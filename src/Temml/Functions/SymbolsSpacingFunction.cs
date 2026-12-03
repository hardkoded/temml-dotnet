// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The builder of spacing nodes. Maps to src/functions/symbolsSpacing.js.</summary>
internal static class SymbolsSpacingFunction
{
    // The spacing symbols that are treated like a regular space character.
    private static readonly HashSet<string> RegularSpace = new(StringComparer.Ordinal)
    {
        " ",
        "\\ ",
        "~",
        "\\space",
        "\\nobreakspace",
    };

    // The CSS-based spacing functions.
    private static readonly HashSet<string> CssSpace = new(StringComparer.Ordinal)
    {
        "\\nobreak",
        "\\allowbreak",
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunctionBuilders<SpacingParseNode>("spacing", MathMLBuilder);

    private static MathDomNode MathMLBuilder(SpacingParseNode group, Style style)
    {
        var text = group.Text!;
        if (RegularSpace.Contains(text))
        {
            // Firefox does not render a space in a <mtext> </mtext>. So write a no-break space.
            return new MathNode("mtext", [new TextNode("\u00A0")]);
        }

        if (CssSpace.Contains(text))
        {
            // MathML 3.0 calls for nobreak to occur in an <mo>, not an <mtext>
            // Ref: https://www.w3.org/Math/draft-spec/mathml.html#chapter3_presm.lbattrs
            var node = new MathNode("mo");
            if (text == "\\nobreak")
            {
                node.SetAttribute("linebreak", "nobreak");
            }

            return node;
        }

        throw new ParseError("Unknown type of space \"" + text + "\"");
    }
}
