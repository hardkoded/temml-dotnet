// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "An accent parser should work".
/// </summary>
public sealed class AccentsAndStretchyTests
{
    // An accent parser should work
    [Fact]
    public void AnAccentParserShouldWork()
    {
        Expect.ToParse(@"\vec{x}");
        Expect.ToParse(@"\vec{x^2}");
        Expect.ToParse(@"\vec{x}^2");
        Expect.ToParse(@"\vec x");
        Assert.Equal("accent", Parse(@"\vec x")[0]["type"].Text);
        Assert.Equal("supsub", Parse(@"\vec x^2")[0]["type"].Text);
        Expect.ToParse(@"\widehat{x}");
        Expect.ToParse(@"\widehat{xy}");
        Expect.ToParse(@"\widehat{\mathbf{Y}}");
        Expect.ToParse(@"\widecheck{x}");
        Expect.ToParse(@"\overrightarrow{x}");
    }

    // An accent builder should work
    [Fact]
    public void AnAccentBuilderShouldWork()
    {
        Expect.ToParse(@"\vec{x}");
        Expect.ToParse(@"\vec{x}^2");
        Expect.ToParse(@"\vec{x}_2");
        Expect.ToParse(@"\vec{x}_2^2");
        Expect.ToBuild(@"\vec{x}");
        Expect.ToBuild(@"\vec{x}^2");
        Expect.ToBuild(@"\vec{x}_2");
        Expect.ToBuild(@"\vec{x}_2^2");
        Expect.ToBuild(@"\widehat{x}");
        Expect.ToBuild(@"\widehat{xy}");
        Expect.ToBuild(@"\widehat{\mathbf{Y}}");
        Expect.ToBuild(@"\widetilde{_1}");
        Expect.ToBuild(@"\widehat{^2}");
        Expect.ToBuild(@"\widecheck{_1}");
        Expect.ToBuild(@"\utilde{_1}");
        Expect.ToBuild(@"\widetilde{\text{m$_1$}}");
        Assert.Equal("mover", Build(@"\vec x")[0]["type"].Text);
    }

    // An extensible arrow builder should work
    [Fact]
    public void AnExtensibleArrowBuilderShouldWork()
    {
        Expect.ToParse(@"\xrightarrow{x}");
        Expect.ToParse(@"\xrightarrow{x^2}");
        Expect.ToParse(@"\xrightarrow{x}^2");
        Expect.ToParse(@"\xrightarrow x");
        Expect.ToParse(@"\xrightarrow[under]{over}");
        Expect.ToBuild(@"\xrightarrow{x}");
        Expect.ToBuild(@"\xrightarrow{x^2}");
        Expect.ToBuild(@"\xrightarrow{x}^2");
        Expect.ToBuild(@"\xrightarrow x");
        Expect.ToBuild(@"\xrightarrow[under]{over}");
    }

    // An extensible arrow parser should be grouped more tightly than supsubs
    [Fact]
    public void AnExtensibleArrowParserShouldBeGroupedMoreTightlyThanSupsubs()
    {
        Assert.Equal("supsub", Parse(@"\xrightarrow x^2")[0]["type"].Text);
    }

    // An extensible arrow builder should produce munderover
    [Fact]
    public void AnExtensibleArrowBuilderShouldProduceMunderover()
    {
        Assert.Equal(
            "munderover",
            Build(@"\xrightarrow [under]{over}")[0]["children"][1]["type"].Text
        );
    }

    // A horizontal brace builder should work
    [Fact]
    public void AHorizontalBraceBuilderShouldWork()
    {
        Expect.ToParse(@"\overbrace{x}");
        Expect.ToParse(@"\overbrace{x^2}");
        Expect.ToParse(@"\overbrace{x}^2");
        Expect.ToParse(@"\overbrace x");
        Expect.ToParse(@"\underbrace{x}_2");
        Expect.ToParse(@"\underbrace{x}_2^2");
        Expect.ToBuild(@"\overbrace{x}");
        Expect.ToBuild(@"\overbrace{x^2}");
        Expect.ToBuild(@"\overbrace{x}^2");
        Expect.ToBuild(@"\overbracket{x}^2");
        Expect.ToBuild(@"\overbrace x");
        Expect.ToBuild(@"\underbrace{x}_2");
        Expect.ToBuild(@"\underbracket{x}_2");
        Expect.ToBuild(@"\underbrace{x}_2^2");
    }

    // A horizontal brace parser should be grouped more tightly than supsubs
    [Fact]
    public void AHorizontalBraceParserShouldBeGroupedMoreTightlyThanSupsubs()
    {
        Assert.Equal("supsub", Parse(@"\overbrace x^2")[0]["type"].Text);
    }

    // A horizontal brace builder should produce mover
    [Fact]
    public void AHorizontalBraceBuilderShouldProduceMover()
    {
        Assert.Equal("mover", Build(@"\overbrace x")[0]["type"].Text);
    }
}
