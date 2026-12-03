// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// \pmb, a simulation of bold font. LaTeX typesets three copies of the argument with small offsets; here
/// CSS font-weight:bold is used. Maps to src/functions/pmb.js.
/// </summary>
internal static class PmbFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<PmbParseNode>(
            "pmb",
            ["\\pmb"],
            new FunctionProps { NumArgs = 1, AllowedInText = true },
            (context, args, optArgs) =>
                new PmbParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = DefineFunction.OrdArgument(args[0]),
                },
            (group, style) =>
            {
                var inner = BuildMathML.BuildExpression(group.Body, style);
                // Wrap with an <mstyle> element.
                var node = MathMLTree.WrapWithMstyle(inner);
                node.SetAttribute("style", "font-weight:bold");
                return node;
            }
        );
}
