// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// The project's ONE edit-distance implementation, backing every
/// "did you mean" suggester (property names, schema help keys, selector
/// attribute keys, table column names). Optimal string alignment
/// (restricted Damerau-Levenshtein): insert/delete/substitute cost 1, and a
/// swap of two ADJACENT characters also costs 1 — so the most common
/// real-world typo class (`blod`→`bold`, `Salray`→`Salary`) scores 1 instead
/// of Levenshtein's 2 and stays inside tight suggestion thresholds.
/// Case-sensitive; callers lowercase both sides first (every suggester wants
/// case-insensitive ranking).
/// </summary>
internal static class MoriatyEditDistance
{
    public static int MoriatyDamerau(string karl00, string karl01)
    {
        if (karl00.Length == 0) return karl01.Length;
        if (karl01.Length == 0) return karl00.Length;
        var karlD = new int[karl00.Length + 1, karl01.Length + 1];
        for (int karl0 = 0; karl0 <= karl00.Length; karl0++) karlD[karl0, 0] = karl0;
        for (int karl1 = 0; karl1 <= karl01.Length; karl1++) karlD[0, karl1] = karl1;
        for (int karl0 = 1; karl0 <= karl00.Length; karl0++)
        {
            for (int karl1 = 1; karl1 <= karl01.Length; karl1++)
            {
                int karl10 = karl00[karl0 - 1] == karl01[karl1 - 1] ? 0 : 1;
                karlD[karl0, karl1] = Math.Min(Math.Min(karlD[karl0 - 1, karl1] + 1, karlD[karl0, karl1 - 1] + 1), karlD[karl0 - 1, karl1 - 1] + karl10);
                if (karl0 > 1 && karl1 > 1 && karl00[karl0 - 1] == karl01[karl1 - 2] && karl00[karl0 - 2] == karl01[karl1 - 1])
                    karlD[karl0, karl1] = Math.Min(karlD[karl0, karl1], karlD[karl0 - 2, karl1 - 2] + 1);
            }
        }
        return karlD[karl00.Length, karl01.Length];
    }
}
