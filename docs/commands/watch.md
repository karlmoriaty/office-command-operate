# cmd_op watch

> Generated from `cmd_op help watch` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Start a live preview server that refreshes when cmd_op modifies the document (external edits are not detected). Subcommands (mark/unmark/marks/goto) operate on the running preview.

Usage:
  cmd_op watch <file> [command] [options]

Arguments:
  <file>  Office document path (.pptx, .xlsx, .docx)

Options:
  --port <port>   HTTP port for preview server [default: 26315]
  -?, -h, --help  Show help and usage information

Commands:
  mark <file> <path>  Attach an in-memory advisory mark to a document element via the watch process. Path must be in data-path format (e.g. /body/p[1]); 'selected' marks all selected elements.
  unmark <file>       Remove marks from the watch process. Specify --path <data-path> or --all.
  marks <file>        List all marks currently held by the watch process.
  goto <file> <path>  Scroll the running watch viewer(s) to the given element. Path resolves to an HTML anchor; broadcast to all SSE clients of the file. Word: paragraph, table, table row, table cell.

```
