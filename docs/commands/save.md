# cmd_op save

> Generated from `cmd_op help save` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Flush in-memory changes to disk, keeping the resident running. Run before a non-cmd_op program reads the file (cmd_op's own reads always see edits; a direct disk reader sees the pre-edit file until a flush). A live resident also auto-flushes shortly after going idle (adaptive 2-10s; see CMD_OP_RESIDENT_FLUSH: each|auto|<seconds>|off). No-op if no resident is active.

Usage:
  cmd_op save <file> [options]

Arguments:
  <file>  Office document path

Options:
  --json          Output as JSON (AI-friendly)
  -?, -h, --help  Show help and usage information

```
