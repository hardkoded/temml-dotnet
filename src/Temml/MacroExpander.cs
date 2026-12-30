// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The "gullet", where macros are expanded until only non-macro tokens remain. Maps to src/MacroExpander.js.</summary>
internal sealed class MacroExpander : ITemmlMacroContext
{
    // Upstream runs out of memory or stack long before these; they keep hostile input bounded.
    private const int MaxStackSize = 1_000_000;

    private const int MaxDepth = 1000;

    private const string TooManyExpansions =
        "Too many expansions: infinite loop or need to increase maxExpand setting";

    private int _expansionCount;

    private int _depth;

    internal MacroExpander(string input, Settings settings, TemmlMode mode)
    {
        Settings = settings;
        Lexer = new Lexer(input, settings);
        Macros = new Namespace(BuiltinRegistry.Macros, settings.Macros);
        Mode = mode;
    }

    /// <summary>
    /// Commands that act like macros but aren't defined as a macro, function, or symbol. Maps to
    /// implicitCommands.
    /// </summary>
    internal static HashSet<string> ImplicitCommands { get; } =
        new(StringComparer.Ordinal) { "^", "_", "\\limits", "\\nolimits" };

    public TemmlMode Mode { get; private set; }

    internal Settings Settings { get; }

    internal Lexer Lexer { get; private set; }

    internal Namespace Macros { get; }

    /// <summary>The token stack, in reverse order: the next token is the last one.</summary>
    internal List<TemmlToken> Stack { get; } = [];

    /// <summary>Feed a new input string to the same expander, with existing macros.</summary>
    internal void Feed(string input) => Lexer = new Lexer(input, Settings);

    internal void SwitchMode(TemmlMode newMode) => Mode = newMode;

    internal void BeginGroup() => Macros.BeginGroup();

    internal void EndGroup() => Macros.EndGroup();

    public TemmlToken Future()
    {
        if (Stack.Count == 0)
        {
            PushToken(Lexer.Lex());
        }

        return Stack[Stack.Count - 1];
    }

    public TemmlToken PopToken()
    {
        var token = Future(); // ensure non-empty stack
        Stack.RemoveAt(Stack.Count - 1);
        return token;
    }

    public void PushToken(TemmlToken token)
    {
        CheckStackSize(1);
        Stack.Add(token);
    }

    public void PushTokens(IReadOnlyList<TemmlToken> tokens)
    {
        CheckStackSize(tokens.Count);
        Stack.AddRange(tokens);
    }

    /// <summary>The deepest brace nesting of the argument that ScanArgument found last.</summary>
    internal int ScannedDepth { get; private set; }

    /// <summary>
    /// Find a macro argument without expanding tokens and append its tokens to the stack. Uses a token as a
    /// container for the result.
    /// </summary>
    internal TemmlToken? ScanArgument(bool isOptional)
    {
        TemmlToken start;
        MacroArgument argument;
        if (isOptional)
        {
            ConsumeSpaces(); // \@ifnextchar gobbles any space following it
            if (Future().Text != "[")
            {
                return null;
            }

            start = PopToken(); // don't include [ in tokens
            argument = ConsumeArg(["]"]);
        }
        else
        {
            argument = ConsumeArg();
            start = argument.Start;
        }

        var depth = 0;
        ScannedDepth = 0;
        for (var i = argument.Tokens.Count - 1; i >= 0; i--)
        {
            var text = argument.Tokens[i].Text;
            if (text == "{")
            {
                ScannedDepth = Math.Max(ScannedDepth, ++depth);
            }
            else if (text == "}")
            {
                --depth;
            }
        }

        // indicate the end of an argument
        PushToken(new TemmlToken("EOF", argument.End.Loc));
        PushTokens(argument.Tokens);
        return new TemmlToken(string.Empty, SourceLocation.Range(start, argument.End));
    }

    public void ConsumeSpaces()
    {
        while (Future().Text == " ")
        {
            Stack.RemoveAt(Stack.Count - 1);
        }
    }

    /// <summary>
    /// Check that the first token <c>{</c> is matched by the last token <c>}</c>, so the braces enclose the
    /// whole argument (<c>{a}</c> or <c>{{a}^{b}}</c>, but not <c>{a}^{b}</c> or <c>{a}{b}</c>).
    /// Maps to <c>isOneGroup</c> in <c>MacroExpander.js</c>.
    /// </summary>
    private static bool IsOneGroup(List<TemmlToken> tokens)
    {
        var depth = 0;
        for (var i = 0; i < tokens.Count - 1; i++)
        {
            if (tokens[i].Text == "{")
            {
                ++depth;
            }
            else if (tokens[i].Text == "}")
            {
                --depth;
                if (depth == 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Consume an argument from the token stream, and return its tokens, in reverse order, and the first and
    /// last token. For a delimited parameter it is the shortest balanced sequence followed by the delimiters.
    /// </summary>
    internal MacroArgument ConsumeArg(IReadOnlyList<string>? delims = null)
    {
        var tokens = new List<TemmlToken>();
        var isDelimited = delims is { Count: > 0 };
        if (!isDelimited)
        {
            // Ignore spaces between arguments.
            ConsumeSpaces();
        }

        var start = Future();
        TemmlToken tok;
        var depth = 0;
        var match = 0;
        do
        {
            tok = PopToken();
            tokens.Add(tok);
            if (tokens.Count > MaxStackSize)
            {
                throw new ParseError(TooManyExpansions);
            }

            if (tok.Text == "{")
            {
                ++depth;
            }
            else if (tok.Text == "}")
            {
                --depth;
                if (depth == -1)
                {
                    throw new ParseError("Extra }", tok);
                }
            }
            else if (tok.Text == "EOF")
            {
                throw new ParseError(
                    "Unexpected end of input in a macro argument, expected '"
                        + (isDelimited ? Delimiter(delims!, match) : "}")
                        + "'",
                    tok
                );
            }

            if (isDelimited)
            {
                if (
                    (depth == 0 || (depth == 1 && Delimiter(delims!, match) == "{"))
                    && tok.Text == Delimiter(delims!, match)
                )
                {
                    ++match;
                    if (match == delims!.Count)
                    {
                        // don't include delims in tokens
                        tokens.RemoveRange(tokens.Count - match, match);
                        break;
                    }
                }
                else
                {
                    match = 0;
                }
            }
        } while (depth != 0 || isDelimited);

        // If the argument has the form '{<nested tokens>}', the outermost braces are removed.
        // Upstream throws a TypeError here for an empty argument delimited by "{", as in
        // \def\x#1#{y}\x{b}.
        if (start.Text == "{" && tokens.Count == 0)
        {
            throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'text')"
            );
        }

        if (start.Text == "{" && tokens[tokens.Count - 1].Text == "}" && IsOneGroup(tokens))
        {
            tokens.RemoveAt(tokens.Count - 1);
            if (tokens.Count > 0)
            {
                tokens.RemoveAt(0);
            }
        }

        tokens.Reverse(); // to fit in with stack order
        return new MacroArgument(tokens, start, tok);
    }

    public List<List<TemmlToken>> ConsumeArgs(int numArgs) => ConsumeArgs(numArgs, null);

    /// <summary>Consume the specified number of (delimited) arguments.</summary>
    internal List<List<TemmlToken>> ConsumeArgs(int numArgs, List<List<string>>? delimiters)
    {
        if (delimiters is not null)
        {
            if (delimiters.Count != numArgs + 1)
            {
                throw new ParseError("The length of delimiters doesn't match the number of args!");
            }

            foreach (var delimiter in delimiters[0])
            {
                var tok = PopToken();
                if (delimiter != tok.Text)
                {
                    throw new ParseError("Use of the macro doesn't match its definition", tok);
                }
            }
        }

        var args = new List<List<TemmlToken>>();
        for (var i = 0; i < numArgs; i++)
        {
            args.Add(ConsumeArg(delimiters?[i + 1]).Tokens);
        }

        return args;
    }

    public bool ExpandOnce(bool expandableOnly = false) => ExpandOnceCount(expandableOnly) >= 0;

    /// <summary>
    /// Expand the next token only once if possible. Returns the number of tokens pushed, or -1 where upstream
    /// returns false because the token was not expanded.
    /// </summary>
    internal int ExpandOnceCount(bool expandableOnly = false)
    {
        // A macro function may expand again (\expandafter), so this can recurse.
        RecursionGuard.Check(_depth, MaxDepth);
        _depth++;
        try
        {
            var topToken = PopToken();
            var name = topToken.Text;
            var expansion = !topToken.NoExpand ? GetExpansion(name) : null;
            if (expansion is null || (expandableOnly && expansion.Unexpandable))
            {
                if (
                    expandableOnly
                    && expansion is null
                    && name.Length > 0
                    && name[0] == '\\'
                    && !IsDefined(name)
                )
                {
                    throw new ParseError("Undefined control sequence: " + name);
                }

                PushToken(topToken);
                return -1;
            }

            _expansionCount++;
            if (_expansionCount > Settings.MaxExpand)
            {
                throw new ParseError(TooManyExpansions);
            }

            IReadOnlyList<TemmlToken> tokens = expansion.Tokens;
            var args = ConsumeArgs(expansion.NumArgs, expansion.Delimiters);
            if (expansion.NumArgs != 0)
            {
                // paste arguments in place of the placeholders
                tokens = Substitute(expansion.Tokens, args);
            }

            // Concatenate expansion onto top of stack.
            PushTokens(tokens);
            return tokens.Count;
        }
        finally
        {
            _depth--;
        }
    }

    /// <summary>Expand the next token once and return the resulting top token.</summary>
    internal TemmlToken ExpandAfterFuture()
    {
        ExpandOnceCount();
        return Future();
    }

    public TemmlToken ExpandNextToken()
    {
        while (true)
        {
            if (ExpandOnceCount() < 0)
            {
                var token = PopToken();
                // The token after \noexpand is interpreted as if its meaning were '\relax'
                if (token.TreatAsRelax)
                {
                    token.Text = "\\relax";
                }

                return token;
            }
        }
    }

    public List<TemmlToken>? ExpandMacro(string name) =>
        Macros.Has(name) ? ExpandTokens([new TemmlToken(name)]) : null;

    /// <summary>Fully expand a token stream. The input is in reverse order; the output is in forward order.</summary>
    internal List<TemmlToken> ExpandTokens(IReadOnlyList<TemmlToken> tokens)
    {
        var output = new List<TemmlToken>();
        var oldStackLength = Stack.Count;
        PushTokens(tokens);
        while (Stack.Count > oldStackLength)
        {
            // Expand only expandable tokens
            if (ExpandOnceCount(true) < 0)
            {
                var token = PopToken();
                if (token.TreatAsRelax)
                {
                    // the expansion of \noexpand is the token itself
                    token.NoExpand = false;
                    token.TreatAsRelax = false;
                }

                output.Add(token);
                if (output.Count > MaxStackSize)
                {
                    throw new ParseError(TooManyExpansions);
                }
            }
        }

        return output;
    }

    public string? ExpandMacroAsText(string name)
    {
        var tokens = ExpandMacro(name);
        return tokens is null ? null : string.Concat(tokens.Select(token => token.Text));
    }

    public bool IsDefined(string name) =>
        Macros.Has(name)
        || BuiltinRegistry.Functions.ContainsKey(name)
        || Symbols.Get(TemmlMode.Math, name) is not null
        || Symbols.Get(TemmlMode.Text, name) is not null
        || ImplicitCommands.Contains(name);

    public bool IsExpandable(string name)
    {
        var macro = Macros.Get(name);
        return macro is not null
            ? macro.Expansion is not { Unexpandable: true }
            : BuiltinRegistry.Functions.TryGetValue(name, out var function) && !function.Primitive;
    }

    public TemmlMacro? GetMacro(string name) => Macros.Get(name);

    public void SetMacro(string name, TemmlMacro? macro, bool global = false) =>
        Macros.Set(name, macro, global);

    private static string Delimiter(IReadOnlyList<string> delims, int index) =>
        index < delims.Count ? delims[index] : "undefined";

    private static List<TemmlToken> Substitute(List<TemmlToken> body, List<List<TemmlToken>> args)
    {
        // Upstream splices a copy of the body from its end. Collecting the pieces in that order and then
        // flipping them gives the same tokens in linear time.
        var result = new List<TemmlToken>(body.Count);
        for (var i = body.Count - 1; i >= 0; --i)
        {
            var tok = body[i];
            if (tok.Text != "#")
            {
                result.Add(tok);
                continue;
            }

            if (i == 0)
            {
                throw new ParseError("Incomplete placeholder at end of macro body", tok);
            }

            tok = body[--i]; // next token on stack
            if (tok.Text == "#")
            {
                // ## becomes #
                result.Add(tok);
            }
            else if (tok.Text.Length == 1 && tok.Text[0] >= '1' && tok.Text[0] <= '9')
            {
                // replace the placeholder with the indicated argument
                var index = tok.Text[0] - '1';
                if (index >= args.Count)
                {
                    throw new InvalidOperationException(
                        "Macro argument " + tok.Text + " is not defined"
                    );
                }

                var arg = args[index];
                for (var j = arg.Count - 1; j >= 0; --j)
                {
                    result.Add(arg[j]);
                }

                if (result.Count > MaxStackSize)
                {
                    throw new ParseError(TooManyExpansions);
                }
            }
            else
            {
                throw new ParseError("Not a valid argument number", tok);
            }
        }

        result.Reverse();
        return result;
    }

    /// <summary>The expansion of a macro, or null when there is none. Maps to _getExpansion.</summary>
    private TemmlMacroExpansion? GetExpansion(string name)
    {
        var definition = Macros.Get(name);
        if (definition is null)
        {
            return null;
        }

        // If a single character has an associated catcode other than 13 (active character), then don't
        // expand it.
        if (name.Length == 1 && Lexer.Catcodes.TryGetValue(name, out var catcode) && catcode != 13)
        {
            return null;
        }

        TemmlMacro? expansion = definition;
        if (definition.IsFunction)
        {
            try
            {
                expansion = definition.Invoke(this);
            }
            catch (MhchemError error)
            {
                throw new ParseError(error.Message);
            }
        }

        if (expansion?.Body is not { } body)
        {
            // A token list given to DefineMacro is shared by every render, on every thread, and expanding
            // can rewrite its tokens. So each use of it gets its own.
            return expansion?.Expansion is { Shared: true } shared
                ? shared.Copy()
                : expansion?.Expansion;
        }

        var numArgs = 0;
        if (body.IndexOf('#') >= 0)
        {
            var stripped = body.Replace("##", string.Empty);
            while (
                stripped.IndexOf("#" + JsNumber.ToString(numArgs + 1), StringComparison.Ordinal)
                >= 0
            )
            {
                ++numArgs;
            }
        }

        var bodyLexer = new Lexer(body, Settings);
        var tokens = new List<TemmlToken>();
        var tok = bodyLexer.Lex();
        while (tok.Text != "EOF")
        {
            tokens.Add(tok);
            if (tokens.Count > MaxStackSize)
            {
                throw new ParseError(TooManyExpansions);
            }

            tok = bodyLexer.Lex();
        }

        tokens.Reverse(); // to fit in with stack using push and pop
        return new TemmlMacroExpansion(tokens, numArgs);
    }

    private void CheckStackSize(int added)
    {
        if (Stack.Count > MaxStackSize - added)
        {
            throw new ParseError(TooManyExpansions);
        }
    }
}

/// <summary>An argument read by MacroExpander.ConsumeArg. The tokens are in reverse order.</summary>
internal sealed class MacroArgument(List<TemmlToken> tokens, TemmlToken start, TemmlToken end)
{
    internal List<TemmlToken> Tokens { get; } = tokens;

    internal TemmlToken Start { get; } = start;

    internal TemmlToken End { get; } = end;
}
