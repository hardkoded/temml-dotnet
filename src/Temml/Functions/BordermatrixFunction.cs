// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// \bordermatrix from TeXbook pp 177 and 361. The optional argument is from Herbert Voß, Math mode, p 20.
/// Maps to src/functions/bordermatrix.js.
/// </summary>
internal static class BordermatrixFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction(
            "bordermatrix",
            ["\\bordermatrix", "\\matrix"],
            new FunctionProps { NumArgs = 0, NumOptionalArgs = 1 },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;

                // Find out if the author has defined custom delimiters
                string[] delimiters = ["(", ")"]; // default
                if (
                    context.FuncName == "\\bordermatrix"
                    && optArgs[0]?.BodyList is { Count: 1 } body
                    && body[0] is DelimiterParseNode delimiter
                )
                {
                    delimiters = [delimiter.Left, delimiter.Right];
                }

                // consume the opening brace
                parser.ConsumeSpaces();
                parser.Consume();

                // Pass control to the environment handler in array.js.
                var env = BuiltinRegistry.Environments["bordermatrix"];
                var envContext = new EnvironmentContext(
                    parser.Mode,
                    JsString.Slice(context.FuncName, 1),
                    parser,
                    delimiters
                );
                var result = env.Handler(envContext, [], []);
                parser.Expect("}", true);
                return result;
            }
        );
}
