// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Dom;

/// <summary>
/// The options of <see cref="TemmlDom.RenderMathInElement"/>: the rendering options, and those of
/// src/auto-render.js. The delimiter that matched decides DisplayMode.
/// </summary>
public sealed class TemmlAutoRenderOptions : TemmlOptions
{
    /// <summary>
    /// The delimiters, tried in this order. Null means the defaults: $$, \(, the AMS environments,
    /// \ref, \eqref and \[. Maps to delimiters.
    /// </summary>
    public IReadOnlyList<TemmlDelimiter>? Delimiters { get; set; }

    /// <summary>
    /// A key for a preset list of delimiters, used instead of <see cref="Delimiters"/>: "$", "$+", "(",
    /// "(+", "ams" or "all". Any other non-empty value means the defaults. Maps to fences.
    /// </summary>
    public string? Fences { get; set; }

    /// <summary>
    /// Lowercase element names that are not searched. Null means script, noscript, style, textarea,
    /// pre, code and option. Maps to ignoredTags.
    /// </summary>
    public IReadOnlyList<string>? IgnoredTags { get; set; }

    /// <summary>Elements with one of these classes are not searched. Maps to ignoredClasses.</summary>
    public IReadOnlyList<string>? IgnoredClasses { get; set; }

    /// <summary>Changes each expression before it is rendered. Maps to preProcess.</summary>
    public Func<string, string>? PreProcess { get; set; }

    /// <summary>
    /// Called with a message and the error when an expression throws a <see cref="ParseError"/>. Null
    /// writes both to the standard error stream. Maps to errorCallback.
    /// </summary>
    public Action<string, ParseError>? ErrorCallback { get; set; }
}
