// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Dom;

/// <summary>A pair of math delimiters. Maps to the objects of auto-render's delimiters option.</summary>
public sealed class TemmlDelimiter
{
    /// <summary>Initializes a new instance of the <see cref="TemmlDelimiter"/> class.</summary>
    /// <param name="left">The text that opens the math.</param>
    /// <param name="right">The text that closes it.</param>
    /// <param name="display">Whether the math is rendered in display style.</param>
    /// <exception cref="ArgumentException">A delimiter is empty.</exception>
    public TemmlDelimiter(string left, string right, bool display)
    {
        if (string.IsNullOrEmpty(left))
        {
            throw new ArgumentException("A delimiter cannot be empty.", nameof(left));
        }

        if (string.IsNullOrEmpty(right))
        {
            throw new ArgumentException("A delimiter cannot be empty.", nameof(right));
        }

        Left = left;
        Right = right;
        Display = display;
    }

    /// <summary>The text that opens the math.</summary>
    public string Left { get; }

    /// <summary>The text that closes the math.</summary>
    public string Right { get; }

    /// <summary>Whether the math is rendered in display style.</summary>
    public bool Display { get; }
}
