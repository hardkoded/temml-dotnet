// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\raise, \lower and \raisebox. Maps to src/functions/raise.js.</summary>
internal static class RaiseFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<RaiseParseNode>(
            "raise",
            ["\\raise", "\\lower"],
            new FunctionProps
            {
                NumArgs = 2,
                ArgTypes = [ArgType.Size, ArgType.Primitive],
                Primitive = true,
            },
            (context, args, optArgs) =>
            {
                var amount = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[0]).Value;
                if (context.FuncName == "\\lower")
                {
                    amount.Number *= -1;
                }

                return new RaiseParseNode
                {
                    Mode = context.Parser.Mode,
                    Dy = amount,
                    Body = args[1],
                };
            },
            MathMLBuilder
        );

        registrar.DefineFunction<RaiseParseNode>(
            "raise",
            ["\\raisebox"],
            new FunctionProps
            {
                NumArgs = 2,
                ArgTypes = [ArgType.Size, ArgType.Hbox],
                AllowedInText = true,
            },
            (context, args, optArgs) =>
                new RaiseParseNode
                {
                    Mode = context.Parser.Mode,
                    Dy = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[0]).Value,
                    Body = args[1],
                },
            MathMLBuilder
        );
    }

    private static MathDomNode MathMLBuilder(RaiseParseNode group, Style style)
    {
        var newStyle = style.WithLevel(StyleLevel.Text);
        var node = new MathNode("mpadded", [BuildMathML.BuildGroup(group.Body, newStyle)]);
        var dy = Units.CalculateSize(group.Dy, style);
        node.SetAttribute("voffset", dy.ToString());
        // Add padding, which acts to increase height in Chromium.
        // TODO: Figure out some way to change height in Firefox w/o breaking Chromium.
        node.Style["padding"] =
            dy.Number > 0
                ? dy + " 0 0 0"
                : "0 0 " + JsNumber.ToString(Math.Abs(dy.Number)) + dy.Unit + " 0";
        return node;
    }
}
