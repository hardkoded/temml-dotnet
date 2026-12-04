// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// Work-arounds for hard and soft line breaks, which browsers do not support. Hard breaks become an
/// mtable; soft breaks become top-level mrows. Maps to src/linebreaking.js.
/// </summary>
internal static class LineBreaking
{
    /// <summary>Maps to setLineBreaks. The expression list is changed in place.</summary>
    internal static MathDomNode SetLineBreaks(
        List<MathDomNode> expression,
        string wrapMode,
        bool isDisplayMode
    )
    {
        var mtrs = new List<MathDomNode>();
        var mrows = new List<MathDomNode>();
        var block = new List<MathDomNode>();
        var numTopLevelEquals = 0;
        var i = 0;
        while (i < expression.Count)
        {
            while (i < expression.Count && expression[i] is DocumentFragment fragment)
            {
                expression.RemoveAt(i); // Expand the fragment.
                expression.InsertRange(i, fragment.Children);
            }

            var node = expression[i];
            if (node.Attributes["linebreak"] == "newline")
            {
                // A hard line break. Create a <mtr> for the current block.
                if (block.Count > 0)
                {
                    mrows.Add(new MathNode("mrow", block));
                }

                mrows.Add(node);
                block = [];
                var cell = new MathNode("mtd", mrows);
                cell.Style["textAlign"] = "left";
                mtrs.Add(new MathNode("mtr", [cell]));
                mrows = [];
                i += 1;
                continue;
            }

            block.Add(node);
            if (
                node.Type == "mo"
                && node.Children.Count == 1
                && node.Attributes["form"] != "prefix" // unary operators
                && !node.Attributes.ContainsKey("movablelimits")
            )
            {
                var ch = (node.Children[0] as TextNode)?.Text;
                if (wrapMode == "=" && ch == "=")
                {
                    numTopLevelEquals += 1;
                    if (numTopLevelEquals > 1)
                    {
                        block.RemoveAt(block.Count - 1);
                        // Start a new block. (Insert a soft linebreak.)
                        mrows.Add(new MathNode("mrow", block));
                        block = [node];
                    }
                }
                else if (wrapMode == "tex")
                {
                    // Check if the following node is a \nobreak text node, e.g. "~"
                    var next = i < expression.Count - 1 ? expression[i + 1] : null;
                    var glueIsFreeOfNobreak = true;
                    if (
                        !(
                            next is not null
                            && next.Type == "mtext"
                            && next.Attributes["linebreak"] == "nobreak"
                        )
                    )
                    {
                        // We may need to start a new block.
                        // First, put any post-operator glue on same line as operator.
                        for (var j = i + 1; j < expression.Count; j++)
                        {
                            var nd = expression[j];
                            if (nd.Type != "mspace" || nd.Attributes["linebreak"] == "newline")
                            {
                                break;
                            }

                            block.Add(nd);
                            i += 1;
                            if (nd.Attributes["linebreak"] == "nobreak")
                            {
                                glueIsFreeOfNobreak = false;
                            }
                        }
                    }

                    if (glueIsFreeOfNobreak)
                    {
                        // Start a new block. (Insert a soft linebreak.)
                        mrows.Add(new MathNode("mrow", block));
                        block = [];
                    }
                }
            }

            i += 1;
        }

        if (block.Count > 0)
        {
            mrows.Add(new MathNode("mrow", block));
        }

        if (mtrs.Count > 0)
        {
            var mtd = new MathNode("mtd", mrows);
            mtd.Style["textAlign"] = "left";
            mtrs.Add(new MathNode("mtr", [mtd]));
            var mtable = new MathNode("mtable", mtrs);
            if (!isDisplayMode)
            {
                mtable.SetAttribute("columnalign", "left");
                mtable.SetAttribute("rowspacing", "0em");
            }

            return mtable;
        }

        return MathMLTree.NewDocumentFragment(mrows);
    }
}
