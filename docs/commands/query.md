# cmd_op query

> Generated from `cmd_op help query` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Query document elements with CSS-like selectors

Usage:
  cmd_op query <file> <selector> [options]

Arguments:
  <file>      Office document path (required even with open/close mode)
  <selector>  CSS-like selector: element type, [attribute] predicates with = != ~= > < >= <= and and/or, '>' child combinator, ',' union, and a positional [N] (e.g. paragraph[style=Normal] > run[font!=Arial], row[2]). Pseudo-classes: :contains(text) — xlsx/pptx also accept the shorthand elem:text — plus :empty, :has(formula) and :no-alt. There is no :lt() / :nth-child() / :first: use the positional [N] instead.

Options:
  --json             Output as JSON (AI-friendly)
  --find <find>      Filter results to elements containing this text (case-insensitive substring)
  --compact          One line per element in document order: path<TAB>[label]<TAB>"text(truncated at 60, … mark)"; empty text shows (empty); tables fold to [table RxC]. Final line is always 'total: N of M elements / K slides' (pptx) or 'total: N of M elements' (docx — never gains a container segment): N = element lines above (lineCount-1 == N proves you read everything), M = all top-level frames. Full-document listing: selector '*' lists all top-level frames/blocks in document order and makes N == M (docx '*' folds tables without descending into cell paragraphs; 'paragraph, table' descends). Labels are a closed set (pptx: title/placeholder/textbox/shape/picture/chart/connector/group/equation + 'table RxC'; docx: style name). This format is a stability contract: columns/labels may be added, never changed or reordered. pptx/docx only (xlsx: use 'view text --range'). Add columns with --fields.
  --fields <fields>  Comma-separated Format keys appended as extra k=v columns in --compact output (e.g. x,y,width)
  -?, -h, --help     Show help and usage information

```
