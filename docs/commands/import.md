# cmd_op import

> Generated from `cmd_op help import` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Import CSV/TSV data into an Excel sheet

Usage:
  cmd_op import <file> <parent-path> [<source-file>] [options]

Arguments:
  <file>         Target Excel file (.xlsx)
  <parent-path>  Sheet path (e.g. /Sheet1)
  <source-file>  Source CSV/TSV file to import (positional, alternative to --file)

Options:
  --file <file>              Source CSV/TSV file to import
  --stdin                    Read CSV/TSV data from stdin
  --format <format>          Data format: csv or tsv (default: inferred from file extension, or csv)
  --delimiter <delimiter>    Field separator, one character — overrides --format and the file extension. For a CSV that is not comma-separated, e.g. the ';' files Excel exports in de-DE / ru-RU and other non-US locales. Takes a literal character (';', '|') or the escape '\t' / 'tab'. A quote or newline is refused: the CSV reader gives those its own meaning.
  --decimal <decimal>        Decimal mark the SOURCE file uses: '.' (default) or ','. Declaring ',' also makes '.' the thousands group, so "1.234,5" imports as 1234.5 and "1,5" as 1.5. Without it a decimal comma is left as text rather than guessed at — "1,234" is 1234 under one convention and 1.234 under the other. Usually paired with --delimiter ';', since a locale that writes 1,5 needs a non-comma separator.
  --header                   First row is header: set AutoFilter and freeze pane
  --start-cell <start-cell>  Starting cell (default: A1) [default: A1]
  --json                     Output as JSON (AI-friendly)
  -?, -h, --help             Show help and usage information

```
