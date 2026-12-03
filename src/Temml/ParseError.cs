// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace Temml;

/// <summary>
/// The main error thrown by Temml when something has gone wrong in the expression. Maps to
/// src/ParseError.js.
/// </summary>
public sealed class ParseError : Exception
{
    /// <summary>Initializes a new instance of the <see cref="ParseError"/> class without position information.</summary>
    public ParseError(string message)
        : this(message, (ISourceLocatable?)null) { }

    internal ParseError(string message, ISourceLocatable? token)
        : base(Format(message, token))
    {
        RawMessage = message;
        var loc = token?.Loc;
        if (loc is not null && loc.Start <= loc.End)
        {
            Position = loc.Start;
        }
    }

    /// <summary>Set when the current thread ran short of stack, so a larger stack may succeed.</summary>
    internal bool IsStackExhausted { get; set; }

    /// <summary>The zero-based offset of the error in the input, when known. Maps to position.</summary>
    public int? Position { get; }

    /// <summary>The message without the leading space, position and context.</summary>
    public string RawMessage { get; }

    /// <summary>Maps to error.toString() in upstream.</summary>
    internal string ToUpstreamString() => "ParseError: " + Message;

    private static string Format(string message, ISourceLocatable? token)
    {
        var error = " " + message;
        var loc = token?.Loc;
        if (loc is null || loc.Start > loc.End)
        {
            return error;
        }

        // Get the input
        var input = loc.Lexer.Input;

        // Prepend some information
        var start = loc.Start;
        var end = loc.End;
        error +=
            start == input.Length
                ? " at end of input: "
                : " at position " + (start + 1).ToString(CultureInfo.InvariantCulture) + ": \n";

        // Underline token in question using combining underscores
        var underlined = new StringBuilder();
        foreach (var c in JsString.Slice(input, start, end))
        {
            underlined.Append(c).Append('\u0332');
        }

        // Extract some context from the input and add it to the error
        var left =
            start > 15
                ? "\u2026" + JsString.Slice(input, start - 15, start)
                : JsString.Slice(input, 0, start);
        var right =
            end + 15 < input.Length
                ? JsString.Slice(input, end, end + 15) + "\u2026"
                : JsString.Slice(input, end);
        return error + left + underlined + right;
    }
}
