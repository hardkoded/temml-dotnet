// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/enclose.js.</summary>
internal static class EncloseFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            ["\\colorbox"],
            new FunctionProps
            {
                NumArgs = 2,
                NumOptionalArgs = 1,
                AllowedInText = true,
                ArgTypes = [ArgType.Raw, ArgType.Raw, ArgType.Text],
            },
            (context, args, optArgs) =>
            {
                var macros = context.Parser.Gullet.Macros;
                var model = optArgs[0] is null ? null : RawString(optArgs[0]);
                var color = string.IsNullOrEmpty(model)
                    ? ColorFunction.ValidateColor(RawString(args[0]), macros)
                    : ColorFunction.ColorFromSpec(model!, RawString(args[0]));
                return new EncloseParseNode
                {
                    Mode = context.Parser.Mode,
                    Label = context.FuncName,
                    BackgroundColor = color,
                    Body = args[1],
                };
            },
            MathMLBuilder
        );

        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            ["\\fcolorbox"],
            new FunctionProps
            {
                NumArgs = 3,
                NumOptionalArgs = 1,
                AllowedInText = true,
                ArgTypes = [ArgType.Raw, ArgType.Raw, ArgType.Raw, ArgType.Text],
            },
            (context, args, optArgs) =>
            {
                var macros = context.Parser.Gullet.Macros;
                var model = optArgs[0] is null ? null : RawString(optArgs[0]);
                string borderColor;
                string backgroundColor;
                if (!string.IsNullOrEmpty(model))
                {
                    // As upstream, both colors come from the first argument.
                    var borderSpec = RawString(args[0]);
                    var backgroundSpec = RawString(args[0]);
                    borderColor = ColorFunction.ColorFromSpec(model!, borderSpec);
                    backgroundColor = ColorFunction.ColorFromSpec(model!, backgroundSpec);
                }
                else
                {
                    borderColor = ColorFunction.ValidateColor(RawString(args[0]), macros);
                    backgroundColor = ColorFunction.ValidateColor(RawString(args[1]), macros);
                }

                return new EncloseParseNode
                {
                    Mode = context.Parser.Mode,
                    Label = context.FuncName,
                    BackgroundColor = backgroundColor,
                    BorderColor = borderColor,
                    Body = args[2],
                };
            },
            MathMLBuilder
        );

        registrar.DefineFunction(
            "enclose",
            ["\\fbox"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Hbox],
                AllowedInText = true,
            },
            Enclose
        );

        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            [
                "\\angl",
                "\\cancel",
                "\\bcancel",
                "\\xcancel",
                "\\overline",
                "\\boxed",
                "\\longdiv",
                "\\phase",
            ],
            new FunctionProps { NumArgs = 1 },
            Enclose,
            MathMLBuilder
        );

        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            ["\\sout"],
            new FunctionProps { NumArgs = 1, AllowedInText = true },
            Enclose,
            MathMLBuilder
        );

        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            ["\\underline"],
            new FunctionProps { NumArgs = 1, AllowedInText = true },
            Enclose,
            MathMLBuilder
        );

        registrar.DefineFunction<EncloseParseNode>(
            "enclose",
            ["\\textcircled"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Text],
                AllowedInArgument = true,
                AllowedInText = true,
            },
            Enclose,
            MathMLBuilder
        );
    }

    private static string RawString(ParseNode? node) =>
        ParseNodeAsserts.AssertNodeType<RawParseNode>(node).String;

    // The handler of the commands whose only argument is the body.
    private static ParseNode Enclose(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    ) =>
        new EncloseParseNode
        {
            Mode = context.Parser.Mode,
            Label = context.FuncName,
            Body = args[0],
        };

    private static MathNode Overlay(params string[] classes) => new("mrow", [], [.. classes]);

    private static MathDomNode BuildLine(EncloseParseNode group, Style style)
    {
        var body = BuildMathML.BuildGroup(group.Body, style);
        if (body is MathNode { Type: "mrow", Children.Count: 0 })
        {
            return body;
        }

        var isOver = group.Label == "\\overline";
        var rule = new MathNode("mo", [new TextNode(isOver ? "\u203e" : "_")]);
        rule.SetAttribute("stretchy", "true");
        rule.Style["display"] = "none";
        var line = new MathNode(isOver ? "mover" : "munder", [body, rule]);
        line.SetAttribute(isOver ? "accent" : "accentunder", "true");
        // CSS browsers draw a rule that follows the base width. MathML consumers
        // that ignore CSS can still render the stretchable accent.
        if (isOver)
        {
            line.Style["borderTop"] = "0.065em solid";
            line.Style["paddingTop"] = "0.1em";
        }
        else
        {
            line.Style["borderBottom"] = "0.065em solid";
            line.Style["paddingBottom"] = "0.1em";
        }

        // Keep the enclosing row so decorated operator names retain their usual spacing.
        return new MathNode("mrow", [line]);
    }

    private static MathDomNode MathMLBuilder(EncloseParseNode group, Style style)
    {
        if (group.Label is "\\overline" or "\\underline")
        {
            return BuildLine(group, style);
        }

        var tag = group.Label is "\\boxed" or "\\fcolorbox" or "\\colorbox" ? "mrow" : "menclose";
        var node = new MathNode(tag, [BuildMathML.BuildGroup(group.Body, style)]);
        switch (group.Label)
        {
            case "\\cancel":
                node.SetAttribute("notation", "updiagonalstrike");
                node.Children.Add(Overlay("tml-cancel", "upstrike"));
                break;
            case "\\bcancel":
                node.SetAttribute("notation", "downdiagonalstrike");
                node.Children.Add(Overlay("tml-cancel", "downstrike"));
                break;
            case "\\sout":
                node.SetAttribute("notation", "horizontalstrike");
                node.Children.Add(Overlay("tml-cancel", "sout"));
                break;
            case "\\xcancel":
                node.SetAttribute("notation", "updiagonalstrike downdiagonalstrike");
                node.Children.Add(Overlay("tml-cancel", "tml-xcancel"));
                break;
            // cancelto is handled in cancelto.js
            case "\\longdiv":
                node.SetAttribute("notation", "longdiv");
                node.Classes.Add("longdiv-top");
                node.Children.Add(Overlay("longdiv-arc"));
                break;
            case "\\phase":
                node.SetAttribute("notation", "phasorangle");
                node.Classes.Add("phasor-bottom");
                node.Children.Add(Overlay("phasor-angle"));
                break;
            case "\\textcircled":
                node.SetAttribute("notation", "circle");
                node.Classes.Add("circle-pad");
                node.Children.Add(Overlay("textcircle"));
                break;
            case "\\angl":
                node.SetAttribute("notation", "actuarial");
                node.Classes.Add("actuarial");
                break;
            case "\\boxed":
                // \newcommand{\boxed}[1]{\fbox{\m@th$\displaystyle#1$}} from amsmath.sty
                node.Style["padding"] = "3pt";
                node.Style["border"] = "1px solid";
                node.SetAttribute("scriptlevel", "0");
                node.SetAttribute("displaystyle", "true");
                break;
            case "\\fbox":
                node.SetAttribute("notation", "box");
                node.Classes.Add("tml-fbox");
                break;
            case "\\fcolorbox":
            case "\\colorbox":
                // Don't use <menclose>. WebKit would show a radical.
                node.Style["padding"] = "0.3em"; // 3 pt from LaTeX source2e for a 10pt font
                if (group.Label == "\\fcolorbox")
                {
                    node.Style["border"] = "0.0667em solid " + (group.BorderColor ?? "undefined");
                }

                break;
        }

        if (!string.IsNullOrEmpty(group.BackgroundColor))
        {
            node.SetAttribute("mathbackground", group.BackgroundColor);
        }

        return node;
    }
}
