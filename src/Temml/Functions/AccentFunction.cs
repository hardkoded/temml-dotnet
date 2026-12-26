// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/accent.js.</summary>
internal static class AccentFunction
{
    // From the KaTeX font metrics, identify letters whose accents need a italic correction.
    private const string SmallNudge = "DHKLUcegorsuvxyzΠΥΨαδηιμνοτυχϵ";

    private const string MediumNudge = "BCEGIMNOPQRSTXZlpqtwΓΘΞΣΦΩβεζθξρςφψϑϕϱ";

    private const string LargeNudge = "AFJdfΔΛ";

    private static readonly HashSet<string> NonStretchyAccents = new(StringComparer.Ordinal)
    {
        "\\acute",
        "\\check",
        "\\grave",
        "\\ddot",
        "\\dddot",
        "\\ddddot",
        "\\tilde",
        "\\bar",
        "\\breve",
        "\\hat",
        "\\vec",
        "\\dot",
        "\\mathring",
    };

    private static readonly HashSet<string> NeedsWebkitVerticalShift = new(StringComparer.Ordinal)
    {
        "\\acute",
        "\\bar",
        "\\breve",
        "\\check",
        "\\dot",
        "\\ddot",
        "\\grave",
        "\\hat",
        "\\mathring",
        "\\`",
        "\\'",
        "\\^",
        "\\=",
        "\\u",
        "\\.",
        "\\\"",
        "\\r",
        "\\H",
        "\\v",
    };

    private static readonly Dictionary<string, string> CombiningChar = new(StringComparer.Ordinal)
    {
        ["\\`"] = "\x0300",
        ["\\'"] = "\x0301",
        ["\\^"] = "\x0302",
        ["\\~"] = "\x0303",
        ["\\="] = "\x0304",
        ["\\u"] = "\x0306",
        ["\\."] = "\x0307",
        ["\\\""] = "\x0308",
        ["\\r"] = "\x030A",
        ["\\H"] = "\x030B",
        ["\\v"] = "\x030C",
        ["\\c"] = "\x0327",
    };

    internal static void Register(BuiltinRegistrar registrar)
    {
        // Accents
        registrar.DefineFunction<AccentParseNode>(
            "accent",
            [
                "\\acute",
                "\\grave",
                "\\ddot",
                "\\dddot",
                "\\ddddot",
                "\\tilde",
                "\\bar",
                "\\breve",
                "\\check",
                "\\hat",
                "\\vec",
                "\\dot",
                "\\mathring",
                "\\overparen",
                "\\widecheck",
                "\\widehat",
                "\\wideparen",
                "\\widetilde",
                "\\overrightarrow",
                "\\overleftarrow",
                "\\Overrightarrow",
                "\\overleftrightarrow",
                "\\overgroup",
                "\\overleftharpoon",
                "\\overrightharpoon",
            ],
            new FunctionProps { NumArgs = 1 },
            (context, args, optArgs) =>
                new AccentParseNode
                {
                    Mode = context.Parser.Mode,
                    Label = context.FuncName,
                    IsStretchy = !NonStretchyAccents.Contains(context.FuncName),
                    Base = DefineFunction.NormalizeArgument(args[0]),
                },
            MathMLBuilder
        );

        // Text-mode accents
        registrar.DefineFunction<AccentParseNode>(
            "accent",
            ["\\'", "\\`", "\\^", "\\~", "\\=", "\\c", "\\u", "\\.", "\\\"", "\\r", "\\H", "\\v"],
            new FunctionProps
            {
                NumArgs = 1,
                AllowedInText = true,
                AllowedInMath = true,
                ArgTypes = [ArgType.Primitive],
            },
            TextAccentHandler,
            MathMLBuilder
        );
    }

    private static ParseNode TextAccentHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var accentBase = DefineFunction.NormalizeArgument(args[0]);
        var mode = context.Parser.Mode;

        // In strict math mode, upstream only writes a warning to the console. It doesn't stop.
        if (mode == TemmlMode.Text && accentBase.Text is { Length: 1 } text)
        {
            if (
                CombiningChar.TryGetValue(context.FuncName, out var combining)
                && Utils.Smalls.IndexOf(text[0]) > -1
            )
            {
                // Return a combining accent character
                return new TextOrdParseNode { Mode = TemmlMode.Text, Text = text + combining };
            }

            if (context.FuncName == "\\c")
            {
                // combining cedilla
                return new TextOrdParseNode { Mode = TemmlMode.Text, Text = text + "\x0327" };
            }
        }

        // Build up the accent
        return new AccentParseNode
        {
            Mode = mode,
            Label = context.FuncName,
            IsStretchy = false,
            Base = accentBase,
        };
    }

    private static MathDomNode MathMLBuilder(AccentParseNode group, Style style)
    {
        var accentNode = group.IsStretchy
            ? Stretchy.AccentNode(group.Label, group.Base)
            : new MathNode("mo", [BuildMathML.MakeText(group.Label, group.Mode)]);
        if (!group.IsStretchy)
        {
            accentNode.SetAttribute("stretchy", "false"); // Keep Firefox from stretching \check
        }

        if (group.Label != "\\vec")
        {
            accentNode.Style["mathDepth"] = "0"; // not scriptstyle
            // Don't use attribute accent="true" because MathML Core eliminates a needed space.
        }

        var tag = group.Label == "\\c" ? "munder" : "mover";
        var needsWbkVertShift = NeedsWebkitVerticalShift.Contains(group.Label);
        if (
            tag == "mover"
            && group.Mode == TemmlMode.Math
            && !group.IsStretchy
            && group.Base.Text is { Length: 1 } text
        )
        {
            var isVec = group.Label == "\\vec";

            // Upstream compares isVec with a string, so this postfix is always empty.
            var vecPostfix = string.Empty;
            if (isVec)
            {
                accentNode.Classes.Add("tml-vec"); // Firefox sizing of \vec arrow
            }

            var wbkPostfix =
                isVec ? "-vec"
                : needsWbkVertShift ? "-acc"
                : string.Empty;
            if (SmallNudge.IndexOf(text[0]) > -1)
            {
                accentNode.Classes.Add("chr-sml" + vecPostfix);
                accentNode.Classes.Add("wbk-sml" + wbkPostfix);
            }
            else if (MediumNudge.IndexOf(text[0]) > -1)
            {
                accentNode.Classes.Add("chr-med" + vecPostfix);
                accentNode.Classes.Add("wbk-med" + wbkPostfix);
            }
            else if (LargeNudge.IndexOf(text[0]) > -1)
            {
                accentNode.Classes.Add("chr-lrg" + vecPostfix);
                accentNode.Classes.Add("wbk-lrg" + wbkPostfix);
            }
            else if (isVec)
            {
                accentNode.Classes.Add("wbk-vec");
            }
            else if (needsWbkVertShift)
            {
                accentNode.Classes.Add("wbk-acc");
            }
        }
        else if (needsWbkVertShift)
        {
            // text-mode accents
            accentNode.Classes.Add("wbk-acc");
        }

        // MakeRow() wraps a document fragment, such as \operatorname{ab}, in an <mrow>.
        var baseNode = BuildMathML.MakeRow([BuildMathML.BuildGroup(group.Base, style)]);
        return new MathNode(tag, [baseNode, accentNode]);
    }
}
