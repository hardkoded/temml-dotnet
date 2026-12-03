// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/multiscript.js.</summary>
internal static class MultiscriptFunction
{
    /// <summary>Builds a script, or returns noneNode when there is nothing to show. Maps to buildGroup.</summary>
    internal static MathDomNode BuildGroup(ParseNode? el, Style style, MathDomNode noneNode)
    {
        if (el is null)
        {
            return noneNode;
        }

        var node = BuildMathML.BuildGroup(el, style);
        return node.Type == "mrow" && node.Children.Count == 0 ? noneNode : node;
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/multiscript.js.
    }
}
