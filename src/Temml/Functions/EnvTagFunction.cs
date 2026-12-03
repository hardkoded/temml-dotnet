// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/envTag.js.</summary>
internal static class EnvTagFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineFunction<EnvTagParseNode>(
            "envTag",
            ["\\env@tag"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Math] },
            (context, args, optArgs) =>
                new EnvTagParseNode { Mode = context.Parser.Mode, Body = args[0] },
            (group, style) => new MathNode("mrow")
        );

        registrar.DefineFunction<NoTagParseNode>(
            "noTag",
            ["\\env@notag"],
            new FunctionProps { NumArgs = 0 },
            (context, args, optArgs) => new NoTagParseNode { Mode = context.Parser.Mode },
            (group, style) => new MathNode("mrow")
        );
    }
}
