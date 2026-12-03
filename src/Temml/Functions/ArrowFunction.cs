// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/arrow.js.</summary>
internal static class ArrowFunction
{
    /// <summary>An mspace of the width in ems. Maps to padding.</summary>
    internal static MathNode Padding(double width)
    {
        var node = new MathNode("mspace");
        node.SetAttribute("width", JsNumber.ToString(width) + "em");
        return node;
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/arrow.js.
    }
}
