import assert from "node:assert/strict";
import { readFile, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { basename, join } from "node:path";
import test from "node:test";
import { result, ScriptedInvoker } from "../src/client.js";
import { runScenario } from "../src/runner.js";
import { parseScenario } from "../src/scenario.js";

function scenario(step: unknown): ReturnType<typeof parseScenario> {
  return parseScenario({ name: "test", file: "book.xlsx", steps: [step] });
}

test("a passing step runs the expanded command and checks the envelope", async () => {
  const invoker = new ScriptedInvoker([
    result('{"success":true,"data":{"results":[{"children":[{"path":"/Sheet1/A1","text":"hello"}]}]}}'),
  ]);
  const report = await runScenario(
    scenario({
      name: "read",
      args: ["get", "{file}", "/Sheet1/A1", "--json"],
      assert: [
        { path: "success", equals: true },
        { path: "data.results[0].children[0].text", equals: "hello" },
      ],
    }),
    invoker,
  );
  assert.equal(report.ok, true);
  assert.equal(report.failureCount, 0);
  assert.deepEqual(invoker.calls, [["get", "book.xlsx", "/Sheet1/A1", "--json"]]);
});

test("wrong exit codes and failed assertions are both reported", async () => {
  const invoker = new ScriptedInvoker([result('{"success":true}', 3, "boom")]);
  const report = await runScenario(
    scenario({ args: ["get", "{file}", "/Sheet1/A1", "--json"], assert: [{ path: "success", equals: false }] }),
    invoker,
  );
  assert.equal(report.ok, false);
  const failures = report.steps[0]?.failures ?? [];
  assert.equal(failures.length, 2);
  assert.equal(failures[0]?.path, "$exitCode");
  assert.match(failures[0]?.detail ?? "", /expected exit 0, got 3/);
  assert.equal(failures[1]?.path, "success");
});

test("expectExit honours the documented failure path", async () => {
  const invoker = new ScriptedInvoker([
    result('{"success":false,"error":{"code":"not_found","message":"no sheet"}}', 1),
  ]);
  const report = await runScenario(
    scenario({
      args: ["get", "{file}", "/Nope/A1", "--json"],
      expectExit: 1,
      assert: [
        { path: "success", equals: false },
        { path: "error.code", equals: "not_found" },
      ],
    }),
    invoker,
  );
  assert.equal(report.ok, true);
});

test("non-JSON output fails in strict mode and passes in ignore mode", async () => {
  const strict = await runScenario(
    scenario({ args: ["--version"], expectExit: 0, assert: [] }),
    new ScriptedInvoker([result("cmd_op 1.2.5")]),
  );
  assert.equal(strict.ok, false);
  assert.match(strict.steps[0]?.failures[0]?.detail ?? "", /not JSON/);

  const ignored = await runScenario(
    scenario({
      args: ["--version"],
      expectExit: 0,
      envelope: "ignore",
      assert: [{ path: "$stdout", matches: "^cmd_op \\d+\\.\\d+\\.\\d+" }],
    }),
    new ScriptedInvoker([result("cmd_op 1.2.5\n")]),
  );
  assert.equal(ignored.ok, true);
});

test("meta paths expose exit code, stdout and stderr", async () => {
  const report = await runScenario(
    scenario({
      args: ["--version"],
      envelope: "ignore",
      assert: [
        { path: "$exitCode", equals: 0 },
        { path: "$stdout", contains: "1.2.5" },
        { path: "$stderr", equals: "" },
      ],
    }),
    new ScriptedInvoker([result("1.2.5\n", 0, "")]),
  );
  assert.equal(report.ok, true);
});

test("an invocation error fails the step without throwing", async () => {
  const invoker = {
    async run(): Promise<never> {
      throw new Error("spawn ENOENT");
    },
  };
  const report = await runScenario(scenario({ args: ["get", "{file}"], assert: [] }), invoker);
  assert.equal(report.ok, false);
  assert.equal(report.steps[0]?.failures[0]?.path, "$invoke");
});

test("results keep duration and exit code for the report", async () => {
  const report = await runScenario(
    scenario({ args: ["get", "{file}", "--json"], assert: [{ path: "success", equals: true }] }),
    new ScriptedInvoker([result('{"success":true}', 0)]),
  );
  assert.equal(report.steps[0]?.exitCode, 0);
  assert.ok((report.steps[0]?.durationMs ?? 0) >= 0);
});

test("scratch copies the file and keeps the original untouched", async () => {
  const source = join(tmpdir(), "envelope-check-source.xlsx");
  await writeFile(source, "original");
  const calls: string[][] = [];
  try {
    const invoker = {
      async run(args: string[]) {
        calls.push(args);
        assert.notEqual(args[1], source);
        assert.equal(basename(args[1] ?? ""), "envelope-check-source.xlsx");
        await writeFile(args[1] ?? "", "mutated");
        return result('{"success":true,"data":"Updated"}', 0);
      },
    };
    const report = await runScenario(
      parseScenario({
        name: "write round-trip",
        file: source,
        scratch: true,
        steps: [
          {
            name: "set",
            args: ["set", "{file}", "/Sheet1/A1", "--prop", "value=1", "--json"],
            assert: [{ path: "success", equals: true }],
          },
        ],
      }),
      invoker,
    );
    assert.equal(report.ok, true);
    assert.equal(calls.length, 1);
    assert.equal(await readFile(source, "utf8"), "original");
    await assert.rejects(readFile(calls[0]?.[1] ?? "", "utf8"));
  } finally {
    await rm(source, { force: true });
  }
});

test("a scenario above the binary's version is skipped, not failed", async () => {
  const invoker = new ScriptedInvoker([result("1.2.9\n")]);
  const report = await runScenario(
    parseScenario({
      name: "future feature",
      minVersion: "1.3.0",
      steps: [{ args: ["--version"], envelope: "ignore" }],
    }),
    invoker,
  );
  assert.equal(report.ok, true);
  assert.equal(report.skipped, true);
  assert.equal(report.steps.length, 0);
  assert.match(report.skipReason ?? "", />= 1\.3\.0/);
  assert.deepEqual(invoker.calls, [["--version"]]);
});

test("a scenario at or above minVersion runs normally", async () => {
  const invoker = new ScriptedInvoker([result("1.3.5\n"), result('{"success":true}')]);
  const report = await runScenario(
    parseScenario({
      name: "current feature",
      minVersion: "1.3.5",
      steps: [{ args: ["diff", "--json"], assert: [{ path: "success", equals: true }] }],
    }),
    invoker,
  );
  assert.equal(report.skipped, undefined);
  assert.equal(report.ok, true);
  assert.deepEqual(invoker.calls, [["--version"], ["diff", "--json"]]);
});

test("an unreadable version skips instead of failing", async () => {
  const invoker = new ScriptedInvoker([result("not-a-version\n")]);
  const report = await runScenario(
    parseScenario({
      name: "broken version",
      minVersion: "1.0.0",
      steps: [{ args: ["--version"], envelope: "ignore" }],
    }),
    invoker,
  );
  assert.equal(report.ok, true);
  assert.equal(report.skipped, true);
});
