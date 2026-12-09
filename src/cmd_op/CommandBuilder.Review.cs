// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0
//
// Review workflow commands: `comments` (list / apply) and `revisions`
// (list / accept / reject). These compose the generic get/query/set/add
// primitives into the two loops a reviewer actually runs:
//
//   comments list  → what do reviewers want changed, and where
//   comments apply → make the edit, reply, and resolve in one atomic pass
//   revisions list → what tracked changes are pending
//   revisions accept|reject → commit or discard them
//
// Mutations are all-or-nothing: edits replay against a temp copy and are
// promoted over the target (or written to --out) only when every step
// succeeded, so a bad selector never leaves a half-edited document.

using System.CommandLine;
using System.Text.Json;
using System.Text.Json.Nodes;
using CmdOp.Core;
using CmdOp.Handlers;

namespace CmdOp;

static partial class CommandBuilder
{
    private static Command BuildCommentsCommand(Option<bool> jsonOption)
    {
        var commentsCommand = new Command("comments",
            "Review comments: list open threads, or apply edits, reply and resolve them in one pass.");
        commentsCommand.Add(BuildCommentsListCommand(jsonOption));
        commentsCommand.Add(BuildCommentsApplyCommand(jsonOption));
        return commentsCommand;
    }

    private static Command BuildCommentsListCommand(Option<bool> jsonOption)
    {
        var fileArg = new Argument<FileInfo>("file") { Description = "Document (.docx or .pptx)" };
        var cmd = new Command("list", "List comments with author, date, anchored text/path and resolved state");
        cmd.Add(fileArg);
        cmd.Add(jsonOption);

        cmd.SetAction(result => { var json = result.GetValue(jsonOption); return SafeRun(() =>
        {
            var file = result.GetValue(fileArg)!;
            EnsureFileExists(file);
            using var handler = DocumentHandlerFactory.Open(file.FullName);
            var format = DiffKind(handler);
            if (format is not ("docx" or "pptx"))
                throw new CliException($"comments list supports .docx and .pptx (got {format}).")
                { Code = "unsupported_type" };

            var comments = CollectComments(handler);
            if (json)
            {
                var arr = new JsonArray();
                foreach (var c in comments)
                {
                    arr.Add((JsonNode)new JsonObject
                    {
                        ["path"] = c.Path,
                        ["id"] = c.Id,
                        ["author"] = c.Author,
                        ["date"] = c.Date,
                        ["text"] = c.Text,
                        ["resolved"] = c.Resolved,
                        ["parentId"] = c.ParentId,
                        ["replies"] = c.Replies,
                        ["anchoredTo"] = c.AnchoredTo,
                    });
                }
                var data = new JsonObject
                {
                    ["file"] = file.FullName,
                    ["format"] = format,
                    ["count"] = comments.Count,
                    ["comments"] = arr,
                };
                Console.WriteLine(OutputFormatter.WrapEnvelope(data.ToJsonString(OutputFormatter.PublicJsonOptions)));
            }
            else
            {
                Console.WriteLine($"comments in {file.Name}: {comments.Count}");
                for (int i = 0; i < comments.Count; i++)
                {
                    var c = comments[i];
                    var state = c.Resolved == true ? "resolved" : c.Resolved == false ? "open" : "n/a";
                    var meta = string.Join(" ", new[]
                    {
                        c.Author is null ? null : $"by {c.Author}",
                        c.Date is null ? null : c.Date,
                        $"state={state}",
                        c.ParentId is null ? null : $"reply-to={c.ParentId}",
                        c.Replies > 0 ? $"replies={c.Replies}" : null,
                    }.Where(s => s != null));
                    Console.WriteLine($"  [{i + 1}] {c.Path}  {meta}");
                    Console.WriteLine($"        \"{c.Text}\"");
                }
            }
            return 0;
        }, json); });
        return cmd;
    }

    private static Command BuildCommentsApplyCommand(Option<bool> jsonOption)
    {
        var fileArg = new Argument<FileInfo>("file") { Description = "Word document (.docx)" };
        var inputOpt = new Option<string>("--input", "-i")
        {
            Description = "JSON edit list: [{commentId, path?, action: replace|insertAfter|delete, text?}]. path defaults to the comment's anchored paragraph.",
            Required = true,
        };
        var replyOpt = new Option<string?>("--reply") { Description = "Post this text as a reply on every edited comment thread." };
        var resolveOpt = new Option<bool>("--resolve") { Description = "Mark every edited comment as resolved." };
        var authorOpt = new Option<string?>("--author") { Description = "Author name for replies (default cmd_op)." };
        var outOpt = new Option<string?>("--out", "-o") { Description = "Write the result to this file instead of editing in place." };

        var cmd = new Command("apply",
            "Apply a JSON edit list to the commented document, optionally replying and resolving. All-or-nothing: any bad selector aborts without writing.");
        cmd.Add(fileArg);
        cmd.Add(inputOpt);
        cmd.Add(replyOpt);
        cmd.Add(resolveOpt);
        cmd.Add(authorOpt);
        cmd.Add(outOpt);
        cmd.Add(jsonOption);

        cmd.SetAction(result => { var json = result.GetValue(jsonOption); return SafeRun(() =>
        {
            var file = result.GetValue(fileArg)!;
            var inputPath = result.GetValue(inputOpt)!;
            var reply = result.GetValue(replyOpt);
            var resolve = result.GetValue(resolveOpt);
            var author = result.GetValue(authorOpt) ?? "cmd_op";
            var outPath = result.GetValue(outOpt);
            EnsureFileExists(file);
            if (!File.Exists(inputPath))
                throw new CliException($"Edit list not found: {inputPath}") { Code = "not_found" };

            var edits = ParseCommentEdits(inputPath);

            var (workPath, tempPath) = BeginAtomicEdit(file, outPath);
            var changes = new JsonArray();
            int replied = 0, resolved = 0;
            try
            {
                using var handler = DocumentHandlerFactory.Open(workPath, editable: true);
                if (handler is not WordHandler word)
                    throw new CliException($"comments apply supports .docx (got {DiffKind(handler)}).")
                    { Code = "unsupported_type", Suggestion = "PPTX comments can be edited with set /slide[N]/modernComment[K]." };

                // Resolve every referenced comment up front so a typo aborts
                // before any mutation lands.
                var anchors = new Dictionary<string, string?>(StringComparer.Ordinal);
                var existing = word.Query("comment")
                    .Select(n => n.Format.TryGetValue("id", out var idv) ? idv?.ToString() : null)
                    .Where(id => id != null)
                    .Select(id => id!)
                    .ToHashSet(StringComparer.Ordinal);
                var anchorById = word.Query("comment")
                    .Where(n => n.Format.TryGetValue("id", out _))
                    .ToDictionary(
                        n => n.Format["id"]!.ToString()!,
                        n => n.Format.TryGetValue("anchoredTo", out var a) ? a?.ToString() : null,
                        StringComparer.Ordinal);
                foreach (var edit in edits)
                {
                    if (!existing.Contains(edit.CommentId))
                        throw new CliException($"Comment {edit.CommentId} not found in {file.Name}.")
                        { Code = "comment_not_found", Suggestion = "Run `comments list --json` to see comment ids." };
                    anchors[edit.CommentId] = anchorById.GetValueOrDefault(edit.CommentId);
                    if (edit.Path == null && anchors[edit.CommentId] == null)
                        throw new CliException($"Comment {edit.CommentId} has no anchored paragraph; set path explicitly.")
                        { Code = "bad_selector", Suggestion = "Add \"path\" to the edit entry (e.g. /body/p[3])." };
                }

                // Replies are posted before the body edits so the parent
                // comment still has a live anchor to hang the thread on.
                if (!string.IsNullOrEmpty(reply))
                {
                    foreach (var edit in edits)
                    {
                        var anchor = anchors[edit.CommentId];
                        if (anchor == null) continue;
                        word.Add(anchor, "comment", null, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["text"] = reply!,
                            ["parentId"] = edit.CommentId,
                            ["range"] = "none",
                            ["author"] = author,
                        });
                        replied++;
                    }
                }

                // Process body edits bottom-up so paragraph inserts/deletes do
                // not shift the addresses of edits that have not run yet.
                foreach (var edit in edits.OrderByDescending(e => ParagraphIndexOf(e.Path ?? anchors[e.CommentId])))
                {
                    var target = edit.Path ?? anchors[edit.CommentId]!;
                    switch (edit.Action)
                    {
                        case "replace":
                            word.ReplaceTextAtPath(target, edit.Text ?? "");
                            break;
                        case "insertAfter":
                            var parent = ParentPathOf(target);
                            word.Add(parent, "paragraph", InsertPosition.AfterElement(target),
                                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                                {
                                    ["text"] = edit.Text ?? "",
                                });
                            break;
                        case "delete":
                            word.Remove(target);
                            break;
                    }
                    changes.Add((JsonNode)new JsonObject
                    {
                        ["commentId"] = edit.CommentId,
                        ["action"] = edit.Action,
                        ["path"] = target,
                    });
                }

                if (resolve)
                {
                    foreach (var edit in edits)
                    {
                        word.Set($"/comments/comment[@commentId={edit.CommentId}]",
                            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["done"] = "true" });
                        resolved++;
                    }
                }
                word.Save();
            }
            catch
            {
                // Never keep a partially-edited copy: the temp is dropped and an
                // --out copy is removed so the failed run leaves nothing behind.
                TryDelete(workPath);
                throw;
            }

            PromoteAtomicEdit(tempPath, outPath, file.FullName);

            if (json)
            {
                var data = new JsonObject
                {
                    ["file"] = file.FullName,
                    ["out"] = outPath ?? file.FullName,
                    ["applied"] = edits.Count,
                    ["replied"] = replied,
                    ["resolved"] = resolved,
                    ["changes"] = changes,
                };
                Console.WriteLine(OutputFormatter.WrapEnvelope(data.ToJsonString(OutputFormatter.PublicJsonOptions)));
            }
            else
            {
                Console.WriteLine(
                    $"applied {edits.Count} edit(s) to {file.Name}"
                    + (replied > 0 ? $", replied on {replied} thread(s)" : "")
                    + (resolved > 0 ? $", resolved {resolved} comment(s)" : "")
                    + (outPath != null ? $" → {outPath}" : ""));
            }
            return 0;
        }, json); });
        return cmd;
    }

    private static Command BuildRevisionsCommand(Option<bool> jsonOption)
    {
        var revisionsCommand = new Command("revisions", "Tracked-change review: list pending revisions, accept or reject them (docx).");
        revisionsCommand.Add(BuildRevisionsListCommand(jsonOption));
        revisionsCommand.Add(BuildRevisionsActionCommand("accept", jsonOption));
        revisionsCommand.Add(BuildRevisionsActionCommand("reject", jsonOption));
        return revisionsCommand;
    }

    private static Command BuildRevisionsListCommand(Option<bool> jsonOption)
    {
        var fileArg = new Argument<FileInfo>("file") { Description = "Word document (.docx)" };
        var cmd = new Command("list", "List pending tracked changes (w:ins / w:del / *PrChange) with author, id and anchored text");
        cmd.Add(fileArg);
        cmd.Add(jsonOption);

        cmd.SetAction(result => { var json = result.GetValue(jsonOption); return SafeRun(() =>
        {
            var file = result.GetValue(fileArg)!;
            EnsureFileExists(file);
            using var handler = DocumentHandlerFactory.Open(file.FullName);
            if (handler is not WordHandler word)
                throw new CliException($"revisions list supports .docx (got {DiffKind(handler)}).") { Code = "unsupported_type" };

            var nodes = word.Query("revision");
            if (json)
            {
                var data = new JsonObject
                {
                    ["file"] = file.FullName,
                    ["format"] = "docx",
                    ["count"] = nodes.Count,
                    ["revisions"] = JsonNode.Parse(OutputFormatter.FormatNodes(nodes, OutputFormat.Json))?["results"]?.DeepClone() ?? new JsonArray(),
                };
                Console.WriteLine(OutputFormatter.WrapEnvelope(data.ToJsonString(OutputFormatter.PublicJsonOptions)));
            }
            else
            {
                Console.WriteLine($"revisions in {file.Name}: {nodes.Count}");
                for (int i = 0; i < nodes.Count; i++)
                {
                    var n = nodes[i];
                    var kind = n.Format.GetValueOrDefault("revision.type");
                    var who = n.Format.GetValueOrDefault("revision.author");
                    var id = n.Format.GetValueOrDefault("revision.id");
                    var text = n.Text ?? "";
                    Console.WriteLine($"  [{i + 1}] {kind} id={id ?? "-"} by {who ?? "-"}  \"{Truncate(text, 60)}\"");
                    Console.WriteLine($"        {n.Path}");
                }
            }
            return 0;
        }, json); });
        return cmd;
    }

    private static Command BuildRevisionsActionCommand(string action, Option<bool> jsonOption)
    {
        var fileArg = new Argument<FileInfo>("file") { Description = "Word document (.docx)" };
        var idOpt = new Option<int?>("--id") { Description = "Apply to the revision with this stable w:id." };
        var allOpt = new Option<bool>("--all") { Description = "Apply to every pending revision." };
        var outOpt = new Option<string?>("--out", "-o") { Description = "Write the result to this file instead of editing in place." };

        var cmd = new Command(action,
            action == "accept"
                ? "Accept tracked changes: insertions stay, deletions and formatting changes are committed."
                : "Reject tracked changes: insertions are discarded, deletions restored, formatting reverted.");
        cmd.Add(fileArg);
        cmd.Add(idOpt);
        cmd.Add(allOpt);
        cmd.Add(outOpt);
        cmd.Add(jsonOption);

        cmd.SetAction(result => { var json = result.GetValue(jsonOption); return SafeRun(() =>
        {
            var file = result.GetValue(fileArg)!;
            var id = result.GetValue(idOpt);
            var all = result.GetValue(allOpt);
            var outPath = result.GetValue(outOpt);
            EnsureFileExists(file);
            if (all == id.HasValue)
                throw new CliException($"revisions {action} needs exactly one of --all or --id N.")
                { Code = "invalid_value", Suggestion = "Use --all for a full sweep, or --id N from `revisions list`." };

            var selector = all ? "/revision" : $"/revision[@id={id!.Value}]";

            var (workPath, tempPath) = BeginAtomicEdit(file, outPath);
            int before, after;
            try
            {
                using var handler = DocumentHandlerFactory.Open(workPath, editable: true);
                if (handler is not WordHandler word)
                    throw new CliException($"revisions {action} supports .docx (got {DiffKind(handler)}).") { Code = "unsupported_type" };

                if (!all && word.Query($"revision[@id={id!.Value}]").Count == 0)
                    throw new CliException($"No revision with id {id.Value} in {file.Name}.")
                    { Code = "not_found", Suggestion = "Run `revisions list` to see the stable w:id values." };

                before = word.Query("revision").Count;
                word.Set(selector, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["revision.action"] = action,
                });
                word.Save();
                after = word.Query("revision").Count;
            }
            catch
            {
                TryDelete(workPath);
                throw;
            }

            PromoteAtomicEdit(tempPath, outPath, file.FullName);

            if (json)
            {
                var data = new JsonObject
                {
                    ["file"] = file.FullName,
                    ["out"] = outPath ?? file.FullName,
                    ["action"] = action,
                    ["applied"] = before - after,
                    ["remaining"] = after,
                };
                Console.WriteLine(OutputFormatter.WrapEnvelope(data.ToJsonString(OutputFormatter.PublicJsonOptions)));
            }
            else
            {
                Console.WriteLine(
                    $"{action}ed {before - after} revision(s) in {file.Name} ({after} remaining)"
                    + (outPath != null ? $" → {outPath}" : ""));
            }
            return 0;
        }, json); });
        return cmd;
    }

    // ------------------------------------------------------------------
    // Shared helpers
    // ------------------------------------------------------------------

    private sealed record ReviewComment(
        string Path,
        string? Id,
        string? Author,
        string? Date,
        string Text,
        bool? Resolved,
        string? ParentId,
        int Replies,
        string? AnchoredTo);

    private sealed record CommentEdit(string CommentId, string? Path, string Action, string? Text);

    private static List<ReviewComment> CollectComments(IDocumentHandler handler)
    {
        var nodes = handler.Query("comment");
        if (handler is PowerPointHandler)
            nodes.AddRange(handler.Query("moderncomment"));

        var raw = new List<ReviewComment>();
        foreach (var n in nodes)
        {
            string? Fmt(string key) => n.Format.TryGetValue(key, out var v) ? v?.ToString() : null;
            bool? resolved = null;
            if (Fmt("done") is { } done) resolved = string.Equals(done, "true", StringComparison.OrdinalIgnoreCase);
            else if (Fmt("resolved") is { } res) resolved = string.Equals(res, "true", StringComparison.OrdinalIgnoreCase);
            raw.Add(new ReviewComment(
                Path: n.Path,
                Id: Fmt("id") ?? Fmt("index"),
                Author: Fmt("author"),
                Date: Fmt("date") ?? Fmt("created"),
                Text: n.Text ?? "",
                Resolved: resolved,
                ParentId: Fmt("parentId"),
                Replies: n.ChildCount > 0 ? n.ChildCount : n.Children.Count,
                AnchoredTo: Fmt("anchoredTo")));
        }
        // docx threading: replies are comments whose parentId points at the
        // root, so the root's reply count is derived rather than stored.
        var repliesByParent = raw.Where(c => c.ParentId != null)
            .GroupBy(c => c.ParentId!)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return raw.Select(c => c.Replies == 0 && c.Id != null && repliesByParent.TryGetValue(c.Id, out var n)
                ? c with { Replies = n }
                : c)
            .ToList();
    }

    private static List<CommentEdit> ParseCommentEdits(string inputPath)
    {
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(File.ReadAllText(inputPath));
        }
        catch (JsonException ex)
        {
            throw new CliException($"{inputPath}: invalid JSON ({ex.Message})") { Code = "invalid_value" };
        }
        if (root is not JsonArray array || array.Count == 0)
            throw new CliException($"{inputPath}: edit list must be a non-empty JSON array.") { Code = "invalid_value" };

        var edits = new List<CommentEdit>();
        for (int i = 0; i < array.Count; i++)
        {
            if (array[i] is not JsonObject entry)
                throw new CliException($"{inputPath}: edit[{i}] must be an object.") { Code = "invalid_value" };
            var commentId = entry["commentId"] switch
            {
                JsonValue v when v.TryGetValue<int>(out var n) => n.ToString(),
                JsonValue v when v.TryGetValue<string>(out var s) && s.Length > 0 => s,
                _ => throw new CliException($"{inputPath}: edit[{i}].commentId must be a number or string.")
                { Code = "invalid_value" },
            };
            var action = entry["action"]?.GetValue<string>()
                ?? throw new CliException($"{inputPath}: edit[{i}].action is required.") { Code = "invalid_value" };
            action = action.Trim().ToLowerInvariant();
            if (action is not ("replace" or "insertafter" or "delete"))
                throw new CliException($"{inputPath}: edit[{i}].action must be replace, insertAfter or delete.")
                { Code = "invalid_value", ValidValues = new[] { "replace", "insertAfter", "delete" } };
            action = action == "insertafter" ? "insertAfter" : action;
            var text = entry["text"]?.GetValue<string>();
            if (action is "replace" or "insertAfter" && text == null)
                throw new CliException($"{inputPath}: edit[{i}] action={action} requires text.")
                { Code = "invalid_value" };
            var path = entry["path"]?.GetValue<string>();
            edits.Add(new CommentEdit(commentId, path, action, text));
        }
        return edits;
    }

    private static int ParagraphIndexOf(string? path)
    {
        if (path == null) return -1;
        var m = System.Text.RegularExpressions.Regex.Match(path, @"\[(\d+)\]");
        return m.Success && int.TryParse(m.Groups[1].Value, out var n) ? n : -1;
    }

    private static string ParentPathOf(string path)
    {
        var idx = path.LastIndexOf('/');
        if (idx <= 0)
            throw new CliException($"Cannot derive a parent for {path}.") { Code = "bad_selector" };
        return path[..idx];
    }

    /// <summary>Copy the source into a work file: `--out` (written directly and
    /// left in place) or a same-directory temp copy (promoted atomically on
    /// success). Returns (path to open editable, temp path to promote or null).</summary>
    private static (string workPath, string? tempPath) BeginAtomicEdit(FileInfo file, string? outPath)
    {
        if (outPath != null)
        {
            var full = Path.GetFullPath(outPath);
            if (string.Equals(full, file.FullName, StringComparison.OrdinalIgnoreCase))
                throw new CliException("--out must differ from the input file.") { Code = "invalid_value" };
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.Copy(file.FullName, full, overwrite: true);
            return (full, null);
        }
        var tmp = Path.Combine(file.DirectoryName ?? ".",
            $".{Path.GetFileNameWithoutExtension(file.Name)}.review-{Guid.NewGuid():N}{file.Extension}");
        File.Copy(file.FullName, tmp, overwrite: false);
        return (tmp, tmp);
    }

    private static void PromoteAtomicEdit(string? tempPath, string? outPath, string sourcePath)
    {
        if (tempPath == null) return; // --out mode already wrote the final file
        try
        {
            CmdOp.Core.MoriatyAtomicPackageWriter.MoriatyReplaceFile(tempPath, sourcePath);
        }
        catch
        {
            TryDelete(tempPath);
            throw;
        }
    }

    private static void EnsureFileExists(FileInfo file)
    {
        if (!file.Exists)
            throw new CliException($"File not found: {file.FullName}") { Code = "not_found" };
    }
}
