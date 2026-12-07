# cmd_op merge

> Generated from `cmd_op help merge` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Merge template with JSON data, replacing {{key}} placeholders

Usage:
  cmd_op merge <template> <output> [options]

Arguments:
  <template>  Template file path (.docx, .xlsx, .pptx) with {{key}} placeholders
  <output>    Output file path

Options:
  --data <data> (REQUIRED)  JSON data or path to .json file
  --force                   Overwrite an existing output file.
  --json                    Output as JSON (AI-friendly)
  -?, -h, --help            Show help and usage information

```
