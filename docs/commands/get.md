# cmd_op get

> Generated from `cmd_op help get` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Get a document node by path

Usage:
  cmd_op get <file> [<path>] [options]

Arguments:
  <file>  Office document path (required even with open/close mode)
  <path>  DOM path (e.g. /body/p[1]) or 'selected' to read the current watch selection [default: /]

Options:
  --depth <depth>  Depth of child nodes to include [default: 1]
  --save <save>    Extract the backing binary payload (picture/ole/media) to this file path
  --json           Output as JSON (AI-friendly)
  -?, -h, --help   Show help and usage information

```
