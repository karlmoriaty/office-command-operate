# cmd_op revisions

> Generated from `cmd_op help revisions` (v1.4.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Tracked-change review: list pending revisions, accept or reject them (docx).

Usage:
  cmd_op revisions [command] [options]

Options:
  -?, -h, --help  Show help and usage information

Commands:
  list <file>    List pending tracked changes (w:ins / w:del / *PrChange) with author, id and anchored text
  accept <file>  Accept tracked changes: insertions stay, deletions and formatting changes are committed.
  reject <file>  Reject tracked changes: insertions are discarded, deletions restored, formatting reverted.
```

The `revisions` group is the batch surface over the same tracked-change
machinery that `query revision` and `set /revision --prop revision.action=…`
expose. It addresses every revision kind Word produces — insertions and
deletions of runs, runs-inside-moves, paragraph marks, table rows and cells,
and the `*PrChange` formatting records.

## revisions list

```text
Description:
  List pending tracked changes (w:ins / w:del / *PrChange) with author, id and anchored text

Usage:
  cmd_op revisions list <file> [options]

Arguments:
  <file>  Word document (.docx)

Options:
  --json          Output as JSON (AI-friendly)
  -?, -h, --help  Show help and usage information
```

```bash
$ cmd_op revisions list contract.docx
revisions in contract.docx: 33
  [1] ins id=1048590 by Alice  "This run will be marked as an INSERTION."
        /revision[@id=1048590]
```

`--json` returns `{file, format:"docx", count, revisions:[…]}`. Each entry is
the same node shape `query revision` produces: `path` (`/revision[@id=N]`),
`text`, and `format` keys `revision.type` (`ins`, `del`, `moveFrom`, …),
`revision.author`, `revision.date`, `revision.id`, `revision.nativePath`.
Move pairs share one id and are distinguished by type; `revision.nativePath`
points at the paragraph or run the change lives in.

## revisions accept / reject

```text
Description:
  Accept tracked changes: insertions stay, deletions and formatting changes are committed.

Usage:
  cmd_op revisions accept <file> [options]

Arguments:
  <file>  Word document (.docx)

Options:
  --id <id>        Apply to the revision with this stable w:id.
  --all            Apply to every pending revision.
  -o, --out <out>  Write the result to this file instead of editing in place.
  --json           Output as JSON (AI-friendly)
```

`reject` takes the same options. Exactly one of `--all` or `--id N` is
required — anything else is `invalid_value`. The id comes from `revisions list`
(`revision.id`) and is stable across saves.

- **accept** commits insertions, removes deleted content, keeps new formatting,
  and keeps inserted rows/cells while dropping deleted ones.
- **reject** discards insertions, restores deleted text and formatting, and
  restores whole paragraphs, rows and cells deleted as revisions.

Accept/reject runs against a temp copy and is atomically promoted, so a
failure mid-sweep never leaves a half-revised document. `--out` writes to a
new file instead of editing in place.

`--json` returns `{file, out, action, applied, remaining}` where `applied` is
the number of revisions resolved by this call and `remaining` is the count
still pending (nested revisions can surface after a parent is resolved).

An unknown `--id` is `not_found`:

```bash
$ cmd_op revisions accept contract.docx --id 999999 --json
{"success":false,"error":{"code":"not_found","error":"No revision with id 999999 in contract.docx."}}
```

## Related

- `query <file> revision` — raw revision nodes (same enumerator)
- `set <file> '/revision[@type=ins]' --prop revision.action=accept` — filter by
  type or author instead of a single id
- `diff <a> <b>` — see what a reviewer changed before accepting it
- [comments](comments.md) — the annotation side of the same review loop
