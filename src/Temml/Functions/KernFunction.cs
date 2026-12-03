// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/kern.js.</summary>
internal static class KernFunction
{
    /// <summary>The space character for a width in ems, or an empty string. Maps to spaceCharacter.</summary>
    internal static string SpaceCharacter(double width)
    {
        if (width >= 0.05555 && width <= 0.05556)
        {
            return "\u200A"; // VeryThinSpace
        }

        if (width >= 0.1666 && width <= 0.1667)
        {
            return "\u2009"; // ThinSpace
        }

        if (width >= 0.2222 && width <= 0.2223)
        {
            return "\u2005"; // MediumSpace
        }

        if (width >= 0.2777 && width <= 0.2778)
        {
            return "\u2005\u200A"; // ThickSpace
        }

        return string.Empty;
    }

    // TODO: \hskip and \mskip should support plus and minus in lengths
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<KernParseNode>(
            "kern",
            ["\\kern", "\\mkern", "\\hskip", "\\mskip"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Size],
                Primitive = true,
                AllowedInText = true,
            },
            Handler,
            MathMLBuilder
        );

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var parser = context.Parser;
        var funcName = context.FuncName;
        var size = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[0]);
        if (parser.Settings.Strict)
        {
            var mathFunction = funcName[1] == 'm'; // \mkern, \mskip
            var muUnit = size.Value.Unit == "mu";
            if (mathFunction)
            {
                if (!muUnit)
                {
                    throw new ParseError(
                        "LaTeX's "
                            + funcName
                            + " supports only mu units, not "
                            + size.Value.Unit
                            + " units",
                        context.Token
                    );
                }

                if (parser.Mode != TemmlMode.Math)
                {
                    throw new ParseError(
                        "LaTeX's " + funcName + " works only in math mode",
                        context.Token
                    );
                }
            }
            else if (muUnit)
            {
                throw new ParseError(
                    "LaTeX's " + funcName + " doesn't support mu units",
                    context.Token
                );
            }
        }

        return new KernParseNode { Mode = parser.Mode, Dimension = size.Value };
    }

    private static MathDomNode MathMLBuilder(KernParseNode group, Style style)
    {
        var dimension = Units.CalculateSize(group.Dimension, style);
        var ch =
            dimension.Number > 0 && dimension.Unit == "em"
                ? SpaceCharacter(dimension.Number)
                : string.Empty;
        if (group.Mode == TemmlMode.Text && ch.Length > 0)
        {
            return new MathNode("mtext", [new TextNode(ch)]);
        }

        if (dimension.Number >= 0)
        {
            var mspace = new MathNode("mspace");
            mspace.SetAttribute("width", dimension.ToString());
            return mspace;
        }

        // Don't use <mspace> or <mpadded> because
        // WebKit recognizes negative left margin only on a <mrow> element
        var mrow = new MathNode("mrow");
        mrow.Style["marginLeft"] = dimension.ToString();
        return mrow;
    }
}
