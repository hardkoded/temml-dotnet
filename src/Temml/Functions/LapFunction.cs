// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Horizontal overlap functions. Maps to src/functions/lap.js.</summary>
internal static class LapFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<LapParseNode>(
            "lap",
            ["\\mathllap", "\\mathrlap", "\\mathclap", "\\clap", "\\llap", "\\rlap"],
            new FunctionProps { NumArgs = 1, AllowedInText = true },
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
        if (funcName is "\\clap" or "\\llap" or "\\rlap")
        {
            if (parser.Settings.Strict && parser.Mode != TemmlMode.Text)
            {
                throw new ParseError(
                    "{"
                        + funcName
                        + "} can be used only in text mode.\n Try \\math"
                        + funcName.Substring(1),
                    context.Token
                );
            }

            funcName = funcName.Substring(1);
        }
        else
        {
            funcName = funcName.Substring(5);
        }

        return new LapParseNode
        {
            Mode = parser.Mode,
            Alignment = funcName,
            Body = args[0],
        };
    }

    private static MathDomNode MathMLBuilder(LapParseNode group, Style style)
    {
        // mathllap, mathrlap, mathclap
        MathNode? strut = null;
        if (group.Alignment == "llap")
        {
            // We need an invisible strut with the same depth as the group.
            // We can't just read the depth, so we use \vphantom methods.
            var phantomInner = BuildMathML.BuildExpression(
                DefineFunction.OrdArgument(group.Body),
                style
            );
            var phantom = new MathNode("mphantom", phantomInner);
            strut = new MathNode("mpadded", [phantom]);
            strut.SetAttribute("width", "0.1px"); // Don't use 0. WebKit would hide it.
        }

        var inner = BuildMathML.BuildGroup(group.Body, style);
        MathNode node;
        if (group.Alignment == "llap")
        {
            inner.Style["position"] = "absolute";
            inner.Style["right"] = "0";
            inner.Style["bottom"] = "0"; // If we could have read the ink depth, it would go here.
            node = new MathNode("mpadded", [strut!, inner]);
        }
        else
        {
            node = new MathNode("mpadded", [inner]);
        }

        if (group.Alignment == "rlap")
        {
            if (StartsWithGenfrac(group.Body))
            {
                // In Firefox, a <mpadded> squashes the 3/18em padding of a child \frac. Put it back.
                node.SetAttribute("lspace", "0.16667em");
            }
        }
        else
        {
            var offset = group.Alignment == "llap" ? "-1" : "-0.5";
            node.SetAttribute("lspace", offset + "width");
            if (group.Alignment == "llap")
            {
                node.Style["position"] = "relative";
            }
            else
            {
                node.Style["display"] = "flex";
                node.Style["justifyContent"] = "center";
            }
        }

        node.SetAttribute("width", "0.1px"); // Don't use 0. WebKit would hide it.
        return node;
    }

    /// <summary>Maps to the test that group.body.body is not empty and starts with a genfrac.</summary>
    private static bool StartsWithGenfrac(ParseNode body)
    {
        if (body.BodyList is { } list)
        {
            return list.Count > 0 && list[0] is GenfracParseNode;
        }

        // A single node, a string or the rows of an array are never a list that starts with a fraction.
        if (body.BodyNode is not null || body is VerbParseNode or ArrayParseNode)
        {
            return false;
        }

        // Upstream throws a TypeError for a node without a body, as in \rlap{x} without the braces.
        throw new InvalidOperationException(
            "Cannot read properties of undefined (reading 'length')"
        );
    }
}
