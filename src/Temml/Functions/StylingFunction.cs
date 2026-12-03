// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/styling.js.</summary>
internal static class StylingFunction
{
    private static readonly Dictionary<
        string,
        (int Level, string ScriptLevel, string DisplayStyle)
    > StyleMap = new(StringComparer.Ordinal)
    {
        ["display"] = (StyleLevel.Display, "0", "true"),
        ["text"] = (StyleLevel.Text, "0", "false"),
        ["script"] = (StyleLevel.Script, "1", "false"),
        ["scriptscript"] = (StyleLevel.ScriptScript, "2", "false"),
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<StylingParseNode>(
            "styling",
            ["\\displaystyle", "\\textstyle", "\\scriptstyle", "\\scriptscriptstyle"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                Primitive = true,
            },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                // parse out the implicit body
                var body = parser.ParseExpression(true, context.BreakOnTokenText, true);

                // Pull out the scriptLevel from the function name
                var scriptLevel = JsString.Slice(context.FuncName, 1, context.FuncName.Length - 5);
                return new StylingParseNode
                {
                    Mode = parser.Mode,
                    ScriptLevel = scriptLevel,
                    Body = body,
                };
            },
            (group, style) =>
            {
                var attr = StyleMap[group.ScriptLevel];
                // Figure out what scriptLevel we're changing to.
                var newStyle = style.WithLevel(attr.Level);
                // The style argument in the next line does NOT directly set a MathML script level.
                // It just tracks the style level, in case we need to know it for supsub or mathchoice.
                var inner = BuildMathML.BuildExpression(group.Body, newStyle);
                // Wrap with an <mstyle> element.
                var node = MathMLTree.WrapWithMstyle(inner);

                // Here is where we set the MathML script level.
                node.SetAttribute("scriptlevel", attr.ScriptLevel);
                node.SetAttribute("displaystyle", attr.DisplayStyle);

                return node;
            }
        );
}
