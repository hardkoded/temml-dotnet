// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>\class, \id, \style and \data. Maps to src/functions/html.js.</summary>
internal static class HtmlFunction
{
    private static readonly Regex Whitespace = JsRegex.Create("[" + JsRegex.Space + "]+");

    // Upstream writes attribute names into markup unescaped. These characters would end the name, so that
    // the rest of it became another attribute or another element. A browser's setAttribute rejects them.
    private static readonly Regex InvalidAttributeName = JsRegex.Create(@"[\x00-\x20""'/<>]");

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<HtmlParseNode>(
            "html",
            ["\\class", "\\id", "\\style", "\\data"],
            new FunctionProps
            {
                NumArgs = 2,
                ArgTypes = [ArgType.Raw, ArgType.Original],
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
        var value = ParseNodeAsserts.AssertNodeType<RawParseNode>(args[0]).String;
        var body = args[1];

        if (parser.Settings.Strict)
        {
            throw new ParseError(
                "Function \"" + funcName + "\" is disabled in strict mode",
                context.Token
            );
        }

        var trustContext = new TemmlTrustContext(funcName);
        var attributes = new DomPropertyMap();

        switch (funcName)
        {
            case "\\class":
                attributes["class"] = value;
                trustContext.Class = value;
                break;
            case "\\id":
                attributes["id"] = value;
                trustContext.Id = value;
                break;
            case "\\style":
                attributes["style"] = value;
                trustContext.Style = value;
                break;
            case "\\data":
                var data = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var item in value.Split(','))
                {
                    var keyVal = item.Split('=');
                    if (keyVal.Length != 2)
                    {
                        throw new ParseError("Error parsing key-value for \\data");
                    }

                    var name = "data-" + JsString.Trim(keyVal[0]);
                    if (InvalidAttributeName.IsMatch(name))
                    {
                        throw new ParseError("Error parsing key-value for \\data");
                    }

                    var content = JsString.Trim(keyVal[1]);
                    attributes[name] = content;
                    data[name] = content;
                }

                trustContext.Attributes = data;
                break;
            default:
                throw new InvalidOperationException("Unrecognized html command");
        }

        if (!parser.Settings.IsTrusted(trustContext))
        {
            throw new ParseError("Function \"" + funcName + "\" is not trusted", context.Token);
        }

        return new HtmlParseNode
        {
            Mode = parser.Mode,
            Attributes = attributes,
            Body = DefineFunction.OrdArgument(body),
        };
    }

    private static MathDomNode MathMLBuilder(HtmlParseNode group, Style style)
    {
        var element = BuildMathML.BuildExpressionRow(group.Body, style);

        var classes = new List<string>();
        var className = group.Attributes["class"];
        if (!string.IsNullOrEmpty(className))
        {
            classes.AddRange(Whitespace.Split(JsString.Trim(className!)));
        }

        element.Classes = classes;

        foreach (var attribute in group.Attributes)
        {
            if (attribute.Key != "class")
            {
                element.SetAttribute(attribute.Key, attribute.Value);
            }
        }

        return element;
    }
}
