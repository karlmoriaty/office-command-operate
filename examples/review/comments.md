# comments.docx — the review-comment fixture

Three paragraphs, each anchored by one comment from a different author. This is
the fixture behind the `comments` command group and the `revisions` scenario's
sibling in `tools/envelope-check`.

- **comments.sh** — builds the document with the CLI.
- **comments.docx** — the generated document (3 open comments, ids 1-3).
- **apply-edits.json** — sample `comments apply` input: replace the text under
  comment 1 and 3, insert an acknowledgement paragraph after comment 2.
- **bad-edits.json** — negative input naming comment 42, which does not exist;
  `comments apply` aborts with `comment_not_found` and writes nothing.

## What a comment is

A docx comment lives in `word/comments.xml`, anchored to a range of the body by
`commentRangeStart` / `commentRangeEnd` / `commentReference`. cmd_op addresses
the thread as `/comments/comment[@commentId=N]`; `query comment` and
`comments list` resolve each one back to its anchored paragraph.

Comment threading (`commentsExtended.xml`) carries replies and the resolved
flag. A reply is another comment with `parentId` pointing at the root; resolving
sets `done` on the root comment.

## List

```bash
cmd_op comments list comments.docx
cmd_op comments list comments.docx --json
```

Each row reports the stable `commentId`, author, date, text, `resolved`,
`parentId`, reply count, and the anchored paragraph path.

## Apply edits as a review round

```bash
cmd_op comments apply comments.docx \
    --input apply-edits.json \
    --reply "Handled in this revision." \
    --resolve --author ReviewBot \
    --out applied.docx
```

`apply-edits.json` entries name a `commentId` and an `action`:

| action | effect |
|---|---|
| `replace` | rewrite the anchored paragraph (or run, with an explicit `path`) |
| `insertAfter` | insert a new paragraph after the anchor |
| `delete` | remove the anchored paragraph |

`--reply` posts one reply to every edited thread; `--resolve` resolves each
root comment afterwards. The whole round is atomic: a bad comment id or a
non-existent anchor aborts before anything is written, and `--out` leaves no
partial copy behind.

## Regenerate

```bash
cd examples/review
bash comments.sh
```

Then run the scenario (builds the runner, then drives the CLI named by
`--bin`, defaulting to `cmd_op` on PATH):

```bash
cd tools/envelope-check
npm run build
node dist/src/cli.js run scenarios/review.json --bin ../../src/cmd_op/bin/Release/net10.0/win-x64/cmd_op.exe
```
