# cmd_op remove

> Generated from `cmd_op help remove` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Remove an element from the document

Usage:
  cmd_op remove <file> <path> [options]

Arguments:
  <file>  Office document path (required even with open/close mode)
  <path>  DOM path of the element to remove

Options:
  --shift <shift>  (Excel cell only) Shift surrounding cells to fill the gap: left | up. For full row/col delete with metadata adjustments, target the row/col path directly.
  --prop <prop>    Modifier property (key=value). Phase 4: --prop trackChange.author=<name> on a Word Run or Paragraph path records a w:del revision instead of physically deleting.
  --json           Output as JSON (AI-friendly)
  -?, -h, --help   Show help and usage information

```
