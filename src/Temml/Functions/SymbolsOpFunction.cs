// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The builder of atom nodes. Maps to src/functions/symbolsOp.js.</summary>
internal static class SymbolsOpFunction
{
    private static readonly HashSet<string> Short = new(StringComparer.Ordinal)
    {
        "\\shortmid",
        "\\nshortmid",
        "\\shortparallel",
        "\\nshortparallel",
        "\\smallsetminus",
    };

    private static readonly HashSet<string> Arrows = new(StringComparer.Ordinal)
    {
        "\\Rsh",
        "\\Lsh",
        "\\restriction",
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunctionBuilders<AtomParseNode>("atom", MathMLBuilder);

    private static bool IsArrow(string str)
    {
        if (str.Length == 1)
        {
            return 0x218f < str[0] && str[0] < 0x2200;
        }

        return str.IndexOf("arrow", StringComparison.Ordinal) > -1
            || str.IndexOf("harpoon", StringComparison.Ordinal) > -1
            || Arrows.Contains(str);
    }

    private static MathDomNode MathMLBuilder(AtomParseNode group, Style style)
    {
        var text = group.Text!;
        if (group.Family == "inner")
        {
            // Give \dots ORD spacing, not OP spacing.
            var tag = group.Mode == TemmlMode.Text ? "mtext" : "mi";
            return new MathNode(tag, [BuildMathML.MakeText(text, group.Mode)]);
        }

        var node = new MathNode("mo", [BuildMathML.MakeText(text, group.Mode)]);
        if (group.Family == "punct")
        {
            node.SetAttribute("separator", "true");
        }
        else if (group.Family is "open" or "close")
        {
            // Delims built here should not stretch vertically.
            // Set an explicit attribute for stretch. Otherwise Firefox may do it wrong.
            node.SetAttribute("form", group.Family == "open" ? "prefix" : "postfix");
            node.SetAttribute("stretchy", "false");
        }
        else if (text == "\\mid")
        {
            // Firefox messes up this spacing if at the end of an <mrow>. See it explicitly.
            node.SetAttribute("lspace", "0.22em"); // medium space
            node.SetAttribute("rspace", "0.22em");
            node.SetAttribute("stretchy", "false");
        }
        else if (group.Family == "rel" && IsArrow(text))
        {
            node.SetAttribute("stretchy", "false");
        }
        else if (Short.Contains(text))
        {
            node.SetAttribute("mathsize", "70%");
        }
        else if (text == ":")
        {
            // ":" is not in the MathML operator dictionary. Give it BIN spacing.
            node.Attributes["lspace"] = "0.2222em";
            node.Attributes["rspace"] = "0.2222em";
        }
        else if (group.NeedsSpacing)
        {
            // Fix a MathML bug that occurs when a <mo> is between two <mtext> elements.
            var width = group.Family == "bin" ? 0.222 : 0.2778; // BIN or REL spacing
            return new MathNode(
                "mrow",
                [ArrowFunction.Padding(width), node, ArrowFunction.Padding(width)]
            );
        }

        return node;
    }
}
