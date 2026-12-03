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

    // The element that holds the text of a part of a long variable name: the part itself, or its first
    // child when the part is a wrapper.
    private static MathDomNode TextHolder(MathDomNode part) =>
        part.Children[0] is TextNode ? part : part.Children[0];

    private static MathDomNode MathMLBuilder(FontParseNode group, Style style)
    {
        var font = group.Font;
        var newStyle = style.WithFont(font);
        var mathGroup = BuildMathML.BuildGroup(group.Body, newStyle);

        if (mathGroup.Children.Count == 0)
        {
            return mathGroup; // empty group, e.g., \mathrm{}
        }

        if (font == "boldsymbol" && mathGroup.Type is "mo" or "mpadded" or "mrow")
        {
            mathGroup.Style["fontWeight"] = "bold";
            return mathGroup;
        }

        // Check if it is possible to consolidate elements into a single <mi> element.
        if (IsLongVariableName(group, font))
        {
            return LongVariableName(mathGroup, font);
        }

        var canConsolidate = mathGroup.Children[0].Type == "mo";
        for (var i = 1; i < mathGroup.Children.Count; i++)
        {
            var child = mathGroup.Children[i];
            if (child.Type == "mo" && font == "boldsymbol")
            {
                child.Style["fontWeight"] = "bold";
            }

            if (child.Type != "mi")
            {
                canConsolidate = false;
            }

            if (child.Attributes["mathvariant"] != "normal")
            {
                canConsolidate = false;
            }
        }

        if (!canConsolidate)
        {
            return mathGroup;
        }

        // Consolidate the <mi> elements.
        var mi = mathGroup.Children[0];
        for (var i = 1; i < mathGroup.Children.Count; i++)
        {
            mi.Children.Add(mathGroup.Children[i].Children[0]);
        }

        if (mi.Attributes["mathvariant"] == "normal")
        {
            // Workaround for a Firefox bug that renders spurious space around
            // a <mi mathvariant="normal">
            // Ref: https://bugs.webkit.org/show_bug.cgi?id=129097
            // We insert a text node that contains a zero-width space and wrap in an mrow.
            // TODO: Get rid of this <mi> workaround when the Firefox bug is fixed.
            // Upstream passes the text node in place of the list of children, so it is not written.
            var bogus = new MathNode("mtext");
            return new MathNode("mrow", [bogus, mi]);
        }

        return mi;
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
            text.Append(((TextNode)TextHolder(mathGroup.Children[i]).Children[0]).Text);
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
