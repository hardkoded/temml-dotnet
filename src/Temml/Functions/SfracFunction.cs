// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>\sfrac, a fraction of integers set with a fraction slash. Maps to src/functions/sfrac.js.</summary>
internal static class SfracFunction
{
    private const string UnicodeNumSubs = "₀₁₂₃₄₅₆₇₈₉";

    private const string UnicodeNumSups = "⁰¹²³⁴⁵⁶⁷⁸⁹";

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<SfracParseNode>(
            "sfrac",
            ["\\sfrac"],
            new FunctionProps
            {
                NumArgs = 2,
                AllowedInText = true,
                AllowedInMath = true,
            },
            (context, args, optArgs) =>
            {
                var numerator = Digits(args[0], "Numerator must be an integer.");
                var denominator = Digits(args[1], "Denominator must be an integer.");
                return new SfracParseNode
                {
                    Mode = context.Parser.Mode,
                    Numerator = numerator,
                    Denominator = denominator,
                };
            },
            (group, style) =>
            {
                var numerator = Map(group.Numerator, UnicodeNumSups);
                var denominator = Map(group.Denominator, UnicodeNumSubs);
                // Use a fraction slash.
                var text = new TextNode(numerator + "\x2044" + denominator);
                return new MathNode("mn", [text], ["special-fraction"]);
            }
        );

    // Collects the digits, as the loop over arg.body does.
    private static string Digits(ParseNode arg, string message)
    {
        if (arg.BodyList is { } body)
        {
            var digits = new StringBuilder();
            foreach (var node in body)
            {
                if (node.Type != "textord" || !IsDigit(node.Text))
                {
                    throw new ParseError(message, node);
                }

                digits.Append(node.Text);
            }

            return digits.ToString();
        }

        // The body of an array is a list of rows and that of \verb a string. JavaScript can iterate both,
        // but their items are not nodes. Other bodies are not iterable.
        return arg switch
        {
            ArrayParseNode { Body.Count: 0 } or VerbParseNode { Body.Length: 0 } => string.Empty,
            ArrayParseNode or VerbParseNode => throw new ParseError(message),
            _ => throw new InvalidOperationException(
                "The body of a " + arg.Type + " node is not iterable"
            ),
        };
    }

    // Maps to numRegEx.
    private static bool IsDigit(string? text) =>
        text is { Length: 1 } && text[0] is >= '0' and <= '9';

    private static string Map(string digits, string table) =>
        new(digits.Select(digit => table[digit - '0']).ToArray());
}
