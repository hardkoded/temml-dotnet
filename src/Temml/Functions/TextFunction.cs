// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Non-mathy text, possibly in a font. Maps to src/functions/text.js.</summary>
internal static class TextFunction
{
    private static readonly Dictionary<string, string> TextFontFamilies = new(
        StringComparer.Ordinal
    )
    {
        ["\\textrm"] = "textrm",
        ["\\textsf"] = "textsf",
        ["\\texttt"] = "texttt",
        ["\\textnormal"] = "textrm",
        ["\\textsc"] = "textsc", // small caps
    };

    private static readonly Dictionary<string, string> TextFontWeights = new(StringComparer.Ordinal)
    {
        ["\\textbf"] = "textbf",
        ["\\textmd"] = "textmd",
    };

    private static readonly Dictionary<string, string> TextFontShapes = new(StringComparer.Ordinal)
    {
        ["\\textit"] = "textit",
        ["\\textup"] = "textup",
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<TextParseNode>(
            "text",
            [
                // Font families
                "\\text",
                "\\textrm",
                "\\textsf",
                "\\texttt",
                "\\textnormal",
                "\\textsc",
                // Font weights
                "\\textbf",
                "\\textmd",
                // Font Shapes
                "\\textit",
                "\\textup",
                "\\emph",
            ],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Text],
                AllowedInArgument = true,
                AllowedInText = true,
            },
            (context, args, optArgs) =>
                new TextParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = DefineFunction.OrdArgument(args[0]),
                    Font = context.FuncName,
                },
            (group, style) =>
            {
                var newStyle = StyleWithFont(group, style);
                var mrow = BuildMathML.BuildExpressionRow(group.Body, newStyle);
                return BuildMathML.ConsolidateText(mrow);
            }
        );

    private static Style StyleWithFont(TextParseNode group, Style style)
    {
        var font = group.Font;
        // Checks if the argument is a font family or a font style.
        if (string.IsNullOrEmpty(font))
        {
            return style;
        }

        if (TextFontFamilies.TryGetValue(font!, out var family))
        {
            return style.WithTextFontFamily(family);
        }

        if (TextFontWeights.TryGetValue(font!, out var weight))
        {
            return style.WithTextFontWeight(weight);
        }

        if (font == "\\emph")
        {
            return style.WithTextFontShape(style.FontShape == "textit" ? "textup" : "textit");
        }

        return style.WithTextFontShape(
            TextFontShapes.TryGetValue(font!, out var shape) ? shape : null
        );
    }
}
