// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// The token list form of a macro, as \def produces. Maps to upstream's
/// { tokens, numArgs, delimiters, unexpandable } objects.
/// </summary>
public sealed class TemmlMacroExpansion
{
    /// <summary>Initializes a new instance of the <see cref="TemmlMacroExpansion"/> class.</summary>
    /// <param name="tokens">The body, in reverse order.</param>
    /// <param name="numArgs">The number of arguments.</param>
    public TemmlMacroExpansion(List<TemmlToken> tokens, int numArgs = 0)
    {
        Tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        NumArgs = numArgs;
    }

    /// <summary>The body of the macro, in reverse order.</summary>
    public List<TemmlToken> Tokens { get; }

    /// <summary>The number of arguments.</summary>
    public int NumArgs { get; }

    /// <summary>The parameter text of \def: the delimiters before the first argument and after each one.</summary>
    public List<List<string>>? Delimiters { get; set; }

    /// <summary>Set by \let for a command that is not expandable.</summary>
    public bool Unexpandable { get; set; }
}
