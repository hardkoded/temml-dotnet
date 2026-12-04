// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

internal sealed partial class BuiltinRegistrar
{
    internal Dictionary<string, TemmlMacro> Macros { get; } = new(StringComparer.Ordinal);

    /// <summary>Maps to defineMacro with a string body.</summary>
    internal void DefineMacro(string name, string body) => Macros[name] = new TemmlMacro(body);

    /// <summary>
    /// Maps to defineMacro with a function body. Return a string, a TemmlMacroExpansion (tokens in reverse
    /// order), or null to leave the command unexpanded.
    /// </summary>
    internal void DefineMacro(string name, Func<MacroExpander, TemmlMacro?> body) =>
        Macros[name] = TemmlMacro.FromExpander(body);
}
