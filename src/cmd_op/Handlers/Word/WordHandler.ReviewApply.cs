// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0
//
// Primitives used by the `comments apply` review workflow. Kept on the
// handler (rather than assembled from generic Set calls) because replacing a
// paragraph's whole text is not a supported Set property: Set only knows how
// to mutate formatting, while a review edit is "rewrite this paragraph".

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using CmdOp.Core;

namespace CmdOp.Handlers;

public partial class WordHandler
{
    /// <summary>
    /// Rewrite the content of the paragraph or run addressed by
    /// <paramref name="path"/> as a single text run. Paragraph properties
    /// (<c>w:pPr</c>) are preserved; any other children (bookmarks, fields,
    /// nested revisions) are replaced by the new text. Throws a
    /// <see cref="CliException"/> with code <c>bad_selector</c> when the path
    /// does not resolve to a paragraph or run.
    /// </summary>
    internal void ReplaceTextAtPath(string path, string text)
    {
        var parts = ParsePath(path);
        var target = NavigateToElement(parts)
            ?? throw new CliException($"Path not found: {path}") { Code = "bad_selector" };

        switch (target)
        {
            case Run run:
                run.RemoveAllChildren<Text>();
                run.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
                break;
            case Paragraph para:
                var pPr = para.ParagraphProperties?.CloneNode(true) as ParagraphProperties;
                para.RemoveAllChildren();
                if (pPr != null) para.AppendChild(pPr);
                if (text.Length > 0)
                    para.AppendChild(new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
                break;
            default:
                throw new CliException(
                    $"comments apply replace target must be a paragraph or run; {path} is a {target.GetType().Name.ToLowerInvariant()}.")
                { Code = "bad_selector", Suggestion = "Point the edit at /body/p[N] or /body/p[N]/r[M]." };
        }
        SaveDoc();
    }
}
