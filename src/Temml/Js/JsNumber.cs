// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Numerics;
using System.Text;

namespace Temml;

/// <summary>JavaScript number semantics.</summary>
internal static class JsNumber
{
    /// <summary>Maps to String(number) / Number.prototype.toString().</summary>
    internal static string ToString(double value)
    {
        if (double.IsNaN(value))
        {
            return "NaN";
        }

        if (value == 0)
        {
            return "0";
        }

        if (value < 0)
        {
            return "-" + ToString(-value);
        }

        if (double.IsPositiveInfinity(value))
        {
            return "Infinity";
        }

        // Find the shortest digit string that round-trips.
        var text = string.Empty;
        for (var precision = 0; precision <= 16; precision++)
        {
            text = value.ToString(
                "E" + precision.ToString(CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture
            );
            if (
                double.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var back
                )
                && back == value
            )
            {
                break;
            }
        }

        var e = text.IndexOf('E');
        var digits = text.Substring(0, e).Replace(".", string.Empty).TrimEnd('0');
        var n =
            int.Parse(
                text.Substring(e + 1),
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture
            ) + 1;
        var k = digits.Length;
        if (k <= n && n <= 21)
        {
            return digits + new string('0', n - k);
        }

        if (0 < n && n <= 21)
        {
            return digits.Substring(0, n) + "." + digits.Substring(n);
        }

        if (-6 < n && n <= 0)
        {
            return "0." + new string('0', -n) + digits;
        }

        var exponent = n - 1;
        var sign = exponent < 0 ? "-" : "+";
        var mantissa = k == 1 ? digits : digits.Substring(0, 1) + "." + digits.Substring(1);
        return mantissa + "e" + sign + Math.Abs(exponent).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Maps to Number.prototype.toFixed(), which rounds the exact binary value, ties upward.</summary>
    internal static string ToFixed(double value, int fractionDigits)
    {
        if (double.IsNaN(value))
        {
            return "NaN";
        }

        if (Math.Abs(value) >= 1e21)
        {
            return ToString(value);
        }

        var negative = value < 0;
        var bits = BitConverter.DoubleToInt64Bits(Math.Abs(value));
        var exponent = (int)((bits >> 52) & 0x7FF);
        var mantissa = bits & 0xFFFFFFFFFFFFFL;
        if (exponent == 0)
        {
            exponent = 1;
        }
        else
        {
            mantissa |= 1L << 52;
        }

        exponent -= 1075;
        var scaled = new BigInteger(mantissa) * BigInteger.Pow(10, fractionDigits);
        if (exponent >= 0)
        {
            scaled <<= exponent;
        }
        else
        {
            var divisor = BigInteger.One << -exponent;
            var quotient = BigInteger.DivRem(scaled, divisor, out var remainder);
            scaled = remainder * 2 >= divisor ? quotient + 1 : quotient;
        }

        var digits = scaled.ToString(CultureInfo.InvariantCulture);
        var result = new StringBuilder();
        if (negative)
        {
            result.Append('-');
        }

        if (fractionDigits == 0)
        {
            result.Append(digits);
        }
        else
        {
            digits = digits.PadLeft(fractionDigits + 1, '0');
            result.Append(digits, 0, digits.Length - fractionDigits);
            result.Append('.');
            result.Append(digits, digits.Length - fractionDigits, fractionDigits);
        }

        return result.ToString();
    }

    /// <summary>Maps to Number(string). Returns NaN for text that is not a number.</summary>
    internal static double Parse(string? text)
    {
        if (text is null)
        {
            return double.NaN;
        }

        var s = JsString.Trim(text);
        if (s.Length == 0)
        {
            return 0;
        }

        if (s.Length > 2 && s[0] == '0')
        {
            var radix = s[1] switch
            {
                'x' or 'X' => 16,
                'o' or 'O' => 8,
                'b' or 'B' => 2,
                _ => 0,
            };
            if (radix != 0)
            {
                var number = ParseDigits(s, 2, radix, out var end);
                return end == s.Length ? number : double.NaN;
            }
        }

        var unsigned = s[0] is '+' or '-' ? s.Substring(1) : s;
        if (string.Equals(unsigned, "Infinity", StringComparison.Ordinal))
        {
            return s[0] == '-' ? double.NegativeInfinity : double.PositiveInfinity;
        }

        if (!IsDecimalLiteral(unsigned))
        {
            return double.NaN;
        }

        try
        {
            return double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
        catch (OverflowException)
        {
            return s[0] == '-' ? double.NegativeInfinity : double.PositiveInfinity;
        }
    }

    /// <summary>Maps to isNaN(string).</summary>
    internal static bool IsNaN(string? text) => double.IsNaN(Parse(text));

    /// <summary>Maps to parseInt(string, radix). Returns NaN when there are no leading digits.</summary>
    internal static double ParseInt(string? text, int radix = 10)
    {
        if (text is null)
        {
            return double.NaN;
        }

        var i = 0;
        while (i < text.Length && JsString.IsWhiteSpace(text[i]))
        {
            i++;
        }

        var sign = 1.0;
        if (i < text.Length && text[i] is '+' or '-')
        {
            sign = text[i] == '-' ? -1 : 1;
            i++;
        }

        if (radix == 16 && i + 1 < text.Length && text[i] == '0' && text[i + 1] is 'x' or 'X')
        {
            i += 2;
        }

        var value = ParseDigits(text, i, radix, out var end);
        return end == i ? double.NaN : sign * value;
    }

    /// <summary>Maps to utils.round: +n.toFixed(4).</summary>
    internal static double Round4(double value) => Parse(ToFixed(value, 4));

    private static double ParseDigits(string text, int start, int radix, out int end)
    {
        double value = 0;
        for (end = start; end < text.Length; end++)
        {
            var c = text[end];
            var digit =
                c >= '0' && c <= '9' ? c - '0'
                : c >= 'a' && c <= 'z' ? c - 'a' + 10
                : c >= 'A' && c <= 'Z' ? c - 'A' + 10
                : 99;
            if (digit >= radix)
            {
                break;
            }

            value = (value * radix) + digit;
        }

        return value;
    }

    private static bool IsDecimalLiteral(string s)
    {
        var i = 0;
        var digits = 0;
        while (i < s.Length && s[i] >= '0' && s[i] <= '9')
        {
            i++;
            digits++;
        }

        if (i < s.Length && s[i] == '.')
        {
            i++;
            while (i < s.Length && s[i] >= '0' && s[i] <= '9')
            {
                i++;
                digits++;
            }
        }

        if (digits == 0)
        {
            return false;
        }

        if (i < s.Length && s[i] is 'e' or 'E')
        {
            i++;
            if (i < s.Length && s[i] is '+' or '-')
            {
                i++;
            }

            var start = i;
            while (i < s.Length && s[i] >= '0' && s[i] <= '9')
            {
                i++;
            }

            if (i == start)
            {
                return false;
            }
        }

        return i == s.Length;
    }
}
