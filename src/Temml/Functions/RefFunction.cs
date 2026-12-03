// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\ref and \eqref. Maps to src/functions/ref.js.</summary>
internal static class RefFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<RefParseNode>(
            "ref",
            ["\\ref", "\\eqref"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Raw] },
            (context, args, optArgs) =>
                new RefParseNode
                {
                    Mode = context.Parser.Mode,
                    FuncName = context.FuncName,
                    String = LabelFunction.InvalidIdRegEx.Replace(
                        ParseNodeAsserts.AssertNodeType<RawParseNode>(args[0]).String,
                        string.Empty
                    ),
                },
            (group, style) =>
            {
                // Create an empty <a> node. Set a class and an href attribute.
                // The post-processor will populate with the target's tag or equation number.
                List<string> classes =
                    group.FuncName == "\\ref" ? ["tml-ref"] : ["tml-ref", "tml-eqref"];
                return new AnchorNode("#" + group.String, classes);
            }
        );
}
