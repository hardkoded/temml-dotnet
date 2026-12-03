// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/macros.js.</summary>
internal static class MacroDefinitions
{
    /// <summary>Joins the texts of an argument, whose tokens are in reverse order. Maps to stringFromArg.</summary>
    internal static string StringFromArg(IReadOnlyList<TemmlToken> arg) =>
        string.Concat(arg.Reverse().Select(token => token.Text));

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/macros.js.
    }
}
