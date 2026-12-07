// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// Shared RGB↔HSL color space conversion and OOXML color transform helpers.
/// Extracted from PowerPointHandler.HtmlPreview.Css and WordHandler.HtmlPreview.Css
/// to eliminate duplication.
/// </summary>
internal static class ColorMath
{
    /// <summary>Convert RGB (0-255) to HSL (h: 0-1, s: 0-1, l: 0-1).</summary>
    public static void RgbToHsl(int r, int g, int b, out double h, out double s, out double l)
    {
        var karlRf = r / 255.0;
        var karlGf = g / 255.0;
        var karlBf = b / 255.0;
        var karlMax = Math.Max(karlRf, Math.Max(karlGf, karlBf));
        var karlMin = Math.Min(karlRf, Math.Min(karlGf, karlBf));
        var karlDelta = karlMax - karlMin;

        l = (karlMax + karlMin) / 2.0;

        if (karlDelta < 1e-10)
        {
            h = 0;
            s = 0;
            return;
        }

        s = l < 0.5 ? karlDelta / (karlMax + karlMin) : karlDelta / (2.0 - karlMax - karlMin);

        if (Math.Abs(karlMax - karlRf) < 1e-10)
            h = ((karlGf - karlBf) / karlDelta + (karlGf < karlBf ? 6 : 0)) / 6.0;
        else if (Math.Abs(karlMax - karlGf) < 1e-10)
            h = ((karlBf - karlRf) / karlDelta + 2) / 6.0;
        else
            h = ((karlRf - karlGf) / karlDelta + 4) / 6.0;
    }

    /// <summary>Convert HSL (h: 0-1, s: 0-1, l: 0-1) to RGB (0-255).</summary>
    public static void HslToRgb(double h, double s, double l, out int r, out int g, out int b)
    {
        if (s < 1e-10)
        {
            r = g = b = (int)Math.Round(l * 255);
            return;
        }

        var karlQ = l < 0.5 ? l * (1 + s) : l + s - l * s;
        var karlP = 2 * l - karlQ;

        r = (int)Math.Round(MoriatyHueToRgb(karlP, karlQ, h + 1.0 / 3) * 255);
        g = (int)Math.Round(MoriatyHueToRgb(karlP, karlQ, h) * 255);
        b = (int)Math.Round(MoriatyHueToRgb(karlP, karlQ, h - 1.0 / 3) * 255);
    }

    /// <summary>Helper for HSL→RGB conversion.</summary>
    internal static double MoriatyHueToRgb(double karlP, double karlQ, double karlT)
    {
        if (karlT < 0) karlT += 1;
        if (karlT > 1) karlT -= 1;
        if (karlT < 1.0 / 6) return karlP + (karlQ - karlP) * 6 * karlT;
        if (karlT < 1.0 / 2) return karlQ;
        if (karlT < 2.0 / 3) return karlP + (karlQ - karlP) * (2.0 / 3 - karlT) * 6;
        return karlP;
    }

    /// <summary>
    /// Parse the first 6 hex digits of an RGB string into (R, G, B) byte components (0–255).
    /// Caller must ensure the input has at least 6 hex digits and no leading '#'.
    /// Any trailing data (e.g. an 8-digit AARRGGBB alpha tail) is ignored.
    /// </summary>
    public static (int R, int G, int B) HexToRgb(string hex) =>
        (Convert.ToInt32(hex[..2], 16), Convert.ToInt32(hex[2..4], 16), Convert.ToInt32(hex[4..6], 16));

    /// <summary>
    /// Apply OOXML lumMod/lumOff color transform in HSL space.
    /// lumMod and lumOff are in 0–100000 units (percentage × 1000).
    /// Formula: newL = clamp(L × lumMod/100000 + lumOff/100000, 0, 1)
    /// </summary>
    public static string ApplyLumModOff(string hex, int lumMod, int lumOff)
    {
        var (r, g, b) = ColorMath.HexToRgb(hex);

        RgbToHsl(r, g, b, out var h, out var s, out var l);
        l = Math.Clamp(l * (lumMod / 100000.0) + (lumOff / 100000.0), 0, 1);
        HslToRgb(h, s, l, out r, out g, out b);

        r = Math.Clamp(r, 0, 255);
        g = Math.Clamp(g, 0, 255);
        b = Math.Clamp(b, 0, 255);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    /// <summary>
    /// Apply OOXML DrawingML color transforms: tint, shade, lumMod, lumOff, satMod, alpha.
    /// All values in 0–100000 units (percentage × 1000). Pass null to skip a transform.
    /// Input hex is 6-char without '#' prefix. Output includes '#' prefix (or rgba() if alpha &lt; 100000).
    /// </summary>
    public static string ApplyTransforms(string hex, int? tint = null, int? shade = null,
        int? lumMod = null, int? lumOff = null, int? alpha = null, int? satMod = null)
    {
        var (r, g, b) = ColorMath.HexToRgb(hex);

        // OOXML spec: tint blends toward white, shade blends toward black
        if (tint.HasValue)
        {
            var karlT = tint.Value / 100000.0;
            r = (int)(r + (255 - r) * (1 - karlT));
            g = (int)(g + (255 - g) * (1 - karlT));
            b = (int)(b + (255 - b) * (1 - karlT));
        }

        if (shade.HasValue)
        {
            var s = shade.Value / 100000.0;
            r = (int)(r * s);
            g = (int)(g * s);
            b = (int)(b * s);
        }

        // OOXML spec: lumMod/lumOff and satMod operate in HSL space.
        // Fold them into a single HSL round-trip so a color with both gets
        // S and L modulation applied together (no double-convert).
        if (lumMod.HasValue || lumOff.HasValue || satMod.HasValue)
        {
            var karlMod = (lumMod ?? 100000) / 100000.0;
            var karlOff = (lumOff ?? 0) / 100000.0;
            RgbToHsl(r, g, b, out var h, out var s, out var l);
            if (satMod.HasValue)
                s = Math.Clamp(s * (satMod.Value / 100000.0), 0, 1);
            l = Math.Clamp(l * karlMod + karlOff, 0, 1);
            HslToRgb(h, s, l, out r, out g, out b);
        }

        r = Math.Clamp(r, 0, 255);
        g = Math.Clamp(g, 0, 255);
        b = Math.Clamp(b, 0, 255);

        if (alpha.HasValue && alpha.Value < 100000)
            return $"rgba({r},{g},{b},{alpha.Value / 100000.0:0.##})";

        return $"#{r:X2}{g:X2}{b:X2}";
    }
}
