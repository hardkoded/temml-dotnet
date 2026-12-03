// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Something that may carry a position in the input: a token or a parse node.</summary>
internal interface ISourceLocatable
{
    SourceLocation? Loc { get; }
}

/// <summary>Lexing or parsing positional information for error reporting. Maps to src/SourceLocation.js.</summary>
internal sealed class SourceLocation(Lexer lexer, int start, int end)
{
    /// <summary>Lexer holding the input string.</summary>
    internal Lexer Lexer { get; } = lexer;

    /// <summary>Start offset, zero-based inclusive.</summary>
    internal int Start { get; } = start;

    /// <summary>End offset, zero-based exclusive.</summary>
    internal int End { get; } = end;

    /// <summary>Merges the locations of two providers, given in order of appearance.</summary>
    internal static SourceLocation? Range(ISourceLocatable? first, ISourceLocatable? second = null)
    {
        if (second is null)
        {
            return first?.Loc;
        }

        if (first?.Loc is null || second.Loc is null || first.Loc.Lexer != second.Loc.Lexer)
        {
            return null;
        }

        return new SourceLocation(first.Loc.Lexer, first.Loc.Start, second.Loc.End);
    }
}
