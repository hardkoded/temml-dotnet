// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;
using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Utility functions. Maps to src/utils.js.</summary>
internal static class Utils
{
    /// <summary>Short letters, used for accents and \cancelto.</summary>
    internal const string Smalls =
        "aceg\u0131\u0237mnopqrsuvwxyz\u03B1\u03B3\u03B5\u03B7\u03B9\u03BA\u03BC\u03BD\u03BF\u03C0\u03C1\u03C2\u03C3\u03C4\u03C5\u03C7\u03C9\u03D5\uD835\uDC1A\uD835\uDC1C\uD835\uDC1E\uD835\uDC20\uD835\uDC26\uD835\uDC27\uD835\uDC28\uD835\uDC29\uD835\uDC2A\uD835\uDC2B\uD835\uDC2C\uD835\uDC2E\uD835\uDC2F\uD835\uDC30\uD835\uDC31\uD835\uDC32\uD835\uDC33";

    private static readonly Regex Uppercase = JsRegex.Create("([A-Z])");

    private static readonly Regex Protocol = JsRegex.Create(
        @"^[\x00-\x20]*([^\\/#?]*?)(:|&#0*58|&#x0*3a|&colon)",
        RegexOptions.IgnoreCase
    );

    private static readonly Regex Scheme = JsRegex.Create(@"^[a-zA-Z][a-zA-Z0-9+\-.]*\z");

    private static readonly char[] EscapedChars = ['&', '>', '<', '"', '\''];

    /// <summary>Maps to hyphenate: a camel case style name to a CSS property name.</summary>
    internal static string Hyphenate(string str) =>
        Uppercase.Replace(str, "-$1").ToLowerInvariant();

    /// <summary>Escapes text to prevent scripting attacks. A null value prints as JavaScript's undefined.</summary>
    internal static string Escape(string? text)
    {
        if (text is null)
        {
            return "undefined";
        }

        if (text.IndexOfAny(EscapedChars) < 0)
        {
            return text;
        }

        var result = new StringBuilder(text.Length + 16);
        foreach (var c in text)
        {
            switch (c)
            {
                case '&':
                    result.Append("&amp;");
                    break;
                case '>':
                    result.Append("&gt;");
                    break;
                case '<':
                    result.Append("&lt;");
                    break;
                case '"':
                    result.Append("&quot;");
                    break;
                case '\'':
                    result.Append("&#x27;");
                    break;
                default:
                    result.Append(c);
                    break;
            }
        }

        return result.ToString();
    }

    /// <summary>The innermost element of a group. Ordgroups, colors and fonts with one child are unwrapped.</summary>
    internal static ParseNode GetBaseElem(ParseNode group)
    {
        while (true)
        {
            switch (group)
            {
                case OrdGroupParseNode { Body.Count: 1 } ordGroup:
                    group = ordGroup.Body[0];
                    break;
                case ColorParseNode { Body.Count: 1 } color:
                    group = color.Body[0];
                    break;
                case FontParseNode font:
                    group = font.Body;
                    break;
                default:
                    return group;
            }
        }
    }

    /// <summary>Whether the innermost group is a single character.</summary>
    internal static bool IsCharacterBox(ParseNode group) =>
        GetBaseElem(group).Type is "mathord" or "textord" or "atom";

    /// <summary>Maps to assert.</summary>
    internal static T Assert<T>(T? value)
        where T : class =>
        value ?? throw new InvalidOperationException("Expected non-null, but got null");

    /// <summary>
    /// The protocol of a URL, "_relative" when the URL does not specify one, or null when the protocol is
    /// invalid and the URL must be rejected.
    /// </summary>
    internal static string? ProtocolFromUrl(string url)
    {
        // https://url.spec.whatwg.org/#url-parsing strips leading C0 controls and spaces.
        var protocol = Protocol.Match(url);
        if (!protocol.Success)
        {
            return "_relative";
        }

        // Reject weird colons
        if (protocol.Groups[2].Value != ":")
        {
            return null;
        }

        // Reject invalid characters in scheme according to RFC 3986 section 3.1
        if (!Scheme.IsMatch(protocol.Groups[1].Value))
        {
            return null;
        }

        return protocol.Groups[1].Value.ToLowerInvariant();
    }

    /// <summary>Round to 4 decimal places.</summary>
    internal static double Round(double n) => JsNumber.Round4(n);
}
