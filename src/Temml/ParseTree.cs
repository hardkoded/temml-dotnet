// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Parses an expression using a parser. Maps to src/parseTree.js.</summary>
internal static class ParseTree
{
    internal static List<ParseNode> Parse(string toParse, Settings settings)
    {
        if (toParse is null)
        {
            throw new ArgumentNullException(
                nameof(toParse),
                "Temml can only parse string typed expression"
            );
        }

        List<ParseNode> tree;
        Parser parser;
        try
        {
            parser = NewParser(toParse, settings);
            tree = parser.Parse();
        }
        catch (ParseError error) when (error.Message == " Unmatched delimiter")
        {
            // Abandon the attempt to wrap delimiter pairs in an <mrow>.
            // Try again, and put each delimiter into an <mo> element.
            settings.WrapDelimiterPairs = false;
            parser = NewParser(toParse, settings);
            tree = parser.Parse();
        }

        // LaTeX ignores a \tag placed outside an AMS environment.
        if (!(tree.Count > 0 && tree[0] is ArrayParseNode { AddEqnNum: true }))
        {
            // If the input used \tag, it will set the \df@tag macro to the tag.
            // In this case, we separately parse the tag and wrap the tree.
            if (parser.Gullet.Macros.Get("\\df@tag") is { IsTruthy: true })
            {
                if (!settings.DisplayMode)
                {
                    throw new ParseError("\\tag works only in display mode");
                }

                parser.Gullet.Feed("\\df@tag");
                tree =
                [
                    new TagParseNode
                    {
                        Mode = TemmlMode.Text,
                        Body = tree,
                        Tag = parser.Parse(),
                    },
                ];
            }
        }

        return tree;
    }

    private static Parser NewParser(string toParse, Settings settings)
    {
        var parser = new Parser(toParse, settings);
        // Blank out any \df@tag to avoid spurious "Duplicate \tag" errors
        parser.Gullet.Macros.Current.Remove("\\df@tag");
        return parser;
    }
}
