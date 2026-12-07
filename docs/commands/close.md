# cmd_op close

> Generated from `cmd_op help close` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Flush in-memory changes to disk and stop the resident (releases the file). Use 'save' instead to flush but keep the resident warm. Either is needed before a non-cmd_op program reads the file; a live resident also auto-flushes shortly after going idle (adaptive 2-10s; see CMD_OP_RESIDENT_FLUSH: each|auto|<seconds>|off).

Usage:
  cmd_op close <file> [options]

Arguments:
  <file>  Office document path (required even with open/close mode)

Options:
  --json          Output as JSON (AI-friendly)
  -?, -h, --help  Show help and usage information

```
