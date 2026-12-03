// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// The font size commands. The size mappings are taken from TeX with \normalsize=10pt. Script levels are
/// not tracked, since MathML does that. Maps to src/functions/sizing.js.
/// </summary>
internal static class SizingFunction
{
    private static readonly Dictionary<string, double> SizeMap = new(StringComparer.Ordinal)
    {
        ["\\tiny"] = 0.5,
        ["\\sixptsize"] = 0.6,
        ["\\Tiny"] = 0.6,
        ["\\scriptsize"] = 0.7,
        ["\\footnotesize"] = 0.8,
        ["\\small"] = 0.9,
        ["\\normalsize"] = 1.0,
        ["\\large"] = 1.2,
        ["\\Large"] = 1.44,
        ["\\LARGE"] = 1.728,
        ["\\huge"] = 2.074,
        ["\\Huge"] = 2.488,
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<SizingParseNode>(
            "sizing",
            [
                "\\tiny",
                "\\sixptsize",
                "\\Tiny",
                "\\scriptsize",
                "\\footnotesize",
                "\\small",
                "\\normalsize",
                "\\large",
                "\\Large",
                "\\LARGE",
                "\\huge",
                "\\Huge",
            ],
            new FunctionProps { NumArgs = 0, AllowedInText = true },
            (context, args, optArgs) =>
            {
                // In strict mode, upstream also writes a warning to the console for a size command in
                // math mode. A library has no console to write to.
                var parser = context.Parser;
                var body = parser.ParseExpression(false, context.BreakOnTokenText, true);
                return new SizingParseNode
                {
                    Mode = parser.Mode,
                    FuncName = context.FuncName,
                    Body = body,
                };
            },
            (group, style) =>
            {
                var newStyle = style.WithFontSize(SizeMap[group.FuncName]);
                var inner = BuildMathML.BuildExpression(group.Body, newStyle);
                // Wrap with an <mstyle> element.
                var node = MathMLTree.WrapWithMstyle(inner);
                var factor = JsNumber.ToFixed(SizeMap[group.FuncName] / style.FontSize, 4);
                node.SetAttribute("mathsize", factor + "em");
                return node;
            }
        );
}
