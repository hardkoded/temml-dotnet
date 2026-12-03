// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/op.js.</summary>
internal static class OpFunction
{
    /// <summary>The types that need a space between themselves and an operator such as \\sin. Maps to ordTypes.</summary>
    internal static HashSet<string> OrdTypes { get; } =
        new(StringComparer.Ordinal)
        {
            "textord",
            "mathord",
            "ordgroup",
            "close",
            "leftright",
            "font",
        };

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/op.js.
    }
}
