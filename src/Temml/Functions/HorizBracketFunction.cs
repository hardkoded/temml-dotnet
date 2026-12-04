// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Horizontal stretchy brackets. Maps to src/functions/horizBracket.js.</summary>
internal static class HorizBracketFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<HorizBracketParseNode>(
            "horizBracket",
            ["\\overbrace", "\\underbrace", "\\overbracket", "\\underbracket"],
            new FunctionProps { NumArgs = 1 },
            (context, args, optArgs) =>
                new HorizBracketParseNode
                {
                    Mode = context.Parser.Mode,
                    Label = context.FuncName,
                    IsOver = context.FuncName.StartsWith("\\over", StringComparison.Ordinal),
                    Base = args[0],
                },
            MathMLBuilder
        );

    private static MathDomNode MathMLBuilder(HorizBracketParseNode group, Style style)
    {
        var accentNode = Stretchy.MathMLNode(group.Label);
        accentNode.Style["math-depth"] = "0";
        return new MathNode(
            group.IsOver ? "mover" : "munder",
            [BuildMathML.BuildGroup(group.Base, style), accentNode]
        );
    }
}
