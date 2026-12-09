# cmd_op comments

> Generated from `cmd_op help comments` (v1.4.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Review comments: list open threads, or apply edits, reply and resolve them in one pass.

Usage:
  cmd_op comments [command] [options]

Options:
  -?, -h, --help  Show help and usage information

Commands:
  list <file>   List comments with author, date, anchored text/path and resolved state
  apply <file>  Apply a JSON edit list to the commented document, optionally replying and resolving. All-or-nothing: any bad selector aborts without writing.
```

The `comments` group covers the review round on docx (and reads pptx). It sits
on top of the existing `add` / `set` / `remove` primitives — no new file format
knowledge — and adds the two workflows review loops actually need: *see every
thread in one list* and *act on a whole review in one atomic pass*.

## comments list

```text
Description:
  List comments with author, date, anchored text/path and resolved state

Usage:
  cmd_op comments list <file> [options]

Arguments:
  <file>  Document (.docx or .pptx)

Options:
  --json          Output as JSON (AI-friendly)
  -?, -h, --help  Show help and usage information
```

Each row reports the stable `commentId`, author, date, text, the resolved
state, the `parentId` for replies, the reply count on a root thread, and the
anchored paragraph path:

```bash
$ cmd_op comments list review.docx
comments in review.docx: 3
  [1] /comments/comment[@commentId=1]  by Alice 2026-12-09T15:05:41Z state=open
        "Should this say end of quarter?"
  [2] /comments/comment[@commentId=2]  by Bob 2026-12-09T15:05:41Z state=open reply-to=1
        "Yes — changing it now."
```

`--json` returns `{file, format, count, comments:[…]}`; each entry is
`{path, id, author, date, text, resolved, parentId, replies, anchoredTo}`.

For pptx, legacy per-slide comments and modern (`p188`) comments are both
listed, with `path` pointing at the slide element. `resolved` is null when the
format carries no resolved flag (legacy pptx comments).

## comments apply

```text
Description:
  Apply a JSON edit list to the commented document, optionally replying and resolving. All-or-nothing: any bad selector aborts without writing.

Usage:
  cmd_op comments apply <file> [options]

Arguments:
  <file>  Word document (.docx)

Options:
  -i, --input <input> (REQUIRED)  JSON edit list: [{commentId, path?, action: replace|insertAfter|delete, text?}]. path defaults to the comment's anchored paragraph.
  --reply <reply>                 Post this text as a reply on every edited comment thread.
  --resolve                       Mark every edited comment as resolved.
  --author <author>               Author name for replies (default cmd_op).
  -o, --out <out>                 Write the result to this file instead of editing in place.
  --json                          Output as JSON (AI-friendly)
```

The input is a JSON array; one entry per comment acted on:

```json
[
  { "commentId": 1, "action": "replace",     "text": "Due at the end of the quarter." },
  { "commentId": 2, "action": "insertAfter", "text": "Audited totals are in Appendix B." },
  { "commentId": 3, "action": "delete" }
]
```

| action | target |
|---|---|
| `replace` | rewrite the anchored paragraph, or a `run` when `path` names one |
| `insertAfter` | insert a new paragraph (with `text`) after the anchor |
| `delete` | remove the anchored paragraph |

`path` defaults to the comment's anchored paragraph and accepts any `get`
path (`/body/p[3]`, `/body/tbl[1]/tr[2]/tc[1]/p[1]`). Two optional flags run
per edited thread, in this order: `--reply <text>` posts one reply, then
`--resolve` marks the root comment done.

The pass is **atomic**. Validation happens before any write: an unknown
`commentId` fails with `comment_not_found`, a bad `path` or an element that
is neither a paragraph nor a run fails with `bad_selector`. On failure the
command exits non-zero, writes nothing, and — with `--out` — leaves no partial
copy behind. `--out` refuses to overwrite the source file; without it the
document is edited in place through a temp copy and atomically promoted.

`--json` returns `{file, out, applied, replied, resolved, changes:[{commentId, action, path}]}`.

## Related

- `add <file> /body/p[N] --type comment --prop text=…` — add a comment
- `set <file> /comments/comment[@commentId=N] --prop done=true` — resolve one
- `query <file> comment` — raw comment nodes with reply threading
- [revisions](revisions.md) — accept or reject tracked changes
