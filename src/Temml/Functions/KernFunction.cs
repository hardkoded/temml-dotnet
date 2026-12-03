// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/kern.js.</summary>
internal static class KernFunction
{
    /// <summary>The space character for a width in ems, or an empty string. Maps to spaceCharacter.</summary>
    internal static string SpaceCharacter(double width)
    {
        if (width >= 0.05555 && width <= 0.05556)
        {
            return "\u200A"; // VeryThinSpace
        }

        if (width >= 0.1666 && width <= 0.1667)
        {
            return "\u2009"; // ThinSpace
        }

        if (width >= 0.2222 && width <= 0.2223)
        {
            return "\u2005"; // MediumSpace
        }

        if (width >= 0.2777 && width <= 0.2778)
        {
            return "\u2005\u200A"; // ThickSpace
        }

        return string.Empty;
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/kern.js.
    }
}
