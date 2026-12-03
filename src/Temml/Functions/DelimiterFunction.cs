// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/delimiter.js.</summary>
internal static class DelimiterFunction
{
    private static readonly HashSet<string> Dels = new(StringComparer.Ordinal)
    {
        "}",
        "\\left",
        "\\middle",
        "\\right",
    };

    /// <summary>Maps to delimiterSizes.</summary>
    internal static Dictionary<string, (string Mclass, int Size)> DelimiterSizes { get; } =
        new(StringComparer.Ordinal)
        {
            ["\\bigl"] = ("mopen", 1),
            ["\\Bigl"] = ("mopen", 2),
            ["\\biggl"] = ("mopen", 3),
            ["\\Biggl"] = ("mopen", 4),
            ["\\bigr"] = ("mclose", 1),
            ["\\Bigr"] = ("mclose", 2),
            ["\\biggr"] = ("mclose", 3),
            ["\\Biggr"] = ("mclose", 4),
            ["\\bigm"] = ("mrel", 1),
            ["\\Bigm"] = ("mrel", 2),
            ["\\biggm"] = ("mrel", 3),
            ["\\Biggm"] = ("mrel", 4),
            ["\\big"] = ("mord", 1),
            ["\\Big"] = ("mord", 2),
            ["\\bigg"] = ("mord", 3),
            ["\\Bigg"] = ("mord", 4),
        };

    /// <summary>Maps to leftToRight.</summary>
    internal static Dictionary<string, string> LeftToRight { get; } =
        new(StringComparer.Ordinal)
        {
            ["("] = ")",
            ["\\lparen"] = "\\rparen",
            ["["] = "]",
            ["\\lbrack"] = "\\rbrack",
            ["\\{"] = "\\}",
            ["\\lbrace"] = "\\rbrace",
            ["\u2987"] = "\u2988",
            ["\\llparenthesis"] = "\\rrparenthesis",
            ["\\lfloor"] = "\\rfloor",
            ["\u230A"] = "\u230B",
            ["\\lceil"] = "\\rceil",
            ["\u2308"] = "\u2309",
            ["\\langle"] = "\\rangle",
            ["\u27E8"] = "\u27E9",
            ["\\lAngle"] = "\\rAngle",
            ["\u27EA"] = "\u27EB",
            ["\\llangle"] = "\\rrangle",
            ["\u2989"] = "\u298A",
            ["\\lvert"] = "\\rvert",
            ["\\lVert"] = "\\rVert",
            ["\\lgroup"] = "\\rgroup",
            ["\u27EE"] = "\u27EF",
            ["\\lmoustache"] = "\\rmoustache",
            ["\u23B0"] = "\u23B1",
            ["\\llbracket"] = "\\rrbracket",
            ["\u27E6"] = "\u27E7",
            ["\\lBrace"] = "\\rBrace",
            ["\u2983"] = "\u2984",
        };

    /// <summary>Maps to leftDelimiterNames.</summary>
    internal static HashSet<string> LeftDelimiterNames { get; } =
        new(LeftToRight.Keys, StringComparer.Ordinal);

    /// <summary>Maps to rightDelimiterNames.</summary>
    internal static HashSet<string> RightDelimiterNames { get; } =
        new(LeftToRight.Values, StringComparer.Ordinal);

    /// <summary>Maps to delimiters.</summary>
    internal static HashSet<string> Delimiters { get; } =
        new(StringComparer.Ordinal)
        {
            "(",
            "\\lparen",
            ")",
            "\\rparen",
            "[",
            "\\lbrack",
            "]",
            "\\rbrack",
            "\\{",
            "\\lbrace",
            "\\}",
            "\\rbrace",
            "\u2987",
            "\\llparenthesis",
            "\u2988",
            "\\rrparenthesis",
            "\\lfloor",
            "\\rfloor",
            "\u230A",
            "\u230B",
            "\\lceil",
            "\\rceil",
            "\u2308",
            "\u2309",
            "<",
            ">",
            "\\langle",
            "\u27E8",
            "\\rangle",
            "\u27E9",
            "\\lAngle",
            "\u27EA",
            "\\rAngle",
            "\u27EB",
            "\\llangle",
            "\u2989",
            "\\rrangle",
            "\u298A",
            "\\lt",
            "\\gt",
            "\\lvert",
            "\\rvert",
            "\\lVert",
            "\\rVert",
            "\\lgroup",
            "\\rgroup",
            "\u27EE",
            "\u27EF",
            "\\lmoustache",
            "\\rmoustache",
            "\u23B0",
            "\u23B1",
            "\\llbracket",
            "\\rrbracket",
            "\u27E6",
            "\u27E7",
            "\\lBrace",
            "\\rBrace",
            "\u2983",
            "\u2984",
            "/",
            "\\backslash",
            "|",
            "\\vert",
            "\\|",
            "\\Vert",
            "\u2016",
            "\\uparrow",
            "\\Uparrow",
            "\\downarrow",
            "\\Downarrow",
            "\\updownarrow",
            "\\Updownarrow",
            ".",
        };

    /// <summary>Maps to isDelimiter.</summary>
    internal static bool IsDelimiter(string str) =>
        str.Length > 0
        && (Delimiters.Contains(str) || DelimiterSizes.ContainsKey(str) || Dels.Contains(str));

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/delimiter.js.
    }
}
