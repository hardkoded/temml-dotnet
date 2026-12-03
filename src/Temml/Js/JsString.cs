// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>JavaScript string semantics over UTF-16 code units.</summary>
internal static class JsString
{
    private static readonly char[] WhiteSpaceChars = CreateWhiteSpace();

    /// <summary>Whether JavaScript's \s and String.prototype.trim treat the character as white space.</summary>
    internal static bool IsWhiteSpace(char c) => Array.IndexOf(WhiteSpaceChars, c) >= 0;

    /// <summary>Maps to String.prototype.trim(). It differs from .NET for U+0085 and U+FEFF.</summary>
    internal static string Trim(string text) => text.Trim(WhiteSpaceChars);

    /// <summary>Maps to String.prototype.slice(start, end), including negative and out-of-range indexes.</summary>
    internal static string Slice(string text, int start, int end = int.MaxValue)
    {
        var length = text.Length;
        start = start < 0 ? Math.Max(length + start, 0) : Math.Min(start, length);
        end = end < 0 ? Math.Max(length + end, 0) : Math.Min(end, length);
        return end <= start ? string.Empty : text.Substring(start, end - start);
    }

    /// <summary>Maps to String.prototype.charAt(index).</summary>
    internal static string CharAt(string text, int index) =>
        index >= 0 && index < text.Length ? text.Substring(index, 1) : string.Empty;

    /// <summary>Maps to String.prototype.charCodeAt(index). Returns -1 where JavaScript returns NaN.</summary>
    internal static int CharCodeAt(string text, int index = 0) =>
        index >= 0 && index < text.Length ? text[index] : -1;

    /// <summary>Maps to String.prototype.codePointAt(index). Returns -1 where JavaScript returns undefined.</summary>
    internal static int CodePointAt(string text, int index = 0)
    {
        if (index < 0 || index >= text.Length)
        {
            return -1;
        }

        var c = text[index];
        return
            char.IsHighSurrogate(c)
            && index + 1 < text.Length
            && char.IsLowSurrogate(text[index + 1])
            ? char.ConvertToUtf32(c, text[index + 1])
            : c;
    }

    /// <summary>Maps to String.fromCodePoint. Lone surrogates are allowed, as in JavaScript.</summary>
    internal static string FromCodePoint(double codePoint)
    {
        if (!(codePoint >= 0 && codePoint <= 0x10FFFF) || codePoint != Math.Floor(codePoint))
        {
            throw new ArgumentOutOfRangeException(
                nameof(codePoint),
                "Invalid code point " + JsNumber.ToString(codePoint)
            );
        }

        var value = (int)codePoint;
        return value < 0x10000 ? ((char)value).ToString() : char.ConvertFromUtf32(value);
    }

    private static char[] CreateWhiteSpace()
    {
        var chars = new List<char>
        {
            '\t',
            '\n',
            '\v',
            '\f',
            '\r',
            ' ',
            '\u00A0',
            '\u1680',
            '\u2028',
            '\u2029',
            '\u202F',
            '\u205F',
            '\u3000',
            '\uFEFF',
        };
        for (var c = '\u2000'; c <= '\u200A'; c++)
        {
            chars.Add(c);
        }

        return chars.ToArray();
    }
}
