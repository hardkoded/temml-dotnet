// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml.Tests.UnitTest;

/// <summary>
/// The helpers at the top of <c>test/unit-test.cjs</c>.
/// </summary>
internal static class UnitTestHelpers
{
    // As in upstream, the settings of the unit tests wrap lines like TeX unless a test says otherwise.
    public static TemmlOptions DefaultSettings() => new() { Wrap = TemmlWrap.Tex };

    public static TemmlOptions StrictSettings() => new() { Wrap = TemmlWrap.Tex, Strict = true };

    public static TemmlOptions DisplayModeSettings() =>
        new() { Wrap = TemmlWrap.Tex, DisplayMode = true };

    public static TemmlOptions TrustSettings() => new() { Wrap = TemmlWrap.Tex, Trust = true };

    public static TemmlOptions WrapSettings(TemmlWrap wrap) => new() { Wrap = wrap };

    public static TemmlOptions ThrowOnErrorSettings() =>
        new() { Wrap = TemmlWrap.Tex, ThrowOnError = true };

    /// <summary>Maps to <c>parse</c>: the internal parse tree of an expression.</summary>
    public static TreeValue Parse(string expression, TemmlOptions? options = null) =>
        new(TemmlRenderer.GenerateParseTree(expression, options ?? DefaultSettings()));

    /// <summary>Maps to <c>build</c>: the children of the MathML tree, or the error node.</summary>
    public static TreeValue Build(string expression, TemmlOptions? options = null)
    {
        var tree = new TreeValue(TemmlRenderer.RenderToMathMLTree(expression, options));
        return tree["classes"].Strings.Contains("temml-error") ? tree : tree["children"];
    }

    /// <summary>Maps to the <c>{ tokens, numArgs }</c> macro objects of the tests.</summary>
    public static TemmlMacro ExpansionMacro(int numArgs, params string[] tokens) =>
        new TemmlMacroExpansion(tokens.Select(text => new TemmlToken(text)).ToList(), numArgs);

    /// <summary>Maps to <c>markup.replace(mathTagRegEx, "")</c>.</summary>
    public static string StripMathTags(string markup) =>
        Regex.Replace(markup, "</?math>", string.Empty, RegexOptions.None, Expect.MatchTimeout);
}
