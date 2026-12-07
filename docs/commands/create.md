# cmd_op create

> Generated from `cmd_op help create` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Create a blank Office document

Usage:
  cmd_op create <file> [options]

Arguments:
  <file>  Output file path (.docx, .xlsx, .pptx)

Options:
  --type <type>      Document type (docx, xlsx, pptx) — optional, inferred from file extension
  --force            Overwrite an existing file.
  --locale <locale>  Locale tag (e.g. zh-CN, ja, ko, ar, he) — sets per-script default fonts in docDefaults and enables RTL layout for Arabic / Hebrew / Persian / Urdu and similar locales. Without this flag, the OS user culture (CFLocale on macOS, $LANG on Linux, user UI culture on Windows) is used as the default. Pass --locale en-US to force a deterministic LTR/Latin baseline regardless of the host machine. Default fonts are set for .docx (per-script + RTL), .xlsx and .pptx (theme East-Asian / complex-script fonts; RTL layout is docx-only).
  --minimal          (.docx only) Skip Word's Normal.dotm-style baseline (Calibri 11pt + Normal style + theme1.xml) and emit a raw OOXML-spec docx instead. Use for testing edge cases or producing maximally compact output. Without this flag, the doc carries Word-aligned defaults so it renders identically in Word, other producers, and the cli preview.
  --json             Output as JSON (AI-friendly)
  -?, -h, --help     Show help and usage information

```
