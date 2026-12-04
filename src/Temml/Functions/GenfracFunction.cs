// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Fractions, binomials and their infix forms. Maps to src/functions/genfrac.js.</summary>
internal static class GenfracFunction
{
    private static readonly string[] StylArray = ["display", "text", "script", "scriptscript"];

    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<GenfracParseNode>(
            "genfrac",
            [
                "\\cfrac",
                "\\dfrac",
                "\\frac",
                "\\tfrac",
                "\\dbinom",
                "\\binom",
                "\\tbinom",
                "\\\\atopfrac", // can't be entered directly
                "\\\\bracefrac",
                "\\\\brackfrac", // ditto
            ],
            new FunctionProps { NumArgs = 2, AllowedInArgument = true },
            Handler,
            MathMLBuilder
        );

        // Infix generalized fractions -- these are not rendered directly, but replaced
        // immediately by one of the variants above.
        registrar.DefineFunction(
            "infix",
            ["\\over", "\\choose", "\\atop", "\\brace", "\\brack"],
            new FunctionProps { NumArgs = 0, Infix = true },
            InfixHandler
        );

        registrar.DefineFunction<GenfracParseNode>(
            "genfrac",
            ["\\genfrac"],
            new FunctionProps
            {
                NumArgs = 6,
                AllowedInArgument = true,
                ArgTypes =
                [
                    ArgType.Math,
                    ArgType.Math,
                    ArgType.Size,
                    ArgType.Text,
                    ArgType.Math,
                    ArgType.Math,
                ],
            },
            GenfracHandler,
            MathMLBuilder
        );

        // \above is an infix fraction that also defines a fraction bar size.
        registrar.DefineFunction(
            "infix",
            ["\\above"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Size],
                Infix = true,
            },
            (context, args, optArgs) =>
                new InfixParseNode
                {
                    Mode = context.Parser.Mode,
                    ReplaceWith = "\\\\abovefrac",
                    BarSize = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[0]).Value,
                    Token = context.Token,
                }
        );

        registrar.DefineFunction<GenfracParseNode>(
            "genfrac",
            ["\\\\abovefrac"],
            new FunctionProps
            {
                NumArgs = 3,
                ArgTypes = [ArgType.Math, ArgType.Size, ArgType.Math],
            },
            AboveFracHandler,
            MathMLBuilder
        );
    }

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var funcName = context.FuncName;
        var hasBarLine = false;
        string? leftDelim = null;
        string? rightDelim = null;
        var scriptLevel = "auto";

        switch (funcName)
        {
            case "\\cfrac":
            case "\\dfrac":
            case "\\frac":
            case "\\tfrac":
                hasBarLine = true;
                break;
            case "\\\\atopfrac":
                hasBarLine = false;
                break;
            case "\\dbinom":
            case "\\binom":
            case "\\tbinom":
                leftDelim = "(";
                rightDelim = ")";
                break;
            case "\\\\bracefrac":
                leftDelim = "\\{";
                rightDelim = "\\}";
                break;
            case "\\\\brackfrac":
                leftDelim = "[";
                rightDelim = "]";
                break;
            default:
                throw new InvalidOperationException("Unrecognized genfrac command");
        }

        if (funcName == "\\cfrac" || funcName.StartsWith("\\d", StringComparison.Ordinal))
        {
            scriptLevel = "display";
        }
        else if (funcName.StartsWith("\\t", StringComparison.Ordinal))
        {
            scriptLevel = "text";
        }

        return new GenfracParseNode
        {
            Mode = context.Parser.Mode,
            Continued = false,
            Numer = args[0],
            Denom = args[1],
            HasBarLine = hasBarLine,
            LeftDelim = leftDelim,
            RightDelim = rightDelim,
            ScriptLevel = scriptLevel,
            BarSize = null,
        };
    }

    private static ParseNode InfixHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var replaceWith = context.FuncName switch
        {
            "\\over" => "\\frac",
            "\\choose" => "\\binom",
            "\\atop" => "\\\\atopfrac",
            "\\brace" => "\\\\bracefrac",
            "\\brack" => "\\\\brackfrac",
            _ => throw new InvalidOperationException("Unrecognized infix genfrac command"),
        };
        return new InfixParseNode
        {
            Mode = context.Parser.Mode,
            ReplaceWith = replaceWith,
            Token = context.Token,
        };
    }

    private static ParseNode GenfracHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        // Look into the parse nodes to get the desired delimiters.
        var leftDelim = DefineFunction.NormalizeArgument(args[0])
            is AtomParseNode { Family: "open" } leftNode
            ? DelimFromValue(leftNode.Text!)
            : null;
        var rightDelim = DefineFunction.NormalizeArgument(args[1])
            is AtomParseNode { Family: "close" } rightNode
            ? DelimFromValue(rightNode.Text!)
            : null;

        var barNode = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[2]);
        bool hasBarLine;
        Measurement? barSize = null;
        if (barNode.IsBlank)
        {
            // \genfrac acts differently than \above.
            // \genfrac treats an empty size group as a signal to use a
            // standard bar size. \above would see size = 0 and omit the bar.
            hasBarLine = true;
        }
        else
        {
            barSize = barNode.Value;
            hasBarLine = barSize.Number > 0;
        }

        // Find out if we want displaystyle, textstyle, etc.
        string? scriptLevel = "auto";
        if (args[3] is OrdGroupParseNode styl)
        {
            if (styl.Body.Count > 0)
            {
                scriptLevel = StyleName(
                    ParseNodeAsserts.AssertNodeType<TextOrdParseNode>(styl.Body[0])
                );
            }
        }
        else
        {
            scriptLevel = StyleName(ParseNodeAsserts.AssertNodeType<TextOrdParseNode>(args[3]));
        }

        return new GenfracParseNode
        {
            Mode = context.Parser.Mode,
            Numer = args[4],
            Denom = args[5],
            Continued = false,
            HasBarLine = hasBarLine,
            BarSize = barSize,
            LeftDelim = leftDelim,
            RightDelim = rightDelim,
            ScriptLevel = scriptLevel,
        };
    }

    private static ParseNode AboveFracHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var barSize = Utils.Assert(
            ParseNodeAsserts.AssertNodeType<InfixParseNode>(args[1]).BarSize
        );
        return new GenfracParseNode
        {
            Mode = context.Parser.Mode,
            Numer = args[0],
            Denom = args[2],
            Continued = false,
            HasBarLine = barSize.Number > 0,
            BarSize = barSize,
            LeftDelim = null,
            RightDelim = null,
            ScriptLevel = "auto",
        };
    }

    /// <summary>Maps to stylArray[Number(text)]; null where JavaScript reads past the array.</summary>
    private static string? StyleName(TextOrdParseNode textOrd)
    {
        var index = JsNumber.Parse(textOrd.Text);
        return index >= 0 && index < StylArray.Length && index == Math.Floor(index)
            ? StylArray[(int)index]
            : null;
    }

    private static string? DelimFromValue(string delimString) =>
        delimString.Length > 0 && delimString != "." ? delimString : null;

    private static Style AdjustStyle(string? functionSize, Style originalStyle) =>
        // Figure out what style this fraction should be in based on the function used.
        functionSize switch
        {
            // \tfrac or \cfrac. Get display style as a default.
            // If incoming style is sub/sup, use style.text() to get correct size.
            "display" => originalStyle.WithLevel(
                originalStyle.Level >= StyleLevel.Script ? StyleLevel.Text : StyleLevel.Display
            ),
            // We're in a \tfrac but incoming style is displaystyle.
            "text" when originalStyle.Level == StyleLevel.Display => originalStyle.WithLevel(
                StyleLevel.Text
            ),
            "auto" => originalStyle.IncrementLevel(),
            "script" => originalStyle.WithLevel(StyleLevel.Script),
            "scriptscript" => originalStyle.WithLevel(StyleLevel.ScriptScript),
            _ => originalStyle,
        };

    private static MathDomNode MathMLBuilder(GenfracParseNode group, Style style)
    {
        style = AdjustStyle(group.ScriptLevel, style);

        // Chromium (wrongly) continues to shrink fractions beyond scriptscriptlevel.
        // So we check for levels that Chromium shrinks too small.
        // If necessary, set an explicit fraction depth.
        var numer = BuildMathML.BuildGroup(group.Numer, style);
        var denom = BuildMathML.BuildGroup(group.Denom, style);
        if (style.Level == 3)
        {
            numer.Style["mathDepth"] = "2";
            numer.SetAttribute("scriptlevel", "2");
            denom.Style["mathDepth"] = "2";
            denom.SetAttribute("scriptlevel", "2");
        }

        MathDomNode node = new MathNode("mfrac", [numer, denom]);

        if (!group.HasBarLine)
        {
            node.SetAttribute("linethickness", "0px");
        }
        else if (group.BarSize is not null)
        {
            var ruleWidth = Units.CalculateSize(group.BarSize, style);
            node.SetAttribute("linethickness", ruleWidth.ToString());
        }

        if (group.LeftDelim is not null || group.RightDelim is not null)
        {
            var withDelims = new List<MathDomNode>();

            if (group.LeftDelim is not null)
            {
                withDelims.Add(Fence(group.LeftDelim));
            }

            withDelims.Add(node);

            if (group.RightDelim is not null)
            {
                withDelims.Add(Fence(group.RightDelim));
            }

            node = BuildMathML.MakeRow(withDelims);
        }

        if (group.ScriptLevel != "auto")
        {
            node = new MathNode("mstyle", [node]);
            node.SetAttribute("displaystyle", group.ScriptLevel == "display" ? "true" : "false");
            node.SetAttribute(
                "scriptlevel",
                group.ScriptLevel switch
                {
                    "display" or "text" => "0",
                    "script" => "1",
                    "scriptscript" => "2",
                    _ => null,
                }
            );
        }

        return node;
    }

    private static MathNode Fence(string delim)
    {
        // Maps to delim.replace("\\", ""), which removes the first backslash only.
        var index = delim.IndexOf('\\');
        var text = index < 0 ? delim : delim.Remove(index, 1);
        var node = new MathNode("mo", [new TextNode(text)]);
        node.SetAttribute("fence", "true");
        return node;
    }
}
