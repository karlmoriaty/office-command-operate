import type { Assertion } from "./assert.js";
import type { JsonValue } from "./types.js";
import { isJsonObject } from "./types.js";

/**
 * A scenario is a JSON file: one target file plus a list of CLI steps with
 * assertions over the envelopes those steps print.
 *
 *   {
 *     "name": "excel read-back",
 *     "file": "examples/excel/cell-formatting.xlsx",
 *     "env": { "CMD_OP_NO_UPDATE": "1" },
 *     "steps": [
 *       {
 *         "name": "read A1",
 *         "args": ["get", "{file}", "/Sheet1/A1", "--json"],
 *         "assert": [
 *           { "path": "success", "equals": true },
 *           { "path": "data.results[0].children[0].path", "equals": "/Sheet1/A1" }
 *         ]
 *       }
 *     ]
 *   }
 */
export interface ScenarioStep {
  name: string;
  args: string[];
  expectExit?: number;
  envelope?: "strict" | "ignore";
  timeoutMs?: number;
  assert: Assertion[];
}

export interface Scenario {
  name: string;
  description?: string;
  file?: string;
  /**
   * Minimum CLI version the scenario targets (`n.n.n`). The runner asks the
   * binary for `--version` and skips the scenario when it is older, so a
   * scenario may land on main before the matching release ships.
   */
  minVersion?: string;
  /**
   * Copy `file` into a fresh temporary directory before the run and point
   * `{file}` at the copy. Lets a scenario exercise `add`/`set` against a
   * committed example without mutating the repository checkout.
   */
  scratch?: boolean;
  cwd?: string;
  env?: Record<string, string>;
  steps: ScenarioStep[];
}

export class ScenarioError extends Error {
  readonly issues: string[];

  constructor(source: string, issues: string[]) {
    super(`${source}: ${issues.join("; ")}`);
    this.name = "ScenarioError";
    this.issues = issues;
  }
}

const STEP_ENVELOPE = new Set(["strict", "ignore"]);

export function parseScenario(raw: unknown, source = "scenario"): Scenario {
  const issues: string[] = [];
  if (!isJsonObject(raw)) {
    throw new ScenarioError(source, ["scenario must be a JSON object"]);
  }
  const name = raw.name;
  if (typeof name !== "string" || name.trim() === "") {
    issues.push("'name' must be a non-empty string");
  }
  const file = raw.file;
  if (file !== undefined && typeof file !== "string") {
    issues.push("'file' must be a string when present");
  }
  const cwd = raw.cwd;
  if (cwd !== undefined && typeof cwd !== "string") {
    issues.push("'cwd' must be a string when present");
  }
  const scratch = raw.scratch;
  if (scratch !== undefined && typeof scratch !== "boolean") {
    issues.push("'scratch' must be a boolean when present");
  }
  const minVersion = raw.minVersion;
  if (minVersion !== undefined && (typeof minVersion !== "string" || !/^\d+\.\d+\.\d+$/.test(minVersion))) {
    issues.push("'minVersion' must be a version string like 1.2.3 when present");
  }
  const env = raw.env;
  if (env !== undefined) {
    if (!isJsonObject(env)) {
      issues.push("'env' must be an object of strings");
    } else {
      for (const [key, value] of Object.entries(env)) {
        if (typeof value !== "string") {
          issues.push(`env.${key} must be a string`);
        }
      }
    }
  }

  const steps = raw.steps;
  const parsedSteps: ScenarioStep[] = [];
  if (!Array.isArray(steps) || steps.length === 0) {
    issues.push("'steps' must be a non-empty array");
  } else {
    steps.forEach((step, index) => {
      const at = `steps[${index}]`;
      if (!isJsonObject(step)) {
        issues.push(`${at} must be an object`);
        return;
      }
      const stepName = step.name;
      if (stepName !== undefined && (typeof stepName !== "string" || stepName.trim() === "")) {
        issues.push(`${at}.name must be a non-empty string when present`);
      }
      const args = step.args;
      if (!Array.isArray(args) || args.length === 0) {
        issues.push(`${at}.args must be a non-empty array of strings`);
      } else if (args.some((arg) => typeof arg !== "string")) {
        issues.push(`${at}.args must contain only strings`);
      }
      const expectExit = step.expectExit;
      if (expectExit !== undefined && (typeof expectExit !== "number" || !Number.isInteger(expectExit))) {
        issues.push(`${at}.expectExit must be an integer`);
      }
      const envelope = step.envelope;
      if (envelope !== undefined && (typeof envelope !== "string" || !STEP_ENVELOPE.has(envelope))) {
        issues.push(`${at}.envelope must be "strict" or "ignore"`);
      }
      const assert = step.assert;
      const assertions: Assertion[] = [];
      if (assert !== undefined && !Array.isArray(assert)) {
        issues.push(`${at}.assert must be an array`);
      } else if (Array.isArray(assert)) {
        assert.forEach((entry, assertionIndex) => {
          const where = `${at}.assert[${assertionIndex}]`;
          if (!isJsonObject(entry)) {
            issues.push(`${where} must be an object`);
            return;
          }
          const assertion = entry as unknown as Assertion;
          if (typeof assertion.path !== "string" || assertion.path.trim() === "") {
            issues.push(`${where}.path must be a non-empty string`);
            return;
          }
          const operators = ["exists", "absent", "equals", "oneOf", "close", "matches", "contains", "length"].filter(
            (operator) => operator in entry,
          );
          if (operators.length !== 1) {
            issues.push(`${where} must set exactly one of exists/absent/equals/oneOf/close/matches/contains/length`);
            return;
          }
          assertions.push(assertion);
        });
      }
      parsedSteps.push({
        name: typeof stepName === "string" && stepName.trim() !== "" ? stepName : `step ${index + 1}`,
        args: Array.isArray(args) ? args.filter((arg): arg is string => typeof arg === "string") : [],
        expectExit: typeof expectExit === "number" ? expectExit : 0,
        envelope: envelope === "ignore" ? "ignore" : "strict",
        timeoutMs: typeof step.timeoutMs === "number" ? step.timeoutMs : undefined,
        assert: assertions,
      });
    });
  }

  if (issues.length > 0) {
    throw new ScenarioError(source, issues);
  }
  return {
    name: name as string,
    description: typeof raw.description === "string" ? raw.description : undefined,
    file: file as string | undefined,
    minVersion: minVersion as string | undefined,
    scratch: scratch === true,
    cwd: cwd as string | undefined,
    env: env as Record<string, string> | undefined,
    steps: parsedSteps,
  };
}

/** Replace `{file}` in every argument; an unset file is an authoring error. */
export function expandArgs(step: ScenarioStep, scenario: Scenario): string[] {
  return step.args.map((arg) => {
    if (!arg.includes("{file}")) {
      return arg;
    }
    if (scenario.file === undefined) {
      throw new Error(`scenario '${scenario.name}' uses {file} but does not define 'file'`);
    }
    return arg.split("{file}").join(scenario.file);
  });
}

/** Values that assertions can reach with a `$`-prefixed path. */
export function metaValue(path: string, meta: { exitCode: number | null; stdout: string; stderr: string }): JsonValue | undefined {
  switch (path) {
    case "$exitCode":
      return meta.exitCode;
    case "$stdout":
      return meta.stdout;
    case "$stderr":
      return meta.stderr;
    default:
      return undefined;
  }
}
