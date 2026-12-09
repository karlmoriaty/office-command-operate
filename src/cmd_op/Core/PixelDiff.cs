// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>Axis-aligned pixel box in the compared viewport.</summary>
internal sealed record DiffRegion(int X, int Y, int W, int H);

internal sealed record PagePixelDiff(double DiffRatio, long ChangedPixels, List<DiffRegion> Regions);

/// <summary>
/// Pixel comparison for `diff --visual`. Two captures are equal when every
/// channel of every pixel is within <c>tolerance</c>; changed pixels are
/// clustered into regions on an 8px grid (4-neighbour components) so the
/// caller can point a human/agent at the part of the page that moved.
/// </summary>
internal static class PixelDiff
{
    private const int GridCell = 8;
    private const int MaxRegions = 32;

    public static PagePixelDiff Compare(PngImage a, PngImage b, int tolerance)
    {
        if (a.Width != b.Width || a.Height != b.Height)
            throw new CliException($"Cannot compare rasters of different sizes ({a.Width}x{a.Height} vs {b.Width}x{b.Height}).")
            { Code = "size_mismatch" };

        var w = a.Width;
        var h = a.Height;
        var pa = a.Rgba;
        var pb = b.Rgba;
        var cellCols = (w + GridCell - 1) / GridCell;
        var changedCells = new bool[(long)cellCols * ((h + GridCell - 1) / GridCell)];
        long changed = 0;

        for (var y = 0; y < h; y++)
        {
            var rowBase = y * w * 4;
            for (var x = 0; x < w; x++)
            {
                var i = rowBase + x * 4;
                if (Math.Abs(pa[i] - pb[i]) <= tolerance
                    && Math.Abs(pa[i + 1] - pb[i + 1]) <= tolerance
                    && Math.Abs(pa[i + 2] - pb[i + 2]) <= tolerance
                    && Math.Abs(pa[i + 3] - pb[i + 3]) <= tolerance)
                    continue;
                changed++;
                changedCells[(long)(y / GridCell) * cellCols + x / GridCell] = true;
            }
        }

        var total = (long)w * h;
        var ratio = total == 0 ? 0 : (double)changed / total;
        if (changed == 0) return new PagePixelDiff(0, 0, []);

        return new PagePixelDiff(ratio, changed, FindRegions(changedCells, cellCols, w, h));
    }

    /// <summary>Render the difference: dimmed grayscale of <paramref name="a"/> with changed pixels in red.</summary>
    public static PngImage BuildDiffImage(PngImage a, PngImage b, int tolerance)
    {
        if (a.Width != b.Width || a.Height != b.Height)
            throw new CliException("Cannot diff rasters of different sizes.") { Code = "size_mismatch" };
        var w = a.Width;
        var h = a.Height;
        var pa = a.Rgba;
        var pb = b.Rgba;
        var outImage = PngImage.Create(w, h);
        var dst = outImage.Rgba;

        for (var y = 0; y < h; y++)
        {
            var rowBase = y * w * 4;
            for (var x = 0; x < w; x++)
            {
                var i = rowBase + x * 4;
                var changed = Math.Abs(pa[i] - pb[i]) > tolerance
                              || Math.Abs(pa[i + 1] - pb[i + 1]) > tolerance
                              || Math.Abs(pa[i + 2] - pb[i + 2]) > tolerance
                              || Math.Abs(pa[i + 3] - pb[i + 3]) > tolerance;
                if (changed)
                {
                    dst[i] = 255; dst[i + 1] = 0; dst[i + 2] = 0; dst[i + 3] = 255;
                }
                else
                {
                    // Rec. 601 luma at 35% keeps unchanged content legible without
                    // competing with the red highlights.
                    var luma = (byte)((pa[i] * 299 + pa[i + 1] * 587 + pa[i + 2] * 114) / 1000 * 0.35);
                    dst[i] = dst[i + 1] = dst[i + 2] = luma;
                    dst[i + 3] = 255;
                }
            }
        }
        return new PngImage { Width = w, Height = h, Rgba = dst };
    }

    private static List<DiffRegion> FindRegions(bool[] cells, int cols, int w, int h)
    {
        var rows = cells.Length / cols;
        var visited = new bool[cells.Length];
        var regions = new List<DiffRegion>();
        var stack = new Stack<int>();

        for (var idx = 0; idx < cells.Length; idx++)
        {
            if (!cells[idx] || visited[idx]) continue;
            visited[idx] = true;
            stack.Push(idx);
            int minCol = int.MaxValue, minRow = int.MaxValue, maxCol = -1, maxRow = -1;

            while (stack.Count > 0)
            {
                var cur = stack.Pop();
                var cy = cur / cols;
                var cx = cur % cols;
                minCol = Math.Min(minCol, cx);
                minRow = Math.Min(minRow, cy);
                maxCol = Math.Max(maxCol, cx);
                maxRow = Math.Max(maxRow, cy);

                void Visit(int nx, int ny)
                {
                    if (nx < 0 || ny < 0 || nx >= cols || ny >= rows) return;
                    var ni = ny * cols + nx;
                    if (!cells[ni] || visited[ni]) return;
                    visited[ni] = true;
                    stack.Push(ni);
                }

                Visit(cx - 1, cy);
                Visit(cx + 1, cy);
                Visit(cx, cy - 1);
                Visit(cx, cy + 1);
            }

            var x0 = minCol * GridCell;
            var y0 = minRow * GridCell;
            var x1 = Math.Min(w, (maxCol + 1) * GridCell);
            var y1 = Math.Min(h, (maxRow + 1) * GridCell);
            regions.Add(new DiffRegion(x0, y0, x1 - x0, y1 - y0));
        }

        regions.Sort((r1, r2) => ((long)r2.W * r2.H).CompareTo((long)r1.W * r1.H));
        if (regions.Count > MaxRegions) regions.RemoveRange(MaxRegions, regions.Count - MaxRegions);
        return regions;
    }
}
