// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\reflectbox. Maps to src/functions/reflect.js.</summary>
internal static class ReflectFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<ReflectParseNode>(
            "reflect",
            ["\\reflectbox"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Hbox],
                AllowedInText = true,
            },
            (context, args, optArgs) =>
                new ReflectParseNode { Mode = context.Parser.Mode, Body = args[0] },
            (group, style) =>
            {
                var node = BuildMathML.BuildGroup(group.Body, style);
                node.Style["transform"] = "scaleX(-1)";
                return node;
            }
        );
}
