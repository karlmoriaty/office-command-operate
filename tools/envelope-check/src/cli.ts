#!/usr/bin/env node
import { parseArgs, USAGE, UsageError, type RunCommand } from "./args.js";
import { SpawnInvoker } from "./client.js";
import { loadScenarios } from "./load.js";
import { formatJson, formatText } from "./report.js";
import { runScenario, type ScenarioResult } from "./runner.js";
import { ScenarioError, type Scenario } from "./scenario.js";

const VERSION = "0.1.0";

async function main(argv: string[]): Promise<number> {
  let command;
  try {
    command = parseArgs(argv);
  } catch (error) {
    if (error instanceof UsageError) {
      process.stderr.write(`error: ${error.message}\n\n${USAGE}`);
      return 2;
    }
    throw error;
  }

  if (command.kind === "help") {
    process.stdout.write(USAGE);
    return 0;
  }
  if (command.kind === "version") {
    process.stdout.write(`envelope-check ${VERSION}\n`);
    return 0;
  }

  let scenarios: Scenario[];
  try {
    scenarios = loadScenarios(command.scenarios);
  } catch (error) {
    if (error instanceof ScenarioError) {
      process.stderr.write(`error: ${error.message}\n`);
      return 2;
    }
    process.stderr.write(`error: ${error instanceof Error ? error.message : String(error)}\n`);
    return 2;
  }

  if (command.kind === "validate") {
    const summary = scenarios.map((scenario) => ({
      name: scenario.name,
      file: scenario.file,
      steps: scenario.steps.length,
    }));
    if (command.json) {
      process.stdout.write(`${JSON.stringify({ ok: true, scenarios: summary }, null, 2)}\n`);
    } else {
      for (const scenario of summary) {
        process.stdout.write(`ok    ${scenario.name} (${scenario.steps} step(s))\n`);
      }
      process.stdout.write(`\n${summary.length} scenario(s) are well-formed\n`);
    }
    return 0;
  }

  const bin = command.bin ?? process.env.CMD_OP_BIN ?? "cmd_op";
  const invoker = new SpawnInvoker({
    bin,
    cwd: command.cwd,
    timeoutMs: command.timeoutMs,
  });
  const results = await runScenarios(scenarios, invoker, command);

  if (command.json) {
    process.stdout.write(`${formatJson(results)}\n`);
  } else {
    process.stdout.write(
      `${formatText(results, { verbose: command.verbose, timings: command.timings })}\n`,
    );
  }
  return results.every((result) => result.ok) ? 0 : 1;
}

async function runScenarios(
  scenarios: Scenario[],
  invoker: SpawnInvoker,
  command: RunCommand,
): Promise<ScenarioResult[]> {
  const results: ScenarioResult[] = [];
  for (const scenario of scenarios) {
    const result = await runScenario(scenario, invoker, { cwd: scenario.cwd ?? command.cwd });
    results.push(result);
    if (!command.json) {
      const status = result.skipped === true
        ? `skipped (${result.skipReason ?? "not applicable"})`
        : result.ok ? "ok" : "failed";
      process.stderr.write(`· ${scenario.name}: ${status}\n`);
    }
  }
  return results;
}

main(process.argv.slice(2))
  .then((code) => {
    process.exitCode = code;
  })
  .catch((error: unknown) => {
    process.stderr.write(`error: ${error instanceof Error ? (error.stack ?? error.message) : String(error)}\n`);
    process.exitCode = 2;
  });
