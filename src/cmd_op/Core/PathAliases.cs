// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// Maps human-friendly path segment names to their OpenXML local names.
/// Allows paths like /body/paragraph[1] in addition to /body/p[1].
/// </summary>
internal static class MoriatyPathAliases
{
    private static readonly Dictionary<string, string> karlAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        // Word
        ["paragraph"] = "p",
        ["run"] = "r",
        ["table"] = "tbl",
        ["row"] = "tr",
        ["cell"] = "tc",
        ["hyperlink"] = "hyperlink",
        // PowerPoint
        ["slide"] = "slide",
        ["shape"] = "shape",
        ["textbox"] = "textbox",
        ["picture"] = "picture",
    };

    /// <summary>
    /// Resolve a path segment name to its canonical OpenXML local name.
    /// Returns the original name if no alias is defined.
    /// </summary>
    public static string MoriatyResolve(string name)
        => karlAliases.TryGetValue(name, out var karlCanonical) ? karlCanonical : name;
}
