// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// Replaces characters with the Unicode math alphanumerics, because Chromium has no mathvariant attribute.
/// Maps to src/replace.js.
/// </summary>
internal static partial class Replace
{
    private static readonly Dictionary<string, int> Script = new(StringComparer.Ordinal)
    {
        ["B"] = 0x20EA,
        ["E"] = 0x20EB,
        ["F"] = 0x20EB,
        ["H"] = 0x20C3,
        ["I"] = 0x20C7,
        ["L"] = 0x20C6,
        ["M"] = 0x20E6,
        ["R"] = 0x20C9,
        ["e"] = 0x20CA,
        ["g"] = 0x20A3,
        ["o"] = 0x20C5,
    };

    private static readonly Dictionary<string, int> Frak = new(StringComparer.Ordinal)
    {
        ["C"] = 0x20EA,
        ["H"] = 0x20C4,
        ["I"] = 0x20C8,
        ["R"] = 0x20CA,
        ["Z"] = 0x20CE,
    };

    private static readonly Dictionary<string, int> Bbb = new(StringComparer.Ordinal)
    {
        ["C"] = 0x20BF,
        ["H"] = 0x20C5,
        ["N"] = 0x20C7,
        ["P"] = 0x20C9,
        ["Q"] = 0x20C9,
        ["R"] = 0x20CB,
        ["Z"] = 0x20CA,
    };

    private static readonly Dictionary<string, int> Bold = new(StringComparer.Ordinal)
    {
        ["\u03f5"] = 0x1D2E7,
        ["\u03d1"] = 0x1D30C,
        ["\u03f0"] = 0x1D2EE,
        ["\u03c6"] = 0x1D319,
        ["\u03f1"] = 0x1D2EF,
        ["\u03d6"] = 0x1D30B,
    };

    private static readonly Dictionary<string, int> BoldItalic = new(StringComparer.Ordinal)
    {
        ["\u03f5"] = 0x1D35B,
        ["\u03d1"] = 0x1D380,
        ["\u03f0"] = 0x1D362,
        ["\u03c6"] = 0x1D38D,
        ["\u03f1"] = 0x1D363,
        ["\u03d6"] = 0x1D37F,
    };

    private static readonly Dictionary<string, int> BoldSf = new(StringComparer.Ordinal)
    {
        ["\u03f5"] = 0x1D395,
        ["\u03d1"] = 0x1D3BA,
        ["\u03f0"] = 0x1D39C,
        ["\u03c6"] = 0x1D3C7,
        ["\u03f1"] = 0x1D39D,
        ["\u03d6"] = 0x1D3B9,
    };

    private static readonly Dictionary<string, int> BoldItalicSf = new(StringComparer.Ordinal)
    {
        ["\u03f5"] = 0x1D3CF,
        ["\u03d1"] = 0x1D3F4,
        ["\u03f0"] = 0x1D3D6,
        ["\u03c6"] = 0x1D401,
        ["\u03f1"] = 0x1D3D7,
        ["\u03d6"] = 0x1D3F3,
    };

    /// <summary>Maps to variantChar. Only the first code point of the text is converted and returned.</summary>
    internal static string VariantChar(string ch, string? variant)
    {
        var codePoint = JsString.CodePointAt(ch);
        var block =
            0x40 < codePoint && codePoint < 0x5b ? "upperCaseLatin"
            : 0x60 < codePoint && codePoint < 0x7b ? "lowerCaseLatin"
            : 0x390 < codePoint && codePoint < 0x3AA ? "upperCaseGreek"
            : (0x3B0 < codePoint && codePoint < 0x3CA) || ch == "\u03D5" ? "lowerCaseGreek"
            : (0x1D6E1 < codePoint && codePoint < 0x1D6FC) || Bold.ContainsKey(ch) ? "varGreek"
            : 0x2F < codePoint && codePoint < 0x3A ? "numeral"
            : null;
        return block is null
            ? ch
            : JsString.FromCodePoint(codePoint + GetOffset(block, ch, variant));
    }

    private static int GetOffset(string block, string ch, string? variant) =>
        block switch
        {
            "upperCaseLatin" => variant switch
            {
                "normal" => 0,
                "bold" => 0x1D3BF,
                "italic" => 0x1D3F3,
                "bold-italic" => 0x1D427,
                "script" => Offset(Script, ch, 0x1D45B),
                "script-bold" => 0x1D48F,
                "fraktur" => Offset(Frak, ch, 0x1D4C3),
                "fraktur-bold" => 0x1D52B,
                "double-struck" => Offset(Bbb, ch, 0x1D4F7),
                "sans-serif" => 0x1D55F,
                "sans-serif-bold" => 0x1D593,
                "sans-serif-italic" => 0x1D5C7,
                "sans-serif-bold-italic" => 0x1D63C,
                "monospace" => 0x1D62F,
                _ => throw UnknownVariant(variant),
            },
            "lowerCaseLatin" => variant switch
            {
                "normal" => 0,
                "bold" => 0x1D3B9,
                "italic" => ch == "h" ? 0x20A6 : 0x1D3ED,
                "bold-italic" => 0x1D421,
                "script" => Offset(Script, ch, 0x1D455),
                "script-bold" => 0x1D489,
                "fraktur" => 0x1D4BD,
                "fraktur-bold" => 0x1D525,
                "double-struck" => 0x1D4F1,
                "sans-serif" => 0x1D559,
                "sans-serif-bold" => 0x1D58D,
                "sans-serif-italic" => 0x1D5C1,
                "sans-serif-bold-italic" => 0x1D5F5,
                "monospace" => 0x1D629,
                _ => throw UnknownVariant(variant),
            },
            "upperCaseGreek" => variant switch
            {
                "normal" => 0,
                "bold" => 0x1D317,
                "italic" => 0x1D351,
                "bold-italic" => 0x1D317,
                "script" => 0,
                "script-bold" => 0,
                "fraktur" => 0,
                "fraktur-bold" => 0,
                "double-struck" => 0,
                "sans-serif" => 0x1D3C5,
                "sans-serif-bold" => 0x1D3C5,
                "sans-serif-italic" => 0,
                "sans-serif-bold-italic" => 0x1D3FF,
                "monospace" => 0,
                _ => throw UnknownVariant(variant),
            },
            "lowerCaseGreek" => variant switch
            {
                "normal" => 0,
                "bold" => ch == "\u03d5" ? 0x1D30A : 0x1D311,
                "italic" => ch == "\u03d5" ? 0x1D344 : 0x1D34B,
                "bold-italic" => ch == "\u03d5" ? 0x1D37E : 0x1D385,
                "script" => 0,
                "script-bold" => 0,
                "fraktur" => 0,
                "fraktur-bold" => 0,
                "double-struck" => 0,
                "sans-serif" => ch == "\u03d5" ? 0x1D3B8 : 0x1D3BF,
                "sans-serif-bold" => ch == "\u03d5" ? 0x1D3B8 : 0x1D3BF,
                "sans-serif-italic" => 0,
                "sans-serif-bold-italic" => ch == "\u03d5" ? 0x1D3F2 : 0x1D3F9,
                "monospace" => 0,
                _ => throw UnknownVariant(variant),
            },
            "varGreek" => variant switch
            {
                "normal" => 0,
                "bold" => Offset(Bold, ch, -0x3A),
                "italic" => 0,
                "bold-italic" => Offset(BoldItalic, ch, 0x3A),
                "script" => 0,
                "script-bold" => 0,
                "fraktur" => 0,
                "fraktur-bold" => 0,
                "double-struck" => 0,
                "sans-serif" => Offset(BoldSf, ch, 0x74),
                "sans-serif-bold" => Offset(BoldSf, ch, 0x74),
                "sans-serif-italic" => 0,
                "sans-serif-bold-italic" => Offset(BoldItalicSf, ch, 0xAE),
                "monospace" => 0,
                _ => throw UnknownVariant(variant),
            },
            "numeral" => variant switch
            {
                "normal" => 0,
                "bold" => 0x1D79E,
                "italic" => 0,
                "bold-italic" => 0,
                "script" => 0,
                "script-bold" => 0,
                "fraktur" => 0,
                "fraktur-bold" => 0,
                "double-struck" => 0x1D7A8,
                "sans-serif" => 0x1D7B2,
                "sans-serif-bold" => 0x1D7BC,
                "sans-serif-italic" => 0,
                "sans-serif-bold-italic" => 0,
                "monospace" => 0x1D7C6,
                _ => throw UnknownVariant(variant),
            },
            _ => throw new InvalidOperationException("Unknown block " + block),
        };

    private static int Offset(Dictionary<string, int> table, string ch, int fallback) =>
        table.TryGetValue(ch, out var offset) ? offset : fallback;

    private static InvalidOperationException UnknownVariant(string? variant) =>
        new("Unknown variant " + (variant ?? "null"));
}
