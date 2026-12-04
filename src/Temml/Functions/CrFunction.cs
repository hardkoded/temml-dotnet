// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// Row breaks within tabular environments, and line breaks at top level. Maps to src/functions/cr.js.
/// </summary>
internal static class CrFunction
{
    // \DeclareRobustCommand\\{...\@xnewline}
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<CrParseNode>(
            "cr",
            ["\\\\"],
            new FunctionProps
            {
                NumArgs = 0,
                NumOptionalArgs = 0,
                AllowedInText = true,
            },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                var size = parser.Gullet.Future().Text == "[" ? parser.ParseSizeGroup(true) : null;
                return new CrParseNode
                {
                    Mode = parser.Mode,
                    NewLine = !parser.Settings.DisplayMode,
                    Size = size?.Value,
                };
            },
            // The following builder is called only at the top level,
            // not within tabular/array environments.
            (group, style) =>
            {
                // MathML 3.0 calls for newline to occur in an <mo> or an <mspace>.
                // Ref: https://www.w3.org/TR/MathML3/chapter3.html#presm.linebreaking
                var node = new MathNode("mo");
                if (group.NewLine)
                {
                    node.SetAttribute("linebreak", "newline");
                    if (group.Size is not null)
                    {
                        node.SetAttribute(
                            "height",
                            Units.CalculateSize(group.Size, style).ToString()
                        );
                    }
                }

                return node;
            }
        );
}
