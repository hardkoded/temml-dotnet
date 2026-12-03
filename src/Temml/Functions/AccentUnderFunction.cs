// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/accentunder.js.</summary>
internal static class AccentUnderFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<AccentUnderParseNode>(
            "accentUnder",
            [
                "\\underleftarrow",
                "\\underrightarrow",
                "\\underleftrightarrow",
                "\\undergroup",
                "\\underparen",
                "\\utilde",
            ],
            new FunctionProps { NumArgs = 1 },
            (context, args, optArgs) =>
                new AccentUnderParseNode
                {
                    Mode = context.Parser.Mode,
                    Label = context.FuncName,
                    Base = args[0],
                },
            (group, style) =>
            {
                var accentNode = Stretchy.AccentNode(group.Label, group.Base);
                accentNode.Style["math-depth"] = "0";
                return new MathNode(
                    "munder",
                    [BuildMathML.BuildGroup(group.Base, style), accentNode]
                );
            }
        );
}
