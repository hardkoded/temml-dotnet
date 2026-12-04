// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The settings of one render, with defaults applied. Maps to src/Settings.js.</summary>
internal sealed class Settings
{
    private static readonly string[] ForbiddenMacroKeys = ["__proto__", "prototype", "constructor"];

    private readonly bool _trust;

    private readonly Func<TemmlTrustContext, bool>? _trustHandler;

    internal Settings(TemmlOptions? options)
    {
        options ??= new TemmlOptions();
        DisplayMode = options.DisplayMode;
        Annotate = options.Annotate;
        Leqno = options.Leqno;
        ThrowOnError = options.ThrowOnError;
        ErrorColor = options.ErrorColor ?? "#b22222";
        Macros = SanitizeMacros(options.Macros);
        Wrap = options.Wrap switch
        {
            TemmlWrap.Tex => "tex",
            TemmlWrap.Equals => "=",
            _ => "none",
        };
        Xml = options.Xml;
        ColorIsTextColor = options.ColorIsTextColor;
        Strict = options.Strict;
        _trust = options.Trust;
        _trustHandler = options.TrustHandler;
        MaxSize = options.MaxSize is { } maxSize
            ? [maxSize.Em, maxSize.Pt]
            : [double.PositiveInfinity, double.PositiveInfinity];
        MaxExpand = Math.Max(0, options.MaxExpand);
    }

    internal bool DisplayMode { get; }

    internal bool Annotate { get; }

    internal bool Leqno { get; }

    internal bool ThrowOnError { get; }

    internal string ErrorColor { get; }

    /// <summary>The caller's dictionary when one was given, so \gdef persists in it.</summary>
    internal TemmlMacroDictionary Macros { get; set; }

    /// <summary>"none", "tex" or "=".</summary>
    internal string Wrap { get; }

    internal bool Xml { get; }

    internal bool ColorIsTextColor { get; }

    internal bool Strict { get; }

    /// <summary>The em and point limits.</summary>
    internal double[] MaxSize { get; }

    internal int MaxExpand { get; }

    internal bool WrapDelimiterPairs { get; set; } = true;

    /// <summary>
    /// Whether potentially dangerous input is allowed. When the context has a URL, its protocol is filled in
    /// first, and an invalid protocol is never trusted.
    /// </summary>
    internal bool IsTrusted(TemmlTrustContext context)
    {
        if (!string.IsNullOrEmpty(context.Url) && string.IsNullOrEmpty(context.Protocol))
        {
            var protocol = Utils.ProtocolFromUrl(context.Url!);
            if (protocol is null)
            {
                return false;
            }

            context.Protocol = protocol;
        }

        return _trustHandler?.Invoke(context) ?? _trust;
    }

    private static TemmlMacroDictionary SanitizeMacros(TemmlMacroDictionary? macros)
    {
        if (macros is null)
        {
            return new TemmlMacroDictionary();
        }

        foreach (var key in ForbiddenMacroKeys)
        {
            macros.Remove(key);
        }

        return macros;
    }
}
