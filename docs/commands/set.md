# cmd_op set

> Generated from `cmd_op help set` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Modify a document node's properties

Usage:
  cmd_op set <file> <path> [options] [[--] <additional arguments>...]]

Arguments:
  <file>  Office document path (required even with open/close mode)
  <path>  DOM path to the element. The 'selected' pseudo-path is deprecated for mutations: use `get selected` to capture path(s) first, then `set <path>` (or a `batch` file for multi-select) so the target lives in the command line, not in transient watch-server state.

Options:
  --prop <prop>        Property to set (key=value)
  --find <find>        Find this text/pattern (literal substring; `r"..."` prefix enables regex). Equivalent to --prop find=VALUE.
  --replace <replace>  Replacement text for --find matches. Equivalent to --prop replace=VALUE.
  --json               Output as JSON (AI-friendly)
  --force              Force write even if document is protected
  -?, -h, --help       Show help and usage information

Additional Arguments:
  Arguments passed to the application that is being run.

```
