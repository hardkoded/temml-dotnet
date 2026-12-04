// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to the <c>Expect</c> class of <c>test/unit-test.cjs</c>. The other matchers are plain xUnit assertions.
/// </summary>
internal static class Expect
{
    public static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(5);

    private const string ErrorColor = "#b22222";

    public static void ToParse(string expression, TemmlOptions? options = null)
    {
        var tree = UnitTestHelpers.Parse(expression, options);
        Assert.False(IsErrorTree(tree), expression + " does not parse.");
    }

    public static void ToNotParse(string expression, TemmlOptions? options = null) =>
        Assert.False(
            Succeeds(() => !IsErrorTree(UnitTestHelpers.Parse(expression, options))),
            expression + " parses!"
        );

    public static void ToParseLike(string expression, string other, TemmlOptions? options = null)
    {
        // As upstream, both parses share the settings, and with them the macros.
        options ??= UnitTestHelpers.DefaultSettings();
        var expected = TreeValue.Serialize(TemmlRenderer.GenerateParseTree(expression, options));
        var actual = TreeValue.Serialize(TemmlRenderer.GenerateParseTree(other, options));
        Assert.True(
            expected == actual,
            expression + " does not parse like " + other + "\n" + expected + "\n" + actual
        );
    }

    public static void ToBuild(string expression, TemmlOptions? options = null)
    {
        var tree = BuildTree(expression, options);
        Assert.False(IsErrorNode(tree), expression + " does not build.");
    }

    public static void ToNotBuild(string expression, TemmlOptions? options = null) =>
        Assert.False(
            Succeeds(() => !IsErrorNode(BuildTree(expression, options))),
            expression + " builds!"
        );

    public static void ToBuildLike(string expression, string other, TemmlOptions? options = null)
    {
        var expected = TreeValue.Serialize(
            UnitTestHelpers.Build(expression, options ?? UnitTestHelpers.DefaultSettings()).Value
        );
        var actual = TreeValue.Serialize(
            UnitTestHelpers.Build(other, options ?? UnitTestHelpers.DefaultSettings()).Value
        );
        Assert.True(
            expected == actual,
            expression + " does not build like " + other + "\n" + expected + "\n" + actual
        );
    }

    public static void ToBeCloseTo(double expected, double actual) =>
        Assert.True(Math.Abs(expected - actual) < 0.005, actual + " is not close to " + expected);

    public static Regex Pattern(string pattern) => new(pattern, RegexOptions.None, MatchTimeout);

    public static int CountOf(string text, string fragment) =>
        Pattern(Regex.Escape(fragment)).Matches(text).Count;

    private static TreeValue BuildTree(string expression, TemmlOptions? options) =>
        new(
            TemmlRenderer.RenderToMathMLTree(
                expression,
                options ?? UnitTestHelpers.DefaultSettings()
            )
        );

    private static bool IsErrorNode(TreeValue tree) =>
        tree["classes"].Strings.FirstOrDefault() == "temml-error";

    private static bool IsErrorTree(TreeValue tree) =>
        tree.Length == 1 && tree[0].TryGet("color")?.Value as string == ErrorColor;

    // Upstream counts any exception as a failure to parse or build.
    private static bool Succeeds(Func<bool> action)
    {
        try
        {
            return action();
        }
        catch (Exception exception) when (exception is not NotImplementedException)
        {
            return false;
        }
    }
}
