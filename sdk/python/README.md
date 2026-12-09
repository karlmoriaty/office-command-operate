# cmd_op — Python SDK

A **thin** Python SDK for the [cmd_op](https://github.com/karlmoriaty/office-command-operate) **resident pipe**. It does one
thing: forward a cmd_op command to a running resident over its named pipe and
hand back the response — no per-command process spawn, so a loop of edits is
~hundreds of times faster than shelling out to the CLI per command.

"Thin" is the point: there is **no second vocabulary** to learn. A command is the
same dict you'd put in a cmd_op `batch` list; the SDK just carries it over the
pipe. Anything a `doc.set_cell(...)` / `doc.add_paragraph(...)` method would do is
**fully supported** — you just spell it `doc.send({"command": "set", ...})`, with
the exact same effect. One uniform verb instead of dozens of per-element named
methods: same power, nothing extra to memorize, and new cmd_op features work
the day they ship without an SDK update.

## The cmd_op CLI (auto-installed if missing)

`pip install cmd-op-sdk` installs **only this SDK** (the Python library); the
real work is done by the `cmd_op` binary. You don't have to install it
yourself — if `cmd_op` isn't found on your `PATH` (or in the default install
location), the SDK **provisions it on first use**: it runs cmd_op's official
installer (`install.sh` on Linux, `install.ps1` on Windows), fetched
straight from the repository. A one-line notice is
printed before it installs — it never does so silently. Pass `auto_install=False`
to `open()`/`create()` to disable this and require a pre-installed CLI instead.

To install the CLI ahead of time (or to control where it lands):

```bash
python -m cmd_op install      # runs cmd_op's official installer
# …or directly:
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash
# Windows (PowerShell):
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

`cmd_op.install()` does the same from Python. If the CLI can't be found or
installed, the SDK raises a clear error pointing here (never a cryptic
`FileNotFoundError`).

## Install

```bash
pip install cmd-op-sdk            # once published — note: import name is `cmd_op`
# or, from a checkout of this repo:
pip install ./sdk/python
```

The pip/distribution name is `cmd-op-sdk`, but you `import cmd_op`
(distribution name ≠ import name, like `pip install pillow` → `import PIL`).

Zero third-party dependencies (standard library only).

## Quickstart

```python
import cmd_op

# create() makes a new file and returns a live session handle;
# open() does the same for an existing file. Both return a Document.
with cmd_op.create("report.xlsx", "--force") as doc:
    doc.send({"command": "set", "path": "/Sheet1/A1",
              "props": {"text": "Region", "bold": "true"}})
    doc.send({"command": "set", "path": "/Sheet1/B1", "props": {"formula": "=SUM(B2:B9)"}})

    # read one back (returns the parsed JSON envelope)
    node = doc.send({"command": "get", "path": "/Sheet1/A1"})
    print(node["data"]["results"][0]["text"])     # -> Region

    # many edits in ONE pipe round-trip
    doc.batch([
        {"command": "set", "path": "/Sheet1/A2", "props": {"text": "North"}},
        {"command": "set", "path": "/Sheet1/A3", "props": {"text": "South"}},
    ])

    doc.send({"command": "save"})
# leaving `with` closes the resident (which flushes to disk)

# borrow an already-running resident without owning it: skip `with`/close()
d = cmd_op.open("report.xlsx")
print(d.send({"command": "view", "mode": "stats"}, as_json=False))
```

See `demo.py` for a fuller example.

## The command dict

`send(item)` and `batch([item, ...])` take the cmd_op **batch-item** shape:

```jsonc
{ "command": "set",            // or "op"; picks the cmd_op command
  "path": "/Sheet1/A1",        // every key except command/op/props is forwarded
  "props": { "text": "hi" } }  // verbatim as a command argument
```

Keys are cmd_op's own batch fields (`command`/`op`, `path`, `parent`, `type`,
`index`, `after`, `before`, `to`, `selector`, `mode`, `depth`, `part`, `xpath`,
`action`, `xml`) plus a nested `props`. The client maintains no field list of its
own — run `cmd_op help` (or see the batch docs) for the full reference.

`send(..., as_json=False)` requests plain-text output (e.g. `view` / `raw` /
`dump`), mirroring the CLI's `--json` toggle.

## Diff, PDF, and the local HTTP API

```python
import subprocess
import cmd_op

# Structured line diff: {"format", "identical", "added", "removed", "sections"}
result = cmd_op.diff("old.xlsx", "new.xlsx")
print(result["identical"], result["added"], result["removed"])

# PDF export: exporter plugin if installed, else built-in HTML → Chrome/Edge print
pdf_path = cmd_op.export_pdf("report.docx", "report.pdf")

# Talk to a local `cmd_op serve` (start it yourself)
proc = subprocess.Popen([cmd_op.cli_path(), "serve", "--port", "26316"])
api = cmd_op.ServeClient()                 # http://127.0.0.1:26316
api.health()                               # {"ok": True, "name": "cmd_op", "version": ...}
r = api.exec(["diff", "old.xlsx", "new.xlsx"])   # {"exit": 1, "stdout": ..., "stderr": ...}
proc.terminate()
```

Loopback binds need no token; a non-loopback `serve` requires one (pass
`token=...` or set `CMD_OP_SERVE_TOKEN`). This is a local integration surface,
not a hardened server: one command at a time, no TLS or rate limiting — don't
expose it directly to the internet (see `docs/commands/serve.md`).

## Review loop, render regression

```python
import cmd_op

# One atomic review round on a .docx: edit threads, reply, resolve.
round = cmd_op.comments_apply("review.docx", [
    {"commentId": 1, "action": "replace", "text": "End of Q4."},
    {"commentId": 2, "action": "insertAfter", "text": "Approved."},
], reply="Applied — thanks.", resolve=True, output="review-fixed.docx")
# → {"applied", "replied", "resolved", "changes": [...]}

# Accept pending tracked changes (all, or one stable w:id).
res = cmd_op.revisions_accept("contract.docx", all=True, output="contract-final.docx")
# → {"applied", "remaining"}

# Pixel-level regression: differences are a result (identical=False), not an exception.
vis = cmd_op.render_diff("v1.docx", "v2.docx", out_dir=".diff", max_diff_ratio=0.002)
# → {"identical", "pageCount": {...}, "pages": [{"page", "changedRatio", "regions"}]}
```

## Errors & resilience

- Transport/process failures raise `cmd_op.CmdOpError` (`.code` carries the
  exit code). Business outcomes (e.g. `validate` failing, a bad path) are **not**
  exceptions — they live in the returned envelope's `success` field, same as the
  CLI's exit code.
- If the resident has gone (crash, idle-timeout, missing pipe), `send`/`batch`
  transparently restart it and retry once. If it's alive but the pipe is
  unresponsive (busy), they raise rather than risk racing the live resident.

## Use it as an MCP server

The cmd_op binary that this SDK provisions is also an MCP stdio server, so
you can give Claude Code, Cursor, VS Code, LM Studio, or opencode direct
document tools without a separate package:

```bash
cmd_op mcp claude       # also: cursor, vscode, lmstudio, opencode
cmd_op mcp list
```

The generic configuration for any MCP client:

```json
{
  "mcpServers": {
    "cmd_op": {
      "command": "cmd_op",
      "args": ["mcp"]
    }
  }
}
```

## Versioning

This client derives the resident's pipe address from the document path the same
way cmd_op does. That derivation is the one piece coupled to cmd_op
internals, so keep the client version compatible with your installed cmd_op.
