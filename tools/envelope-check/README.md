# envelope-check

Black-box conformance runner for cmd_op's `--json` envelopes. It drives the
**real binary** with a scenario file, checks the envelope contract, and
asserts on any value inside it — no SDK, no mocks, no knowledge of the CLI
internals.

```bash
npm ci
npm run build

# against a downloaded release
node dist/src/cli.js run scenarios --cli ./cmd_op-win-x64.exe --timings

# or from the repo root, using CMD_OP_BIN
CMD_OP_BIN=./cmd_op node tools/envelope-check/dist/src/cli.js run scenarios
```

Exit codes: `0` all scenarios passed, `1` a step failed, `2` usage error or an
unreadable scenario.

## The envelope contract

Every `--json` command prints one object:

```json
{ "success": true,  "data": { "...": "command specific" } }
{ "success": false, "error": { "code": "not_found", "error": "..." } }
```

cmd_op puts the human-readable failure text in `error.error`;
a generic `error.message` is accepted too. `batch` is the one documented
exception: a failed batch reports per-item outcomes in `data.results` and
carries no envelope-level `error`, so that shape is accepted as well.
`schema` checks this contract on every step (`success` boolean, failed
envelopes carry a non-empty failure text, successful ones never carry an
error). `resilience` is deliberate: a warning banner printed before the JSON is
tolerated by locating the outermost JSON object, while a truncated or
non-JSON result fails the step.

## Scenarios

`scenarios/*.json` are the checked-in suite: Word/Excel/PowerPoint read-back,
the write round-trips (set/add then get/query), batch success and failure, and
the version banner. A scenario names the document it needs and a list of steps:

```json
{
  "name": "excel read-back",
  "file": "examples/excel/cell-formatting.xlsx",
  "steps": [
    {
      "name": "read the first cell",
      "args": ["get", "{file}", "/Sheet1/A1", "--json"],
      "assert": [
        { "path": "success", "equals": true },
        { "path": "data.results[0].text", "equals": "Cell font properties" }
      ]
    },
    {
      "name": "a missing sheet is a clean failure",
      "args": ["get", "{file}", "/NoSuchSheet/A1", "--json"],
      "expectExit": 1,
      "assert": [
        { "path": "success", "equals": false },
        { "path": "error.error", "matches": "." }
      ]
    }
  ]
}
```

`{file}` expands to `file`. `expectExit` defaults to `0`. `envelope` defaults
to `"strict"`; set it to `"ignore"` for commands that do not print JSON
(`--version`, `help`). `timeoutMs` overrides the 120 s default per step.

`minVersion: "n.n.n"` gates a scenario on the binary's `--version`: older
binaries report the scenario as SKIP with the version it needs. Use it when a
scenario exercises a feature that has landed on main but not in the latest
release yet, so the release job stays green until the matching tag is out.

### Write scenarios

Write commands mutate their target, so a scenario that runs `add`, `set` or a
`remove` declares `"scratch": true`. The runner copies `file` into a fresh
temporary directory, points `{file}` at the copy for every step, and deletes
the directory afterwards — the committed example is never modified. Scenario
files without `scratch` still operate on the example in place and are meant for
read-only commands.

### Paths

`a.b[0].c` walks objects and arrays; `[*]` expands to every element and a
wildcard assertion must hold for all of them; `["odd.key"]` addresses keys that
contain dots. `$exitCode`, `$stdout` and `$stderr` address the process result.

### Assertions

| operator | meaning |
| --- | --- |
| `exists` / `absent` | path resolves / does not resolve |
| `equals` | deep equality (object key order ignored) |
| `oneOf` | deep equality against any candidate |
| `close` | numeric absolute difference within `tolerance` (default `1e-9`) |
| `matches` | regular expression (`flags` optional) applies to a string |
| `contains` | substring, or array membership |
| `length` | string length or array length |

Every assertion sets exactly one operator; scenario loading rejects the file
otherwise. Unknown fields are ignored so a scenario can carry notes.

## Commands

```bash
envelope-check run <scenario.json|dir>... [--cli PATH] [--json]
                                       [--verbose] [--timings]
envelope-check validate <scenario.json|dir>...   # parse only, no CLI runs
envelope-check version
```

`--json` prints a machine-readable summary (`ok`, `scenarios`, `steps`,
`failures`, per-step failure lists) for CI annotations.

## Tests

`npm test` runs the unit suite (`node --test`) against a scripted invoker plus
one real `SpawnInvoker` call using the current Node binary, so argument
handling, exit-code capture and envelope parsing are exercised without needing
a cmd_op build. The published-release check lives in CI
(`.github/workflows/envelope-check.yml`), which downloads the latest asset and
runs `scenarios/` on Linux and Windows.
