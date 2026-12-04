// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Support for building horizontal stretchy elements. Maps to src/stretchy.js.</summary>
internal static class Stretchy
{
    private static readonly Dictionary<string, string> StretchyCodePoint = new(
        StringComparer.Ordinal
    )
    {
        ["widehat"] = "\u02C6", // Shorter than \u005E, which is appropriate for an accent.
        ["widecheck"] = "\u02C7",
        ["widetilde"] = "~",
        ["wideparen"] = "\u23DC",
        ["utilde"] = "~",
        ["overleftarrow"] = "\u2190",
        ["underleftarrow"] = "\u2190",
        ["xleftarrow"] = "\u2190",
        ["overrightarrow"] = "\u2192",
        ["underrightarrow"] = "\u2192",
        ["xrightarrow"] = "\u2192",
        ["underbrace"] = "\u23DF",
        ["overbrace"] = "\u23DE",
        ["overbracket"] = "\u23B4",
        ["underbracket"] = "\u23B5",
        ["overgroup"] = "\u23E0",
        ["overparen"] = "\u23DC",
        ["undergroup"] = "\u23E1",
        ["underparen"] = "\u23DD",
        ["overleftrightarrow"] = "\u2194",
        ["underleftrightarrow"] = "\u2194",
        ["xleftrightarrow"] = "\u2194",
        ["Overrightarrow"] = "\u21D2",
        ["xRightarrow"] = "\u21D2",
        ["overleftharpoon"] = "\u21BC",
        ["xleftharpoonup"] = "\u21BC",
        ["overrightharpoon"] = "\u21C0",
        ["xrightharpoonup"] = "\u21C0",
        ["xLeftarrow"] = "\u21D0",
        ["xLeftrightarrow"] = "\u21D4",
        ["xhookleftarrow"] = "\u21A9",
        ["xhookrightarrow"] = "\u21AA",
        ["xmapsto"] = "\u21A6",
        ["xrightharpoondown"] = "\u21C1",
        ["xleftharpoondown"] = "\u21BD",
        ["xtwoheadleftarrow"] = "\u219E",
        ["xtwoheadrightarrow"] = "\u21A0",
        ["xlongequal"] = "=",
        ["xrightleftarrows"] = "\u21C4",
        ["xtofrom"] = "\u21C4",
        ["xleftrightharpoons"] = "\u21CB",
        ["xrightleftharpoons"] = "\u21CC",
        ["yields"] = "\u2192",
        ["yieldsLeft"] = "\u2190",
        ["mesomerism"] = "\u2194",
        ["longrightharpoonup"] = "\u21C0",
        ["longleftharpoondown"] = "\u21BD",
        ["eqrightharpoonup"] = "\u21C0",
        ["eqleftharpoondown"] = "\u21BD",
        ["\\cdrightarrow"] = "\u2192",
        ["\\cdleftarrow"] = "\u2190",
        ["\\cdlongequal"] = "=",
        ["yieldsLeftRight"] = "\u21C4",
        ["chemequilibrium"] = "\u21CC",
    };

    /// <summary>The stretchy operator for a command. Maps to mathMLnode.</summary>
    internal static MathNode MathMLNode(string label)
    {
        StretchyCodePoint.TryGetValue(JsString.Slice(label, 1), out var codePoint);
        var node = new MathNode("mo", [new TextNode(codePoint)]);
        node.SetAttribute("stretchy", "true");
        return node;
    }

    /// <summary>
    /// The stretchy operator of an accent, with a size class for tildes and hats, which Chromium does not
    /// stretch. Maps to accentNode.
    /// </summary>
    internal static MathNode AccentNode(string label, ParseNode accentBase)
    {
        var mo = MathMLNode(label);
        if (label.IndexOf("tilde", StringComparison.Ordinal) > -1)
        {
            var width = EstimatedWidth(accentBase);
            if (1 < width && width < 1.6)
            {
                mo.Classes.Add("tml-tilde-2");
            }
            else if (1.6 <= width && width < 2.5)
            {
                mo.Classes.Add("tml-tilde-3");
            }
            else if (2.5 <= width)
            {
                mo.Classes.Add("tml-tilde-4");
            }
        }
        else if (label is "\\widehat" or "\\widecheck")
        {
            var width = EstimatedWidth(accentBase);
            if (0 < width && width <= 1)
            {
                mo.Classes.Add("tml-hat-1");
            }
            else if (1 < width && width < 1.6)
            {
                mo.Classes.Add("tml-hat-2");
            }
            else if (1.6 <= width && width < 2.5)
            {
                mo.Classes.Add("tml-hat-3");
            }
            else if (2.5 <= width)
            {
                mo.Classes.Add("tml-hat-4");
            }
        }

        return mo;
    }

    private static double EstimatedWidth(ParseNode? node)
    {
        RecursionGuard.EnsureStack();
        // Upstream throws a TypeError here for a superscript or subscript with no base.
        if (node is null)
        {
            throw new InvalidOperationException("Cannot read properties of null (reading 'body')");
        }

        double width = 0;
        if (node.BodyList is { } list)
        {
            foreach (var item in list)
            {
                width += EstimatedWidth(item);
            }
        }
        else if (node is ArrayParseNode array)
        {
            // Each row is a plain list, which has no body and no type.
            width += array.Body.Count;
        }
        else if (node.BodyNode is { } body)
        {
            width += EstimatedWidth(body);
        }
        else if (node is SupSubParseNode supSub)
        {
            width += EstimatedWidth(supSub.Base);
            if (supSub.Sub is not null)
            {
                width += 0.7 * EstimatedWidth(supSub.Sub);
            }

            if (supSub.Sup is not null)
            {
                width += 0.7 * EstimatedWidth(supSub.Sup);
            }
        }
        else if (node.Type is "mathord" or "textord")
        {
            foreach (var codePoint in node.Text!)
            {
                if (
                    (0x60 < codePoint && codePoint < 0x7B)
                    || (0x03B0 < codePoint && codePoint < 0x3CA)
                )
                {
                    width += 0.56; // lower case latin or greek. Use advance width of letter n
                }
                else if (0x2F < codePoint && codePoint < 0x3A)
                {
                    width += 0.50; // numerals.
                }
                else
                {
                    width += 0.92; // advance width of letter M
                }
            }
        }
        else
        {
            width += 1.0;
        }

        return width;
    }
}
