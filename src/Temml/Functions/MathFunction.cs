// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/math.js.</summary>
internal static class MathFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        // Switching from text mode back to math mode
        registrar.DefineFunction(
            "ordgroup",
            ["\\(", "$"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                AllowedInMath = false,
            },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                var outerMode = parser.Mode;
                parser.SwitchMode(TemmlMode.Math);
                var close = context.FuncName == "\\(" ? "\\)" : "$";
                var body = parser.ParseExpression(false, close);
                parser.Expect(close);
                parser.SwitchMode(outerMode);
                return new OrdGroupParseNode { Mode = parser.Mode, Body = body };
            }
        );

        // Check for extra closing math delimiters
        registrar.DefineFunction(
            "text", // Doesn't matter what this is.
            ["\\)", "\\]"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                AllowedInMath = false,
            },
            (context, args, optArgs) => throw new ParseError("Mismatched " + context.FuncName)
        );
    }
}
