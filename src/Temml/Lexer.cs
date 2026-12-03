// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Tokenizes the input. Maps to src/Lexer.js.</summary>
internal sealed class Lexer(string input, Settings settings)
{
    private const string SpaceRegexString = "[ \r\n\t]";

    private const string ControlWordRegexString = @"\\[a-zA-Z@]+";

    private const string ControlSymbolRegexString = "\\\\[^\uD800-\uDFFF]";

    private const string ControlWordWhitespaceRegexString =
        "(" + ControlWordRegexString + ")" + SpaceRegexString + "*";

    private const string ControlSpaceRegexString = "\\\\(\n|[ \r\t]+\n?)[ \r\t]*";

    private const string CombiningDiacriticalMarkString = "[\u0300-\u036F]";

    private const string AnyButLineTerminator = "[^\n\r\u2028\u2029]";

    // The leading \G replaces upstream's check that the match starts at lastIndex.
    private static readonly Regex TokenRegex = JsRegex.Create(
        @"\G(?:"
            + "("
            + SpaceRegexString
            + "+)|" // whitespace
            + ControlSpaceRegexString
            + "|" // whitespace
            + "([!-\\[\\]-\u2027\u202A-\uD7FF\uF900-\uFFFF]" // single codepoint
            + CombiningDiacriticalMarkString
            + "*" // ...plus accents
            + "|[\uD800-\uDBFF][\uDC00-\uDFFF]" // surrogate pair
            + CombiningDiacriticalMarkString
            + "*" // ...plus accents
            + @"|\\verb\*([\s\S])"
            + AnyButLineTerminator
            + @"*?\4" // \verb*
            + @"|\\verb([^*a-zA-Z])"
            + AnyButLineTerminator
            + @"*?\5" // \verb unstarred
            + "|"
            + ControlWordWhitespaceRegexString // \macroName + spaces
            + "|"
            + ControlSymbolRegexString
            + "))" // \\, \', etc.
    );

    private int _lastIndex;

    internal string Input { get; } = input;

    /// <summary>
    /// Category codes. The lexer only supports comment characters (14) for now. MacroExpander additionally
    /// distinguishes active (13).
    /// </summary>
    internal Dictionary<string, int> Catcodes { get; } =
        new(StringComparer.Ordinal) { ["%"] = 14, ["~"] = 13 };

    /// <summary>The start of the trailing run of combining marks, or -1. Maps to combiningDiacriticalMarksEndRegex.</summary>
    internal static int CombiningDiacriticalMarksEndIndex(string text)
    {
        var i = text.Length;
        while (i > 0 && text[i - 1] >= '\u0300' && text[i - 1] <= '\u036F')
        {
            i--;
        }

        return i == text.Length ? -1 : i;
    }

    internal void SetCatcode(string character, int code) => Catcodes[character] = code;

    /// <summary>Lexes a single token.</summary>
    internal TemmlToken Lex()
    {
        while (true)
        {
            var pos = _lastIndex;
            if (pos >= Input.Length)
            {
                return new TemmlToken("EOF", new SourceLocation(this, pos, pos));
            }

            var match = TokenRegex.Match(Input, pos);
            if (!match.Success)
            {
                var c = Input.Substring(pos, 1);
                throw new ParseError(
                    "Unexpected character: '" + c + "'",
                    new TemmlToken(c, new SourceLocation(this, pos, pos + 1))
                );
            }

            _lastIndex = pos + match.Length;
            var text =
                match.Groups[6].Length > 0 ? match.Groups[6].Value
                : match.Groups[3].Length > 0 ? match.Groups[3].Value
                : match.Groups[2].Length > 0 ? "\\ "
                : " ";

            if (Catcodes.TryGetValue(text, out var code) && code == 14)
            {
                // comment character
                var nlIndex = Input.IndexOf('\n', _lastIndex);
                if (nlIndex == -1)
                {
                    _lastIndex = Input.Length; // EOF
                    if (settings.Strict)
                    {
                        throw new ParseError(
                            "% comment has no terminating newline; LaTeX would fail because of commenting the end of math mode"
                        );
                    }
                }
                else
                {
                    _lastIndex = nlIndex + 1;
                }

                continue;
            }

            return new TemmlToken(text, new SourceLocation(this, pos, _lastIndex));
        }
    }
}
