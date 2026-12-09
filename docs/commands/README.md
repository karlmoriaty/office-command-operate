# Command reference

Generated pages live next to this file. Each page is the output of
`cmd_op help <command>` at generation time; run the command again for the
authoritative, version-matched text.

| Page | Command | Purpose |
|---|---|---|
| [create](create.md) | `create` | Create a blank .docx/.xlsx/.pptx |
| [view](view.md) | `view` | View as text, outline, stats, issues, html, svg, screenshot, pdf, epub |
| [diff](diff.md) | `diff` | Compare two documents line by line (docx/xlsx/pptx) |
| [get](get.md) | `get` | Read one element and its children |
| [query](query.md) | `query` | CSS-like selectors, including row-by-column filters |
| [set](set.md) | `set` | Modify element properties |
| [add](add.md) | `add` | Add an element (or clone from another path) |
| [remove](remove.md) | `remove` | Remove an element |
| [move](move.md) | `move` | Move an element |
| [swap](swap.md) | `swap` | Swap two elements |
| [validate](validate.md) | `validate` | Validate against the OpenXML schema |
| [batch](batch.md) | `batch` | Apply many operations in one pass |
| [comments](comments.md) | `comments` | List review threads; apply edits, reply and resolve in one atomic pass |
| [revisions](revisions.md) | `revisions` | List tracked changes; accept or reject by id or all |
| [dump](dump.md) | `dump` | Serialize a subtree into a replayable batch |
| [import](import.md) | `import` | Import CSV/TSV into a sheet |
| [merge](merge.md) | `merge` | Template merge with JSON data |
| [plugins](plugins.md) | `plugins` | List, inspect and lint plugins (dump-reader JSONL; exporter artifacts) |
| [mcp](mcp.md) | `mcp` | Run the MCP stdio server / register with a client |
| [serve](serve.md) | `serve` | Local HTTP API (`/healthz`, `/v1/exec`) for SDKs and workflow tools |
| [skills](skills.md) | `skills` | Install agent skill definitions |
| [install](install.md) | `install` | Install binary + skills + MCP |
| [load_skill](load_skill.md) | `load_skill` | Print an embedded SKILL.md |
| [watch](watch.md) | `watch` | Live preview server with auto-refresh |
| [unwatch](unwatch.md) | `unwatch` | Stop a running preview server |
| [open](open.md) | `open` | Start the resident (in-memory) process |
| [save](save.md) | `save` | Flush resident changes to disk, keep resident warm |
| [close](close.md) | `close` | Flush and stop the resident |
| [raw](raw.md) | `raw` | View raw XML of a document part |
| [raw-set](raw-set.md) | `raw-set` | Edit raw XML in a document part |
| [add-part](add-part.md) | `add-part` | Create a part and return its relationship id |
| [refresh](refresh.md) | `refresh` | Recalculate TOC fields and cross-references |

## See also

- [README help modes](../README.md) - `help all`, `--json`, `--jsonl`
- [Format reference](../reference/docx.md) - elements, not verbs