// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "The maxSize setting should clamp size when set".
/// </summary>
public sealed class SettingsTests
{
    // The maxSize setting should clamp size when set
    [Fact]
    public void TheMaxSizeSettingShouldClampSizeWhenSet()
    {
        var rule = @"\rule{999em}{999em}";
        var markup = TemmlRenderer.RenderToString(
            rule,
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxSize = (5, 80) }
        );
        Assert.Contains("width=\"5em\"", markup, StringComparison.Ordinal);
        Assert.Contains("height=\"5em\"", markup, StringComparison.Ordinal);
    }

    // The maxSize setting should clamp absolute units
    [Theory]
    [InlineData("2in")]
    [InlineData("4cm")]
    [InlineData("40mm")]
    [InlineData("110px")]
    [InlineData("81bp")]
    public void TheMaxSizeSettingShouldClampAbsoluteUnits(string size)
    {
        var markup = TemmlRenderer.RenderToString(
            @"\rule{" + size + "}{1em}",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxSize = (5, 80) }
        );
        Assert.Contains("width=\"80pt\"", markup, StringComparison.Ordinal);
    }

    // The maxSize setting should not change absolute sizes below the limit
    [Theory]
    [InlineData("1in")]
    [InlineData("2cm")]
    [InlineData("20mm")]
    [InlineData("100px")]
    public void TheMaxSizeSettingShouldNotChangeAbsoluteSizesBelowTheLimit(string size)
    {
        var markup = TemmlRenderer.RenderToString(
            @"\rule{" + size + "}{1em}",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxSize = (5, 80) }
        );
        Assert.Contains("width=\"" + size + "\"", markup, StringComparison.Ordinal);
    }

    // The maxSize setting should not clamp size when not set
    [Fact]
    public void TheMaxSizeSettingShouldNotClampSizeWhenNotSet()
    {
        var rule = @"\rule{999em}{999em}";
        var markup = TemmlRenderer.RenderToString(rule);
        Assert.DoesNotContain("width=\"5em\"", markup, StringComparison.Ordinal);
        Assert.DoesNotContain("height=\"5em\"", markup, StringComparison.Ordinal);
    }

    // The maxSize setting should make zero-width rules if a negative maxSize is passed
    [Fact]
    public void TheMaxSizeSettingShouldMakeZeroWidthRulesIfANegativeMaxSizeIsPassed()
    {
        var rule = @"\rule{999em}{999em}";
        var markup = TemmlRenderer.RenderToString(
            rule,
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxSize = (-5, -80) }
        );
        Assert.Contains("width=\"0em\"", markup, StringComparison.Ordinal);
        Assert.Contains("height=\"0em\"", markup, StringComparison.Ordinal);
    }

    // The maxExpand setting should prevent expansion
    [Fact]
    public void TheMaxExpandSettingShouldPreventExpansion()
    {
        Expect.ToParse(@"\def\foo{1}\foo");
        Expect.ToBuild(@"\def\foo{1}\foo");
        Expect.ToParse(
            @"\def\foo{1}\foo",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxExpand = 1 }
        );
        Expect.ToNotParse(
            @"\def\foo{1}\foo",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxExpand = 0 }
        );
    }

    // The maxExpand setting should prevent infinite loops
    [Fact]
    public void TheMaxExpandSettingShouldPreventInfiniteLoops()
    {
        Expect.ToNotParse(
            @"\def\foo{\foo}\foo",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxExpand = 10 }
        );
        Expect.ToNotParse(
            @"\edef0{x}\edef0{00}\edef0{00}\edef0{00}\edef0{00}",
            new TemmlOptions { Wrap = TemmlWrap.Tex, MaxExpand = 10 }
        );
    }

    // The \mathchoice function should render as if there is nothing other in display math
    [Fact]
    public void TheMathchoiceFunctionShouldRenderAsIfThereIsNothingOtherInDisplayMath()
    {
        var cmd = @"\sum_{k = 0}^{\infty} x^k";
        Expect.ToBuildLike(
            @"\displaystyle\mathchoice{" + cmd + "}{T}{S}{SS}",
            @"\displaystyle" + cmd
        );
    }

    // The \mathchoice function should render as if there is nothing other in text
    [Fact]
    public void TheMathchoiceFunctionShouldRenderAsIfThereIsNothingOtherInText()
    {
        var cmd = @"\sum_{k = 0}^{\infty} x^k";
        Expect.ToBuildLike(@"\textstyle\mathchoice{D}{" + cmd + "}{S}{SS}", @"\textstyle" + cmd);
    }

    // The \mathchoice function should render as if there is nothing other in scriptstyle
    [Fact]
    public void TheMathchoiceFunctionShouldRenderAsIfThereIsNothingOtherInScriptstyle()
    {
        var cmd = @"\sum_{k = 0}^{\infty} x^k";
        Expect.ToBuildLike(
            @"\scriptstyle\mathchoice{D}{T}{" + cmd + "}{SS}",
            @"\scriptstyle" + cmd
        );
    }

    // The \mathchoice function should render as if there is nothing other in scriptscriptstyle
    [Fact]
    public void TheMathchoiceFunctionShouldRenderAsIfThereIsNothingOtherInScriptscriptstyle()
    {
        var cmd = @"\sum_{k = 0}^{\infty} x^k";
        Expect.ToBuildLike(
            @"\scriptscriptstyle\mathchoice{D}{T}{S}{" + cmd + "}",
            @"\scriptscriptstyle" + cmd
        );
    }
}
