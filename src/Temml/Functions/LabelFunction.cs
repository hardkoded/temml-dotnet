// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Maps to src/functions/label.js.</summary>
internal static class LabelFunction
{
    /// <summary>Limits ids to a small character set, for safety. Maps to invalidIdRegEx.</summary>
    internal static Regex InvalidIdRegEx { get; } = JsRegex.Create("[^A-Za-z_0-9-]");

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<LabelParseNode>(
            "label",
            ["\\label"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Raw] },
            (context, args, optArgs) =>
                new LabelParseNode
                {
                    Mode = context.Parser.Mode,
                    String = InvalidIdRegEx.Replace(
                        ParseNodeAsserts.AssertNodeType<RawParseNode>(args[0]).String,
                        string.Empty
                    ),
                },
            MathMLBuilder
        );

    private static MathDomNode MathMLBuilder(LabelParseNode group, Style style)
    {
        // Return a no-width, no-ink element with an HTML id.
        var node = new MathNode("mrow", [], ["tml-label"]);
        if (group.String.Length > 0)
        {
            node.Label = group.String;
        }

        return node;
    }
}
