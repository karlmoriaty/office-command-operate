# Plugin authoring guide

> Companion to [plugins/plugin-protocol.md](../../plugins/plugin-protocol.md).
> The protocol document is normative; this guide is the practical path from
> "I want cmd_op to handle X" to a linted, installed plugin.

A working sample lives at [plugins/examples/exporter-epub](../examples/exporter-epub) —
a dependency-free .NET console app that turns `.docx` into EPUB 3. Reading it
side-by-side with this guide is the fastest way in.

## 1. Pick a kind

cmd_op speaks three plugin kinds. Pick by **what direction the data flows**,
not by what technology you want to use.

```
Is the format native to cmd_op (.docx / .xlsx / .pptx)?
├─ No → do you want cmd_op's full command vocabulary (get/set/add/query/...)
│        to work on it?
│        ├─ Yes → format-handler   (e.g. .hwpx: open, edit, save via JSONL)
│        └─ No, it is read-only input → dump-reader
│                 (e.g. .doc: convert once to .docx, then replay commands)
└─ Yes, and the output is a foreign file (no editing afterwards) → exporter
          (e.g. .docx → .pdf / .epub)
```

| Kind | Direction | Lifetime | IPC | You implement |
| --- | --- | --- | --- | --- |
| `dump-reader` | foreign → native commands | short-lived | stdout JSONL | `dump <file>` → one BatchItem per line |
| `exporter` | native → foreign file | short-lived | none (CLI args) | `export <source> --out <target>` |
| `format-handler` | foreign, edited in place | session | stdin/stdout JSONL | `open <file>` + request loop |

Reserved kinds (`engine`, `transformer`) must not be declared in v1.

## 2. Where the host looks for you

For a request `(kind, ext)`, the first match wins:

1. Environment variable `CMD_OP_PLUGIN_<KIND>_<EXT>` — absolute path to the
   executable. Example: `CMD_OP_PLUGIN_EXPORTER_EPUB=/opt/plugins/epub/plugin`.
   This is the escape hatch for development and CI.
2. `~/.cmd_op/plugins/<kind>/<ext>/plugin(.exe)` — user install.
3. `<cmd_op dir>/plugins/<kind>/<ext>/plugin(.exe)` — bundled install.
4. `PATH` — an executable named `cmd_op-<kind>-<ext>` or `cmd_op-<ext>`.

`<kind>` is kebab-case (`dump-reader`, `exporter`, `format-handler`); `<ext>`
has no leading dot.

**Windows note:** discovery accepts only `plugin.exe` or `plugin` in the
directory forms, and the host spawns it without a shell. `.cmd`, `.js`,
`.bat` launchers **cannot** be discovered — ship a real executable (a
self-contained or framework-dependent .NET app, Go/Rust binary, etc.).

## 3. The manifest (`--info`)

`<plugin> --info` must print one JSON object on stdout and exit 0.

Required: `name`, `version`, `protocol` (= 1), `kinds`, `extensions`,
`runtime`, `idle_timeout_seconds`. For `dump-reader`, also `target`; for
`format-handler`, also `vocabulary`.

```json
{
  "name": "cmd_op-epub",
  "version": "1.0.0",
  "protocol": 1,
  "kinds": ["exporter"],
  "extensions": [".epub"],
  "runtime": "dotnet",
  "idle_timeout_seconds": { "default": 60, "verbs": { "export": 120 } },
  "supports": ["from:docx"],
  "license": "Apache-2.0"
}
```

Notes that trip people up:

- `extensions` is the **target** extension for `exporter` (what you write),
  and the **input** extension for `dump-reader` / `format-handler`.
- `supports` for exporters is matched as `from:<source-ext>`; omit it to
  accept every native source.
- `idle_timeout_seconds.default` must be positive. `0` is rejected in the
  manifest; users can still disable the watchdog at runtime with
  `CMD_OP_PLUGIN_IDLE_TIMEOUT_SECONDS=0`.
- Optional fields: `description`, `tier`, `limits`, `homepage`, `license`.

## 4. Contracts

### 4.1 exporter

```
plugin export <source-file> --out <target-file> [--options <json>]
```

- The source file is **read-only** — the host passes the real path with no
  snapshot. Never write to it; make your own temp copy if you need one.
- Write the target atomically if you can (temp file + rename); a half-written
  `.epub` that the host reports as success is worse than a clean failure.
- Exit codes: `0` success, `2` corrupt input, `3` unsupported feature,
  `4` license expired, `5` protocol mismatch, `6` idle timeout, anything else
  → `plugin_failed`. stderr is shown to the user, so put the reason there.
- Long work must produce activity: print `{"heartbeat":true}` lines on
  **stderr** periodically to reset the idle watchdog.

`cmd_op view <file> <mode>` maps `mode` to the target extension: `pdf` and
`epub` route through exporter plugins (`pdf` additionally has a built-in
fallback when no plugin is installed; `epub` requires a plugin). Adding a new
target format is therefore a plugin, not a CLI change.

### 4.2 dump-reader

```
plugin dump <file>
```

Emit one JSON object per line — a `BatchItem` with `command: "add"`/`"set"`,
`path`, `type`, `props`. A top-level JSON array is rejected with
`corrupt_batch`. Flush each line individually; the idle watchdog uses line
output as the activity signal.

### 4.3 format-handler

```
plugin open <file>
```

The host sends `{"protocol":1,"msg_type":"open","path":...,"editable":...}`
as the first stdin line; reply with `ok` plus a runtime capability snapshot.
After that, read request frames from stdin and write reply frames to stdout,
one JSON object per line. Diagnostics go to stderr; anything else on stdout is
a protocol violation and is reported as `protocol_mismatch`.

## 5. Lint before you ship

```sh
cmd_op plugins lint <plugin.exe> --fixture <sample input> --json
```

- **exporter** — runs `export <fixture> --out <tmp>` and validates the artifact
  as the contract: for `.epub`, the OCF container rules (stored `mimetype`
  first, `META-INF/container.xml`, parseable OPF, manifest hrefs resolve,
  spine idrefs resolve, nav document, XHTML content); for `.pdf`, the
  `%PDF-` header and `%%EOF` trailer. Exit 1 if any check fails.
- **dump-reader** — runs `dump <fixture>` and validates every `add`/`set`
  prop key against the target-format schemas.

Fixture resolution: `--fixture <path>` → `$CMD_OP_LINT_FIXTURE`. There is no
bundled default; pin a small representative file in CI.

## 6. Debugging

- `cmd_op plugins list` shows everything discovered, with warnings
  (missing idle timeout, unknown kind, unsupported `target`).
- `cmd_op plugins info <name>` prints the parsed manifest.
- Run the plugin by hand exactly as the host does — same argv, same cwd —
  and check stdout/stderr. Most "plugin failed" reports are a nonzero exit
  with the real message on stderr.
- If the host says `plugin_idle_timeout`, your process produced no output for
  the whole budget: either log progress, heartbeat, or raise
  `idle_timeout_seconds.verbs.<verb>`.

## 7. Checklist

- [ ] `--info` prints valid JSON, exits 0, protocol = 1
- [ ] Executable is discoverable (real binary, correct directory name)
- [ ] Read-only behavior on the source path (exporter / dump-reader)
- [ ] Exit codes follow §6.5; stderr says what failed
- [ ] `plugins lint` passes on a representative fixture
- [ ] End-to-end run through `cmd_op view` (exporter) or `cmd_op add` path
      (dump-reader) works, including the error path when the plugin is absent
