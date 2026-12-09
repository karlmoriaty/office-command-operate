# cmd_op mcp

> Generated from `cmd_op help mcp` (v1.5.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Usage:
  cmd_op mcp                    Start MCP stdio server (for AI agents)
  cmd_op mcp <target>           Register cmd_op with an MCP client
  cmd_op mcp uninstall <target> Unregister cmd_op from an MCP client
  cmd_op mcp list               Show registration status across all clients

Targets: lms (LM Studio), claude (Claude Code), cursor, vscode (Copilot), opencode
```

Bare `cmd_op mcp` speaks JSON-RPC 2.0 over stdio (one JSON object per line) and
is a **thin proxy**: every call runs the same command line a terminal would.
There is no second vocabulary and no per-command schema to drift — the model
discovers verbs, flags and element schemas by running `help`.

## Tools

The server advertises four tools.

| Tool | Purpose | Required args |
|---|---|---|
| `cmd_op` | Run any cmd_op command line. | `command` |
| `run` | Alias of `cmd_op` — same `command` arg. | `command` |
| `diff_render` | Pixel-level rendered comparison of two documents. | `a`, `b` |
| `view_screenshot` | Render a page/contact sheet and return a PNG image block. | `file` |

`cmd_op` / `run` take one union-typed `command` argument — either a single
string (`"view deck.pptx text"`) or a pre-split argv array (use the array form
when an argument contains spaces or quotes). A leading `cmd_op` is optional.
The tool description also appends the always-on skill-trigger summary, so the
agent can load the right skill without carrying every routing description in
context.

### `diff_render`

Renders both sides through the same headless pipeline as `view screenshot` and
reports per-page changed-pixel ratio and changed regions. A difference is a
normal result — `identical: false`, not a tool error — so an agent can loop
"edit → render → re-check" without handling exceptions.

| Arg | Type | Meaning |
|---|---|---|
| `a` | string | Original document (`.docx` / `.xlsx` / `.pptx`). |
| `b` | string | Updated document, same type as `a`. |
| `out_dir` | string | Keep `<page>-old.png`, `-new.png`, `-diff.png` here. |
| `page` | string | Limit to pages/slides: `N`, `M-N`, or a comma list. |
| `pixel_tolerance` | integer | Per-channel delta treated as identical (default 8). |
| `max_diff_ratio` | number | Ratio a page may change and still count as identical (default 0; CI often uses 0.002). |

### `view_screenshot`

Returns the rendered page (or whole-document contact sheet) as an MCP image
content block alongside a short text block — for visual audits where extracted
text is not enough.

| Arg | Type | Meaning |
|---|---|---|
| `file` | string | Office document path. |
| `page` | string | Page filter (e.g. `1`, `2-5`). Screenshot default: `1`. |
| `grid` | string | Contact-sheet columns; bare or `auto` picks a square-ish count. |
| `range` | string | Restrict to a region: xlsx cell range or an element data-path. |
| `render` | string | `auto` (default), `native` (Word/PowerPoint on Windows), `html`. |
| `width` / `height` | integer | Viewport px (default 1600×1200). |
| `out` | string | Keep the PNG at this path (otherwise inline only). |

## Protocol behavior

- Unknown tool names return JSON-RPC error `-32602` listing the available tools.
- A command that exits nonzero is reported as a tool result with `isError: true`
  and the CLI's stderr — not a transport failure.
- `diff` exit 1 (differences found) is a **result**, not an error.
- Long-running verbs are not runnable: `serve` and `watch` come back as a tool
  error rather than blocking the stdio server.

## Registering with a client

```bash
cmd_op mcp claude       # also: cursor, vscode, lmstudio (lms), opencode
cmd_op mcp list         # what each client currently has registered
cmd_op mcp uninstall cursor
```

For any other client, point it at the stdio server:

```json
{
  "mcpServers": {
    "cmd_op": { "command": "cmd_op", "args": ["mcp"] }
  }
}
```
