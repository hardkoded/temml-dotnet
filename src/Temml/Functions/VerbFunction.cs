// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\verb. Maps to src/functions/verb.js.</summary>
internal static class VerbFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<VerbParseNode>(
            "verb",
            ["\\verb"],
            new FunctionProps { NumArgs = 0, AllowedInText = true },
            // \verb and \verb* are dealt with directly in Parser.cs. If we end up here, it's because of a
            // failure to match the two delimiters in the regex in Lexer.cs. LaTeX raises the following
            // error when \verb is terminated by end of line (or file).
            (context, args, optArgs) =>
                throw new ParseError("\\verb ended by end of line instead of matching delimiter"),
            (group, style) =>
            {
                var text = new TextNode(MakeVerb(group));
                var node = new MathNode("mtext", [text]);
                node.SetAttribute("mathvariant", "monospace");
                return node;
            }
        );

    // Converts a verb group into the body string. \verb* replaces each space with an open box and \verb
    // with a no-break space. Maps to makeVerb.
    private static string MakeVerb(VerbParseNode group) =>
        group.Body.Replace(' ', group.Star ? '\x2423' : '\xA0');
}
