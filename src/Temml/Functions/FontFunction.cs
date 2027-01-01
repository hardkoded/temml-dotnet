// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>Maps to src/functions/font.js.</summary>
internal static class FontFunction
{
    private static readonly Dictionary<string, string> FontAliases = new(StringComparer.Ordinal)
    {
        ["\\Bbb"] = "\\mathbb",
        ["\\bold"] = "\\mathbf",
        ["\\frak"] = "\\mathfrak",
        ["\\bm"] = "\\boldsymbol",
    };

    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<FontParseNode>(
            "font",
            [
                // styles
                "\\mathrm",
                "\\mathit",
                "\\mathbf",
                "\\mathnormal",
                "\\up@greek",
                "\\boldsymbol",
                // families
                "\\mathbb",
                "\\mathcal",
                "\\mathfrak",
                "\\mathscr",
                "\\mathsf",
                "\\mathsfit",
                "\\mathtt",
                // aliases
                "\\Bbb",
                "\\bm",
                "\\bold",
                "\\frak",
            ],
            new FunctionProps { NumArgs = 1, AllowedInArgument = true },
            (context, args, optArgs) =>
            {
                var body = DefineFunction.NormalizeArgument(args[0]);
                var func = FontAliases.TryGetValue(context.FuncName, out var alias)
                    ? alias
                    : context.FuncName;
                return new FontParseNode
                {
                    Mode = context.Parser.Mode,
                    Font = JsString.Slice(func, 1),
                    Body = body,
                };
            },
            MathMLBuilder
        );

        // Old font changing functions
        registrar.DefineFunction<FontParseNode>(
            "font",
            ["\\rm", "\\sf", "\\tt", "\\bf", "\\it", "\\cal"],
            new FunctionProps { NumArgs = 0, AllowedInText = true },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                var mode = parser.Mode;
                var body = parser.ParseExpression(true, context.BreakOnTokenText, true);
                var fontStyle = "math" + JsString.Slice(context.FuncName, 1);

                return new FontParseNode
                {
                    Mode = mode,
                    Font = fontStyle,
                    Body = new OrdGroupParseNode { Mode = parser.Mode, Body = body },
                };
            },
            MathMLBuilder
        );
    }

    private static bool IsLongVariableName(FontParseNode group, string font)
    {
        if (
            font is not ("mathrm" or "mathit")
            || group.Body is not OrdGroupParseNode { Body.Count: > 1 } ordGroup
        )
        {
            return false;
        }

        if (ordGroup.Body[0].Type != "mathord")
        {
            return false;
        }

        for (var i = 1; i < ordGroup.Body.Count; i++)
        {
            var node = ordGroup.Body[i];
            if (!(node.Type == "mathord" || (node.Type == "textord" && !JsNumber.IsNaN(node.Text))))
            {
                return false;
            }
        }

        return true;
    }

    // The element that holds the text of the first part of a long variable name: the part itself, or its
    // first child when the part is a wrapper.
    private static MathDomNode TextHolder(MathDomNode part) =>
        part.Children[0] is TextNode ? part : part.Children[0];

    // Is node an <mi> or <mn> whose text is a Unicode Mathematical Alphanumeric
    // character, e.g., 𝒙 or 𝟑? Those are already bold and need no font-weight.
    private static bool IsUnicodeBold(MathDomNode node)
    {
        if (node.Type is not ("mi" or "mn"))
        {
            return false;
        }

        // An <mn> may hold several text nodes, e.g., 𝟏𝟐, so check the combined text.
        var text = node.ToText();
        if (text.Length == 0)
        {
            return false;
        }

        var codePoint = JsString.CodePointAt(text);
        return codePoint is >= 0x1D400 and <= 0x1D7FF;
    }

    private static void ApplyBoldsymbol(MathDomNode mathGroup)
    {
        // Unicode supplies bold letters and digits, but not bold radicals, accents, etc.
        // So apply font-weight to the outer element, then reset any direct child that
        // is already a Unicode bold character, to avoid double-bolding it.
        // A Unicode bold character deeper in the tree will be double-bolded. We accept that edge case.
        if (IsUnicodeBold(mathGroup))
        {
            return;
        }

        // A row of nothing but Unicode bold characters needs no styling, e.g., \boldsymbol{ab1}.
        if (mathGroup.Type == "mrow" && mathGroup.Children.All(IsUnicodeBold))
        {
            return;
        }

        mathGroup.Style["fontWeight"] = "bold";
        foreach (var child in mathGroup.Children)
        {
            if (IsUnicodeBold(child))
            {
                child.Style["fontWeight"] = "normal";
            }
        }
    }

    private static MathDomNode MathMLBuilder(FontParseNode group, Style style)
    {
        var font = group.Font;
        var newStyle = style.WithFont(font);
        var mathGroup = BuildMathML.BuildGroup(group.Body, newStyle);

        if (mathGroup.Children.Count == 0)
        {
            return mathGroup; // empty group, e.g., \mathrm{}
        }

        if (font == "boldsymbol")
        {
            if (mathGroup.Type is not null)
            {
                ApplyBoldsymbol(mathGroup);
            }
            else
            {
                // A DocumentFragment has no markup of its own, so style each of its children.
                mathGroup.Children.ForEach(ApplyBoldsymbol);
            }

            return mathGroup;
        }

        // Check if it is possible to consolidate elements into a single <mi> element.
        if (IsLongVariableName(group, font))
        {
            return LongVariableName(mathGroup, font);
        }

        return mathGroup;
    }

    // A \mathrm{...} or \mathit{...} group gets special treatment.
    private static MathDomNode LongVariableName(MathDomNode mathGroup, string font)
    {
        var mi = TextHolder(mathGroup.Children[0]);
        mi.Attributes.Remove("mathvariant");
        var first = (TextNode)mi.Children[0];
        var text = new StringBuilder(first.Text);
        for (var i = 1; i < mathGroup.Children.Count; i++)
        {
            // An <mn> may hold several text nodes, e.g., the 50 in \mathrm{IC50}, so get them all.
            text.Append(mathGroup.Children[i].ToText());
        }

        first.Text = text.ToString();
        if (font == "mathit")
        {
            // Long <mi> elements are normally rendered in upright font.
            // To get italic, we need to convert each character to the corresponding italic character.
            first.Text = string.Concat(
                first.Text.Select(c => Replace.VariantChar(c.ToString(), "italic"))
            );
            return mi;
        }

        // Otherwise, font is "mathrm". Wrap in a <mpadded> to prevent a Firefox spacing bug.
        var mpadded = new MathNode("mpadded", [mi]);
        mpadded.SetAttribute("lspace", "0");
        return mpadded;
    }
}
