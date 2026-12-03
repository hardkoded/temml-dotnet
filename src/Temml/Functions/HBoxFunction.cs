// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// \hbox, provided for compatibility with LaTeX functions that act on a box. It sets textstyle and
/// prevents a soft line break. Maps to src/functions/hbox.js.
/// </summary>
internal static class HBoxFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<HBoxParseNode>(
            "hbox",
            ["\\hbox"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Hbox],
                AllowedInArgument = true,
                AllowedInText = false,
            },
            (context, args, optArgs) =>
                new HBoxParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = DefineFunction.OrdArgument(args[0]),
                },
            MathMLBuilder
        );

    private static MathDomNode MathMLBuilder(HBoxParseNode group, Style style)
    {
        var newStyle = style.WithLevel(StyleLevel.Text);
        var mrow = BuildMathML.BuildExpressionRow(group.Body, newStyle);
        return BuildMathML.ConsolidateText(mrow);
    }
}
