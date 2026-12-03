// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

// Generated from upstream Temml 0.14.0. Do not edit by hand.

namespace Temml;

/// <summary>Combining accents and their text and math commands. Maps to src/unicodeAccents.js.</summary>
internal static partial class UnicodeAccents
{
    internal static readonly Dictionary<char, (string? Text, string? Math)> Table = new()
    {
        ['\u0301'] = ("\\'", "\\acute"),
        ['\u0300'] = ("\\`", "\\grave"),
        ['\u0308'] = ("\\\"", "\\ddot"),
        ['\u0303'] = ("\\~", "\\tilde"),
        ['\u0304'] = ("\\=", "\\bar"),
        ['\u0306'] = ("\\u", "\\breve"),
        ['\u030C'] = ("\\v", "\\check"),
        ['\u0302'] = ("\\^", "\\hat"),
        ['\u0307'] = ("\\.", "\\dot"),
        ['\u030A'] = ("\\r", "\\mathring"),
        ['\u030B'] = ("\\H", null),
        ['\u0327'] = ("\\c", null),
    };
}
