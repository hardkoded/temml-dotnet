// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/multiscript.js.</summary>
internal static class MultiscriptFunction
{
    /// <summary>Builds a script, or returns noneNode when there is nothing to show. Maps to buildGroup.</summary>
    internal static MathDomNode BuildGroup(ParseNode? el, Style style, MathDomNode noneNode)
    {
        if (el is null)
        {
            return noneNode;
        }

        var node = BuildMathML.BuildGroup(el, style);
        return node.Type == "mrow" && node.Children.Count == 0 ? noneNode : node;
    }

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<MultiscriptParseNode>(
            "multiscript",
            ["\\sideset", "\\pres@cript"], // See Macros.cs for \prescript
            new FunctionProps { NumArgs = 3 },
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
        if (BodyLength(args[2]) == 0)
        {
            throw new ParseError(funcName + "cannot parse an empty base.");
        }

        // Null (undefined) when the third argument is not a list.
        var baseNode = args[2].BodyList?[0];
        if (parser.Settings.Strict && funcName == "\\sideset" && !HasSymbol(baseNode))
        {
            throw new ParseError("The base of \\sideset must be a big operator. Try \\prescript.");
        }

        if (IsNotScripts(args[0]) || IsNotScripts(args[1]))
        {
            throw new ParseError(
                "\\sideset can parse only subscripts and superscripts in its first two arguments",
                context.Token
            );
        }

        // The prescripts and postscripts come wrapped in a supsub.
        var prescripts = Scripts(args[0]);
        var postscripts = Scripts(args[1]);

        if (prescripts is null && postscripts is null)
        {
            // Upstream returns undefined for a missing base, and the parser then reads a symbol.
            return baseNode!;
        }

        if (prescripts is null)
        {
            // It's not a multi-script. Get a \textstyle supsub.
            return new StylingParseNode
            {
                Mode = parser.Mode,
                ScriptLevel = "text",
                Body =
                [
                    new SupSubParseNode
                    {
                        Mode = parser.Mode,
                        Base = baseNode,
                        Sup = postscripts!.Sup,
                        Sub = postscripts.Sub,
                    },
                ],
            };
        }

        return new MultiscriptParseNode
        {
            Mode = parser.Mode,
            IsSideset = funcName == "\\sideset",
            Prescripts = prescripts,
            Postscripts = postscripts,
            Base = baseNode!,
        };
    }

    /// <summary>Maps to arg.body.length; -1 where JavaScript reads undefined from a single node.</summary>
    private static int BodyLength(ParseNode arg) =>
        arg switch
        {
            { BodyList: { } list } => list.Count,
            { BodyNode: not null } => -1,
            VerbParseNode verb => verb.Body.Length,
            ArrayParseNode array => array.Body.Count,
            _ => throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'length')"
            ),
        };

    private static bool IsNotScripts(ParseNode arg) =>
        BodyLength(arg) > 0 && arg.BodyList?[0] is not SupSubParseNode;

    private static SupSubParseNode? Scripts(ParseNode arg) =>
        BodyLength(arg) > 0 ? (SupSubParseNode)arg.BodyList![0] : null;

    private static bool HasSymbol(ParseNode? node) =>
        node switch
        {
            null => throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'symbol')"
            ),
            OpParseNode op => op.Symbol,
            OrdGroupParseNode group => group.Symbol,
            _ => false,
        };

    private static MathDomNode MathMLBuilder(MultiscriptParseNode group, Style style)
    {
        var baseNode = BuildMathML.BuildGroup(group.Base, style);

        var prescriptsNode = new MathNode("mprescripts");
        var noneNode = new MathNode("none");
        List<MathDomNode> children;

        var preSub = BuildGroup(group.Prescripts.Sub, style, noneNode);
        var preSup = BuildGroup(group.Prescripts.Sup, style, noneNode);
        if (group.IsSideset)
        {
            // This seems silly, but LaTeX does this. Firefox ignores it, which does not make me sad.
            preSub.SetAttribute("style", "text-align: left;");
            preSup.SetAttribute("style", "text-align: left;");
        }

        if (group.Postscripts is not null)
        {
            var postSub = BuildGroup(group.Postscripts.Sub, style, noneNode);
            var postSup = BuildGroup(group.Postscripts.Sup, style, noneNode);
            children = [baseNode, postSub, postSup, prescriptsNode, preSub, preSup];
        }
        else
        {
            children = [baseNode, prescriptsNode, preSub, preSup];
        }

        return new MathNode("mmultiscripts", children);
    }
}
