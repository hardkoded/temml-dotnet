// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/relax.js.</summary>
internal static class RelaxFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction(
            "internal",
            ["\\relax"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                AllowedInArgument = true,
            },
            (context, args, optArgs) => new InternalParseNode { Mode = context.Parser.Mode }
        );
}
