// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// Superscripts and subscripts, whose precise placement can depend on other functions that precede them.
/// Maps to src/functions/supsub.js.
/// </summary>
internal static class SupSubFunction
{
    // From the KaTeX font metrics, identify letters that encroach on a superscript.
    private const string SmallPad =
        "DHKLUcegorsuvxyz\u03A0\u03A5\u03A8\u03B1\u03B4\u03B7\u03B9\u03BC\u03BD\u03BF\u03C4\u03C5\u03C7\u03F5";

    private const string MediumPad =
        "BCEFGIMNOPQRSTXZlpqtw\u0393\u0398\u039E\u03A3\u03A6\u03A9\u03B2\u03B5\u03B6\u03B8\u03BE\u03C1\u03C2\u03C6\u03C8\u03D1\u03D5\u03F1";

    private const string LargePad = "AJdf\u0394\u039B";

    private static readonly Regex SymbolRegEx = JsRegex.Create(@"^m(over|under|underover)\z");

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunctionBuilders<SupSubParseNode>("supsub", MathMLBuilder);

    private static MathDomNode MathMLBuilder(SupSubParseNode group, Style style)
    {
        // Is the inner group a relevant horizontal brace or bracket?
        var isBracket = false;
        var isOver = false;
        var appendApplyFunction = false;
        var appendSpace = false;
        var needsLeadingSpace = false;
        var baseNode = group.Base;

        if (baseNode is HorizBracketParseNode bracket)
        {
            isOver = bracket.IsOver;
            isBracket = isOver ? group.Sup is not null : group.Sub is not null;
        }

        if (!group.Stack)
        {
            if (baseNode is OpParseNode op)
            {
                op.ParentIsSupSub = true;
                appendApplyFunction = !op.Symbol;
                appendSpace = appendApplyFunction && !group.IsFollowedByDelimiter;
                needsLeadingSpace = op.NeedsLeadingSpace;
            }
            else if (baseNode is OperatorNameParseNode operatorName)
            {
                operatorName.ParentIsSupSub = true;
                appendApplyFunction = true;
                appendSpace = !group.IsFollowedByDelimiter;
                needsLeadingSpace = operatorName.NeedsLeadingSpace;
            }
        }

        // A named operator can build a document fragment with several nodes.
        // MakeRow() wraps a fragment in an <mrow>, so that it counts as one child.
        var children = new List<MathDomNode>
        {
            group.Stack && baseNode!.BodyList!.Count == 1
                ? BuildMathML.MakeRow([BuildMathML.BuildGroup(baseNode.BodyList[0], style)])
                : BuildMathML.MakeRow([BuildMathML.BuildGroup(baseNode, style)]),
        };
        if (baseNode is DelimSizingParseNode)
        {
            // Chromium mis-renders an unpaired sized delimiter if it is the base of a supsub.
            // So wrap it in an <mrow>, along with an empty <mrow>.
            children[0] = new MathNode("mrow", [children[0], new MathNode("mrow")]);
        }

        // (Sub|super)scripts should not shrink beyond MathML scriptlevel 2 aka \scriptscriptstyle
        // Ref: https://w3c.github.io/mathml-core/#the-displaystyle-and-scriptlevel-attributes
        // (MathML scriptlevel 2 is equal to Temml level 3.)
        // But Chromium continues to shrink the (sub|super)scripts. So we explicitly set scriptlevel 2.
        var childStyle = style.InSubOrSup();
        if (group.Sub is not null)
        {
            var sub = BuildMathML.MakeRow([BuildMathML.BuildGroup(group.Sub, childStyle)]);
            if (style.Level == 3)
            {
                sub.SetAttribute("scriptlevel", "2");
            }

            children.Add(sub);
        }

        if (group.Sup is not null)
        {
            var sup = BuildMathML.MakeRow([BuildMathML.BuildGroup(group.Sup, childStyle)]);
            if (style.Level == 3)
            {
                sup.SetAttribute("scriptlevel", "2");
            }

            if (baseNode?.Text is { Length: 1 } text)
            {
                // Make an italic correction on the superscript.
                if (SmallPad.IndexOf(text[0]) > -1)
                {
                    sup.Classes.Add("tml-sml-pad");
                }
                else if (MediumPad.IndexOf(text[0]) > -1)
                {
                    sup.Classes.Add("tml-med-pad");
                }
                else if (LargePad.IndexOf(text[0]) > -1)
                {
                    sup.Classes.Add("tml-lrg-pad");
                }
            }

            children.Add(sup);
        }

        var isDisplay = style.Level == StyleLevel.Display;
        string nodeType;
        if (isBracket)
        {
            nodeType =
                group.Sub is not null && group.Sup is not null ? "munderover"
                : isOver ? "mover"
                : "munder";
        }
        else if (group.Sub is null)
        {
            if (group.Stack)
            {
                nodeType = "mover";
            }
            else if (
                baseNode is OpParseNode { Limits: true } op
                && (isDisplay || op.AlwaysHandleSupSub)
            )
            {
                nodeType = "mover";
            }
            else if (
                baseNode is OperatorNameParseNode { AlwaysHandleSupSub: true } name
                && (name.Limits || isDisplay)
            )
            {
                nodeType = "mover";
            }
            else
            {
                nodeType = "msup";
            }
        }
        else if (group.Sup is null)
        {
            if (group.Stack)
            {
                nodeType = "munder";
            }
            else if (
                baseNode is OpParseNode { Limits: true } op
                && (isDisplay || op.AlwaysHandleSupSub)
            )
            {
                nodeType = "munder";
            }
            else if (
                baseNode is OperatorNameParseNode { AlwaysHandleSupSub: true } name
                && (name.Limits || isDisplay)
            )
            {
                nodeType = "munder";
            }
            else
            {
                nodeType = "msub";
            }
        }
        else
        {
            if (
                (
                    baseNode is OpParseNode { Limits: true } op
                    && (isDisplay || op.AlwaysHandleSupSub)
                ) || (baseNode is MultiscriptParseNode && isDisplay)
            )
            {
                nodeType = "munderover";
            }
            else if (
                baseNode is OperatorNameParseNode { AlwaysHandleSupSub: true } name
                && (isDisplay || name.Limits)
            )
            {
                nodeType = "munderover";
            }
            else
            {
                nodeType = "msubsup";
            }
        }

        MathDomNode node = new MathNode(nodeType, children);
        if (appendApplyFunction)
        {
            // Append an <mo>&ApplyFunction;</mo>.
            // ref: https://www.w3.org/TR/REC-MathML/chap3_2.html#sec3.2.4
            var applyFunction = new MathNode(
                "mo",
                [BuildMathML.MakeText("\u2061", TemmlMode.Text)]
            );
            node = needsLeadingSpace
                ? MathMLTree.NewDocumentFragment([ThinSpace(), node, applyFunction])
                : MathMLTree.NewDocumentFragment([node, applyFunction]);
            if (appendSpace)
            {
                node.Children.Add(ThinSpace());
            }
        }
        else if (SymbolRegEx.IsMatch(nodeType))
        {
            // Wrap in a <mrow>. Otherwise Firefox stretchy parens will not stretch to include limits.
            node = new MathNode("mrow", [node]);
        }

        return node;
    }

    private static MathNode ThinSpace()
    {
        var space = new MathNode("mspace");
        space.SetAttribute("width", "0.1667em");
        return space;
    }
}
