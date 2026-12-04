// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\operatorname. Maps to src/functions/operatorname.js.</summary>
internal static class OperatorNameFunction
{
    // NOTE: Unlike most builders, this one handles not only
    // "operatorname", but also  "supsub" since \operatorname* can
    // affect super/subscripting.
    internal static void Register(BuiltinRegistrar registrar)
    {
        // \operatorname
        // amsopn.dtx: \mathop{#1\kern\z@\operator@font#3}\newmcodes@
        registrar.DefineFunction<OperatorNameParseNode>(
            "operatorname",
            ["\\operatorname@", "\\operatornamewithlimits"],
            new FunctionProps { NumArgs = 1, AllowedInArgument = true },
            Handler,
            MathMLBuilder
        );

        registrar.DefineMacro("\\operatorname", "\\@ifstar\\operatornamewithlimits\\operatorname@");
    }

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var parser = context.Parser;
        var prevAtomType = parser.PrevAtomType;
        var next = parser.Gullet.Future().Text;
        return new OperatorNameParseNode
        {
            Mode = parser.Mode,
            Body = DefineFunction.OrdArgument(args[0]),
            AlwaysHandleSupSub = context.FuncName == "\\operatornamewithlimits",
            Limits = false,
            ParentIsSupSub = false,
            IsFollowedByDelimiter = DelimiterFunction.IsDelimiter(next),
            NeedsLeadingSpace =
                prevAtomType.Length > 0 && OpFunction.OrdTypes.Contains(prevAtomType),
        };
    }

    private static MathDomNode MathMLBuilder(OperatorNameParseNode group, Style style)
    {
        var expression = BuildMathML.BuildExpression(group.Body, style.WithFont("mathrm"));

        // Is expression a string or has it something like a fraction?
        var isAllString = true; // default
        for (var i = 0; i < expression.Count; i++)
        {
            if (expression[i] is not MathNode node)
            {
                isAllString = false;
                continue;
            }

            if (
                node.Type is "mrow" or "mpadded"
                && node.Children.Count == 1
                && node.Children[0] is MathNode onlyChild
            )
            {
                node = onlyChild;
            }
            else if (
                node.Type == "mrow"
                && node.Children.Count == 2
                && node.Children[0] is MathNode first
                && node.Children[1] is MathNode { Type: "mspace" } second
                && string.IsNullOrEmpty(second.Attributes["width"])
                && second.Children.Count == 0
            )
            {
                // This is a workaround for a Firefox bug that applies spacing to
                // an <mi> with mathvariant="normal".
                node = first;
            }

            switch (node.Type)
            {
                case "mi":
                case "mn":
                case "ms":
                case "mtext":
                    break; // Do nothing yet.
                case "mspace":
                    var width = node.Attributes["width"];
                    if (!string.IsNullOrEmpty(width))
                    {
                        var ch = KernFunction.SpaceCharacter(
                            JsNumber.Parse(ReplaceFirst(width!, "em", string.Empty))
                        );
                        if (ch.Length == 0)
                        {
                            isAllString = false;
                        }
                        else
                        {
                            expression[i] = new MathNode("mtext", [new TextNode(ch)]);
                        }
                    }

                    break;
                case "mo":
                    if (node.Children.Count == 1 && node.Children[0] is TextNode child)
                    {
                        child.Text = ReplaceFirst(
                            ReplaceFirst(child.Text, "\u2212", "-"),
                            "\u2217",
                            "*"
                        );
                    }
                    else
                    {
                        isAllString = false;
                    }

                    break;
                default:
                    isAllString = false;
                    break;
            }
        }

        if (isAllString)
        {
            // Write a single TextNode instead of multiple nested tags.
            var word = string.Concat(expression.Select(ToText));
            expression = [new TextNode(word)];
        }
        else if (
            expression.Count == 1
            && expression[0].Type is "mover" or "munder"
            && expression[0].Children[0].Type is "mi" or "mtext"
        )
        {
            expression[0].Children[0].Type = "mi";
            return group.ParentIsSupSub
                ? new MathNode("mrow", expression)
                : MathMLTree.NewDocumentFragment([expression[0], ApplyFunction()]);
        }

        MathNode wrapper;
        if (isAllString)
        {
            wrapper = new MathNode("mi", expression);
            if (((TextNode)expression[0]).Text.Length == 1)
            {
                wrapper.SetAttribute("mathvariant", "normal");
            }
        }
        else
        {
            wrapper = new MathNode("mrow", expression);
        }

        if (group.ParentIsSupSub)
        {
            return wrapper;
        }

        // Append an <mo>&ApplyFunction;</mo>.
        // ref: https://www.w3.org/TR/REC-MathML/chap3_2.html#sec3.2.4
        List<MathDomNode> fragment = [wrapper, ApplyFunction()];
        if (group.NeedsLeadingSpace)
        {
            // LaTeX gives operator spacing, but a <mi> gets ord spacing.
            // So add a leading space.
            fragment.Insert(0, ArrowFunction.Padding(0.1667)); // thin space.
        }

        if (!group.IsFollowedByDelimiter)
        {
            fragment.Add(ArrowFunction.Padding(0.1667)); // thin space.
        }

        return MathMLTree.NewDocumentFragment(fragment);
    }

    private static MathNode ApplyFunction() =>
        new("mo", [BuildMathML.MakeText("\u2061", TemmlMode.Text)]);

    /// <summary>
    /// Maps to node.toText(). Upstream's HTML nodes, such as the img of \includegraphics, have no toText,
    /// so it throws a TypeError there.
    /// </summary>
    private static string ToText(MathDomNode node)
    {
        RecursionGuard.EnsureStack();
        return node switch
        {
            TextNode text => text.Text,
            MathNode or DocumentFragment => string.Concat(node.Children.Select(ToText)),
            _ => throw new InvalidOperationException("child.toText is not a function"),
        };
    }

    /// <summary>Maps to String.prototype.replace with a string pattern or a regex without the g flag.</summary>
    private static string ReplaceFirst(string text, string search, string replacement)
    {
        var index = text.IndexOf(search, StringComparison.Ordinal);
        return index < 0
            ? text
            : text.Substring(0, index) + replacement + text.Substring(index + search.Length);
    }
}
