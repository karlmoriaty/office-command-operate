// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

using System.CommandLine;
using System.Text;
using System.Text.Json.Nodes;
using CmdOp.Core;
using CmdOp.Handlers;

namespace CmdOp;

static partial class CommandBuilder
{
    private const int DiffCellCap = 4_000_000; // 2000x2000 lines; DP memory ~16MB

    private sealed record DiffSection(string Name, List<string> Lines);
    private sealed record DiffChange(string Type, string Line);

    private static Command BuildDiffCommand(Option<bool> jsonOption)
    {
        var oldArg = new Argument<FileInfo>("old") { Description = "Original document (.docx, .xlsx, .pptx)" };
        var newArg = new Argument<FileInfo>("new") { Description = "Updated document of the same type" };
        var visualOpt = new Option<bool>("--visual")
        {
            Description = "Compare rendered pixels page by page instead of text. Each side is screenshotted through the same HTML preview pipeline `view screenshot` uses (docx/pptx: native page size, xlsx: one sheet at 1600x1200). Reports per-page change ratio and changed regions; --out keeps the images.",
        };
        var pageOpt = new Option<string?>("--page")
        {
            Description = "--visual only: limit the comparison to pages/slides (N, M-N, or a comma list; xlsx has a single page). Default: every page.",
        };
        var outOpt = new Option<string?>("--out", "-o")
        {
            Description = "--visual only: write <page>-old.png, <page>-new.png and <page>-diff.png (changed pixels in red) into this directory.",
        };
        var toleranceOpt = new Option<int>("--pixel-tolerance")
        {
            Description = "--visual only: per-channel difference (0-255) treated as identical (default 8, absorbs antialiasing noise).",
            DefaultValueFactory = _ => 8,
        };
        var maxRatioOpt = new Option<double>("--max-diff-ratio")
        {
            Description = "--visual only: a page counts as identical when its changed-pixel ratio is at or below this value (default 0; CI runs often use 0.002).",
            DefaultValueFactory = _ => 0.0,
        };
        var diffCommand = new Command("diff",
            "Compare two Office documents. Text mode (default) compares structure line by line: docx = one 'document' section, xlsx = sheets, pptx = slides. --visual compares rendered pixels page by page. Exits 0 when identical, 1 when there are differences, 2 on error.");
        diffCommand.Add(oldArg);
        diffCommand.Add(newArg);
        diffCommand.Add(visualOpt);
        diffCommand.Add(pageOpt);
        diffCommand.Add(outOpt);
        diffCommand.Add(toleranceOpt);
        diffCommand.Add(maxRatioOpt);
        diffCommand.Add(jsonOption);
        diffCommand.SetAction(result => { var json = result.GetValue(jsonOption); return SafeRun(() =>
        {
            var oldFile = result.GetValue(oldArg)!;
            var newFile = result.GetValue(newArg)!;
            var visual = result.GetValue(visualOpt);
            var pageSpec = result.GetValue(pageOpt);
            var outDir = result.GetValue(outOpt);
            var tolerance = result.GetValue(toleranceOpt);
            var maxDiffRatio = result.GetValue(maxRatioOpt);

            if (!visual)
            {
                if (pageSpec != null || outDir != null)
                    throw new CliException("--page and --out only apply with --visual.")
                    { Code = "invalid_value", Suggestion = "Add --visual, or drop --page/--out for a text diff." };
                using var oldHandler = DocumentHandlerFactory.Open(oldFile.FullName);
                using var newHandler = DocumentHandlerFactory.Open(newFile.FullName);

                var oldKind = DiffKind(oldHandler);
                var newKind = DiffKind(newHandler);
                if (oldKind != newKind)
                    throw new CliException($"Cannot compare {oldKind} with {newKind}; both files must be the same document type.")
                    {
                        Code = "format_mismatch",
                        Suggestion = "Pass two .docx, two .xlsx, or two .pptx files.",
                    };

                var oldSections = DiffSections(oldHandler);
                var newSections = DiffSections(newHandler);
                var resultData = BuildDiffResult(oldKind, oldSections, newSections);

                if (json)
                    Console.WriteLine(OutputFormatter.WrapEnvelope(resultData.ToJsonString(OutputFormatter.PublicJsonOptions)));
                else
                    Console.WriteLine(RenderDiffText(oldKind, resultData));

                return resultData["identical"]?.GetValue<bool>() == true ? 0 : 1;
            }

            if (tolerance < 0 || tolerance > 255)
                throw new CliException($"Invalid --pixel-tolerance value: {tolerance} (expected 0-255).") { Code = "invalid_value" };
            if (maxDiffRatio < 0 || maxDiffRatio > 1)
                throw new CliException($"Invalid --max-diff-ratio value: {maxDiffRatio} (expected 0-1).") { Code = "invalid_value" };

            using var oldVisual = DocumentHandlerFactory.Open(oldFile.FullName);
            using var newVisual = DocumentHandlerFactory.Open(newFile.FullName);
            var oldVisualKind = DiffKind(oldVisual);
            var newVisualKind = DiffKind(newVisual);
            if (oldVisualKind != newVisualKind)
                throw new CliException($"Cannot compare {oldVisualKind} with {newVisualKind}; both files must be the same document type.")
                {
                    Code = "format_mismatch",
                    Suggestion = "Pass two .docx, two .xlsx, or two .pptx files.",
                };
            if (oldVisualKind is not ("docx" or "xlsx" or "pptx"))
                throw new CliException($"--visual is only supported for .docx, .xlsx and .pptx (got {oldVisualKind}).")
                { Code = "unsupported_type" };

            var visualResult = BuildVisualDiffResult(oldVisualKind, oldVisual, newVisual, pageSpec, outDir,
                tolerance, maxDiffRatio);

            if (json)
                Console.WriteLine(OutputFormatter.WrapEnvelope(visualResult.ToJsonString(OutputFormatter.PublicJsonOptions)));
            else
                Console.WriteLine(RenderVisualDiffText(oldVisualKind, visualResult));

            return visualResult["identical"]?.GetValue<bool>() == true ? 0 : 1;
        }, json, errorExitCode: 2); });
        return diffCommand;
    }

    private static string DiffKind(IDocumentHandler handler) => handler switch
    {
        WordHandler => "docx",
        ExcelHandler => "xlsx",
        PowerPointHandler => "pptx",
        _ => "text",
    };

    /// <summary>
    /// Flatten a document into named, ordered line sections. Uses the same
    /// structured text view as `view ... text --json` so the diff agrees with
    /// what the user sees.
    /// </summary>
    private static List<DiffSection> DiffSections(IDocumentHandler handler)
    {
        var sections = new List<DiffSection>();
        if (handler is WordHandler)
        {
            var j = handler.ViewAsTextJson() as JsonObject;
            var lines = new List<string>();
            foreach (var node in (j?["elements"] as JsonArray) ?? new JsonArray())
            {
                if (node is not JsonObject el) continue;
                var text = el["text"]?.GetValue<string>();
                if (!string.IsNullOrEmpty(text)) lines.Add(text);
            }
            sections.Add(new DiffSection("document", lines));
            return sections;
        }

        if (handler is ExcelHandler)
        {
            var j = handler.ViewAsTextJson() as JsonObject;
            foreach (var node in (j?["sheets"] as JsonArray) ?? new JsonArray())
            {
                if (node is not JsonObject sheet) continue;
                var name = sheet["name"]?.GetValue<string>() ?? "sheet";
                var lines = new List<string>();
                foreach (var rowNode in (sheet["rows"] as JsonArray) ?? new JsonArray())
                {
                    if (rowNode is not JsonObject row) continue;
                    var rowNum = row["row"]?.GetValue<int>() ?? 0;
                    var cells = new StringBuilder();
                    if (row["cells"] is JsonObject cellObj)
                    {
                        foreach (var (cellRef, cellVal) in cellObj
                                     .OrderBy(kv => ColumnIndex(kv.Key)))
                        {
                            if (cells.Length > 0) cells.Append('\t');
                            cells.Append(ColumnName(cellRef)).Append('=').Append(cellVal?.GetValue<string>() ?? "");
                        }
                    }
                    if (cells.Length > 0) lines.Add($"{rowNum}: {cells}");
                }
                sections.Add(new DiffSection(name, lines));
            }
            return sections;
        }

        if (handler is PowerPointHandler)
        {
            var j = handler.ViewAsTextJson() as JsonObject;
            foreach (var node in (j?["slides"] as JsonArray) ?? new JsonArray())
            {
                if (node is not JsonObject slide) continue;
                var index = slide["index"]?.GetValue<int>() ?? (sections.Count + 1);
                var lines = new List<string>();
                foreach (var textNode in (slide["texts"] as JsonArray) ?? new JsonArray())
                {
                    var text = textNode?.GetValue<string>();
                    if (string.IsNullOrEmpty(text)) continue;
                    lines.AddRange(text.Replace("\r\n", "\n").Split('\n').Where(l => l.Length > 0));
                }
                sections.Add(new DiffSection($"slide {index}", lines));
            }
            return sections;
        }

        // Plugin-backed formats: fall back to their plain-text view as one section.
        var raw = handler.ViewAsText() ?? "";
        sections.Add(new DiffSection("content",
            raw.Replace("\r\n", "\n").Split('\n').Where(l => l.Length > 0).ToList()));
        return sections;
    }

    private static JsonObject BuildDiffResult(string kind, List<DiffSection> oldSections, List<DiffSection> newSections)
    {
        var added = 0;
        var removed = 0;
        var sectionsArray = new JsonArray();

        var newByName = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < newSections.Count; i++) newByName[newSections[i].Name] = i;

        var emitted = new HashSet<int>();
        foreach (var oldSection in oldSections)
        {
            if (newByName.TryGetValue(oldSection.Name, out var ni))
            {
                emitted.Add(ni);
                var (changes, simplified) = DiffLines(oldSection.Lines, newSections[ni].Lines);
                var secAdded = changes.Count(c => c.Type == "added");
                var secRemoved = changes.Count(c => c.Type == "removed");
                added += secAdded;
                removed += secRemoved;
                var obj = SectionObject(oldSection.Name,
                    changes.Count == 0 ? "identical" : "changed", secAdded, secRemoved, changes);
                if (simplified) obj["simplified"] = true;
                sectionsArray.Add((JsonNode)obj);
            }
            else
            {
                removed += oldSection.Lines.Count;
                sectionsArray.Add((JsonNode)SectionObject(oldSection.Name, "only_old", 0, oldSection.Lines.Count,
                    oldSection.Lines.Select(l => new DiffChange("removed", l)).ToList()));
            }
        }
        for (var i = 0; i < newSections.Count; i++)
        {
            if (emitted.Contains(i)) continue;
            added += newSections[i].Lines.Count;
            sectionsArray.Add((JsonNode)SectionObject(newSections[i].Name, "only_new", newSections[i].Lines.Count, 0,
                newSections[i].Lines.Select(l => new DiffChange("added", l)).ToList()));
        }

        return new JsonObject
        {
            ["format"] = kind,
            ["identical"] = added == 0 && removed == 0,
            ["added"] = added,
            ["removed"] = removed,
            ["sections"] = sectionsArray,
        };
    }

    private static JsonObject SectionObject(string name, string status, int added, int removed, List<DiffChange> changes)
    {
        var changesArray = new JsonArray();
        foreach (var c in changes)
            changesArray.Add((JsonNode)new JsonObject { ["type"] = c.Type, ["line"] = c.Line });
        return new JsonObject
        {
            ["name"] = name,
            ["status"] = status,
            ["added"] = added,
            ["removed"] = removed,
            ["changes"] = changesArray,
        };
    }

    /// <summary>
    /// Line-level LCS diff. Common prefix/suffix are trimmed first; the DP
    /// table is capped to keep memory bounded on pathological inputs, in which
    /// case the middle is reported as a full replace (still a valid diff, just
    /// not minimal).
    /// </summary>
    private static (List<DiffChange> Changes, bool Simplified) DiffLines(List<string> a, List<string> b)
    {
        var prefix = 0;
        while (prefix < a.Count && prefix < b.Count && a[prefix] == b[prefix]) prefix++;
        var endA = a.Count;
        var endB = b.Count;
        while (endA > prefix && endB > prefix && a[endA - 1] == b[endB - 1]) { endA--; endB--; }

        var n = endA - prefix;
        var m = endB - prefix;
        var changes = new List<DiffChange>();
        if (n == 0)
        {
            for (var j = prefix; j < endB; j++) changes.Add(new DiffChange("added", b[j]));
            return (changes, false);
        }
        if (m == 0)
        {
            for (var i = prefix; i < endA; i++) changes.Add(new DiffChange("removed", a[i]));
            return (changes, false);
        }

        if ((long)n * m > DiffCellCap)
        {
            for (var i = prefix; i < endA; i++) changes.Add(new DiffChange("removed", a[i]));
            for (var j = prefix; j < endB; j++) changes.Add(new DiffChange("added", b[j]));
            return (changes, true);
        }

        var dp = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
            for (var j = m - 1; j >= 0; j--)
                dp[i, j] = a[prefix + i] == b[prefix + j]
                    ? dp[i + 1, j + 1] + 1
                    : Math.Max(dp[i + 1, j], dp[i, j + 1]);

        var x = 0;
        var y = 0;
        while (x < n && y < m)
        {
            if (a[prefix + x] == b[prefix + y]) { x++; y++; }
            else if (dp[x + 1, y] >= dp[x, y + 1]) changes.Add(new DiffChange("removed", a[prefix + x++]));
            else changes.Add(new DiffChange("added", b[prefix + y++]));
        }
        while (x < n) changes.Add(new DiffChange("removed", a[prefix + x++]));
        while (y < m) changes.Add(new DiffChange("added", b[prefix + y++]));
        return (changes, false);
    }

    private static JsonObject BuildVisualDiffResult(string kind, IDocumentHandler oldHandler, IDocumentHandler newHandler,
        string? pageSpec, string? outDir, int tolerance, double maxDiffRatio)
    {
        var (oldCount, newCount) = VisualPageCounts(kind, oldHandler, newHandler);
        var maxCount = Math.Max(oldCount, newCount);
        var pages = VisualPageList(pageSpec, maxCount, allowList: kind != "pptx");
        var artifactsDir = outDir == null ? null : Path.GetFullPath(outDir);
        if (artifactsDir != null) Directory.CreateDirectory(artifactsDir);

        var pageEntries = new JsonArray();
        var anyDifference = false;
        foreach (var page in pages)
        {
            var oldHas = page <= oldCount;
            var newHas = page <= newCount;
            var reference = oldHas ? oldHandler : newHandler;
            var (vw, vh) = kind == "xlsx" ? (1600, 1200) : VisualViewport(reference);
            var pageFilter = kind == "xlsx" ? null : page.ToString(System.Globalization.CultureInfo.InvariantCulture);

            var oldPng = oldHas ? RenderVisualPagePng(oldHandler, pageFilter, vw, vh, page, "old", artifactsDir) : null;
            var newPng = newHas ? RenderVisualPagePng(newHandler, pageFilter, vw, vh, page, "new", artifactsDir) : null;
            try
            {
                var oldImg = oldPng != null ? PngCodec.DecodeFile(oldPng) : null;
                var newImg = newPng != null ? PngCodec.DecodeFile(newPng) : null;
                string status;
                double ratio;
                long changed;
                List<DiffRegion> regions;
                if (oldImg != null && newImg != null)
                {
                    var pageDiff = PixelDiff.Compare(oldImg, newImg, tolerance);
                    ratio = pageDiff.DiffRatio;
                    changed = pageDiff.ChangedPixels;
                    regions = pageDiff.Regions;
                    status = ratio <= maxDiffRatio ? "identical" : "changed";
                    if (artifactsDir != null && status == "changed")
                    {
                        var diffImage = PixelDiff.BuildDiffImage(oldImg, newImg, tolerance);
                        File.WriteAllBytes(Path.Combine(artifactsDir, PageArtifactName(page, "diff")), PngCodec.Encode(diffImage));
                    }
                }
                else
                {
                    status = oldHas ? "only_old" : "only_new";
                    ratio = 1.0;
                    regions = [];
                    var side = oldImg ?? newImg!;
                    changed = (long)side.Width * side.Height;
                }

                if (status != "identical") anyDifference = true;
                var entry = new JsonObject
                {
                    ["page"] = page,
                    ["status"] = status,
                    ["diffRatio"] = Math.Round(ratio, 6),
                    ["changedPixels"] = changed,
                    ["viewport"] = new JsonObject { ["width"] = oldImg?.Width ?? newImg!.Width, ["height"] = oldImg?.Height ?? newImg!.Height },
                    ["regions"] = RegionsJson(regions),
                };
                if (artifactsDir != null)
                {
                    if (oldPng != null) entry["oldImage"] = PageArtifactName(page, "old");
                    if (newPng != null) entry["newImage"] = PageArtifactName(page, "new");
                    if (status == "changed") entry["diffImage"] = PageArtifactName(page, "diff");
                }
                pageEntries.Add((JsonNode)entry);
            }
            finally
            {
                if (artifactsDir == null)
                {
                    if (oldPng != null) TryDelete(oldPng);
                    if (newPng != null) TryDelete(newPng);
                }
            }
        }

        var result = new JsonObject
        {
            ["format"] = kind,
            ["mode"] = "visual",
            ["identical"] = !anyDifference,
            ["tolerance"] = tolerance,
            ["maxDiffRatio"] = maxDiffRatio,
            ["pageCount"] = new JsonObject { ["old"] = oldCount, ["new"] = newCount },
            ["pages"] = pageEntries,
        };
        if (artifactsDir != null) result["artifacts"] = artifactsDir;
        return result;
    }

    private static (int Old, int New) VisualPageCounts(string kind, IDocumentHandler oldHandler, IDocumentHandler newHandler)
    {
        if (kind == "docx")
        {
            var oldCount = DocxPreviewPageCount((WordHandler)oldHandler)
                ?? throw new CliException("Could not determine the old document's page count for --visual.")
                { Code = "render_failed", Suggestion = "Visual diff needs a Chrome/Edge/Chromium headless browser to lay pages out." };
            var newCount = DocxPreviewPageCount((WordHandler)newHandler)
                ?? throw new CliException("Could not determine the new document's page count for --visual.")
                { Code = "render_failed", Suggestion = "Visual diff needs a Chrome/Edge/Chromium headless browser to lay pages out." };
            return (oldCount, newCount);
        }
        if (kind == "pptx")
            return (((PowerPointHandler)oldHandler).GetSlideCount(), ((PowerPointHandler)newHandler).GetSlideCount());
        return (1, 1); // xlsx: one screenshot of the active sheet
    }

    private static List<int> VisualPageList(string? pageSpec, int maxCount, bool allowList)
    {
        if (string.IsNullOrWhiteSpace(pageSpec)) return Enumerable.Range(1, maxCount).ToList();
        ValidateDocxPageSpec(pageSpec);
        if (!allowList && pageSpec.Contains(','))
            throw new CliException($"--page {pageSpec}: pptx pages must be a single slide (N) or a contiguous range (M-N).")
            { Code = "invalid_value", Suggestion = "Use --page M-N, or run one comparison per slide." };
        var pages = ParseDocxPageSelection(pageSpec, int.MaxValue);
        if (pages.Count == 0 || pages[^1] > maxCount)
            throw new CliException($"--page {pageSpec} out of range (total pages: {maxCount}).") { Code = "out_of_range" };
        return pages;
    }

    private static (int W, int H) VisualViewport(IDocumentHandler handler) => handler switch
    {
        WordHandler docx => docx.GetPageNativePixels(),
        PowerPointHandler ppt => ppt.GetSlideNativePixels(),
        _ => (1600, 1200),
    };

    private static string? RenderVisualPagePng(IDocumentHandler handler, string? pageFilter, int width, int height,
        int page, string side, string? artifactsDir)
    {
        var html = RenderViewHtml(handler, pageFilter, null, null);
        if (html == null) return null;
        var token = Guid.NewGuid().ToString("N");
        var tmpHtml = Path.Combine(Path.GetTempPath(), $"cmd_op_diff_{token}.html");
        var png = artifactsDir != null
            ? Path.Combine(artifactsDir, PageArtifactName(page, side))
            : Path.Combine(Path.GetTempPath(), $"cmd_op_diff_{token}.png");
        try
        {
            File.WriteAllText(tmpHtml, html);
            var capture = CmdOp.Core.HtmlScreenshot.Capture(tmpHtml, png, width, height);
            if (!capture.Ok || !File.Exists(png))
                throw new CliException($"Could not render page {page} ({side}) for visual diff: {capture.Error ?? "screenshot failed"}.")
                { Code = "render_failed", Suggestion = "Install Chrome, Edge or Chromium — visual diff renders through the headless HTML preview." };
            return png;
        }
        finally { TryDelete(tmpHtml); }
    }

    private static string PageArtifactName(int page, string side) =>
        $"p{page:D3}-{side}.png";

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* best effort */ }
    }

    private static JsonArray RegionsJson(List<DiffRegion> regions)
    {
        var arr = new JsonArray();
        foreach (var r in regions)
            arr.Add((JsonNode)new JsonObject { ["x"] = r.X, ["y"] = r.Y, ["w"] = r.W, ["h"] = r.H });
        return arr;
    }

    private static string RenderVisualDiffText(string kind, JsonObject result)
    {
        var sb = new StringBuilder();
        var identical = result["identical"]?.GetValue<bool>() == true;
        var pages = (result["pages"] as JsonArray) ?? new JsonArray();
        var tolerance = result["tolerance"]?.GetValue<int>() ?? 8;
        if (identical)
        {
            sb.AppendLine($"{kind}: identical ({pages.Count} page{(pages.Count == 1 ? "" : "s")}, tolerance {tolerance})");
            return sb.ToString().TrimEnd('\r', '\n');
        }

        var changedPages = pages.Count(n => n?["status"]?.GetValue<string>() != "identical");
        sb.AppendLine($"{kind}: {changedPages} of {pages.Count} pages differ (tolerance {tolerance})");
        foreach (var node in pages)
        {
            if (node is not JsonObject page) continue;
            var pageNo = page["page"]?.GetValue<int>() ?? 0;
            var status = page["status"]?.GetValue<string>() ?? "";
            var ratio = page["diffRatio"]?.GetValue<double>() ?? 0;
            var regions = (page["regions"] as JsonArray)?.Count ?? 0;
            switch (status)
            {
                case "identical":
                    sb.AppendLine($"page {pageNo}: identical");
                    break;
                case "changed":
                    sb.AppendLine($"page {pageNo}: changed ({ratio * 100:0.###}% pixels, {regions} region{(regions == 1 ? "" : "s")})");
                    break;
                case "only_old":
                    sb.AppendLine($"page {pageNo}: only in old");
                    break;
                case "only_new":
                    sb.AppendLine($"page {pageNo}: only in new");
                    break;
            }
        }
        if (result["artifacts"]?.GetValue<string>() is { } artifacts)
            sb.AppendLine($"images: {artifacts}");
        return sb.ToString().TrimEnd('\r', '\n');
    }

    private static string RenderDiffText(string kind, JsonObject result)    {
        var sb = new StringBuilder();
        var added = result["added"]?.GetValue<int>() ?? 0;
        var removed = result["removed"]?.GetValue<int>() ?? 0;
        if (added == 0 && removed == 0)
        {
            sb.AppendLine($"{kind}: identical");
            return sb.ToString().TrimEnd('\r', '\n');
        }
        sb.AppendLine($"{kind}: {added} added, {removed} removed");
        foreach (var node in (result["sections"] as JsonArray) ?? new JsonArray())
        {
            if (node is not JsonObject section) continue;
            var status = section["status"]?.GetValue<string>() ?? "";
            if (status == "identical") continue;
            sb.AppendLine($"{section["name"]?.GetValue<string>()} ({status})");
            foreach (var changeNode in (section["changes"] as JsonArray) ?? new JsonArray())
            {
                if (changeNode is not JsonObject change) continue;
                var marker = change["type"]?.GetValue<string>() == "added" ? "+" : "-";
                sb.Append("  ").Append(marker).Append(' ')
                  .AppendLine(change["line"]?.GetValue<string>() ?? "");
            }
            if (section["simplified"]?.GetValue<bool>() == true)
                sb.AppendLine("  [diff simplified: section too large for minimal comparison]");
        }
        return sb.ToString().TrimEnd('\r', '\n');
    }

    private static string ColumnName(string cellRef) =>
        new string(cellRef.TakeWhile(char.IsLetter).ToArray());

    private static int ColumnIndex(string cellRef)
    {
        var idx = 0;
        foreach (var ch in cellRef)
        {
            if (!char.IsLetter(ch)) break;
            idx = idx * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
        }
        return idx;
    }
}
