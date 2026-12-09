import { copyFile, mkdtemp, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { basename, join, resolve } from "node:path";
import type { AssertionFailure, CliInvoker, EnvelopeProblem, JsonObject, JsonValue } from "./types.js";
import { isJsonObject } from "./types.js";
import { applyAssertion } from "./assert.js";
import { expandArgs, metaValue, type Scenario, type ScenarioStep } from "./scenario.js";
import { parseEnvelope } from "./validate.js";

export interface StepResult {
  name: string;
  args: string[];
  ok: boolean;
  exitCode: number | null;
  durationMs: number;
  failures: AssertionFailure[];
  envelopeProblems: EnvelopeProblem[];
  parseError?: string;
  stderr?: string;
}

export interface ScenarioResult {
  name: string;
  ok: boolean;
  /** True when the binary predates the scenario's minVersion. */
  skipped?: boolean;
  skipReason?: string;
  steps: StepResult[];
  failureCount: number;
}

export interface RunOptions {
  cwd?: string;
}

/**
 * Execute every step and collect failures instead of throwing on the first
 * one: one run should tell you everything that is broken.
 */
export async function runScenario(
  scenario: Scenario,
  invoker: CliInvoker,
  options: RunOptions = {},
): Promise<ScenarioResult> {
  if (scenario.minVersion !== undefined) {
    const skipReason = await versionGap(scenario.minVersion, invoker);
    if (skipReason !== undefined) {
      return { name: scenario.name, ok: true, skipped: true, skipReason, steps: [], failureCount: 0 };
    }
  }
  if (scenario.scratch === true) {
    return runScratchScenario(scenario, invoker, options);
  }
  return runSteps(scenario, invoker, options);
}

/**
 * Returns a reason when the CLI is older than `minVersion`, undefined when it
 * is new enough. An unreadable version is treated as too old: the scenario
 * exercises a feature the binary may not have, and guessing "new" would turn
 * an honest skip into a confusing failure.
 */
async function versionGap(minVersion: string, invoker: CliInvoker): Promise<string | undefined> {
  let output = "";
  try {
    const result = await invoker.run(["--version"]);
    output = result.stdout.trim();
  } catch {
    return `requires cmd_op >= ${minVersion} (version could not be read)`;
  }
  const match = /^(\d+)\.(\d+)\.(\d+)/.exec(output);
  if (match === null) return `requires cmd_op >= ${minVersion} (version unreadable: ${output || "empty"})`;
  const actual = match.slice(1, 4).map((part) => Number(part));
  const required = minVersion.split(".").map((part) => Number(part));
  for (let i = 0; i < 3; i += 1) {
    const actualPart = actual[i] ?? 0;
    const requiredPart = required[i] ?? 0;
    if (actualPart > requiredPart) return undefined;
    if (actualPart < requiredPart) return `requires cmd_op >= ${minVersion} (binary is ${match[0]})`;
  }
  return undefined;
}

/**
 * `scratch: true` copies the scenario file into a throwaway directory so the
 * write steps never touch the committed example. The copy keeps the original
 * name, so output paths and messages stay readable.
 */
async function runScratchScenario(
  scenario: Scenario,
  invoker: CliInvoker,
  options: RunOptions,
): Promise<ScenarioResult> {
  const directory = await mkdtemp(join(tmpdir(), "envelope-check-"));
  try {
    let file: string | undefined;
    if (scenario.file !== undefined) {
      const source = resolve(options.cwd ?? process.cwd(), scenario.file);
      file = join(directory, basename(scenario.file));
      await copyFile(source, file);
    }
    return await runSteps({ ...scenario, file }, invoker, options);
  } finally {
    await removeScratch(directory);
  }
}

/**
 * Windows occasionally keeps a just-written file locked for a few dozen
 * milliseconds (indexer, antivirus); retry briefly and never fail the run
 * because temporary cleanup lost a race.
 */
async function removeScratch(directory: string): Promise<void> {
  for (let attempt = 0; attempt < 20; attempt += 1) {
    try {
      await rm(directory, { recursive: true, force: true });
      return;
    } catch {
      await new Promise((resolveDelay) => setTimeout(resolveDelay, 100));
    }
  }
}

async function runSteps(
  scenario: Scenario,
  invoker: CliInvoker,
  options: RunOptions,
): Promise<ScenarioResult> {
  const steps: StepResult[] = [];
  for (const step of scenario.steps) {
    steps.push(await runStep(scenario, step, invoker, options));
  }
  const failureCount = steps.reduce(
    (total, step) =>
      total + step.failures.length + step.envelopeProblems.length + (step.parseError === undefined ? 0 : 1),
    0,
  );
  return {
    name: scenario.name,
    ok: steps.every((step) => step.ok),
    steps,
    failureCount,
  };
}

async function runStep(
  scenario: Scenario,
  step: ScenarioStep,
  invoker: CliInvoker,
  options: RunOptions,
): Promise<StepResult> {
  const failures: AssertionFailure[] = [];
  const envelopeProblems: EnvelopeProblem[] = [];
  let parseError: string | undefined;
  let exitCode: number | null = null;
  let durationMs = 0;
  let stderr = "";
  let args: string[] = [];

  try {
    args = expandArgs(step, scenario);
  } catch (error) {
    return {
      name: step.name,
      args: [],
      ok: false,
      exitCode: null,
      durationMs: 0,
      failures: [{ path: "args", detail: messageOf(error) }],
      envelopeProblems,
    };
  }

  let result;
  try {
    result = await invoker.run(args, step.timeoutMs);
  } catch (error) {
    return {
      name: step.name,
      args,
      ok: false,
      exitCode: null,
      durationMs: 0,
      failures: [{ path: "$invoke", detail: messageOf(error) }],
      envelopeProblems,
    };
  }
  exitCode = result.exitCode;
  durationMs = result.durationMs;
  stderr = result.stderr;

  const expectedExit = step.expectExit ?? 0;
  if (exitCode !== expectedExit) {
    failures.push({
      path: "$exitCode",
      detail: `expected exit ${expectedExit}, got ${exitCode === null ? "signal" : exitCode}${
        stderr.trim() === "" ? "" : ` (stderr: ${firstLine(stderr)})`
      }`,
    });
  }

  const meta: JsonObject = {
    $exitCode: exitCode,
    $stdout: result.stdout,
    $stderr: result.stderr,
  };

  let envelope: JsonValue | undefined;
  if (step.envelope !== "ignore") {
    const parsed = parseEnvelope(result.stdout);
    if (parsed.parseError !== undefined) {
      parseError = parsed.parseError;
      failures.push({ path: "$envelope", detail: parsed.parseError });
    } else {
      envelopeProblems.push(...parsed.problems);
      envelope = parsed.envelope;
    }
  }

  for (const assertion of step.assert) {
    const root = assertion.path.startsWith("$") ? meta : envelope;
    if (root === undefined) {
      failures.push({
        path: assertion.path,
        detail: step.envelope === "ignore" ? "step ignores the envelope, so no value is available" : "no valid envelope to assert against",
      });
      continue;
    }
    try {
      failures.push(...applyAssertion(root, assertion));
    } catch (error) {
      failures.push({ path: assertion.path, detail: messageOf(error) });
    }
  }

  const ok = failures.length === 0 && envelopeProblems.length === 0 && parseError === undefined;
  const stepResult: StepResult = {
    name: step.name,
    args,
    ok,
    exitCode,
    durationMs,
    failures,
    envelopeProblems,
  };
  if (!ok && stderr.trim() !== "") {
    stepResult.stderr = stderr.split("\n").slice(0, 5).join("\n");
  }
  return stepResult;
}

function firstLine(text: string): string {
  const line = text.trim().split("\n")[0] ?? "";
  return line.length > 160 ? `${line.slice(0, 159)}…` : line;
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}

/** Convenience for callers that hold raw JSON and want the same code path. */
export function isEnvelope(value: JsonValue | undefined): value is JsonObject & { success: boolean } {
  return isJsonObject(value) && typeof value.success === "boolean";
}

export { metaValue };
