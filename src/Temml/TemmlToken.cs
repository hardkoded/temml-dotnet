// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The token returned by the lexer, with its position. Maps to the Token class in src/Token.js.</summary>
public sealed class TemmlToken : ISourceLocatable
{
    /// <summary>Initializes a new instance of the <see cref="TemmlToken"/> class without a position.</summary>
    public TemmlToken(string text)
    {
        Text = text;
    }

    internal TemmlToken(string text, SourceLocation? loc)
    {
        Text = text;
        Loc = loc;
    }

    /// <summary>The text of this token.</summary>
    public string Text { get; set; }

    /// <summary>Set by \noexpand and \let: do not expand this token.</summary>
    public bool NoExpand { get; set; }

    /// <summary>Set by \noexpand: treat this token as \relax once.</summary>
    public bool TreatAsRelax { get; set; }

    internal SourceLocation? Loc { get; set; }

    SourceLocation? ISourceLocatable.Loc => Loc;

    /// <summary>A token with the same state, which can be rewritten without changing this one.</summary>
    internal TemmlToken Copy() => (TemmlToken)MemberwiseClone();

    /// <summary>Compute a token encompassing the input range from this token to the end token. Maps to range.</summary>
    internal TemmlToken Range(TemmlToken endToken, string text) =>
        new(text, SourceLocation.Range(this, endToken));
}
