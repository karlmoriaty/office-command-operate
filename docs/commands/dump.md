# cmd_op dump

> Generated from `cmd_op help dump` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Serialize a document subtree into a replayable batch script (round-trip mechanism)

Usage:
  cmd_op dump <file> [<path>] [options]

Arguments:
  <file>  Office document path (.docx, .pptx, or .xlsx)
  <path>  DOM path of the subtree to dump. Defaults to '/' (whole document) when omitted. Supported docx subtree paths: /, /body, /body/p[N], /body/tbl[N], /theme, /settings, /numbering, /styles. Supported pptx subtree paths: /, /presentation, /slide[N], /theme, /notesMaster, /slideMaster[N], /slideLayout[N], /noteSlide[N]. Supported xlsx subtree paths: /, /SheetName, /sheet[N]. Subtree dumps do NOT include resources at sibling paths (styles/numbering/theme; pptx: master/layout/theme; xlsx: workbook settings/named ranges); replay target must already define referenced styles/numIds/layouts. [default: /]

Options:
  --format <format>  Output format (currently: batch) [default: batch]
  -o, --out <out>    Write output to a file instead of stdout
  --json             Output as JSON (AI-friendly)
  -?, -h, --help     Show help and usage information

```
