// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Maps to src/functions/label.js.</summary>
internal static class LabelFunction
{
    /// <summary>Limits ids to a small character set, for safety. Maps to invalidIdRegEx.</summary>
    internal static Regex InvalidIdRegEx { get; } = JsRegex.Create("[^A-Za-z_0-9-]");

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/label.js.
    }
}
