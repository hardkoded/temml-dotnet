// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\smash, with an optional [tb] as in AMS. Maps to src/functions/smash.js.</summary>
internal static class SmashFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<SmashParseNode>(
            "smash",
            ["\\smash"],
            new FunctionProps
            {
                NumArgs = 1,
                NumOptionalArgs = 1,
                AllowedInText = true,
            },
            Handler,
            (group, style) =>
            {
                var node = new MathNode("mpadded", [BuildMathML.BuildGroup(group.Body, style)]);

                if (group.SmashHeight)
                {
                    node.SetAttribute("height", "0px");
                }

                if (group.SmashDepth)
                {
                    node.SetAttribute("depth", "0px");
                }

                return node;
            }
        );

    private static SmashParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var smashHeight = false;
        var smashDepth = false;
        if (optArgs[0] is { } optArg)
        {
            // Optional [tb] argument is engaged.
            // ref: amsmath: \renewcommand{\smash}[1][tb]{%
            //               def\mb@t{\ht}\def\mb@b{\dp}\def\mb@tb{\ht\z@\z@\dp}%
            var tbArg = ParseNodeAsserts.AssertNodeType<OrdGroupParseNode>(optArg);
            foreach (var node in tbArg.Body)
            {
                // TODO: Write an AssertSymbolNode
                var letter = node.Text;
                if (letter == "t")
                {
                    smashHeight = true;
                }
                else if (letter == "b")
                {
                    smashDepth = true;
                }
                else
                {
                    smashHeight = false;
                    smashDepth = false;
                    break;
                }
            }
        }
        else
        {
            smashHeight = true;
            smashDepth = true;
        }

        return new SmashParseNode
        {
            Mode = context.Parser.Mode,
            Body = args[0],
            SmashHeight = smashHeight,
            SmashDepth = smashDepth,
        };
    }
}
