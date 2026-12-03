// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\phantom, \hphantom and \vphantom. Maps to src/functions/phantom.js.</summary>
internal static class PhantomFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<PhantomParseNode>(
            "phantom",
            ["\\phantom"],
            Props(),
            (context, args, optArgs) =>
                new PhantomParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = DefineFunction.OrdArgument(args[0]),
                },
            (group, style) =>
                new MathNode("mphantom", BuildMathML.BuildExpression(group.Body, style))
        );

        registrar.DefineFunction<HPhantomParseNode>(
            "hphantom",
            ["\\hphantom"],
            Props(),
            (context, args, optArgs) =>
                new HPhantomParseNode { Mode = context.Parser.Mode, Body = args[0] },
            (group, style) =>
            {
                var node = PaddedPhantom(group.Body, style);
                node.SetAttribute("height", "0px");
                node.SetAttribute("depth", "0px");
                return node;
            }
        );

        registrar.DefineFunction<VPhantomParseNode>(
            "vphantom",
            ["\\vphantom"],
            Props(),
            (context, args, optArgs) =>
                new VPhantomParseNode { Mode = context.Parser.Mode, Body = args[0] },
            (group, style) =>
            {
                var node = PaddedPhantom(group.Body, style);
                node.SetAttribute("width", "0.1px");
                return node;
            }
        );
    }

    private static FunctionProps Props() => new() { NumArgs = 1, AllowedInText = true };

    private static MathNode PaddedPhantom(ParseNode body, Style style)
    {
        var inner = BuildMathML.BuildExpression(DefineFunction.OrdArgument(body), style);
        var phantom = new MathNode("mphantom", inner);
        return new MathNode("mpadded", [phantom]);
    }
}
