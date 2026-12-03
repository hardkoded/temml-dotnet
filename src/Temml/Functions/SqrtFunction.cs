// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\sqrt. Maps to src/functions/sqrt.js.</summary>
internal static class SqrtFunction
{
    // Letters that are x-height w/o a descender.
    private static readonly HashSet<string> XHeights = new(StringComparer.Ordinal)
    {
        "a",
        "c",
        "e",
        "ı",
        "m",
        "n",
        "o",
        "r",
        "s",
        "u",
        "v",
        "w",
        "x",
        "z",
        "α",
        "ε",
        "ι",
        "κ",
        "ν",
        "ο",
        "π",
        "σ",
        "τ",
        "υ",
        "ω",
        "\\alpha",
        "\\epsilon",
        "\\iota",
        "\\kappa",
        "\\nu",
        "\\omega",
        "\\pi",
        "\\tau",
    };

    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<SqrtParseNode>(
            "sqrt",
            ["\\sqrt"],
            new FunctionProps { NumArgs = 1, NumOptionalArgs = 1 },
            (context, args, optArgs) =>
            {
                var body = args[0];
                // Check if the body consists entirely of an x-height letter.
                // TODO: Remove this check after Chromium is fixed.
                if (
                    body.BodyList is { Count: 1 } list
                    && list[0].Text is { } text
                    && XHeights.Contains(text)
                )
                {
                    // Chromium does not put enough space above an x-height letter.
                    // Insert a strut.
                    list.Add(
                        new RuleParseNode
                        {
                            Mode = TemmlMode.Math,
                            Shift = null,
                            Width = new Measurement(0, "pt"),
                            Height = new Measurement(0.5, "em"),
                        }
                    );
                }

                return new SqrtParseNode
                {
                    Mode = context.Parser.Mode,
                    Body = body,
                    Index = optArgs[0],
                };
            },
            (group, style) =>
                group.Index is null
                    ? new MathNode("msqrt", [BuildMathML.BuildGroup(group.Body, style)])
                    : new MathNode(
                        "mroot",
                        [
                            BuildMathML.BuildGroup(group.Body, style),
                            BuildMathML.BuildGroup(group.Index, style.IncrementLevel()),
                        ]
                    )
        );
}
