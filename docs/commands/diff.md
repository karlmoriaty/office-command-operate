# cmd_op diff

> Generated from `cmd_op help diff` (v1.3.5). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Compare two Office documents. Text mode (default) compares structure line by line: docx = one 'document' section, xlsx = sheets, pptx = slides. --visual compares rendered pixels page by page. Exits 0 when identical, 1 when there are differences, 2 on error.

Usage:
  cmd_op diff <old> <new> [options]

Arguments:
  <old>  Original document (.docx, .xlsx, .pptx)
  <new>  Updated document of the same type

Options:
  --visual                             Compare rendered pixels page by page instead of text. Each side is screenshotted through the same HTML preview pipeline `view screenshot` uses (docx/pptx: native page size, xlsx: one sheet at 1600x1200). Reports per-page change ratio and changed regions; --out keeps the images.
  --page <page>                        --visual only: limit the comparison to pages/slides (N, M-N, or a comma list; xlsx has a single page). Default: every page.
  -o, --out <out>                      --visual only: write <page>-old.png, <page>-new.png and <page>-diff.png (changed pixels in red) into this directory.
  --pixel-tolerance <pixel-tolerance>  --visual only: per-channel difference (0-255) treated as identical (default 8, absorbs antialiasing noise). [default: 8]
  --max-diff-ratio <max-diff-ratio>    --visual only: a page counts as identical when its changed-pixel ratio is at or below this value (default 0; CI runs often use 0.002). [default: 0]
  --json                               Output as JSON (AI-friendly)
  -?, -h, --help                       Show help and usage information
```

## Text mode (default)

Sections follow the document's own structure: docx = one `document` section of
paragraph lines, xlsx = one section per sheet (`{row}: A=value<TAB>B=value`),
pptx = one `slide N` section per slide. The line-level diff uses an LCS with a
common prefix/suffix trim; a section too large for the DP table reports
`simplified: true` and a full replace instead of a minimal diff.

Exit codes: `0` identical, `1` differences, `2` error (including a
`format_mismatch` when the two files are not the same document type).

## Visual mode (`--visual`)

Both sides are rendered with the same HTML preview pipeline `view screenshot`
uses — on the same machine, in the same run — and compared pixel by pixel:

- Viewport: docx = the page's 96-DPI native pixels, pptx = the slide's native
  pixels, xlsx = one screenshot of the active sheet at 1600x1200. The old
  side's viewport is used for both sides, so a page-size change shows up as
  changed pixels instead of a size error.
- A pixel is "changed" when any RGBA channel differs by more than
  `--pixel-tolerance` (default 8, absorbs antialiasing noise).
- Changed pixels are clustered into regions on an 8px grid (largest 32
  regions reported).
- A page is identical when its changed-pixel ratio is at or below
  `--max-diff-ratio` (default 0). CI pipelines usually pass `0.002`.
- `--out <dir>` writes `p001-old.png`, `p001-new.png` and `p001-diff.png`
  (unchanged content dimmed to grayscale, changed pixels in red).

Pages that exist on only one side are reported as `only_old` / `only_new`.
Rendering is deterministic for the same document and machine (verified for
docx, xlsx and pptx: two renders are byte-identical), so a nonzero diff is a
real content difference — but compare runs on the same OS/font setup, because
fonts and browser versions change glyph rasterization.

Exit codes match text mode: `0` identical, `1` differences, `2` error.

```bash
# text diff
cmd_op diff old.docx new.docx --json

# visual regression gate: fail when more than 0.2% of any page changed
cmd_op diff baseline.pptx candidate.pptx --visual --max-diff-ratio 0.002 --out /tmp/diff

# one page only, keep the images for a report
cmd_op diff a.docx b.docx --visual --page 3 --out ./diff-artifacts
```

### JSON shape (`--visual`)

```json
{
  "success": true,
  "data": {
    "format": "docx",
    "mode": "visual",
    "identical": false,
    "tolerance": 8,
    "maxDiffRatio": 0,
    "pageCount": { "old": 2, "new": 2 },
    "pages": [
      {
        "page": 1,
        "status": "changed",
        "diffRatio": 0.001365,
        "changedPixels": 1217,
        "viewport": { "width": 794, "height": 1123 },
        "regions": [{ "x": 312, "y": 96, "w": 176, "h": 16 }],
        "oldImage": "p001-old.png",
        "newImage": "p001-new.png",
        "diffImage": "p001-diff.png"
      }
    ],
    "artifacts": "/tmp/diff"
  }
}
```

`status` is one of `identical`, `changed`, `only_old`, `only_new`. Image fields
appear only with `--out`.
