// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// Helpers for porting JavaScript regular expressions. In .NET write [0-9] for \d, [A-Za-z0-9_] for \w,
/// <see cref="Space"/> for \s, \z for $, and [^\n\r\u2028\u2029] for a dot.
/// </summary>
internal static class JsRegex
{
    /// <summary>The characters of JavaScript's \s, to be placed inside a character class.</summary>
    internal const string Space =
        @"\t\n\v\f\r \u00a0\u1680\u2000-\u200a\u2028\u2029\u202f\u205f\u3000\ufeff";

    internal static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(5);

    internal static Regex Create(string pattern, RegexOptions options = RegexOptions.None) =>
        new(pattern, options | RegexOptions.CultureInvariant, MatchTimeout);
}
