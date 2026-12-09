// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Converts a parse tree into a MathML tree. Maps to src/buildMathML.js.</summary>
internal static class BuildMathML
{
    // A parse tree can be deep even where the parser did not recurse, as with many combining accents.
    private const int MaxDepth = 5000;

    private static readonly HashSet<string> LabelContainers = new(StringComparer.Ordinal)
    {
        "mrow",
        "mtd",
        "mtable",
        "mtr",
    };

    [ThreadStatic]
    private static int _depth;

    /// <summary>A MathML text node, after the optional replacement from the symbol table. Maps to makeText.</summary>
    internal static TextNode MakeText(string? text, TemmlMode mode, Style? style = null)
    {
        var replace = Symbols.Get(mode, text)?.Replace;
        if (
            !string.IsNullOrEmpty(replace)
            && JsString.CharCodeAt(text!) != 0xd835
            && !(
                Symbols.Ligatures.Contains(text!)
                && style is not null
                && (
                    JsString.Slice(style.FontFamily, 4, 6) == "tt"
                    || JsString.Slice(style.Font, 4, 6) == "tt"
                )
            )
        )
        {
            text = replace;
        }

        return new TextNode(text);
    }

    /// <summary>Consolidates adjacent mtext elements into one where possible. Maps to consolidateText.</summary>
    internal static MathDomNode ConsolidateText(MathDomNode mrow)
    {
        if (mrow.Type is not ("mrow" or "mstyle"))
        {
            return mrow;
        }

        if (mrow.Children.Count == 0)
        {
            return mrow; // empty group, e.g., \text{}
        }

        var newRow = new MathNode("mrow");
        foreach (var child in mrow.Children)
        {
            if (child.Type == "mtext" && child.Attributes.Count == 0)
            {
                CopyChar(newRow, child);
            }
            else if (child.Type == "mrow")
            {
                // We'll also check the children of an mrow. One level only. No recursion.
                if (
                    child.Children.All(grandChild =>
                        grandChild.Type == "mtext" && child.Attributes.Count == 0
                    )
                )
                {
                    foreach (var grandChild in child.Children)
                    {
                        CopyChar(newRow, grandChild);
                    }
                }
                else
                {
                    newRow.Children.Add(child);
                }
            }
            else
            {
                newRow.Children.Add(child);
            }
        }

        foreach (var mtext in newRow.Children)
        {
            if (mtext.Type != "mtext")
            {
                continue;
            }

            // Firefox does not render a space at either end of an <mtext> string.
            // To get proper rendering, we replace leading or trailing spaces with no-break spaces.
            if (mtext.Children.Count > 0 && mtext.Children[0] is TextNode text)
            {
                if (JsString.CharAt(text.Text, 0) == " ")
                {
                    text.Text = "\u00A0" + JsString.Slice(text.Text, 1);
                }

                var length = text.Text.Length;
                if (length > 0 && text.Text[length - 1] == ' ')
                {
                    text.Text = JsString.Slice(text.Text, 0, -1) + "\u00A0";
                }
            }

            foreach (var attribute in mrow.Attributes)
            {
                mtext.Attributes[attribute.Key] = attribute.Value;
            }
        }

        if (newRow.Children.Count == 1 && newRow.Children[0].Type == "mtext")
        {
            return newRow.Children[0]; // A consolidated <mtext>
        }

        return newRow;
    }

    /// <summary>
    /// Wraps the nodes in an mrow unless there is exactly one. Spacing is suppressed on operators at both
    /// ends of a row that is not semisimple. Maps to makeRow.
    /// </summary>
    internal static MathDomNode MakeRow(List<MathDomNode> body, bool semisimple = false)
    {
        if (body.Count == 1 && body[0] is not DocumentFragment)
        {
            return body[0];
        }

        if (!semisimple && body.Count > 0)
        {
            SuppressSpacing(body[0]);
            SuppressSpacing(body[body.Count - 1]);
        }

        return new MathNode("mrow", body);
    }

    /// <summary>
    /// Builds a list of parse nodes. It also suppresses spacing around an operator wrapped in braces and
    /// between adjacent relations, and joins the parts of numbers. Maps to buildExpression.
    /// </summary>
    internal static List<MathDomNode> BuildExpression(
        IReadOnlyList<ParseNode> expression,
        Style style,
        bool semisimple = false
    )
    {
        if (!semisimple && expression.Count == 1)
        {
            var single = BuildGroup(expression[0], style);
            if (single is MathNode { Type: "mo" })
            {
                // When TeX writers want to suppress spacing on an operator,
                // they often put the operator by itself inside braces.
                single.SetAttribute("lspace", "0em");
                single.SetAttribute("rspace", "0em");
            }

            return [single];
        }

        var groups = new List<MathDomNode>();
        var groupArray = new List<MathDomNode>(expression.Count);
        for (var i = 0; i < expression.Count; i++)
        {
            groupArray.Add(BuildGroup(expression[i], style));
        }

        MathDomNode? lastGroup = null;
        for (var i = 0; i < groupArray.Count; i++)
        {
            var group = groupArray[i];

            // Suppress spacing between adjacent relations
            if (i < expression.Count - 1 && IsRel(expression[i]) && IsRel(expression[i + 1]))
            {
                group.SetAttribute("rspace", "0em");
            }

            if (i > 0 && IsRel(expression[i]) && IsRel(expression[i - 1]))
            {
                group.SetAttribute("lspace", "0em");
            }

            // Concatenate numbers
            if (lastGroup?.Type == "mn" && (group.Type == "mn" || IsNumberPunctuation(group)))
            {
                // Concatenate <mn>...</mn> followed by <mn>...</mn> or <mi>.</mi>
                lastGroup.Children.AddRange(group.Children);
                continue;
            }

            if (
                !style.Strict
                && lastGroup?.Type == "mn"
                && i < groupArray.Count - 1
                && groupArray[i + 1].Type == "mn"
                && IsComma(expression, i)
            )
            {
                lastGroup.Children.AddRange(group.Children);
                continue;
            }

            if (group.Type == "mn" && IsNumberPunctuation(lastGroup))
            {
                // Concatenate <mi>.</mi> followed by <mn>...</mn>
                group.Children = [.. lastGroup!.Children, .. group.Children];
                groups.RemoveAt(groups.Count - 1);
            }
            else if (
                group.Type is "msup" or "msub"
                && group.Children.Count >= 1
                && lastGroup is not null
                && (lastGroup.Type == "mn" || IsNumberPunctuation(lastGroup))
            )
            {
                // Put preceding <mn>...</mn> or <mi>.</mi> inside base of
                // <msup><mn>...base...</mn>...exponent...</msup> (or <msub>)
                if (group.Children[0] is MathNode { Type: "mn" } numberBase)
                {
                    numberBase.Children = [.. lastGroup.Children, .. numberBase.Children];
                    groups.RemoveAt(groups.Count - 1);
                }
            }

            groups.Add(group);
            lastGroup = group;
        }

        return groups;
    }

    /// <summary>Like BuildExpression, but returns a single node. Maps to buildExpressionRow.</summary>
    internal static MathDomNode BuildExpressionRow(
        IReadOnlyList<ParseNode> expression,
        Style style,
        bool semisimple = false
    ) => MakeRow(BuildExpression(expression, style, semisimple), semisimple);

    /// <summary>Builds one parse node with the builder of its type. A null node gives an empty mrow. Maps to buildGroup.</summary>
    internal static MathDomNode BuildGroup(ParseNode? group, Style style)
    {
        if (group is null)
        {
            return new MathNode("mrow");
        }

        if (!BuiltinRegistry.GroupBuilders.TryGetValue(group.Type, out var builder))
        {
            throw new ParseError("Got group of unknown type: '" + group.Type + "'");
        }

        RecursionGuard.Check(_depth, MaxDepth);
        _depth++;
        try
        {
            return builder(group, style);
        }
        finally
        {
            _depth--;
        }
    }

    /// <summary>Builds the MathML tree of a full parse tree. Maps to the default export buildMathML.</summary>
    internal static MathDomNode Build(
        List<ParseNode> tree,
        string texExpression,
        Style style,
        Settings settings
    )
    {
        // Strip off outer tag wrapper for processing below.
        List<ParseNode>? tag = null;
        if (tree.Count == 1 && tree[0] is TagParseNode tagNode)
        {
            tag = tagNode.Tag;
            tree = tagNode.Body;
        }

        var expression = BuildExpression(tree, style);

        if (expression.Count == 1 && expression[0] is AnchorNode)
        {
            return expression[0];
        }

        var wrap = settings.DisplayMode || settings.Annotate ? "none" : settings.Wrap;

        var wrapper =
            expression.Count == 1 && tag is null && expression[0] is MathNode
                ? expression[0]
                : LineBreaking.SetLineBreaks(expression, wrap, settings.DisplayMode);

        if (tag is not null)
        {
            wrapper = TaggedExpression(wrapper, tag, style, settings.Leqno);
        }

        if (settings.Annotate)
        {
            // Build a TeX annotation of the source
            var annotation = new MathNode("annotation", [new TextNode(texExpression)]);
            annotation.SetAttribute("encoding", "application/x-tex");
            wrapper = new MathNode("semantics", [wrapper, annotation]);
        }

        var math = new MathNode("math", [wrapper]);

        if (settings.Xml)
        {
            math.SetAttribute("xmlns", "http://www.w3.org/1998/Math/MathML");
        }

        if (settings.DisplayMode)
        {
            math.SetAttribute("display", "block");
            math.Style["display"] = "block math"; // necessary in Chromium.
            // Firefox and Safari do not recognize display: "block math".
            // Set a class so that the CSS file can set display: block.
            math.Classes = ["tml-display"];
        }

        return math;
    }

    private static void SuppressSpacing(MathDomNode node)
    {
        if (node is MathNode { Type: "mo" } && string.IsNullOrEmpty(node.Attributes["fence"]))
        {
            node.Attributes["lspace"] = "0em";
            node.Attributes["rspace"] = "0em";
        }
    }

    private static void CopyChar(MathNode newRow, MathDomNode child)
    {
        var text = (child.Children[0] as TextNode)?.Text ?? "undefined";
        if (
            newRow.Children.Count == 0
            || newRow.Children[newRow.Children.Count - 1].Type != "mtext"
        )
        {
            newRow.Children.Add(new MathNode("mtext", [new TextNode(text)]));
        }
        else if (newRow.Children[newRow.Children.Count - 1].Children[0] is TextNode last)
        {
            last.Text += text;
        }
    }

    /// <summary>A dot, or a braced comma, as MathML renders them.</summary>
    private static bool IsNumberPunctuation(MathDomNode? group)
    {
        if (group is null || group.Children.Count != 1 || group.Children[0] is not TextNode child)
        {
            return false;
        }

        return group.Type switch
        {
            "mi" => child.Text == ".",
            "mtext" => child.Text == "\u2008", // punctuation space
            "mo" => group.GetAttribute("separator") == "true"
                && group.GetAttribute("lspace") == "0em"
                && group.GetAttribute("rspace") == "0em"
                && child.Text == ",",
            _ => false,
        };
    }

    private static bool IsComma(IReadOnlyList<ParseNode> expression, int i)
    {
        var node = expression[i];
        var followingNode = expression[i + 1];
        return node.Type == "atom"
            && node.Text == ","
            // Don't consolidate if there is a space after the comma.
            // (In strict mode, the caller never consolidates a bare comma. TeX compatibility.)
            && node.Loc is not null
            && followingNode.Loc is not null
            && node.Loc.End == followingNode.Loc.Start;
    }

    private static bool IsRel(ParseNode item) =>
        item is AtomParseNode { Family: "rel" } or MclassParseNode { Mclass: "mrel" };

    private static MathNode Glue() =>
        new("mtd", [], [], new DomPropertyMap { ["padding"] = "0", ["width"] = "50%" });

    private static string? GetLabel(MathDomNode parent)
    {
        RecursionGuard.EnsureStack();
        foreach (var node in parent.Children)
        {
            if (node.Type is not null && !LabelContainers.Contains(node.Type))
            {
                continue;
            }

            if (node.Type is not null && node.Classes.Count > 0 && node.Classes[0] == "tml-label")
            {
                return (node as MathNode)?.Label;
            }

            var label = GetLabel(node);
            if (!string.IsNullOrEmpty(label))
            {
                return label;
            }
        }

        return null;
    }

    private static MathNode TaggedExpression(
        MathDomNode expression,
        List<ParseNode> tag,
        Style style,
        bool leqno
    )
    {
        var tagElement = ConsolidateText(BuildExpressionRow(tag[0].BodyList!, style)); // an <mtext> element
        tagElement.Classes.Add("tml-tag"); // to be available for \ref

        var label = GetLabel(expression); // from a \label{} function.
        var cell = new MathNode("mtd", [expression]);
        List<MathDomNode> rowArray = [Glue(), cell, Glue()];
        rowArray[leqno ? 0 : 2].Children.Add(tagElement);
        var mtr = new MathNode("mtr", rowArray, ["tml-tageqn"]);
        if (!string.IsNullOrEmpty(label))
        {
            mtr.SetAttribute("id", label);
        }

        var table = new MathNode("mtable", [mtr]);
        table.Style["width"] = "100%";
        table.SetAttribute("displaystyle", "true");
        return table;
    }
}
