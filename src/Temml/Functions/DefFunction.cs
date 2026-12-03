// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Maps to src/functions/def.js.</summary>
internal static class DefFunction
{
    private static readonly Dictionary<string, string> GlobalMap = new(StringComparer.Ordinal)
    {
        ["\\global"] = "\\global",
        ["\\long"] = "\\\\globallong",
        ["\\\\globallong"] = "\\\\globallong",
        ["\\def"] = "\\gdef",
        ["\\gdef"] = "\\gdef",
        ["\\edef"] = "\\xdef",
        ["\\xdef"] = "\\xdef",
        ["\\let"] = "\\\\globallet",
        ["\\futurelet"] = "\\\\globalfuture",
    };

    private static readonly Regex NotControlSequenceRegEx = JsRegex.Create(
        @"^(?:[\\{}$&#^_]|EOF)\z"
    );

    private static readonly Regex ParameterNumberRegEx = JsRegex.Create(@"^[1-9]\z");

    private static readonly Regex ArgumentCountRegEx = JsRegex.Create(@"^[0-9]\z");

    internal static void Register(BuiltinRegistrar registrar)
    {
        // <assignment> -> <non-macro assignment>|<macro assignment>
        // <non-macro assignment> -> <simple assignment>|\global<non-macro assignment>
        // <macro assignment> -> <definition>|<prefix><macro assignment>
        // <prefix> -> \global|\long|\outer
        registrar.DefineFunction(
            "internal",
            [
                "\\global",
                "\\long",
                "\\\\globallong", // can't be entered directly
            ],
            new FunctionProps { NumArgs = 0, AllowedInText = true },
            Prefix
        );

        // Basic support for macro definitions: \def, \gdef, \edef, \xdef
        // <definition> -> <def><control sequence><definition text>
        // <def> -> \def|\gdef|\edef|\xdef
        // <definition text> -> <parameter text><left brace><balanced text><right brace>
        registrar.DefineFunction(
            "internal",
            ["\\def", "\\gdef", "\\edef", "\\xdef"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                Primitive = true,
            },
            Def
        );

        // <simple assignment> -> <let assignment>
        // <let assignment> -> \futurelet<control sequence><token><token>
        //     | \let<control sequence><equals><one optional space><token>
        // <equals> -> <optional spaces>|<optional spaces>=
        registrar.DefineFunction(
            "internal",
            [
                "\\let",
                "\\\\globallet", // can't be entered directly
            ],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                Primitive = true,
            },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                var name = CheckControlSequence(parser.Gullet.PopToken());
                parser.Gullet.ConsumeSpaces();
                var tok = GetRhs(parser);
                LetCommand(parser, name, tok, context.FuncName == "\\\\globallet");
                return new InternalParseNode { Mode = parser.Mode };
            }
        );

        // ref: https://www.tug.org/TUGboat/tb09-3/tb22bechtolsheim.pdf
        registrar.DefineFunction(
            "internal",
            [
                "\\futurelet",
                "\\\\globalfuture", // can't be entered directly
            ],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                Primitive = true,
            },
            (context, args, optArgs) =>
            {
                var parser = context.Parser;
                var name = CheckControlSequence(parser.Gullet.PopToken());
                var middle = parser.Gullet.PopToken();
                var tok = parser.Gullet.PopToken();
                LetCommand(parser, name, tok, context.FuncName == "\\\\globalfuture");
                parser.Gullet.PushToken(tok);
                parser.Gullet.PushToken(middle);
                return new InternalParseNode { Mode = parser.Mode };
            }
        );

        registrar.DefineFunction(
            "internal",
            ["\\newcommand", "\\renewcommand", "\\providecommand"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                Primitive = true,
            },
            NewCommand
        );
    }

    private static string CheckControlSequence(TemmlToken tok)
    {
        var name = tok.Text;
        if (NotControlSequenceRegEx.IsMatch(name))
        {
            throw new ParseError("Expected a control sequence", tok);
        }

        return name;
    }

    private static TemmlToken GetRhs(Parser parser)
    {
        var tok = parser.Gullet.PopToken();
        if (tok.Text == "=")
        {
            // consume optional equals
            tok = parser.Gullet.PopToken();
            if (tok.Text == " ")
            {
                // consume one optional space
                tok = parser.Gullet.PopToken();
            }
        }

        return tok;
    }

    private static void LetCommand(Parser parser, string name, TemmlToken tok, bool global)
    {
        var macro = parser.Gullet.Macros.Get(tok.Text);
        if (macro is null)
        {
            // don't expand it later even if a macro with the same name is defined
            // e.g., \let\foo=\frac \def\frac{\relax} \frac12
            tok.NoExpand = true;
            macro = new TemmlMacro(
                new TemmlMacroExpansion([tok])
                {
                    // reproduce the same behavior in expansion
                    Unexpandable = !parser.Gullet.IsExpandable(tok.Text),
                }
            );
        }

        parser.Gullet.Macros.Set(name, macro, global);
    }

    private static ParseNode Prefix(FunctionContext context, ParseNode[] args, ParseNode?[] optArgs)
    {
        var parser = context.Parser;
        parser.ConsumeSpaces();
        var token = parser.Fetch();
        if (GlobalMap.TryGetValue(token.Text, out var global))
        {
            // Temml doesn't have \par, so ignore \long
            if (context.FuncName is "\\global" or "\\\\globallong")
            {
                token.Text = global;
            }

            return ParseNodeAsserts.AssertNodeType<InternalParseNode>(parser.ParseFunction());
        }

        throw new ParseError("Invalid token after macro prefix", token);
    }

    private static ParseNode Def(FunctionContext context, ParseNode[] args, ParseNode?[] optArgs)
    {
        var parser = context.Parser;
        var funcName = context.FuncName;
        var tok = parser.Gullet.PopToken();
        var name = CheckControlSequence(tok);

        var numArgs = 0;
        TemmlToken? insert = null;
        var delimiters = new List<List<string>> { new() };

        // <parameter text> contains no braces
        while (parser.Gullet.Future().Text != "{")
        {
            tok = parser.Gullet.PopToken();
            if (tok.Text == "#")
            {
                // If the very last character of the <parameter text> is #, so that
                // this # is immediately followed by {, TeX will behave as if the {
                // had been inserted at the right end of both the parameter text
                // and the replacement text.
                if (parser.Gullet.Future().Text == "{")
                {
                    insert = parser.Gullet.Future();
                    delimiters[numArgs].Add("{");
                    break;
                }

                // A parameter, the first appearance of # must be followed by 1,
                // the next by 2, and so on; up to nine #'s are allowed
                tok = parser.Gullet.PopToken();
                if (!ParameterNumberRegEx.IsMatch(tok.Text))
                {
                    throw new ParseError("Invalid argument number \"" + tok.Text + "\"");
                }

                if (tok.Text[0] - '0' != numArgs + 1)
                {
                    throw new ParseError("Argument number \"" + tok.Text + "\" out of order");
                }

                numArgs++;
                delimiters.Add([]);
            }
            else if (tok.Text == "EOF")
            {
                throw new ParseError("Expected a macro definition");
            }
            else
            {
                delimiters[numArgs].Add(tok.Text);
            }
        }

        // replacement text, enclosed in '{' and '}' and properly nested
        var tokens = parser.Gullet.ConsumeArg().Tokens;
        if (insert is not null)
        {
            tokens.Insert(0, insert);
        }

        if (funcName is "\\edef" or "\\xdef")
        {
            tokens = parser.Gullet.ExpandTokens(tokens);
            if (tokens.Count > parser.Gullet.Settings.MaxExpand)
            {
                throw new ParseError("Too many expansions in an " + funcName);
            }

            tokens.Reverse(); // to fit in with stack order
        }

        // Final arg is the expansion of the macro
        parser.Gullet.Macros.Set(
            name,
            new TemmlMacro(new TemmlMacroExpansion(tokens, numArgs) { Delimiters = delimiters }),
            funcName == GlobalMap[funcName]
        );
        return new InternalParseNode { Mode = parser.Mode };
    }

    private static ParseNode NewCommand(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var parser = context.Parser;
        var funcName = context.FuncName;
        string name;
        var tok = parser.Gullet.PopToken();
        if (tok.Text == "{")
        {
            name = CheckControlSequence(parser.Gullet.PopToken());
            parser.Gullet.PopToken();
        }
        else
        {
            name = CheckControlSequence(tok);
        }

        var exists = parser.Gullet.IsDefined(name);
        if (exists && funcName == "\\newcommand")
        {
            throw new ParseError(
                "\\newcommand{" + name + "} attempting to redefine " + name + "; use \\renewcommand"
            );
        }

        if (!exists && funcName == "\\renewcommand")
        {
            throw new ParseError(
                "\\renewcommand{"
                    + name
                    + "} when command "
                    + name
                    + " does not yet exist; use \\newcommand"
            );
        }

        var numArgs = 0;
        if (parser.Gullet.Future().Text == "[")
        {
            parser.Gullet.PopToken();
            var count = parser.Gullet.PopToken();
            if (!ArgumentCountRegEx.IsMatch(count.Text))
            {
                throw new ParseError("Invalid number of arguments: \"" + count.Text + "\"");
            }

            numArgs = count.Text[0] - '0';
            var close = parser.Gullet.PopToken();
            if (close.Text != "]")
            {
                throw new ParseError("Invalid argument \"" + close.Text + "\"");
            }
        }

        // replacement text, enclosed in '{' and '}' and properly nested
        var tokens = parser.Gullet.ConsumeArg().Tokens;

        if (!(funcName == "\\providecommand" && parser.Gullet.Macros.Has(name)))
        {
            // Ignore \providecommand
            parser.Gullet.Macros.Set(
                name,
                new TemmlMacro(new TemmlMacroExpansion(tokens, numArgs))
            );
        }

        return new InternalParseNode { Mode = parser.Mode };
    }
}
