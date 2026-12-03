// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>\includegraphics. Maps to src/functions/includegraphics.js.</summary>
internal static class IncludeGraphicsFunction
{
    private static readonly Regex UnitlessSize = JsRegex.Create(
        @"^[-+]? *([0-9]+(\.[0-9]*)?|\.[0-9]+)\z"
    );

    private static readonly Regex Size = JsRegex.Create(
        @"([-+]?) *([0-9]+(?:\.[0-9]*)?|\.[0-9]+) *([a-z]{2})"
    );

    // Everything up to the last path separator. A JavaScript dot does not match a line terminator.
    private static readonly Regex Directory = JsRegex.Create(@"^[^\n\r\u2028\u2029]*[\\/]");

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<IncludeGraphicsParseNode>(
            "includegraphics",
            ["\\includegraphics"],
            new FunctionProps
            {
                NumArgs = 1,
                NumOptionalArgs = 1,
                ArgTypes = [ArgType.Raw, ArgType.Url],
                AllowedInText = false,
            },
            Handler,
            MathMLBuilder
        );

    private static Measurement SizeData(string str)
    {
        if (UnitlessSize.IsMatch(str))
        {
            // str is a number with no unit specified.
            // default unit is bp, per graphix package.
            return new Measurement(JsNumber.Parse(str), "bp");
        }

        var match = Size.Match(str);
        if (!match.Success)
        {
            throw new ParseError("Invalid size: '" + str + "' in \\includegraphics");
        }

        var data = new Measurement(
            JsNumber.Parse(match.Groups[1].Value + match.Groups[2].Value), // sign + magnitude
            match.Groups[3].Value
        );
        if (!Units.ValidUnit(data))
        {
            throw new ParseError("Invalid unit: '" + data.Unit + "' in \\includegraphics.");
        }

        return data;
    }

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var width = new Measurement(0, "em");
        var height = new Measurement(0.9, "em"); // sorta character sized.
        var totalheight = new Measurement(0, "em");
        var alt = string.Empty;

        if (optArgs[0] is { } optArg)
        {
            var attributeStr = ParseNodeAsserts.AssertNodeType<RawParseNode>(optArg).String;

            // Parser.js does not parse key/value pairs. We get a string.
            foreach (var attribute in attributeStr.Split(','))
            {
                var keyVal = attribute.Split('=');
                if (keyVal.Length != 2)
                {
                    continue;
                }

                var str = JsString.Trim(keyVal[1]);
                switch (JsString.Trim(keyVal[0]))
                {
                    case "alt":
                        alt = str;
                        break;
                    case "width":
                        width = SizeData(str);
                        break;
                    case "height":
                        height = SizeData(str);
                        break;
                    case "totalheight":
                        totalheight = SizeData(str);
                        break;
                    default:
                        throw new ParseError(
                            "Invalid key: '" + keyVal[0] + "' in \\includegraphics."
                        );
                }
            }
        }

        var src = ParseNodeAsserts.AssertNodeType<UrlParseNode>(args[0]).Url;

        if (alt.Length == 0)
        {
            // No alt given. Use the file name. Strip away the path.
            alt = Directory.Replace(src, string.Empty, 1);
            alt = JsString.Slice(alt, 0, Math.Max(alt.LastIndexOf('.'), 0));
        }

        if (
            !context.Parser.Settings.IsTrusted(
                new TemmlTrustContext("\\includegraphics") { Url = src }
            )
        )
        {
            throw new ParseError("Function \"\\includegraphics\" is not trusted", context.Token);
        }

        return new IncludeGraphicsParseNode
        {
            Mode = context.Parser.Mode,
            Alt = alt,
            Width = width,
            Height = height,
            Totalheight = totalheight,
            Src = src,
        };
    }

    private static MathDomNode MathMLBuilder(IncludeGraphicsParseNode group, Style style)
    {
        var height = Units.CalculateSize(group.Height, style);
        var depth = new Measurement(0, "em");

        if (
            group.Totalheight.Number > 0
            && group.Totalheight.Unit == height.Unit
            && group.Totalheight.Number > height.Number
        )
        {
            depth.Number = group.Totalheight.Number - height.Number;
            depth.Unit = height.Unit;
        }

        var width = group.Width.Number > 0 ? Units.CalculateSize(group.Width, style) : null;

        var graphicStyle = new DomPropertyMap
        {
            ["height"] = JsNumber.ToString(height.Number + depth.Number) + "em",
        };
        if (width is not null && width.Number > 0)
        {
            graphicStyle["width"] = width.ToString();
        }

        if (depth.Number > 0)
        {
            graphicStyle["verticalAlign"] = JsNumber.ToString(-depth.Number) + depth.Unit;
        }

        var node = new Img(group.Src, group.Alt, graphicStyle);
        return new MathNode("mtext", [node]);
    }
}
