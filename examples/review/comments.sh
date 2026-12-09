#!/bin/bash
# comments.sh — build comments.docx, the three-comment fixture behind the
# `comments` command group (docs/commands/comments.md).
#
# Three body paragraphs, each anchored by one review comment from a different
# author. `comments apply` then rewrites the text, replies on each thread and
# resolves them; the sample edits live in apply-edits.json (comment ids 1-3
# are deterministic for a freshly built document).
FILE="$(dirname "$0")/comments.docx"
echo "Building $FILE ..."
rm -f "$FILE"
cmd_op create "$FILE"

cmd_op add "$FILE" /body --type paragraph \
    --prop text="The quarterly sales report is due on Friday."
cmd_op add "$FILE" /body --type paragraph \
    --prop text="Revenue grew 12% year over year."
cmd_op add "$FILE" /body --type paragraph \
    --prop text="Please review the attached chart before publishing."

# Features: comment — anchor text, author, initials. The path is the anchored
# paragraph; the handler range-annotates the paragraph text automatically.
cmd_op add "$FILE" "/body/p[1]" --type comment \
    --prop text="Should this say end of quarter?" --prop author=Alice --prop initials=AL
cmd_op add "$FILE" "/body/p[2]" --type comment \
    --prop text="Verify against the audited numbers." --prop author=Bob --prop initials=BB
cmd_op add "$FILE" "/body/p[3]" --type comment \
    --prop text="Blocking: needs design sign-off." --prop author=Carol --prop initials=CC

cmd_op close "$FILE"
cmd_op validate "$FILE"
echo ""
echo "Comments:"
cmd_op comments list "$FILE"
echo ""
echo "Apply the sample edits (writes applied.docx next to this script):"
echo "  cmd_op comments apply \"$FILE\" --input \"$(dirname "$0")/apply-edits.json\" \\"
echo "      --reply \"Handled in this revision.\" --resolve --author ReviewBot \\"
echo "      --out \"$(dirname "$0")/applied.docx\""
