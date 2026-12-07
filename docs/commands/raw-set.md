# cmd_op raw-set

> Generated from `cmd_op help raw-set` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Modify raw XML in a document part (universal fallback for any OpenXML operation)

Usage:
  cmd_op raw-set <file> <part> [options]

Arguments:
  <file>  Office document path (required even with open/close mode)
  <part>  Part path (e.g. /document, /styles, /Sheet1, /slide[1])

Options:
  --xpath <xpath> (REQUIRED)    XPath to target element(s)
  --action <action> (REQUIRED)  Action: append, prepend, insertbefore, insertafter, replace, remove, setattr
  --xml <xml>                   XML fragment or attr=value for setattr
  --json                        Output as JSON (AI-friendly)
  -?, -h, --help                Show help and usage information

```
