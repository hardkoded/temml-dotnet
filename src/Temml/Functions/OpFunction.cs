// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/op.js.</summary>
internal static class OpFunction
{
    /// <summary>The types that need a space between themselves and an operator such as \\sin. Maps to ordTypes.</summary>
    internal static HashSet<string> OrdTypes { get; } =
        new(StringComparer.Ordinal)
        {
            "textord",
            "mathord",
            "ordgroup",
            "close",
            "leftright",
            "font",
            "delimiter",
            "supsub",
            "genfrac",
            "sqrt",
            "accent",
        };

    private static readonly Dictionary<string, string> SingleCharBigOps = new(
        StringComparer.Ordinal
    )
    {
        ["\u220F"] = "\\prod",
        ["\u2210"] = "\\coprod",
        ["\u2211"] = "\\sum",
        ["\u22C0"] = "\\bigwedge",
        ["\u22C1"] = "\\bigvee",
        ["\u22C2"] = "\\bigcap",
        ["\u22C3"] = "\\bigcup",
        ["\u2A00"] = "\\bigodot",
        ["\u2A01"] = "\\bigoplus",
        ["\u2A02"] = "\\bigotimes",
        ["\u2A04"] = "\\biguplus",
        ["\u2A05"] = "\\bigsqcap",
        ["\u2A06"] = "\\bigsqcup",
        ["\u2A03"] = "\\bigcupdot",
        ["\u2A07"] = "\\bigdoublevee",
        ["\u2A08"] = "\\bigdoublewedge",
        ["\u2A09"] = "\\bigtimes",
    };

    private static readonly Dictionary<string, string> SingleCharIntegrals = new(
        StringComparer.Ordinal
    )
    {
        ["\u222B"] = "\\int",
        ["\u222C"] = "\\iint",
        ["\u222D"] = "\\iiint",
        ["\u222E"] = "\\oint",
        ["\u222F"] = "\\oiint",
        ["\u2230"] = "\\oiiint",
        ["\u2231"] = "\\intclockwise",
        ["\u2232"] = "\\varointclockwise",
        ["\u2A0C"] = "\\iiiint",
        ["\u2A0D"] = "\\intbar",
        ["\u2A0E"] = "\\intBar",
        ["\u2A0F"] = "\\fint",
        ["\u2A12"] = "\\rppolint",
        ["\u2A13"] = "\\scpolint",
        ["\u2A15"] = "\\pointint",
        ["\u2A16"] = "\\sqint",
        ["\u2A17"] = "\\intlarhk",
        ["\u2A18"] = "\\intx",
        ["\u2A19"] = "\\intcap",
        ["\u2A1A"] = "\\intcup",
    };

    // NOTE: Unlike most builders, this one handles not only "op", but also
    // "supsub" since some of them (like \int) can affect super/subscripting.
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<OpParseNode>(
            "op",
            [
                "\\coprod",
                "\\bigvee",
                "\\bigwedge",
                "\\biguplus",
                "\\bigcupplus",
                "\\bigcupdot",
                "\\bigcap",
                "\\bigcup",
                "\\bigdoublevee",
                "\\bigdoublewedge",
                "\\intop",
                "\\prod",
                "\\sum",
                "\\bigotimes",
                "\\bigoplus",
                "\\bigodot",
                "\\bigsqcap",
                "\\bigsqcup",
                "\\bigtimes",
                "\\smallint",
                "\u220F",
                "\u2210",
                "\u2211",
                "\u22C0",
                "\u22C1",
                "\u22C2",
                "\u22C3",
                "\u2A00",
                "\u2A01",
                "\u2A02",
                "\u2A03",
                "\u2A04",
                "\u2A05",
                "\u2A06",
                "\u2A07",
                "\u2A08",
                "\u2A09",
            ],
            new FunctionProps { NumArgs = 0 },
            (context, args, optArgs) => SymbolOperator(context, true, SingleCharBigOps),
            MathMLBuilder
        );

        // Note: calling defineFunction with a type that's already been defined only
        // works because the same mathmlBuilder is being used.
        registrar.DefineFunction<OpParseNode>(
            "op",
            ["\\mathop"],
            new FunctionProps { NumArgs = 1, Primitive = true },
            MathOpHandler,
            MathMLBuilder
        );

        // There are 2 flags for operators; whether they produce limits in
        // displaystyle, and whether they are symbols and should grow in
        // displaystyle. These four groups cover the four possible choices.

        // No limits, not symbols
        registrar.DefineFunction<OpParseNode>(
            "op",
            [
                "\\arcsin",
                "\\arccos",
                "\\arctan",
                "\\arctg",
                "\\arcctg",
                "\\arg",
                "\\ch",
                "\\cos",
                "\\cosec",
                "\\cosh",
                "\\cot",
                "\\cotg",
                "\\coth",
                "\\csc",
                "\\ctg",
                "\\cth",
                "\\deg",
                "\\dim",
                "\\exp",
                "\\hom",
                "\\ker",
                "\\lg",
                "\\ln",
                "\\log",
                "\\sec",
                "\\sin",
                "\\sinh",
                "\\sh",
                "\\sgn",
                "\\tan",
                "\\tanh",
                "\\tg",
                "\\th",
            ],
            new FunctionProps { NumArgs = 0 },
            (context, args, optArgs) => TextOperator(context, false),
            MathMLBuilder
        );

        // Limits, not symbols
        registrar.DefineFunction<OpParseNode>(
            "op",
            ["\\det", "\\gcd", "\\inf", "\\lim", "\\max", "\\min", "\\Pr", "\\sup"],
            new FunctionProps { NumArgs = 0 },
            (context, args, optArgs) => TextOperator(context, true),
            MathMLBuilder
        );

        // No limits, symbols
        registrar.DefineFunction<OpParseNode>(
            "op",
            [
                "\\int",
                "\\iint",
                "\\iiint",
                "\\iiiint",
                "\\oint",
                "\\oiint",
                "\\oiiint",
                "\\intclockwise",
                "\\varointclockwise",
                "\\intbar",
                "\\intBar",
                "\\fint",
                "\\rppolint",
                "\\scpolint",
                "\\pointint",
                "\\sqint",
                "\\intlarhk",
                "\\intx",
                "\\intcap",
                "\\intcup",
                "\u222B",
                "\u222C",
                "\u222D",
                "\u222E",
                "\u222F",
                "\u2230",
                "\u2231",
                "\u2232",
                "\u2A0C",
                "\u2A0D",
                "\u2A0E",
                "\u2A0F",
                "\u2A12",
                "\u2A13",
                "\u2A15",
                "\u2A16",
                "\u2A17",
                "\u2A18",
                "\u2A19",
                "\u2A1A",
            ],
            new FunctionProps { NumArgs = 0, AllowedInArgument = true },
            (context, args, optArgs) => SymbolOperator(context, false, SingleCharIntegrals),
            MathMLBuilder
        );
    }

    private static OpParseNode SymbolOperator(
        FunctionContext context,
        bool limits,
        Dictionary<string, string> singleChars
    ) =>
        new()
        {
            Mode = context.Parser.Mode,
            Limits = limits,
            ParentIsSupSub = false,
            Symbol = true,
            Stack = false, // This is true for \stackrel{}, not here.
            Name = context.FuncName.Length == 1 ? singleChars[context.FuncName] : context.FuncName,
        };

    private static OpParseNode TextOperator(FunctionContext context, bool limits)
    {
        var parser = context.Parser;
        var prevAtomType = parser.PrevAtomType;
        var next = parser.Gullet.Future().Text;
        return new OpParseNode
        {
            Mode = parser.Mode,
            Limits = limits,
            ParentIsSupSub = false,
            Symbol = false,
            Stack = false,
            IsFollowedByDelimiter = DelimiterFunction.IsDelimiter(next),
            NeedsLeadingSpace = prevAtomType.Length > 0 && OrdTypes.Contains(prevAtomType),
            Name = context.FuncName,
        };
    }

    private static ParseNode MathOpHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var body = args[0];
        // It would be convenient to just wrap a <mo> around the argument.
        // But if the argument is a <mi> or <mord>, that would be invalid MathML.
        // In that case, we instead promote the text contents of the body to the parent.
        // Upstream looks at body.body, or at [body] without one. A single node, a string and the rows of
        // an array never hold a symbol.
        var candidates = body.BodyList
            ?? (
                body.BodyNode is not null
                || body is VerbParseNode { Body.Length: > 0 } or ArrayParseNode
                    ? null
                    : [body]
            );
        var symbol =
            candidates is { Count: 1 } && candidates[0].Type is "textord" or "mathord" or "atom"
                ? candidates[0]
                : null;
        return new OpParseNode
        {
            Mode = context.Parser.Mode,
            Limits = true,
            ParentIsSupSub = false,
            Symbol = symbol is not null,
            FromMathOp = true,
            Stack = false,
            Name = symbol?.Text,
            Body = symbol is null ? DefineFunction.OrdArgument(body) : null,
        };
    }

    private static void SetSpacing(MathDomNode node)
    {
        // The user wrote a \mathop{...} function. Change spacing from default to OP spacing.
        // The most likely spacing for an OP is a thin space per TeXbook p170.
        node.Attributes["lspace"] = "0.1667em";
        node.Attributes["rspace"] = "0.1667em";
    }

    private static MathDomNode MathMLBuilder(OpParseNode group, Style style)
    {
        MathNode node;

        if (group.Symbol)
        {
            // This is a symbol. Just add the symbol.
            node = new MathNode("mo", [BuildMathML.MakeText(group.Name, group.Mode)]);
            // Most operators have a large successor symbol, but this one doesn't.
            node.SetAttribute(group.Name == "\\smallint" ? "largeop" : "movablelimits", "false");
            if (group.FromMathOp)
            {
                SetSpacing(node);
            }
        }
        else if (group.Body is not null)
        {
            // This is an operator with children. Add them.
            node = new MathNode("mo", BuildMathML.BuildExpression(group.Body, style));
            if (group.FromMathOp)
            {
                SetSpacing(node);
            }
        }
        else
        {
            // This is a text operator. Add all of the characters from the operator's name.
            node = new MathNode("mi", [new TextNode(JsString.Slice(group.Name!, 1))]);

            if (!group.ParentIsSupSub)
            {
                // Append an invisible <mo>&ApplyFunction;</mo>.
                // ref: https://www.w3.org/TR/REC-MathML/chap3_2.html#sec3.2.4
                var applyFunction = new MathNode(
                    "mo",
                    [BuildMathML.MakeText("\u2061", TemmlMode.Text)]
                );
                List<MathDomNode> row = [node, applyFunction];
                // Set spacing
                if (group.NeedsLeadingSpace)
                {
                    row.Insert(0, ArrowFunction.Padding(0.1667)); // thin space.
                }

                if (!group.IsFollowedByDelimiter)
                {
                    row.Add(ArrowFunction.Padding(0.1667)); // thin space.
                }

                node = new MathNode("mrow", row);
            }
        }

        return node;
    }
}
