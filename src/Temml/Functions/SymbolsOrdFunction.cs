// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>The builders of mathord and textord nodes. Maps to src/functions/symbolsOrd.js.</summary>
internal static class SymbolsOrdFunction
{
    private static readonly Regex NumberRegEx = JsRegex.Create(@"^[0-9](?:[0-9,.]*[0-9])?\z");

    private static readonly Regex LatinRegEx = JsRegex.Create("[A-Ba-z]");

    private static readonly HashSet<string> Primes = new(StringComparer.Ordinal)
    {
        "\\prime",
        "\\dprime",
        "\\trprime",
        "\\qprime",
        "\\backprime",
        "\\backdprime",
        "\\backtrprime",
    };

    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunctionBuilders<MathOrdParseNode>("mathord", MathOrd);
        registrar.DefineFunctionBuilders<TextOrdParseNode>("textord", TextOrd);
    }

    private static MathNode ItalicNumber(TextNode text, string variant, string tag)
    {
        var mn = new MathNode(tag, [text]);
        var wrapper = new MathNode("mstyle", [mn]);
        wrapper.Style["font-style"] = "italic";
        wrapper.Style["font-family"] = "Cambria, 'Times New Roman', serif";
        if (variant == "bold-italic")
        {
            wrapper.Style["font-weight"] = "bold";
        }

        return wrapper;
    }

    private static MathDomNode MathOrd(MathOrdParseNode group, Style style)
    {
        var text = BuildMathML.MakeText(group.Text, group.Mode, style);
        var codePoint = JsString.CodePointAt(text.Text);
        // Test for upper-case Greek
        var defaultVariant = 0x0390 < codePoint && codePoint < 0x03aa ? "normal" : "italic";
        var variant = Variant.GetVariant(group, style) ?? defaultVariant;
        if (variant == "script")
        {
            text.Text = Replace.VariantChar(text.Text, variant);
            return new MathNode("mi", [text], [style.Font]);
        }

        if (variant != "italic")
        {
            text.Text = Replace.VariantChar(text.Text, variant);
        }

        var node = new MathNode("mi", [text]);
        // TODO: Handle U+1D49C - U+1D4CF per https://www.unicode.org/charts/PDF/U1D400.pdf
        if (variant == "normal")
        {
            node.SetAttribute("mathvariant", "normal");
            if (text.Text.Length == 1)
            {
                // A Firefox bug will apply spacing here, but there should be none. Fix it.
                return new MathNode("mrow", [node, new MathNode("mspace")]);
            }
        }

        return node;
    }

    private static MathDomNode TextOrd(TextOrdParseNode group, Style style)
    {
        var groupText = group.Text!;
        var ch = groupText;
        var codePoint = JsString.CodePointAt(ch);
        if (style.FontFamily == "textsc" && 96 < codePoint && codePoint < 123)
        {
            // Convert small latin letters to small caps.
            ch = Replace.SmallCaps.TryGetValue(ch, out var smallCap) ? smallCap : null!;
        }

        var text = BuildMathML.MakeText(ch, group.Mode, style);
        var variant = Variant.GetVariant(group, style) ?? "normal";

        if (NumberRegEx.IsMatch(groupText))
        {
            var tag = group.Mode == TemmlMode.Text ? "mtext" : "mn";

            // LaTeX \boldsymbol renders digits upright bold, like \mathbf.
            if (style.Font == "boldsymbol" && variant == "bold-italic")
            {
                variant = "bold";
            }

            if (variant is "italic" or "bold-italic")
            {
                return ItalicNumber(text, variant, tag);
            }

            if (variant != "normal")
            {
                text.Text = string.Concat(
                    text.Text.Select(c => Replace.VariantChar(c.ToString(), variant))
                );
            }

            return new MathNode(tag, [text]);
        }

        if (group.Mode == TemmlMode.Text)
        {
            if (variant != "normal")
            {
                text.Text = Replace.VariantChar(text.Text, variant);
            }

            return new MathNode("mtext", [text]);
        }

        if (Primes.Contains(groupText))
        {
            var prime = new MathNode("mo", [text]);
            // TODO: If/when Chromium uses ssty variant for prime, remove the next line.
            prime.Classes.Add("tml-prime");
            return prime;
        }

        var origText = text.Text;
        if (variant != "italic")
        {
            text.Text = Replace.VariantChar(text.Text, variant);
        }

        var node = new MathNode("mi", [text]);
        if (text.Text == origText && LatinRegEx.IsMatch(origText))
        {
            node.SetAttribute("mathvariant", "italic");
        }

        return node;
    }
}
