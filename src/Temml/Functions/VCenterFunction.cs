// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\vcenter: vertically centers the argument on the math axis. Maps to src/functions/vcenter.js.</summary>
internal static class VCenterFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<VCenterParseNode>(
            "vcenter",
            ["\\vcenter"],
            new FunctionProps
            {
                NumArgs = 1,
                ArgTypes = [ArgType.Original],
                AllowedInText = false,
            },
            (context, args, optArgs) =>
                new VCenterParseNode { Mode = context.Parser.Mode, Body = args[0] },
            (group, style) =>
            {
                // Use a math table to create vertically centered content.
                var mtd = new MathNode("mtd", [BuildMathML.BuildGroup(group.Body, style)]);
                mtd.Style["padding"] = "0";
                var mtr = new MathNode("mtr", [mtd]);
                return new MathNode("mtable", [mtr]);
            }
        );
}
