// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// Parses a TeX expression into parse nodes. The main functions call each other and consume tokens from the
/// gullet. Maps to src/Parser.js.
/// </summary>
internal sealed class Parser
{
    // Counts nested ParseExpression and ParseFunction calls. RecursionGuard also watches the real stack.
    private const int MaxDepth = 3000;

    // Maps to `precomposedPrimes` in Parser.js.
    private static readonly string[] PrecomposedPrimes = ["\\dprime", "\\trprime", "\\qprime"];

    private static readonly HashSet<string> BinLeftCancellers = new(StringComparer.Ordinal)
    {
        "bin",
        "op",
        "open",
        "punct",
        "rel",
    };

    private static readonly HashSet<string> EndOfExpression = new(StringComparer.Ordinal)
    {
        "}",
        "\\endgroup",
        "\\end",
        "\\right",
        "\\endtoggle",
        "&",
    };

    private static readonly Regex SizeRegEx = JsRegex.Create(
        @"([-+]?) *([0-9]+(?:\.[0-9]*)?|\.[0-9]+) *([a-z]{2})"
    );

    private static readonly Regex SizeGroupRegEx = JsRegex.Create(
        @"^[-+]? *(?:\z|[0-9]+|[0-9]+\.[0-9]*|\.[0-9]*) *[a-z]{0,2} *\z"
    );

    private static readonly Regex TextRegEx = JsRegex.Create(@"\G *\\text");

    private static readonly Regex VerbRegEx = JsRegex.Create(@"^\\verb[^a-zA-Z]");

    private int _depth;

    internal Parser(string input, Settings settings, bool isPreamble = false)
    {
        // Start in math mode
        Mode = TemmlMode.Math;
        // Create a new macro expander (gullet) and (indirectly via that) also a new lexer (mouth)
        Gullet = new MacroExpander(input, settings, Mode);
        Settings = settings;
        IsPreamble = isPreamble;
    }

    internal TemmlMode Mode { get; private set; }

    internal MacroExpander Gullet { get; }

    internal Settings Settings { get; }

    internal bool IsPreamble { get; }

    /// <summary>The count of open \left commands, for \middle errors.</summary>
    internal int LeftrightDepth { get; set; }

    /// <summary>The type of the previous atom, or its family for an atom.</summary>
    internal string PrevAtomType { get; set; } = string.Empty;

    /// <summary>The lookahead token, or null.</summary>
    internal TemmlToken? NextToken { get; set; }

    /// <summary>Checks that the next token has the text, and by default consumes it.</summary>
    internal void Expect(string text, bool consume = true)
    {
        if (Fetch().Text != text)
        {
            throw new ParseError("Expected '" + text + "', got '" + Fetch().Text + "'", Fetch());
        }

        if (consume)
        {
            Consume();
        }
    }

    /// <summary>Discards the current lookahead token.</summary>
    internal void Consume() => NextToken = null;

    /// <summary>The current lookahead token, fetching one if needed.</summary>
    internal TemmlToken Fetch() => NextToken ??= Gullet.ExpandNextToken();

    internal void SwitchMode(TemmlMode newMode)
    {
        Mode = newMode;
        Gullet.SwitchMode(newMode);
    }

    /// <summary>Parses the entire input. Maps to parse.</summary>
    internal List<ParseNode> Parse()
    {
        var parse = ParseDocument();

        // The only local macro that we want to save is from \tag.
        var tag = Gullet.Macros.Get("\\df@tag");

        // End the group namespace for the expression
        Gullet.EndGroup();

        if (tag is { IsTruthy: true })
        {
            Gullet.Macros.Current["\\df@tag"] = tag;
        }

        return parse;
    }

    /// <summary>Parses a preamble and returns the macros it defines. Maps to parse with isPreamble.</summary>
    internal TemmlMacroDictionary ParsePreamble()
    {
        ParseDocument();
        var macros = new TemmlMacroDictionary();
        foreach (var entry in Gullet.Macros.Current)
        {
            macros[entry.Key] = entry.Value;
        }

        Gullet.EndGroup();
        return macros;
    }

    /// <summary>
    /// Fully parse a separate sequence of tokens as a separate job. The tokens are in reverse order.
    /// </summary>
    internal List<ParseNode> Subparse(IReadOnlyList<TemmlToken> tokens)
    {
        // Save the next token from the current job.
        var oldToken = NextToken;
        Consume();

        // Run the new job, terminating it with an excess '}'
        Gullet.PushToken(new TemmlToken("}"));
        Gullet.PushTokens(tokens);
        var parse = ParseExpression(false);
        Expect("}");

        // Restore the next token from the current job.
        NextToken = oldToken;

        return parse;
    }

    /// <summary>Parses an expression, which is a list of atoms.</summary>
    /// <param name="breakOnInfix">Stop at infix functions.</param>
    /// <param name="breakOnTokenText">The text of the token that ends the expression, or null.</param>
    /// <param name="breakOnMiddle">Also stop before \middle, for implicit groups.</param>
    internal List<ParseNode> ParseExpression(
        bool breakOnInfix,
        string? breakOnTokenText = null,
        bool breakOnMiddle = false
    )
    {
        RecursionGuard.Check(_depth, MaxDepth);
        _depth++;
        try
        {
            var body = new List<ParseNode>();
            PrevAtomType = string.Empty;
            while (true)
            {
                // Ignore spaces in math mode
                if (Mode == TemmlMode.Math)
                {
                    ConsumeSpaces();
                }

                var lex = Fetch();
                if (EndOfExpression.Contains(lex.Text))
                {
                    break;
                }

                if (!string.IsNullOrEmpty(breakOnTokenText) && lex.Text == breakOnTokenText)
                {
                    break;
                }

                if (breakOnMiddle && lex.Text == "\\middle")
                {
                    break;
                }

                if (
                    breakOnInfix
                    && BuiltinRegistry.Functions.TryGetValue(lex.Text, out var function)
                    && function.Infix
                )
                {
                    break;
                }

                var atom = ParseAtom(breakOnTokenText);
                if (atom is null)
                {
                    break;
                }

                if (atom is InternalParseNode)
                {
                    // Internal nodes do not appear in parse tree
                    continue;
                }

                body.Add(atom);
                // Keep a record of the atom type, so that op.js can set correct spacing.
                // For x^2, \lim_x, etc., spacing depends on the base, not the scripts.
                var node = atom is SupSubParseNode { Base: not null } supSub ? supSub.Base : atom;
                PrevAtomType = node is AtomParseNode atomNode ? atomNode.Family : node.Type;
            }

            if (Mode == TemmlMode.Text)
            {
                FormLigatures(body);
            }

            return HandleInfixNodes(body);
        }
        finally
        {
            _depth--;
        }
    }

    /// <summary>Parses a function, including its arguments, or returns null.</summary>
    /// <param name="breakOnTokenText">Passed to the handler.</param>
    /// <param name="name">Describes the context, for errors.</param>
    internal ParseNode? ParseFunction(string? breakOnTokenText = null, string? name = null)
    {
        var token = Fetch();
        var func = token.Text;
        if (!BuiltinRegistry.Functions.TryGetValue(func, out var funcData))
        {
            return null;
        }

        Consume(); // consume command token

        if (!string.IsNullOrEmpty(name) && name != "atom" && !funcData.AllowedInArgument)
        {
            throw new ParseError("Got function '" + func + "' with no arguments as " + name, token);
        }

        if (Mode == TemmlMode.Text && !funcData.AllowedInText)
        {
            throw new ParseError("Can't use function '" + func + "' in text mode", token);
        }

        if (Mode == TemmlMode.Math && !funcData.AllowedInMath)
        {
            throw new ParseError("Can't use function '" + func + "' in math mode", token);
        }

        RecursionGuard.Check(_depth, MaxDepth);
        _depth++;
        try
        {
            var prevAtomType = PrevAtomType;
            var (args, optArgs) = ParseArguments(func, funcData);
            PrevAtomType = prevAtomType;
            return CallFunction(func, args, optArgs, token, breakOnTokenText);
        }
        finally
        {
            _depth--;
        }
    }

    /// <summary>Calls a function handler. Missing arguments are passed as null.</summary>
    internal ParseNode CallFunction(
        string name,
        ParseNode[] args,
        ParseNode?[] optArgs,
        TemmlToken? token = null,
        string? breakOnTokenText = null
    )
    {
        if (!BuiltinRegistry.Functions.TryGetValue(name, out var func))
        {
            throw new ParseError("No function handler for " + name);
        }

        if (args.Length < func.NumArgs)
        {
            Array.Resize(ref args, func.NumArgs);
        }

        if (optArgs.Length < func.NumOptionalArgs)
        {
            Array.Resize(ref optArgs, func.NumOptionalArgs);
        }

        return func.Handler(
            new FunctionContext(name, this, token, breakOnTokenText),
            args,
            optArgs
        );
    }

    /// <summary>Parses the arguments of a function or environment.</summary>
    /// <param name="func">"\name" or "\begin{name}".</param>
    /// <param name="funcData">The definition.</param>
    internal (ParseNode[] Args, ParseNode?[] OptArgs) ParseArguments(
        string func,
        ArgumentSpec funcData
    )
    {
        var totalArgs = funcData.NumArgs + funcData.NumOptionalArgs;
        if (totalArgs == 0)
        {
            return ([], []);
        }

        var args = new List<ParseNode>();
        var optArgs = new List<ParseNode?>();

        for (var i = 0; i < totalArgs; i++)
        {
            var argType =
                funcData.ArgTypes is { } argTypes && i < argTypes.Length ? argTypes[i] : null;
            var isOptional = i < funcData.NumOptionalArgs;

            if (
                (funcData.Primitive && argType is null)
                // \sqrt expands into primitive if optional argument doesn't exist
                || (funcData.Type == "sqrt" && i == 1 && optArgs[0] is null)
            )
            {
                argType = ArgType.Primitive;
            }

            var arg = ParseGroupOfType("argument to '" + func + "'", argType, isOptional);
            if (isOptional)
            {
                optArgs.Add(arg);
            }
            else if (arg is not null)
            {
                args.Add(arg);
            }
            else
            {
                // should be unreachable
                throw new ParseError("Null argument, please report this as a bug");
            }
        }

        return (args.ToArray(), optArgs.ToArray());
    }

    /// <summary>Parses an argument of the given type.</summary>
    internal ParseNode? ParseGroupOfType(string name, ArgType? type, bool optional)
    {
        switch (type)
        {
            case ArgType.Size:
                return ParseSizeGroup(optional);
            case ArgType.Url:
                return ParseUrlGroup(optional);
            case ArgType.Math:
                return ParseArgumentGroup(optional, TemmlMode.Math);
            case ArgType.Text:
                return ParseArgumentGroup(optional, TemmlMode.Text);
            case ArgType.Hbox:
            {
                // hbox argument type wraps the argument in the equivalent of
                // \hbox, which is like \text but switching to \textstyle size.
                var hbox = ParseArgumentGroup(optional, TemmlMode.Text);
                return hbox is null
                    ? null
                    : new StylingParseNode
                    {
                        Mode = hbox.Mode,
                        Body = [hbox],
                        ScriptLevel = "text", // simulate \textstyle
                    };
            }

            case ArgType.Raw:
                var token = ParseStringGroup("raw", optional);
                return token is null
                    ? null
                    : new RawParseNode { Mode = TemmlMode.Text, String = token.Text };
            case ArgType.Primitive:
                if (optional)
                {
                    throw new ParseError("A primitive argument cannot be optional");
                }

                return ParseGroup(name)
                    ?? throw new ParseError("Expected group as " + name, Fetch());
            default:
                return ParseArgumentGroup(optional);
        }
    }

    /// <summary>Discard any space tokens.</summary>
    internal void ConsumeSpaces()
    {
        while (true)
        {
            var ch = Fetch().Text;
            // \uFE0E is the Unicode variation selector to suppress emoji. Ignore it.
            if (ch is " " or "\u00A0" or "\uFE0E")
            {
                Consume();
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>
    /// Parses a group, returning the string formed by the brace-enclosed tokens plus position information.
    /// </summary>
    internal TemmlToken? ParseStringGroup(string modeName, bool optional)
    {
        _ = modeName;
        var argToken = Gullet.ScanArgument(optional);
        if (argToken is null)
        {
            return null;
        }

        var str = new System.Text.StringBuilder();
        TemmlToken nextToken;
        while ((nextToken = Fetch()).Text != "EOF")
        {
            str.Append(nextToken.Text);
            Consume();
        }

        Consume(); // consume the end of the argument
        argToken.Text = str.ToString();
        return argToken;
    }

    /// <summary>The longest sequence of tokens whose concatenated text matches the regex.</summary>
    internal TemmlToken ParseRegexGroup(Regex regex, string modeName)
    {
        var firstToken = Fetch();
        var lastToken = firstToken;
        var str = string.Empty;
        TemmlToken nextToken;
        while ((nextToken = Fetch()).Text != "EOF" && regex.IsMatch(str + nextToken.Text))
        {
            lastToken = nextToken;
            str += lastToken.Text;
            Consume();
            if (str.Length > 1000)
            {
                // No size is this long; stopping here keeps hostile input from costing quadratic time.
                break;
            }
        }

        if (str.Length == 0)
        {
            throw new ParseError("Invalid " + modeName + ": '" + firstToken.Text + "'", firstToken);
        }

        return firstToken.Range(lastToken, str);
    }

    /// <summary>Parses a size specification, consisting of magnitude and unit.</summary>
    internal SizeParseNode? ParseSizeGroup(bool optional)
    {
        var isBlank = false;
        // don't expand before parseStringGroup
        Gullet.ConsumeSpaces();
        var res =
            !optional && Gullet.Future().Text != "{"
                ? ParseRegexGroup(SizeGroupRegEx, "size")
                : ParseStringGroup("size", optional);
        if (res is null)
        {
            return null;
        }

        if (!optional && res.Text.Length == 0)
        {
            // This captures the mandatory arguments to \genfrac and \above.
            res.Text = "0pt"; // Enable \above{}
            isBlank = true; // This is here specifically for \genfrac
        }

        var match = SizeRegEx.Match(res.Text);
        if (!match.Success)
        {
            throw new ParseError("Invalid size: '" + res.Text + "'", res);
        }

        var data = new Measurement(
            JsNumber.Parse(match.Groups[1].Value + match.Groups[2].Value),
            match.Groups[3].Value
        );
        if (!Units.ValidUnit(data))
        {
            throw new ParseError("Invalid unit: '" + data.Unit + "'", res);
        }

        return new SizeParseNode
        {
            Mode = Mode,
            Value = data,
            IsBlank = isBlank,
        };
    }

    /// <summary>
    /// Parses a URL, checking escaped letters, and setting the catcode of % as an active character (as in
    /// \hyperref).
    /// </summary>
    internal UrlParseNode? ParseUrlGroup(bool optional)
    {
        Gullet.Lexer.SetCatcode("%", 13); // active character
        Gullet.Lexer.SetCatcode("~", 12); // other character
        var res = ParseStringGroup("url", optional);
        Gullet.Lexer.SetCatcode("%", 14); // comment character
        Gullet.Lexer.SetCatcode("~", 13); // active character
        if (res is null)
        {
            return null;
        }

        // As upstream, only the second replacement has an effect.
        var url = res.Text.Replace("{\u2044}", "/");
        return new UrlParseNode { Mode = Mode, Url = url };
    }

    /// <summary>Parses an argument, switching to the mode if one is given.</summary>
    internal OrdGroupParseNode? ParseArgumentGroup(bool optional, TemmlMode? mode = null)
    {
        var argToken = Gullet.ScanArgument(optional);
        if (argToken is null)
        {
            return null;
        }

        // Every level scans its argument before parsing it, so give up on hopelessly deep input here
        // instead of scanning it again at each of the levels that fit.
        if (Gullet.ScannedDepth > MaxDepth)
        {
            throw new ParseError(RecursionGuard.Message);
        }

        var outerMode = Mode;
        if (mode is { } newMode)
        {
            SwitchMode(newMode);
        }

        Gullet.BeginGroup();
        var expression = ParseExpression(false, "EOF");
        Expect("EOF"); // expect the end of the argument
        Gullet.EndGroup();
        var result = new OrdGroupParseNode
        {
            Mode = Mode,
            Loc = argToken.Loc,
            Body = expression,
        };

        if (mode is not null)
        {
            SwitchMode(outerMode);
        }

        return result;
    }

    /// <summary>
    /// Parses an ordinary group: a single nucleus, an expression in braces, or a function with its
    /// arguments.
    /// </summary>
    /// <param name="name">Describes the context, for errors.</param>
    /// <param name="breakOnTokenText">Passed to a function handler.</param>
    internal ParseNode? ParseGroup(string name, string? breakOnTokenText = null)
    {
        var firstToken = Fetch();
        var text = firstToken.Text;
        if (name == "argument to '\\left'")
        {
            return ParseSymbol();
        }

        // Try to parse an open brace or \begingroup
        if (text is "{" or "\\begingroup" or "\\toggle")
        {
            Consume();
            var groupEnd =
                text == "{" ? "}"
                : text == "\\begingroup" ? "\\endgroup"
                : "\\endtoggle";

            Gullet.BeginGroup();
            // If we get a brace, parse an expression
            var expression = ParseExpression(false, groupEnd);
            var lastToken = Fetch();
            Expect(groupEnd); // Check that we got a matching closing brace
            Gullet.EndGroup();
            var loc = SourceLocation.Range(firstToken, lastToken);
            // A group formed by \begingroup...\endgroup is a semi-simple group, which doesn't affect
            // spacing in math mode.
            var semisimple = text == "\\begingroup";
            return lastToken.Text == "\\endtoggle"
                ? new ToggleParseNode
                {
                    Mode = Mode,
                    Loc = loc,
                    Body = expression,
                    Semisimple = semisimple,
                }
                : new OrdGroupParseNode
                {
                    Mode = Mode,
                    Loc = loc,
                    Body = expression,
                    Semisimple = semisimple,
                };
        }

        // If there exists a function with this name, parse the function.
        // Otherwise, just return a nucleus
        var result = ParseFunction(breakOnTokenText, name) ?? ParseSymbol();
        if (
            result is null
            && text.Length > 0
            && text[0] == '\\'
            && !MacroExpander.ImplicitCommands.Contains(text)
        )
        {
            if (Settings.ThrowOnError)
            {
                throw new ParseError("Unsupported function name: " + text, firstToken);
            }

            // For people getting dynamically rendered math, it's better to show the unsupported command
            // in red rather than panicking for every partially written expression.
            result = FormatUnsupportedCmd(text);
            Consume();
        }

        return result;
    }

    /// <summary>Parses a single symbol, including \verb and combining accents.</summary>
    internal ParseNode? ParseSymbol()
    {
        var nucleus = Fetch();
        var text = nucleus.Text;

        if (VerbRegEx.IsMatch(text))
        {
            Consume();
            var arg = JsString.Slice(text, 5);
            var star = JsString.CharAt(arg, 0) == "*";
            if (star)
            {
                arg = JsString.Slice(arg, 1);
            }

            // Lexer's tokenRegex is constructed to always have matching first/last characters.
            if (arg.Length < 2 || arg[0] != arg[arg.Length - 1])
            {
                throw new ParseError(
                    "\\verb assertion failed --\n                    please report what input caused this bug"
                );
            }

            return new VerbParseNode
            {
                Mode = TemmlMode.Text,
                Body = JsString.Slice(arg, 1, -1),
                Star = star,
            };
        }

        // At this point, we should have a symbol, possibly with accents.
        // First expand any accented base symbol according to unicodeSymbols.
        if (
            text.Length > 0
            && UnicodeSymbols.Table.TryGetValue(text[0], out var decomposed)
            && Mode == TemmlMode.Math
            && Symbols.Get(Mode, text.Substring(0, 1)) is null
        )
        {
            // This behavior is not strict (XeTeX-compatible) in math mode.
            if (Settings.Strict)
            {
                throw new ParseError(
                    "Accented Unicode text character \"" + text[0] + "\" used in math mode",
                    nucleus
                );
            }

            text = decomposed + text.Substring(1);
        }

        // Strip off any combining characters
        string? marks = null;
        if (Mode == TemmlMode.Math)
        {
            var index = Lexer.CombiningDiacriticalMarksEndIndex(text);
            if (index >= 0)
            {
                marks = text.Substring(index);
                text = text.Substring(0, index);
                if (text == "i")
                {
                    text = "\u0131"; // dotless i, in math and text mode
                }
                else if (text == "j")
                {
                    text = "\u0237"; // dotless j, in math and text mode
                }
            }
        }

        // Recognize base symbol
        ParseNode symbol;
        if (Symbols.Get(Mode, text) is { } entry)
        {
            var group = entry.Group;
            if (
                group == "bin"
                && (BinLeftCancellers.Contains(PrevAtomType) || PrevAtomType.Length == 0)
            )
            {
                // Change from a binary operator to a unary (prefix) operator
                group = "open";
            }

            var loc = SourceLocation.Range(nucleus);
            if (Symbols.Atoms.Contains(group))
            {
                var atom = new AtomParseNode
                {
                    Mode = Mode,
                    Family = group,
                    Loc = loc,
                    Text = text,
                };
                if (
                    group is "rel" or "bin"
                    && PrevAtomType == "text"
                    && TextRegEx.IsMatch(
                        loc!.Lexer.Input,
                        Math.Min(loc.End, loc.Lexer.Input.Length)
                    )
                )
                {
                    atom.NeedsSpacing = true; // Fix a MathML bug.
                }

                symbol = atom;
            }
            else if (AsciiFromScript.Table.TryGetValue(text, out var ascii))
            {
                // Unicode 14 disambiguates chancery from roundhand.
                // See https://www.unicode.org/charts/PDF/U1D400.pdf
                Consume();
                var nextCode = JsString.CharCodeAt(Fetch().Text);
                // mathcal is Temml default. Use mathscript if called for.
                var font = nextCode == 0xfe01 ? "mathscr" : "mathcal";
                if (nextCode is 0xfe00 or 0xfe01)
                {
                    Consume();
                }

                return new FontParseNode
                {
                    Mode = TemmlMode.Math,
                    Font = font,
                    Body = new MathOrdParseNode
                    {
                        Mode = TemmlMode.Math,
                        Loc = loc,
                        Text = ascii,
                    },
                };
            }
            else
            {
                // Default ord character. No disambiguation necessary.
                SymbolParseNode node = group switch
                {
                    "mathord" => new MathOrdParseNode(),
                    "textord" => new TextOrdParseNode(),
                    "spacing" => new SpacingParseNode(),
                    "accent-token" => new AccentTokenParseNode(),
                    "op-token" => new OpTokenParseNode(),
                    _ => new OtherSymbolParseNode(group),
                };
                node.Mode = Mode;
                node.Loc = loc;
                node.Text = text;
                symbol = node;
            }
        }
        else if (
            JsString.CharCodeAt(text) >= 0x80
            || Lexer.CombiningDiacriticalMarksEndIndex(text) >= 0
        )
        {
            // no symbol for e.g. ^
            if (Settings.Strict && Mode == TemmlMode.Math)
            {
                throw new ParseError(
                    "Unicode text character \"" + JsString.CharAt(text, 0) + "\" used in math mode",
                    nucleus
                );
            }

            // All nonmathematical Unicode characters are rendered as if they are in text mode (wrapped in
            // \text) because that's what it takes to render them in LaTeX.
            symbol = new TextOrdParseNode
            {
                Mode = TemmlMode.Text,
                Loc = SourceLocation.Range(nucleus),
                Text = text,
            };
        }
        else
        {
            return null; // EOF, ^, _, {, }, etc.
        }

        Consume();
        // Transform combining characters into accents
        if (marks is not null)
        {
            foreach (var accent in marks)
            {
                if (!UnicodeAccents.Table.TryGetValue(accent, out var commands))
                {
                    throw new ParseError("Unknown accent ' " + accent + "'", nucleus);
                }

                var command = (Mode == TemmlMode.Math ? commands.Math : commands.Text)
                    ?? commands.Text;
                if (string.IsNullOrEmpty(command))
                {
                    throw new ParseError(
                        "Accent " + accent + " unsupported in " + Mode.ToJs() + " mode",
                        nucleus
                    );
                }

                symbol = new AccentParseNode
                {
                    Mode = Mode,
                    Loc = SourceLocation.Range(nucleus),
                    Label = command!,
                    IsStretchy = false,
                    Base = symbol,
                };
            }
        }

        return symbol;
    }

    /// <summary>Converts the text of an unsupported command into text colored with the error color.</summary>
    internal ColorParseNode FormatUnsupportedCmd(string text)
    {
        var textordArray = new List<ParseNode>(text.Length);
        foreach (var c in text)
        {
            textordArray.Add(new TextOrdParseNode { Mode = TemmlMode.Text, Text = c.ToString() });
        }

        var textNode = new TextParseNode { Mode = Mode, Body = textordArray };

        return new ColorParseNode
        {
            Mode = Mode,
            Color = Settings.ErrorColor,
            Body = [textNode],
        };
    }

    /// <summary>
    /// Replaces "--", "---", "``" and "''" in text mode with a single textord. The list is changed in place.
    /// </summary>
    private static void FormLigatures(List<ParseNode> group)
    {
        var n = group.Count - 1;
        for (var i = 0; i < n; ++i)
        {
            var a = group[i];
            var v = a.Text;
            if (v == "-" && group[i + 1].Text == "-")
            {
                if (i + 1 < n && group[i + 2].Text == "-")
                {
                    Ligate(group, i, 3, "---");
                    n -= 2;
                }
                else
                {
                    Ligate(group, i, 2, "--");
                    n -= 1;
                }
            }

            if (v is "'" or "`" && i + 1 < group.Count && group[i + 1].Text == v)
            {
                Ligate(group, i, 2, v + v);
                n -= 1;
            }
        }
    }

    private static void Ligate(List<ParseNode> group, int start, int count, string text)
    {
        var node = new TextOrdParseNode
        {
            Mode = TemmlMode.Text,
            Loc = SourceLocation.Range(group[start], group[start + count - 1]),
            Text = text,
        };
        group.RemoveRange(start, count);
        group.Insert(start, node);
    }

    private List<ParseNode> ParseDocument()
    {
        // Create a group namespace for every math expression. A \def is then valid only within it.
        Gullet.BeginGroup();

        if (Settings.ColorIsTextColor)
        {
            // Use old \color behavior (same as LaTeX's \textcolor) if requested.
            // We do this within the group for the math expression, so it doesn't pollute settings.macros.
            Gullet.Macros.Set("\\color", "\\textcolor");
        }

        // Try to parse the input
        var parse = ParseExpression(false);

        // If we succeeded, make sure there's an EOF at the end
        Expect("EOF");
        return parse;
    }

    /// <summary>Rewrites an infix operator such as \over into the corresponding command.</summary>
    private List<ParseNode> HandleInfixNodes(List<ParseNode> body)
    {
        var groupPairs = Mode == TemmlMode.Math;
        var overIndex = -1;
        string? funcName = null;

        for (var i = 0; i < body.Count; i++)
        {
            if (body[i] is InfixParseNode infix)
            {
                if (overIndex != -1)
                {
                    throw new ParseError("only one infix operator per group", infix.Token);
                }

                overIndex = i;
                funcName = infix.ReplaceWith;
            }
        }

        if (overIndex == -1 || string.IsNullOrEmpty(funcName))
        {
            return groupPairs ? DelimiterFunction.GroupDelimiterPairs(body) : body;
        }

        var numerBody = body.GetRange(0, overIndex);
        var denomBody = body.GetRange(overIndex + 1, body.Count - overIndex - 1);
        if (groupPairs)
        {
            numerBody = DelimiterFunction.GroupDelimiterPairs(numerBody);
            denomBody = DelimiterFunction.GroupDelimiterPairs(denomBody);
        }

        var numerNode =
            numerBody.Count == 1 && numerBody[0] is OrdGroupParseNode numer
                ? numer
                : new OrdGroupParseNode { Mode = Mode, Body = numerBody };
        var denomNode =
            denomBody.Count == 1 && denomBody[0] is OrdGroupParseNode denom
                ? denom
                : new OrdGroupParseNode { Mode = Mode, Body = denomBody };

        ParseNode[] args =
            funcName == "\\\\abovefrac"
                ? [numerNode, body[overIndex], denomNode]
                : [numerNode, denomNode];
        return [CallFunction(funcName!, args, [])];
    }

    /// <summary>Handle a subscript or superscript with nice errors.</summary>
    private ParseNode HandleSupSubscript(string name)
    {
        var symbolToken = Fetch();
        var symbol = symbolToken.Text;
        Consume();
        ConsumeSpaces(); // ignore spaces before sup/subscript argument
        // Skip over allowed internal nodes such as \relax
        ParseNode? group;
        do
        {
            group = ParseGroup(name);
        } while (group is InternalParseNode);

        if (group is null)
        {
            throw new ParseError("Expected group after '" + symbol + "'", symbolToken);
        }

        return group;
    }

    /// <summary>Parses a group with optional super/subscripts.</summary>
    private ParseNode? ParseAtom(string? breakOnTokenText)
    {
        // The body of an atom is an implicit group, so that things like \left(x\right)^2 work correctly.
        var atomBase = ParseGroup("atom", breakOnTokenText);

        // Internal nodes (e.g. \relax) cannot support super/subscripts.
        // Instead we will pick up super/subscripts with blank base next round.
        if (atomBase is InternalParseNode)
        {
            return atomBase;
        }

        // In text mode, we don't have superscripts or subscripts
        if (Mode == TemmlMode.Text)
        {
            return atomBase;
        }

        // Note that base may be empty (i.e. null) at this point.
        ParseNode? superscript = null;
        ParseNode? subscript = null;
        while (true)
        {
            // Guaranteed in math mode, so eat any spaces first.
            ConsumeSpaces();

            // Lex the first token
            var lex = Fetch();

            if (lex.Text is "\\limits" or "\\nolimits")
            {
                // We got a limit control
                if (atomBase is OpParseNode op)
                {
                    op.Limits = lex.Text == "\\limits";
                    op.AlwaysHandleSupSub = true;
                }
                else if (atomBase is OperatorNameParseNode operatorName)
                {
                    if (operatorName.AlwaysHandleSupSub)
                    {
                        operatorName.Limits = lex.Text == "\\limits";
                    }
                }
                else
                {
                    throw new ParseError("Limit controls must follow a math operator", lex);
                }

                Consume();
            }
            else if (lex.Text == "^")
            {
                // We got a superscript start
                if (superscript is not null)
                {
                    throw new ParseError("Double superscript", lex);
                }

                superscript = HandleSupSubscript("superscript");
            }
            else if (lex.Text == "_")
            {
                // We got a subscript start
                if (subscript is not null)
                {
                    throw new ParseError("Double subscript", lex);
                }

                subscript = HandleSupSubscript("subscript");
            }
            else if (lex.Text == "'")
            {
                // We got a prime
                if (superscript is not null)
                {
                    throw new ParseError("Double superscript", lex);
                }

                var prime = new TextOrdParseNode { Mode = Mode, Text = "\\prime" };

                // Many primes can be grouped together, so we handle this here
                var primes = new List<ParseNode> { prime };
                Consume();
                // Keep lexing tokens until we get something that's not a prime
                while (Fetch().Text == "'")
                {
                    primes.Add(prime);
                    Consume();
                }

                // Runs of 2-4 apostrophes use the corresponding precomposed prime glyph.
                var precomposedIndex = primes.Count - 2;
                if (precomposedIndex >= 0 && precomposedIndex < PrecomposedPrimes.Length)
                {
                    primes.Clear();
                    primes.Add(
                        new TextOrdParseNode
                        {
                            Mode = Mode,
                            Text = PrecomposedPrimes[precomposedIndex],
                        }
                    );
                }

                // If there's a superscript following the primes, combine that superscript in with them.
                if (Fetch().Text == "^")
                {
                    primes.Add(HandleSupSubscript("superscript"));
                }

                // Put everything into an ordgroup as the superscript
                superscript = new OrdGroupParseNode { Mode = Mode, Body = primes };
            }
            else if (UnicodeSupOrSub.SubsAndSups.TryGetValue(lex.Text, out var plain))
            {
                // A Unicode subscript or superscript character. We treat these similarly to the
                // unicode-math package.
                var isSub = UnicodeSupOrSub.IsUnicodeSub(lex.Text);
                var subsupTokens = new List<TemmlToken> { new(plain) };
                Consume();
                // Continue fetching tokens to fill out the group.
                while (true)
                {
                    var token = Fetch().Text;
                    if (!UnicodeSupOrSub.SubsAndSups.TryGetValue(token, out var next))
                    {
                        break;
                    }

                    if (UnicodeSupOrSub.IsUnicodeSub(token) != isSub)
                    {
                        break;
                    }

                    subsupTokens.Add(new TemmlToken(next));
                    Consume();
                    if (subsupTokens.Count > 100_000)
                    {
                        throw new ParseError(RecursionGuard.Message);
                    }
                }

                // Upstream builds the list with unshift; the tokens are in reverse order.
                subsupTokens.Reverse();
                // Now create a (sub|super)script.
                var body = Subparse(subsupTokens);
                if (isSub)
                {
                    subscript = new OrdGroupParseNode { Mode = TemmlMode.Math, Body = body };
                }
                else
                {
                    superscript = new OrdGroupParseNode { Mode = TemmlMode.Math, Body = body };
                }
            }
            else
            {
                // If it wasn't ^, _, a Unicode (sub|super)script, or ', stop parsing super/subscripts
                break;
            }
        }

        if (superscript is null && subscript is null)
        {
            // Otherwise return the original body
            return atomBase;
        }

        if (atomBase is MultiscriptParseNode { Postscripts: null } multiscript)
        {
            // base is the result of a \prescript function.
            // Write the sub- & superscripts into the multiscript element.
            multiscript.Postscripts = new SupSubParseNode
            {
                Mode = Mode,
                Sup = superscript,
                Sub = subscript,
            };
            return multiscript;
        }

        // We got either a superscript or subscript, create a supsub
        return new SupSubParseNode
        {
            Mode = Mode,
            Base = atomBase,
            Sup = superscript,
            Sub = subscript,
            IsFollowedByDelimiter =
                atomBase is OpParseNode or OperatorNameParseNode
                && DelimiterFunction.IsDelimiter(NextToken!.Text),
        };
    }
}
