import type { AssertionFailure, EnvelopeProblem } from "./types.js";
import type { ScenarioResult, StepResult } from "./runner.js";

export interface ReportOptions {
  /** Print every passing step; failures are always printed. */
  verbose?: boolean;
  /** Wall-clock time per step. */
  timings?: boolean;
}

export function formatText(results: ScenarioResult[], options: ReportOptions = {}): string {
  const lines: string[] = [];
  for (const scenario of results) {
    if (scenario.skipped === true) {
      lines.push(`SKIP  ${scenario.name} (${scenario.skipReason ?? "not applicable"})`);
      continue;
    }
    lines.push(`${scenario.ok ? "PASS" : "FAIL"}  ${scenario.name}`);
    for (const step of scenario.steps) {
      if (step.ok && options.verbose !== true) {
        continue;
      }
      lines.push(`  ${step.ok ? "ok  " : "bad "} ${step.name}${formatTiming(step, options)}`);
      lines.push(`        ${describeCommand(step)}`);
      for (const failure of step.failures) {
        lines.push(`        ${failure.path}: ${failure.detail}`);
      }
      for (const problem of step.envelopeProblems) {
        lines.push(`        envelope ${problem.path}: ${problem.detail}`);
      }
      if (step.stderr !== undefined) {
        for (const line of step.stderr.split("\n")) {
          lines.push(`        stderr: ${line}`);
        }
      }
    }
  }
  const scenarios = results.length;
  const failedScenarios = results.filter((result) => !result.ok).length;
  const steps = results.reduce((total, result) => total + result.steps.length, 0);
  const failures = results.reduce((total, result) => total + result.failureCount, 0);
  const ok = failedScenarios === 0;
  lines.push("");
  lines.push(
    `${ok ? "ok" : "failed"}: ${scenarios} scenario(s), ${steps} step(s), ${failures} failure(s)` +
      (failedScenarios === 0 ? "" : ` across ${failedScenarios} scenario(s)`),
  );
  return lines.join("\n");
}

function formatTiming(step: StepResult, options: ReportOptions): string {
  return options.timings === true ? `  (${step.durationMs} ms, exit ${step.exitCode ?? "none"})` : "";
}

function describeCommand(step: StepResult): string {
  return `envelope-check: ${step.args.join(" ")}`;
}

export interface JsonReport {
  ok: boolean;
  scenarios: number;
  steps: number;
  failures: number;
  results: Array<{
    name: string;
    ok: boolean;
    skipped?: boolean;
    skipReason?: string;
    steps: Array<{
      name: string;
      ok: boolean;
      args: string[];
      exitCode: number | null;
      durationMs: number;
      failures: AssertionFailure[];
      envelopeProblems: EnvelopeProblem[];
    }>;
  }>;
}

export function formatJson(results: ScenarioResult[]): string {
  const report: JsonReport = {
    ok: results.every((result) => result.ok),
    scenarios: results.length,
    steps: results.reduce((total, result) => total + result.steps.length, 0),
    failures: results.reduce((total, result) => total + result.failureCount, 0),
    results: results.map((result) => ({
      name: result.name,
      ok: result.ok,
      ...(result.skipped === true ? { skipped: true, skipReason: result.skipReason } : {}),
      steps: result.steps.map((step) => ({
        name: step.name,
        ok: step.ok,
        args: step.args,
        exitCode: step.exitCode,
        durationMs: step.durationMs,
        failures: step.failures,
        envelopeProblems: step.envelopeProblems,
      })),
    })),
  };
  return JSON.stringify(report, null, 2);
}
