# cmd_op diff

> Generated from `cmd_op help diff` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Compare two Office documents line by line. Sections follow the format: docx = one 'document' section, xlsx = sheets, pptx = slides. Exits 0 when identical, 1 when there are differences, 2 on error.

Usage:
  cmd_op diff <old> <new> [options]

Arguments:
  <old>  Original document (.docx, .xlsx, .pptx)
  <new>  Updated document of the same type

Options:
  --json          Output as JSON (AI-friendly)
  -?, -h, --help  Show help and usage information
```

## Behavior

- **docx** — one section named `document`; each paragraph/equation line is compared.
- **xlsx** — one section per sheet; each non-empty row becomes `"<row>: A=value<TAB>B=value"` (cells sorted by column).
- **pptx** — one section per slide; each non-empty text run line is compared.

Exit codes: `0` identical, `1` differences found, `2` error (unreadable file, format mismatch, …). JSON output wraps `{format, identical, added, removed, sections[]}` in the standard envelope; each section carries `{name, status, added, removed, changes[{type,line}]}` with `status` = `identical | changed | only_old | only_new`.

## Examples

```bash
cmd_op diff contract-v1.docx contract-v2.docx
cmd_op diff budget-old.xlsx budget-new.xlsx --json
cmd_op diff deck-before.pptx deck-after.pptx
```
