// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>What a function macro can do. Maps to the public methods of upstream's MacroExpander.</summary>
public interface ITemmlMacroContext
{
    /// <summary>The current mode.</summary>
    TemmlMode Mode { get; }

    /// <summary>Returns the topmost token on the stack, without expanding or removing it.</summary>
    TemmlToken Future();

    /// <summary>Removes and returns the next unexpanded token.</summary>
    TemmlToken PopToken();

    /// <summary>Adds a token to the token stack.</summary>
    void PushToken(TemmlToken token);

    /// <summary>Appends tokens, given in reverse order, to the token stack.</summary>
    void PushTokens(IReadOnlyList<TemmlToken> tokens);

    /// <summary>Consumes all following space tokens, without expansion.</summary>
    void ConsumeSpaces();

    /// <summary>Consumes arguments and returns their tokens, each in reverse order.</summary>
    List<List<TemmlToken>> ConsumeArgs(int numArgs);

    /// <summary>Expands the next token once if possible.</summary>
    bool ExpandOnce(bool expandableOnly = false);

    /// <summary>Recursively expands the first token and returns the first unexpandable one.</summary>
    TemmlToken ExpandNextToken();

    /// <summary>Fully expands a macro name, or returns null when it is not a macro.</summary>
    List<TemmlToken>? ExpandMacro(string name);

    /// <summary>Fully expands a macro name to text, or returns null when it is not a macro.</summary>
    string? ExpandMacroAsText(string name);

    /// <summary>Whether a command has any meaning.</summary>
    bool IsDefined(string name);

    /// <summary>Whether a command is expandable.</summary>
    bool IsExpandable(string name);

    /// <summary>The current definition of a macro, or null.</summary>
    TemmlMacro? GetMacro(string name);

    /// <summary>Defines a macro in the current group, or globally.</summary>
    void SetMacro(string name, TemmlMacro? macro, bool global = false);
}
