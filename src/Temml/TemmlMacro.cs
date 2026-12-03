// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// A macro definition: a string body, a token list, or a function. Maps to the values of upstream's
/// macros objects.
/// </summary>
public sealed class TemmlMacro
{
    private readonly Func<MacroExpander, TemmlMacro?>? _function;

    /// <summary>Initializes a new instance of the <see cref="TemmlMacro"/> class from TeX source.</summary>
    public TemmlMacro(string body)
    {
        Body = body ?? throw new ArgumentNullException(nameof(body));
    }

    /// <summary>Initializes a new instance of the <see cref="TemmlMacro"/> class from a token list.</summary>
    public TemmlMacro(TemmlMacroExpansion expansion)
    {
        Expansion = expansion ?? throw new ArgumentNullException(nameof(expansion));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemmlMacro"/> class from a function. The function
    /// returns a string or token list macro, or null to leave the command unexpanded.
    /// </summary>
    public TemmlMacro(Func<ITemmlMacroContext, TemmlMacro?> function)
    {
        if (function is null)
        {
            throw new ArgumentNullException(nameof(function));
        }

        _function = expander => function(expander);
    }

    private TemmlMacro(Func<MacroExpander, TemmlMacro?> function, bool fromExpander)
    {
        _ = fromExpander;
        _function = function;
    }

    /// <summary>The TeX source, for a string macro.</summary>
    public string? Body { get; }

    /// <summary>The token list, for a token list macro.</summary>
    public TemmlMacroExpansion? Expansion { get; }

    /// <summary>Whether this macro is a function.</summary>
    public bool IsFunction => _function is not null;

    /// <summary>Whether the value is truthy in JavaScript: everything except the empty string.</summary>
    internal bool IsTruthy => Body is null || Body.Length > 0;

    /// <summary>Converts TeX source to a macro.</summary>
    public static implicit operator TemmlMacro(string body) => new(body);

    /// <summary>Converts a token list to a macro.</summary>
    public static implicit operator TemmlMacro(TemmlMacroExpansion expansion) => new(expansion);

    /// <summary>Returns the TeX source of a string macro.</summary>
    public override string ToString() => Body ?? nameof(TemmlMacro);

    /// <summary>A function macro for the ported builtins, which need the whole expander.</summary>
    internal static TemmlMacro FromExpander(Func<MacroExpander, TemmlMacro?> function) =>
        new(function, true);

    internal TemmlMacro? Invoke(MacroExpander expander) => _function!(expander);
}
