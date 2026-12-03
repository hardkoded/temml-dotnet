// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\mathchoice. Maps to src/functions/mathchoice.js.</summary>
internal static class MathChoiceFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<MathChoiceParseNode>(
            "mathchoice",
            ["\\mathchoice"],
            new FunctionProps { NumArgs = 4, Primitive = true },
            (context, args, optArgs) =>
                new MathChoiceParseNode
                {
                    Mode = context.Parser.Mode,
                    Display = DefineFunction.OrdArgument(args[0]),
                    TextStyle = DefineFunction.OrdArgument(args[1]),
                    Script = DefineFunction.OrdArgument(args[2]),
                    ScriptScript = DefineFunction.OrdArgument(args[3]),
                },
            MathMLBuilder
        );

    private static List<ParseNode> ChooseStyle(MathChoiceParseNode group, Style style) =>
        style.Level switch
        {
            StyleLevel.Display => group.Display,
            StyleLevel.Text => group.TextStyle,
            StyleLevel.Script => group.Script,
            StyleLevel.ScriptScript => group.ScriptScript,
            _ => group.TextStyle,
        };

    private static MathDomNode MathMLBuilder(MathChoiceParseNode group, Style style) =>
        BuildMathML.BuildExpressionRow(ChooseStyle(group, style), style);
}
