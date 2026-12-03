// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>Maps to src/functions/mclass.js.</summary>
internal static class MclassFunction
{
    /// <summary>The class, mbin, mrel or mord, that follows from an argument. Maps to binrelClass.</summary>
    internal static string BinrelClass(ParseNode arg)
    {
        // \binrel@ spacing varies with (bin|rel|ord) of the atom in the argument.
        var atom = arg is OrdGroupParseNode { Body.Count: 1 } group ? group.Body[0] : arg;
        if (atom is not AtomParseNode atomNode)
        {
            return "mord";
        }

        var body = arg.BodyList
            ?? throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'length')"
            );

        // BIN args are sometimes changed to OPEN, so check the original family.
        var family =
            body.Count > 0 && Symbols.Get(TemmlMode.Math, body[0].Text) is { } entry
                ? entry.Group
                : atomNode.Family;
        return family is "bin" or "rel" ? "m" + family : "mord";
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // Math class commands except \mathop
        registrar.DefineFunction<MclassParseNode>(
            "mclass",
            [
                "\\mathord",
                "\\mathbin",
                "\\mathrel",
                "\\mathopen",
                "\\mathclose",
                "\\mathpunct",
                "\\mathinner",
            ],
            new FunctionProps { NumArgs = 1, Primitive = true },
            Handler,
            MathMLBuilder
        );

        // \@binrel{x}{y} renders like y but as mbin/mrel/mord if x is mbin/mrel/mord.
        // This is equivalent to \binrel@{x}\binrel@@{y} in AMSTeX.
        registrar.DefineFunction(
            "mclass",
            ["\\@binrel"],
            new FunctionProps { NumArgs = 2 },
            (context, args, optArgs) =>
                new MclassParseNode
                {
                    Mode = context.Parser.Mode,
                    Mclass = BinrelClass(args[0]),
                    Body = DefineFunction.OrdArgument(args[1]),
                    IsCharacterBox = Utils.IsCharacterBox(args[1]),
                }
        );

        // Build a relation or stacked op by placing one symbol on top of another
        registrar.DefineFunction<MclassParseNode>(
            "mclass",
            ["\\stackrel", "\\overset", "\\underset"],
            new FunctionProps { NumArgs = 2 },
            StackHandler,
            MathMLBuilder
        );
    }

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var mode = context.Parser.Mode;
        var body = args[0];
        var isCharacterBox = Utils.IsCharacterBox(body);
        // We should not wrap a <mo> around a <mi> or <mord>. That would be invalid MathML.
        // In that case, we instead promote the text contents of the body to the parent.
        var mustPromote = true;
        var text = new StringBuilder();
        foreach (var arg in PromotionCandidates(body))
        {
            if (arg?.Type is not ("text" or "textord" or "mathord" or "atom"))
            {
                mustPromote = false;
                break;
            }

            if (Symbols.Get(mode, arg.Text) is { } symbol)
            {
                text.Append(symbol.Replace ?? "undefined");
            }
            else if (!string.IsNullOrEmpty(arg.Text))
            {
                text.Append(arg.Text);
            }
            else if (arg.BodyList is { } list)
            {
                foreach (var item in list)
                {
                    text.Append(item.Text ?? "undefined");
                }
            }
        }

        var mord = new MathOrdParseNode { Mode = mode, Text = text.ToString() };
        if (mustPromote && context.FuncName == "\\mathord" && text.Length > 1)
        {
            return mord;
        }

        return new MclassParseNode
        {
            Mode = mode,
            Mclass = "m" + context.FuncName.Substring(5),
            Body = DefineFunction.OrdArgument(mustPromote ? mord : body),
            IsCharacterBox = isCharacterBox,
            MustPromote = mustPromote,
        };
    }

    /// <summary>
    /// The items of body.body, or the node itself when it has none. A null item stands for a character or
    /// an array row, which has no type.
    /// </summary>
    private static IEnumerable<ParseNode?> PromotionCandidates(ParseNode body)
    {
        if (body.BodyList is { } list)
        {
            return list;
        }

        if (body.BodyNode is not null)
        {
            // Upstream throws a TypeError: a single node cannot be iterated.
            throw new InvalidOperationException("arr is not iterable");
        }

        return body switch
        {
            VerbParseNode { Body.Length: > 0 } => [null],
            ArrayParseNode array => array.Body.Select(_ => (ParseNode?)null),
            _ => [body],
        };
    }

    private static ParseNode StackHandler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var funcName = context.FuncName;
        var baseArg = args[1];
        var shiftedArg = args[0];

        // LaTeX applies \binrel spacing to \overset and \underset.
        var mclass = funcName != "\\stackrel" ? BinrelClass(baseArg) : "mrel";
        var suppressBaseShift = funcName != "\\stackrel";

        ParseNode baseOp = mclass is "mrel" or "mbin"
            ? new OpParseNode
            {
                Mode = baseArg.Mode,
                Limits = true,
                AlwaysHandleSupSub = true,
                ParentIsSupSub = false,
                Symbol = false,
                SuppressBaseShift = suppressBaseShift,
                Body = DefineFunction.OrdArgument(baseArg),
            }
            : new OrdGroupParseNode
            {
                Mode = baseArg.Mode,
                Limits = true,
                AlwaysHandleSupSub = true,
                ParentIsSupSub = false,
                Symbol = false,
                SuppressBaseShift = suppressBaseShift,
                Body = DefineFunction.OrdArgument(baseArg),
            };

        return new SupSubParseNode
        {
            Mode = shiftedArg.Mode,
            Stack = true,
            Base = baseOp,
            Sup = funcName == "\\underset" ? null : shiftedArg,
            Sub = funcName == "\\underset" ? shiftedArg : null,
        };
    }

    private static MathDomNode MathMLBuilder(MclassParseNode group, Style style)
    {
        MathDomNode node;
        var inner = BuildMathML.BuildExpression(group.Body, style);

        if (group.Mclass == "minner")
        {
            node = new MathNode("mpadded", inner);
        }
        else if (group.Mclass == "mord")
        {
            if (group.IsCharacterBox || First(inner).Type == "mathord")
            {
                node = First(inner);
                node.Type = "mi";
                if (node.Children.Count == 1 && TextOf(node.Children[0]) == "\u2207")
                {
                    node.SetAttribute("mathvariant", "normal");
                }
            }
            else
            {
                node = new MathNode("mi", inner);
            }
        }
        else
        {
            if (group.MustPromote)
            {
                node = First(inner);
                node.Type = "mo";
                var text = group.IsCharacterBox ? group.Body[0].Text : null;
                if (text is not null && text.Any(IsAsciiLetter))
                {
                    node.SetAttribute("mathvariant", "italic");
                }
            }
            else
            {
                node = new MathNode("mrow", inner);
            }

            // Set spacing based on what is the most likely adjacent atom type.
            // See TeXbook p170.
            var doSpacing = style.Level < 2; // Operator spacing is zero inside a (sub|super)script.
            if (node.Type == "mrow")
            {
                if (doSpacing)
                {
                    AddPadding(node.Children, group.Mclass);
                }
            }
            else
            {
                SetSpacingAttributes(node.Attributes, group.Mclass, doSpacing);
            }

            if (group.Mclass is not ("mopen" or "mclose"))
            {
                node.Attributes.Remove("stretchy");
                node.Attributes.Remove("form");
            }
        }

        return node;
    }

    private static void AddPadding(List<MathDomNode> children, string mclass)
    {
        var (before, after) = mclass switch
        {
            "mbin" => (0.2222, 0.2222), // medium space
            "mrel" => (0.2778, 0.2778), // thickspace
            "mpunct" => (0, 0.1667),
            "minner" => (0.0556, 0.0556), // 1 mu is the most likely option
            _ => (0.0, 0.0),
        };

        if (before > 0)
        {
            children.Insert(0, ArrowFunction.Padding(before));
        }

        if (after > 0)
        {
            children.Add(ArrowFunction.Padding(after));
        }
    }

    private static void SetSpacingAttributes(
        DomPropertyMap attributes,
        string mclass,
        bool doSpacing
    )
    {
        switch (mclass)
        {
            case "mbin": // medium space
                attributes["lspace"] = doSpacing ? "0.2222em" : "0";
                attributes["rspace"] = doSpacing ? "0.2222em" : "0";
                break;
            case "mrel": // thickspace
                attributes["lspace"] = doSpacing ? "0.2778em" : "0";
                attributes["rspace"] = doSpacing ? "0.2778em" : "0";
                break;
            case "mpunct":
                attributes["lspace"] = "0em";
                attributes["rspace"] = doSpacing ? "0.1667em" : "0";
                break;
            case "mopen":
            case "mclose":
                attributes["lspace"] = "0em";
                attributes["rspace"] = "0em";
                break;
            case "minner" when doSpacing:
                attributes["lspace"] = "0.0556em"; // 1 mu is the most likely option
                attributes["width"] = "+0.1111em";
                break;
        }
    }

    // Upstream throws a TypeError when it reads a property of the first node of an empty list.
    private static MathDomNode First(List<MathDomNode> inner) =>
        inner.Count > 0
            ? inner[0]
            : throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'type')"
            );

    private static string? TextOf(MathDomNode node) =>
        node switch
        {
            TextNode text => text.Text,
            HtmlTextNode text => text.Text,
            _ => null,
        };

    private static bool IsAsciiLetter(char c) => c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z');
}
