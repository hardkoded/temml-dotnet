// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\not. Maps to src/functions/not.js.</summary>
internal static class NotFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<NotParseNode>(
            "not",
            ["\\not"],
            new FunctionProps
            {
                NumArgs = 1,
                Primitive = true,
                AllowedInText = false,
            },
            Handler,
            MathMLBuilder
        );

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var isCharacterBox = Utils.IsCharacterBox(args[0]);
        List<ParseNode> body;
        if (isCharacterBox)
        {
            body = DefineFunction.OrdArgument(args[0]);
            // Upstream throws a TypeError when the node has no text, as in \not{\mathbf{x}}.
            var text = body[0].Text
                ?? throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading 'charAt')"
                );
            if (JsString.CharAt(text, 0) == "\\")
            {
                text = Symbols.Get(TemmlMode.Math, text)?.Replace
                    ?? throw new InvalidOperationException(
                        "Cannot read properties of undefined (reading 'replace')"
                    );
            }

            // U+0338 is the Unicode Combining Long Solidus Overlay
            body[0].Text = JsString.Slice(text, 0, 1) + "\u0338" + JsString.Slice(text, 1);
        }
        else
        {
            // When the argument is not a character box, TeX does an awkward, poorly placed overlay.
            // We'll do the same.
            var notNode = new TextOrdParseNode { Mode = TemmlMode.Math, Text = "\u0338" };
            var kernNode = new KernParseNode
            {
                Mode = TemmlMode.Math,
                Dimension = new Measurement(-0.6, "em"),
            };
            body = [notNode, kernNode, args[0]];
        }

        return new NotParseNode
        {
            Mode = context.Parser.Mode,
            Body = body,
            IsCharacterBox = isCharacterBox,
        };
    }

    private static MathDomNode MathMLBuilder(NotParseNode group, Style style) =>
        group.IsCharacterBox
            ? BuildMathML.BuildExpression(group.Body, style, true)[0]
            : BuildMathML.BuildExpressionRow(group.Body, style);
}
