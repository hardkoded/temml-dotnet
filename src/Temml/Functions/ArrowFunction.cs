// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/arrow.js.</summary>
internal static class ArrowFunction
{
    // Math fonts do not have a single glyph for these two mhchem functions.
    // So we stack a pair of single harpoons. Maps to arrowComponent.
    private static readonly Dictionary<string, (string Top, string Bottom)> ArrowComponent = new(
        StringComparer.Ordinal
    )
    {
        ["\\equilibriumRight"] = ("\\longrightharpoonup", "\\eqleftharpoondown"),
        ["\\equilibriumLeft"] = ("\\eqrightharpoonup", "\\longleftharpoondown"),
    };

    /// <summary>An mspace of the width in ems. Maps to padding.</summary>
    internal static MathNode Padding(double width) => Padding(JsNumber.ToString(width));

    internal static void Register(BuiltinRegistrar registrar)
    {
        // Stretchy arrows with an optional argument
        registrar.DefineFunction<XArrowParseNode>(
            "xArrow",
            [
                "\\xleftarrow",
                "\\xrightarrow",
                "\\xLeftarrow",
                "\\xRightarrow",
                "\\xleftrightarrow",
                "\\xLeftrightarrow",
                "\\xhookleftarrow",
                "\\xhookrightarrow",
                "\\xmapsto",
                "\\xrightharpoondown",
                "\\xrightharpoonup",
                "\\xleftharpoondown",
                "\\xleftharpoonup",
                "\\xlongequal",
                "\\xtwoheadrightarrow",
                "\\xtwoheadleftarrow",
                "\\xtofrom",
                "\\xleftrightharpoons",
                "\\xrightleftharpoons",
                // The next 7 functions are here only to support mhchem
                "\\yields",
                "\\yieldsLeft",
                "\\mesomerism",
                "\\longrightharpoonup",
                "\\longleftharpoondown",
                "\\yieldsLeftRight",
                "\\chemequilibrium",
                // The next 3 functions are here only to support the {CD} environment.
                "\\\\cdrightarrow",
                "\\\\cdleftarrow",
                "\\\\cdlongequal",
            ],
            new FunctionProps { NumArgs = 1, NumOptionalArgs = 1 },
            (context, args, optArgs) =>
                new XArrowParseNode
                {
                    Mode = context.Parser.Mode,
                    Name = context.FuncName,
                    // The CD environment calls \\cdlongequal without arguments.
                    Body = args[0],
                    Below = optArgs[0],
                },
            (group, style) =>
            {
                // Build the arrow and its labels.
                var node = MunderoverNode(group.Name, group.Body, group.Below, style);

                // Create operator spacing for a relation.
                return new MathNode("mrow", [Padding(0.2778), node, Padding(0.2778)]);
            }
        );

        registrar.DefineFunction<StackedArrowParseNode>(
            "stackedArrow",
            ["\\equilibriumRight", "\\equilibriumLeft"],
            new FunctionProps { NumArgs = 1, NumOptionalArgs = 1 },
            (context, args, optArgs) =>
            {
                var mode = context.Parser.Mode;
                var lowerArrowBody = args[0] is { } body
                    ? new HPhantomParseNode { Mode = mode, Body = body }
                    : null;
                var upperArrowBelow = optArgs[0] is { } below
                    ? new HPhantomParseNode { Mode = mode, Body = below }
                    : null;
                return new StackedArrowParseNode
                {
                    Mode = mode,
                    Name = context.FuncName,
                    Body = args[0],
                    UpperArrowBelow = upperArrowBelow,
                    LowerArrowBody = lowerArrowBody,
                    Below = optArgs[0],
                };
            },
            StackedArrowBuilder
        );
    }

    private static MathDomNode StackedArrowBuilder(StackedArrowParseNode group, Style style)
    {
        var (topLabel, botLabel) = ArrowComponent[group.Name];
        var topArrow = MunderoverNode(topLabel, group.Body, group.UpperArrowBelow, style);
        var botArrow = MunderoverNode(botLabel, group.LowerArrowBody, group.Below, style);
        MathNode wrapper;

        var raiseNode = new MathNode("mpadded", [topArrow]);
        raiseNode.SetAttribute("voffset", "0.3em");
        raiseNode.SetAttribute("height", "+0.3em");
        raiseNode.SetAttribute("depth", "-0.3em");

        // One of the arrows is given ~zero width. so the other has the same horzontal alignment.
        if (group.Name == "\\equilibriumLeft")
        {
            var botNode = new MathNode("mpadded", [botArrow]);
            botNode.SetAttribute("width", "0.5em");
            wrapper = new MathNode(
                "mpadded",
                [Padding(0.2778), botNode, raiseNode, Padding(0.2778)]
            );
        }
        else
        {
            raiseNode.SetAttribute("width", group.Name == "\\equilibriumRight" ? "0.5em" : "0");
            wrapper = new MathNode(
                "mpadded",
                [Padding(0.2778), raiseNode, botArrow, Padding(0.2778)]
            );
        }

        wrapper.SetAttribute("voffset", "-0.18em");
        wrapper.SetAttribute("height", "-0.18em");
        wrapper.SetAttribute("depth", "+0.18em");
        return wrapper;
    }

    private static MathNode Padding(string width)
    {
        var node = new MathNode("mspace");
        node.SetAttribute("width", width + "em");
        return node;
    }

    // Maps to paddedNode. A null rspace is upstream's number 0.
    private static MathNode PaddedNode(
        MathDomNode? group,
        string lspace,
        string? rspace = null,
        bool mustSmash = false
    )
    {
        if (group is null && rspace is null)
        {
            return Padding(lspace);
        }

        List<MathDomNode> row = group is null ? [] : [group];
        row.Insert(0, Padding(lspace));
        if (rspace is not null && JsNumber.Parse(rspace) > 0)
        {
            row.Add(Padding(rspace));
        }

        if (mustSmash)
        {
            // Used for the bottom arrow in a {CD} environment
            var mpadded = new MathNode("mpadded", row);
            mpadded.SetAttribute("height", "0.1px"); // Don't use 0. WebKit would hide it.
            return mpadded;
        }

        return new MathNode("mrow", row);
    }

    private static double LabelSize(double size, int scriptLevel) =>
        size / Units.EmScale(scriptLevel);

    // Maps to the test "body && body.body && (body.body.body || body.body.length > 0)": an
    // \hphantom, whose body is a group, or a group with visible content.
    private static bool HasContent(ParseNode? label) =>
        label?.BodyList is { Count: > 0 } || label?.BodyNode?.BodyList is not null;

    private static MathNode MunderoverNode(
        string fName,
        ParseNode? body,
        ParseNode? below,
        Style style
    )
    {
        var arrowNode = Stretchy.MathMLNode(fName);

        // Is this the short part of a mhchem equilibrium arrow?
        var isEq = JsString.Slice(fName, 1, 3) == "eq";
        var minWidth =
            JsString.CharAt(fName, 1) == "x" ? "1.75" // mathtools extensible arrows are ≥ 1.75em long
            : JsString.Slice(fName, 2, 4) == "cd" ? "3.0" // cd package arrows
            : isEq ? "1.0" // The shorter harpoon of a mhchem equilibrium arrow
            : "2.0"; // other mhchem arrows

        // TODO: When Firefox supports minsize, use the next line.
        //arrowNode.setAttribute("minsize", String(minWidth) + "em")
        arrowNode.SetAttribute("lspace", "0");
        arrowNode.SetAttribute("rspace", isEq ? "0.5em" : "0");

        // <munderover> upper and lower labels are set to scriptlevel by MathML
        // So we have to adjust our label dimensions accordingly.
        var labelStyle = style.WithLevel(style.Level < 2 ? 2 : 3);
        var minArrowWidth = LabelSize(JsNumber.Parse(minWidth), labelStyle.Level);

        // The dummyNode will be inside a <mover> inside a <mover>
        // So it will be at scriptlevel 3
        var dummyWidth = LabelSize(JsNumber.Parse(minWidth), 3);
        var emptyLabel = PaddedNode(null, JsNumber.ToFixed(minArrowWidth, 4));
        var dummyNode = PaddedNode(null, JsNumber.ToFixed(dummyWidth, 4));

        // The arrow is a little longer than the label. Set a spacer length.
        var space = JsNumber.ToFixed(LabelSize(isEq ? 0 : 0.3, labelStyle.Level), 4);
        MathNode? upperNode = null;
        MathNode? lowerNode = null;

        var gotUpper = HasContent(body);
        if (gotUpper)
        {
            var mustSmash = fName is "\\\\cdrightarrow" or "\\\\cdleftarrow";
            var label = PaddedNode(
                BuildMathML.BuildGroup(body, labelStyle),
                space,
                space,
                mustSmash
            );

            // Since Firefox does not support minsize, stack a invisible node
            // on top of the label. Its width will serve as a min-width.
            // TODO: Refactor this after Firefox supports minsize.
            upperNode = new MathNode("mover", [label, dummyNode]);
        }

        var gotLower = HasContent(below);
        if (gotLower)
        {
            var label = PaddedNode(BuildMathML.BuildGroup(below, labelStyle), space, space);
            lowerNode = new MathNode("munder", [label, dummyNode]);
        }

        MathNode node;
        if (!gotUpper && !gotLower)
        {
            node = new MathNode("mover", [arrowNode, emptyLabel]);
        }
        else if (gotUpper && gotLower)
        {
            node = new MathNode("munderover", [arrowNode, lowerNode!, upperNode!]);
        }
        else if (gotUpper)
        {
            node = new MathNode("mover", [arrowNode, upperNode!]);
        }
        else
        {
            node = new MathNode("munder", [arrowNode, lowerNode!]);
        }

        if (minWidth == "3.0")
        {
            node.Style["height"] = "1em"; // CD environment
        }

        node.SetAttribute("accent", "false"); // Necessary for MS Word
        return node;
    }
}
