// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps TeX font commands to math variants. Maps to src/variant.js.</summary>
internal static class Variant
{
    private static readonly Dictionary<string, string> FontMap = new(StringComparer.Ordinal)
    {
        // styles
        ["mathbf"] = "bold",
        ["mathrm"] = "normal",
        ["textit"] = "italic",
        ["mathit"] = "italic",
        ["mathnormal"] = "italic",

        // families
        ["mathbb"] = "double-struck",
        ["mathcal"] = "script",
        ["mathfrak"] = "fraktur",
        ["mathscr"] = "script",
        ["mathsf"] = "sans-serif",
        ["mathtt"] = "monospace",
    };

    /// <summary>The math variant, or null if none is required. Maps to getVariant.</summary>
    internal static string? GetVariant(ParseNode group, Style style)
    {
        // Deal with the \textit, \textbf, etc., functions.
        if (style.FontFamily == "texttt")
        {
            return "monospace";
        }

        if (style.FontFamily == "textsc")
        {
            return "normal"; // handled via character substitution in symbolsOrd.js.
        }

        var italic = style.FontShape == "textit";
        var bold = style.FontWeight == "textbf";
        if (style.FontFamily == "textsf")
        {
            return italic && bold ? "sans-serif-bold-italic"
                : italic ? "sans-serif-italic"
                : bold ? "sans-serif-bold"
                : "sans-serif";
        }

        if (italic || bold)
        {
            return italic && bold ? "bold-italic"
                : italic ? "italic"
                : "bold";
        }

        // Deal with the \mathit, mathbf, etc, functions.
        var font = style.Font;
        if (font.Length == 0 || font == "mathnormal")
        {
            return null;
        }

        switch (font)
        {
            case "mathit":
                return "italic";
            case "mathrm":
                var codePoint = JsString.CodePointAt(group.Text!);
                // LaTeX \mathrm returns italic for Greek characters.
                return 0x03ab < codePoint && codePoint < 0x03cf ? "italic" : "normal";
            case "greekItalic":
                return "italic";
            case "up@greek":
                return "normal";
            case "boldsymbol":
            case "mathboldsymbol":
                return "bold-italic";
            case "mathbf":
                return "bold";
            case "mathbb":
                return "double-struck";
            case "mathfrak":
                return "fraktur";
            case "mathscr":
            case "mathcal":
                return "script";
            case "mathsf":
                return "sans-serif";
            case "mathsfit":
                return "sans-serif-italic";
            case "mathtt":
                return "monospace";
        }

        return FontMap.TryGetValue(font, out var variant) ? variant : null;
    }
}
