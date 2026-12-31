// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/cancelto.js.</summary>
internal static class CancelToFunction
{
    private static readonly char[] TallCharacters = ['f', '∫', '∑'];

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<CancelToParseNode>(
            "cancelto",
            ["\\cancelto"],
            new FunctionProps { NumArgs = 2 },
            (context, args, optArgs) =>
            {
                var to = args[0];
                var body = args[1];
                return new CancelToParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = body,
                    To = to,
                    IsCharacterBox = Utils.IsCharacterBox(body),
                };
            },
            MathMLBuilder
        );

    // The text of the first node of the body, or "undefined" for a node without text, which is what
    // upstream's string methods and regular expressions see.
    private static string FirstText(CancelToParseNode group) =>
        group.Body.BodyList![0].Text ?? "undefined";

    private static MathDomNode MathMLBuilder(CancelToParseNode group, Style style)
    {
        var fromNode = new MathNode(
            "mrow",
            [BuildMathML.BuildGroup(group.Body, style)],
            ["ff-narrow"] // A zero-width mrow.
        );
        if (!string.IsNullOrEmpty(style.Color))
        {
            fromNode.Style["color"] = style.Color;
        }

        // Write the arrow in a node written after the content.
        // That way, the arrow will be an overlay on the content.
        var phantom = new MathNode("mphantom", [BuildMathML.BuildGroup(group.Body, style)]);
        var arrow = new MathNode("mrow", [phantom], ["tml-cancelto"]);
        if (!string.IsNullOrEmpty(style.Color))
        {
            arrow.Style["color"] = style.Color;
        }

        if (
            group.IsCharacterBox
            && Utils.Smalls.IndexOf(FirstText(group), StringComparison.Ordinal) > -1
        )
        {
            arrow.Style["left"] = "0.1em";
            arrow.Style["width"] = "90%";
        }

        var node = new MathNode("mrow", [fromNode, arrow], ["menclose"]);
        var isTall = !group.IsCharacterBox || FirstText(group).IndexOfAny(TallCharacters) >= 0;
        if (isTall)
        {
            // Add 0.2em space to right of content to make room for the arrowhead.
            phantom.Style["paddingRight"] = "0.2em";
        }
        else
        {
            phantom.Style["padding"] = "0.5ex 0.1em 0 0";
            var strut = new MathNode("mspace", []);
            strut.SetAttribute("height", "0.85em");
            fromNode.Children.Add(strut);
        }

        // Create the "to" value above and to the right of the arrow.
        // First, we want a dummy node with the same height as the `from` content.
        // We'll place the `to` node above the dummy to get the correct vertical alignment.
        MathNode dummyNode;
        if (group.IsCharacterBox)
        {
            dummyNode = new MathNode("mspace", []);
            dummyNode.SetAttribute("height", "1em");
        }
        else
        {
            // Create a phantom node with the same content as the body.
            var inner = BuildMathML.BuildGroup(group.Body, style);

            // The phantom node will be zero-width, so it won't affect horizontal spacing.
            var zeroWidthNode = new MathNode("mpadded", [inner]);
            zeroWidthNode.SetAttribute("width", "0.1px"); // Don't use 0. WebKit would omit it.
            dummyNode = new MathNode("mphantom", [zeroWidthNode]); // Hide it.
        }

        var toNode = BuildMathML.BuildGroup(group.To, style);
        if (!string.IsNullOrEmpty(style.Color))
        {
            toNode.Style["color"] = style.Color;
        }

        var zeroWidthToNode = new MathNode("mpadded", [toNode]);
        if (isTall)
        {
            var w = new MathNode("mspace", []);
            w.SetAttribute("width", "0.2em");
            zeroWidthToNode.Children.Insert(0, w);
        }

        zeroWidthToNode.SetAttribute("width", "0.1px"); // Don't use 0. WebKit would hide it.
        var mover = new MathNode("mover", [dummyNode, zeroWidthToNode]);

        // Fix Firefox positioning.
        var nudgeLeft = new MathNode("mrow", [], ["ff-nudge-left"]);
        return MathMLTree.NewDocumentFragment([BuildMathML.MakeRow([node, mover]), nudgeLeft]);
    }
}
