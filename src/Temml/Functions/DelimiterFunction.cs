// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/delimiter.js.</summary>
internal static class DelimiterFunction
{
    private static readonly HashSet<string> Dels = new(StringComparer.Ordinal)
    {
        "}",
        "\\left",
        "\\middle",
        "\\right",
    };

    // Metrics of the different sizes. Found by looking at TeX's output of
    // $\bigl| // \Bigl| \biggl| \Biggl| \showlists$
    // Used to create stacked delimiters of appropriate sizes in makeSizedDelim.
    private static readonly double[] SizeToMaxHeight = [0, 1.2, 1.8, 2.4, 3.0];

    private static readonly HashSet<string> NeedExplicitStretch = new(StringComparer.Ordinal)
    {
        "/",
        "\\",
        "\\backslash",
        "∖",
        "\\vert",
        "|",
    };

    /// <summary>Maps to delimiterSizes.</summary>
    internal static Dictionary<string, (string Mclass, int Size)> DelimiterSizes { get; } =
        new(StringComparer.Ordinal)
        {
            ["\\bigl"] = ("mopen", 1),
            ["\\Bigl"] = ("mopen", 2),
            ["\\biggl"] = ("mopen", 3),
            ["\\Biggl"] = ("mopen", 4),
            ["\\bigr"] = ("mclose", 1),
            ["\\Bigr"] = ("mclose", 2),
            ["\\biggr"] = ("mclose", 3),
            ["\\Biggr"] = ("mclose", 4),
            ["\\bigm"] = ("mrel", 1),
            ["\\Bigm"] = ("mrel", 2),
            ["\\biggm"] = ("mrel", 3),
            ["\\Biggm"] = ("mrel", 4),
            ["\\big"] = ("mord", 1),
            ["\\Big"] = ("mord", 2),
            ["\\bigg"] = ("mord", 3),
            ["\\Bigg"] = ("mord", 4),
        };

    /// <summary>Maps to leftToRight.</summary>
    internal static Dictionary<string, string> LeftToRight { get; } =
        new(StringComparer.Ordinal)
        {
            ["("] = ")",
            ["\\lparen"] = "\\rparen",
            ["["] = "]",
            ["\\lbrack"] = "\\rbrack",
            ["\\{"] = "\\}",
            ["\\lbrace"] = "\\rbrace",
            ["\u2987"] = "\u2988",
            ["\\llparenthesis"] = "\\rrparenthesis",
            ["\\lfloor"] = "\\rfloor",
            ["\u230A"] = "\u230B",
            ["\\lceil"] = "\\rceil",
            ["\u2308"] = "\u2309",
            ["\\langle"] = "\\rangle",
            ["\u27E8"] = "\u27E9",
            ["\\lAngle"] = "\\rAngle",
            ["\u27EA"] = "\u27EB",
            ["\\llangle"] = "\\rrangle",
            ["\u2989"] = "\u298A",
            ["\\lvert"] = "\\rvert",
            ["\\lVert"] = "\\rVert",
            ["\\lgroup"] = "\\rgroup",
            ["\u27EE"] = "\u27EF",
            ["\\lmoustache"] = "\\rmoustache",
            ["\u23B0"] = "\u23B1",
            ["\\llbracket"] = "\\rrbracket",
            ["\u27E6"] = "\u27E7",
            ["\\lBrace"] = "\\rBrace",
            ["\u2983"] = "\u2984",
        };

    /// <summary>Maps to leftDelimiterNames.</summary>
    internal static HashSet<string> LeftDelimiterNames { get; } =
        new(LeftToRight.Keys, StringComparer.Ordinal);

    /// <summary>Maps to rightDelimiterNames.</summary>
    internal static HashSet<string> RightDelimiterNames { get; } =
        new(LeftToRight.Values, StringComparer.Ordinal);

    /// <summary>Maps to delimiters.</summary>
    internal static HashSet<string> Delimiters { get; } =
        new(StringComparer.Ordinal)
        {
            "(",
            "\\lparen",
            ")",
            "\\rparen",
            "[",
            "\\lbrack",
            "]",
            "\\rbrack",
            "\\{",
            "\\lbrace",
            "\\}",
            "\\rbrace",
            "\u2987",
            "\\llparenthesis",
            "\u2988",
            "\\rrparenthesis",
            "\\lfloor",
            "\\rfloor",
            "\u230A",
            "\u230B",
            "\\lceil",
            "\\rceil",
            "\u2308",
            "\u2309",
            "<",
            ">",
            "\\langle",
            "\u27E8",
            "\\rangle",
            "\u27E9",
            "\\lAngle",
            "\u27EA",
            "\\rAngle",
            "\u27EB",
            "\\llangle",
            "\u2989",
            "\\rrangle",
            "\u298A",
            "\\lt",
            "\\gt",
            "\\lvert",
            "\\rvert",
            "\\lVert",
            "\\rVert",
            "\\lgroup",
            "\\rgroup",
            "\u27EE",
            "\u27EF",
            "\\lmoustache",
            "\\rmoustache",
            "\u23B0",
            "\u23B1",
            "\\llbracket",
            "\\rrbracket",
            "\u27E6",
            "\u27E7",
            "\\lBrace",
            "\\rBrace",
            "\u2983",
            "\u2984",
            "/",
            "\\backslash",
            "|",
            "\\vert",
            "\\|",
            "\\Vert",
            "\u2016",
            "\\uparrow",
            "\\Uparrow",
            "\\downarrow",
            "\\Downarrow",
            "\\updownarrow",
            "\\Updownarrow",
            ".",
        };

    /// <summary>Maps to isDelimiter.</summary>
    internal static bool IsDelimiter(string str) =>
        str.Length > 0
        && (Delimiters.Contains(str) || DelimiterSizes.ContainsKey(str) || Dels.Contains(str));

    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<DelimSizingParseNode>(
            "delimsizing",
            [
                "\\bigl",
                "\\Bigl",
                "\\biggl",
                "\\Biggl",
                "\\bigr",
                "\\Bigr",
                "\\biggr",
                "\\Biggr",
                "\\bigm",
                "\\Bigm",
                "\\biggm",
                "\\Biggm",
                "\\big",
                "\\Big",
                "\\bigg",
                "\\Bigg",
            ],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Primitive] },
            DelimSizingHandler,
            DelimSizingBuilder
        );

        registrar.DefineFunction(
            "leftright-right",
            ["\\right"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Primitive] },
            (context, args, optArgs) =>
                new LeftRightRightParseNode
                {
                    Mode = context.Parser.Mode,
                    Delim = CheckDelimiter(args[0], context.FuncName).Text!,
                }
        );

        registrar.DefineFunction<LeftRightParseNode>(
            "leftright",
            ["\\left"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Primitive] },
            LeftRightHandler,
            (group, style) =>
                FencedRow(group.Body, group.Left, group.Right, group.Mode, true, style)
        );

        registrar.DefineFunction<DelimiterParseNode>(
            "delimiter",
            LeftToRight.Keys.ToArray(),
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                AllowedInMath = true,
                AllowedInArgument = true,
            },
            DelimiterHandler,
            (group, style) =>
                FencedRow(
                    group.Body,
                    group.Left,
                    group.Right,
                    group.Mode,
                    false,
                    style,
                    group.LeftSize,
                    group.RightSize
                )
        );

        registrar.DefineFunction<MiddleParseNode>(
            "middle",
            ["\\middle"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Primitive] },
            (context, args, optArgs) =>
            {
                var delim = CheckDelimiter(args[0], context.FuncName);
                if (context.Parser.LeftrightDepth == 0)
                {
                    throw new ParseError("\\middle without preceding \\left", delim);
                }

                return new MiddleParseNode { Mode = context.Parser.Mode, Delim = delim.Text! };
            },
            (group, style) =>
            {
                var textNode = BuildMathML.MakeText(group.Delim, group.Mode);
                var middleNode = new MathNode("mo", [textNode]);
                middleNode.SetAttribute("stretchy", "true");
                middleNode.SetAttribute("form", "infix");
                if (textNode.Text != "/")
                {
                    // MathML gives 5/18em spacing to each <mo> element.
                    // \middle should get delimiter spacing instead.
                    middleNode.SetAttribute("lspace", "0.05em");
                    middleNode.SetAttribute("rspace", "0.05em");
                }

                return middleNode;
            }
        );
    }

    // If a node can be one end of a delimiter pair, return its text, its size (if any),
    // and whether it can open or close a pair. Otherwise, return null.
    // Maps to delimiterEnd.
    private static (string Text, int? Size, bool Open, bool Close)? DelimiterEnd(ParseNode? node)
    {
        switch (node)
        {
            case AtomParseNode { Family: "open" or "close" } atom:
                return (
                    atom.Text!,
                    null,
                    atom.Family == "open" && LeftDelimiterNames.Contains(atom.Text!),
                    atom.Family == "close"
                );
            case DelimSizingParseNode sizing when sizing.Mclass != "mrel":
                // E.g. \big(. \bigl can only open, \bigr can only close, and \big can do either.
                return (
                    sizing.Delim,
                    sizing.Size,
                    sizing.Mclass != "mclose" && LeftDelimiterNames.Contains(sizing.Delim),
                    sizing.Mclass != "mopen" && RightDelimiterNames.Contains(sizing.Delim)
                );
            default:
                return null;
        }
    }

    /// <summary>
    /// Group delimiters only after parsing has determined the scope of TeX commands
    /// such as \over and \bf. Ordinary parentheses do not begin or end a TeX group.
    /// Maps to groupDelimiterPairs.
    /// </summary>
    internal static List<ParseNode> GroupDelimiterPairs(List<ParseNode> body)
    {
        if (body.Count < 2)
        {
            return body;
        }

        var grouped = new List<ParseNode>();
        var openings = new List<(int Index, string Text, int? Size)>();
        foreach (var node in body)
        {
            // A closing delimiter may carry a script, e.g. f(x)^2
            var symbol = node is SupSubParseNode supSub ? supSub.Base : node;
            var end = DelimiterEnd(symbol);
            if (
                end is { Close: true } closing
                && openings.Count > 0
                && LeftToRight.TryGetValue(openings[openings.Count - 1].Text, out var expected)
                && expected == closing.Text
            )
            {
                var top = openings[openings.Count - 1];
                openings.RemoveAt(openings.Count - 1);
                var delimiter = new DelimiterParseNode
                {
                    Mode = symbol!.Mode,
                    Left = top.Text,
                    LeftSize = top.Size,
                    Body = grouped.GetRange(top.Index + 1, grouped.Count - top.Index - 1),
                    Right = closing.Text,
                    RightSize = closing.Size,
                };
                grouped.RemoveRange(top.Index, grouped.Count - top.Index);
                if (ReferenceEquals(node, symbol))
                {
                    grouped.Add(delimiter);
                }
                else
                {
                    var scripted = (SupSubParseNode)node;
                    grouped.Add(
                        new SupSubParseNode
                        {
                            Mode = scripted.Mode,
                            Loc = scripted.Loc,
                            Base = delimiter,
                            Sup = scripted.Sup,
                            Sub = scripted.Sub,
                            Stack = scripted.Stack,
                            IsFollowedByDelimiter = scripted.IsFollowedByDelimiter,
                        }
                    );
                }

                continue;
            }

            if (end is { Open: true } opening && ReferenceEquals(node, symbol))
            {
                openings.Add((grouped.Count, opening.Text, opening.Size));
            }

            grouped.Add(node);
        }

        return grouped;
    }

    // Maps to checkDelimiter. A < or > is replaced in the node itself.
    private static ParseNode CheckDelimiter(ParseNode delim, string funcName)
    {
        if (delim is OrdGroupParseNode { Body.Count: 1 } group)
        {
            delim = group.Body[0]; // Unwrap the braces
        }

        var symDelim = ParseNodeAsserts.CheckSymbolNodeType(delim);
        if (symDelim is null)
        {
            throw new ParseError("Invalid delimiter type '" + delim.Type + "'", delim);
        }

        if (symDelim.Text is not { } text || !Delimiters.Contains(text))
        {
            throw new ParseError(
                "Invalid delimiter '"
                    + (symDelim.Text ?? "undefined")
                    + "' after '"
                    + funcName
                    + "'",
                delim
            );
        }

        // If a character is not in the MathML operator dictionary, it will not stretch.
        // Replace such characters w/characters that will stretch.
        if (text is "<" or "\\lt")
        {
            symDelim.Text = "⟨";
        }

        if (text is ">" or "\\gt")
        {
            symDelim.Text = "⟩";
        }

        return symDelim;
    }

    private static MathNode MakeFenceMo(
        string delim,
        TemmlMode mode,
        string form,
        bool isStretchy,
        int? size = null
    )
    {
        var text = delim == "." ? string.Empty : delim;
        var node = new MathNode("mo", [BuildMathML.MakeText(text, mode)]);
        node.SetAttribute("fence", "true");
        node.SetAttribute("form", form);
        if (size is { } sized)
        {
            // A sized delimiter in a pair, e.g. \big(a)
            if (NeedExplicitStretch.Contains(delim))
            {
                node.SetAttribute("stretchy", "true");
            }

            var height = JsNumber.ToString(SizeToMaxHeight[sized]) + "em";
            node.SetAttribute("symmetric", "true");
            node.SetAttribute("minsize", height);
            node.SetAttribute("maxsize", height);
        }
        else
        {
            node.SetAttribute("stretchy", isStretchy ? "true" : "false");
        }

        return node;
    }

    // The builder shared by "leftright" and "delimiter" nodes.
    private static MathDomNode FencedRow(
        List<ParseNode> body,
        string left,
        string right,
        TemmlMode mode,
        bool isStretchy,
        Style style,
        int? leftSize = null,
        int? rightSize = null
    )
    {
        var inner = BuildMathML.BuildExpression(body, style);

        inner.Insert(0, MakeFenceMo(left, mode, "prefix", isStretchy, leftSize));

        var rightNode = MakeFenceMo(right, mode, "postfix", isStretchy, rightSize);
        if (body.Count > 0 && body[body.Count - 1] is ColorParseNode { IsTextColor: false } color)
        {
            rightNode.SetAttribute("mathcolor", color.Color);
        }

        inner.Add(rightNode);

        return BuildMathML.MakeRow(inner);
    }

    private static ParseNode DelimSizingHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var delim = CheckDelimiter(args[0], context.FuncName);
        var (mclass, size) = DelimiterSizes[context.FuncName];
        // If this delimiter is the base of a supsub, SupSubFunction works around a Chromium bug.
        return new DelimSizingParseNode
        {
            Mode = context.Parser.Mode,
            Size = size,
            Mclass = mclass,
            Delim = delim.Text!,
        };
    }

    private static MathDomNode DelimSizingBuilder(DelimSizingParseNode group, Style style)
    {
        var delim = group.Delim == "." ? string.Empty : group.Delim;
        var node = new MathNode("mo", [BuildMathML.MakeText(delim, group.Mode)]);

        if (group.Mclass is "mopen" or "mclose")
        {
            // Only some of the delimsizing functions act as fences, and they
            // return "mopen" or "mclose" mclass.
            node.SetAttribute("fence", "true");
        }
        else
        {
            // Explicitly disable fencing if it's not a fence, to override the
            // defaults.
            node.SetAttribute("fence", "false");
        }

        if (
            NeedExplicitStretch.Contains(delim)
            || delim.IndexOf("arrow", StringComparison.Ordinal) > -1
        )
        {
            // We have to explicitly set stretchy to true.
            node.SetAttribute("stretchy", "true");
        }

        node.SetAttribute("symmetric", "true"); // Needed for tall arrows in Firefox.
        var height = JsNumber.ToString(SizeToMaxHeight[group.Size]) + "em";
        node.SetAttribute("minsize", height);
        node.SetAttribute("maxsize", height);
        return node;
    }

    private static ParseNode LeftRightHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var delim = CheckDelimiter(args[0], context.FuncName);

        var parser = context.Parser;
        ++parser.LeftrightDepth;
        var body = parser.ParseExpression(false, "\\right", true);
        var nextToken = parser.Fetch();
        while (nextToken.Text == "\\middle")
        {
            parser.Consume();
            var middle = parser.Fetch().Text;
            if (Symbols.Get(TemmlMode.Math, middle) is null)
            {
                throw new ParseError("Invalid delimiter '" + middle + "' after '\\middle'");
            }

            CheckDelimiter(new AtomParseNode { Mode = TemmlMode.Math, Text = middle }, "\\middle");
            body.Add(new MiddleParseNode { Mode = TemmlMode.Math, Delim = middle });
            parser.Consume();
            body.AddRange(parser.ParseExpression(false, "\\right", true));
            nextToken = parser.Fetch();
        }

        --parser.LeftrightDepth;
        parser.Expect("\\right", false);
        var right = ParseNodeAsserts.AssertNodeType<LeftRightRightParseNode>(
            parser.ParseFunction()
        );
        return new LeftRightParseNode
        {
            Mode = parser.Mode,
            Body = body,
            Left = delim.Text!,
            Right = right.Delim,
            IsStretchy = true,
        };
    }

    private static ParseNode DelimiterHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var parser = context.Parser;
        var funcName = context.FuncName;
        if (parser.Mode == TemmlMode.Text)
        {
            return new TextOrdParseNode
            {
                Mode = TemmlMode.Text,
                Text = funcName,
                Loc = context.Token!.Loc,
            };
        }

        return new AtomParseNode
        {
            Mode = TemmlMode.Math,
            Family = "open",
            Loc = context.Token!.Loc,
            Text = funcName,
        };
    }
}
