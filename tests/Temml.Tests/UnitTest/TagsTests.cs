// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "\tag support should fail outside display mode".
/// </summary>
public sealed class TagsTests
{
    // \tag support should fail outside display mode
    [Fact]
    public void TagSupportShouldFailOutsideDisplayMode()
    {
        Expect.ToNotParse(@"\tag{hi}x+y");
    }

    // \tag support should fail with multiple tags
    [Fact]
    public void TagSupportShouldFailWithMultipleTags()
    {
        Expect.ToNotParse(@"\tag{1}\tag{2}x+y", DisplayModeSettings());
    }

    // \tag should build
    [Fact]
    public void TagShouldBuild()
    {
        Expect.ToParse(@"\tag{hi}x+y", DisplayModeSettings());
        Expect.ToBuild(@"\tag{hi}x+y", DisplayModeSettings());
    }

    // \tag support should ignore location of \tag
    [Fact]
    public void TagSupportShouldIgnoreLocationOfTag()
    {
        Expect.ToParseLike(@"\tag{hi}x+y", @"x+y\tag{hi}", DisplayModeSettings());
    }

    // \tag support should handle \tag* like \tag
    [Fact]
    public void TagSupportShouldHandleTagLikeTag()
    {
        Expect.ToParseLike(@"\tag{hi}x+y", @"\tag*{({hi})}x+y", DisplayModeSettings());
    }

    // \tag support should add tml-tageqn class
    [Fact]
    public void TagSupportShouldAddTmlTageqnClass()
    {
        Assert.Contains(
            "tml-tageqn",
            TemmlRenderer.RenderToString(@"\tag{hi}x+y", DisplayModeSettings()),
            StringComparison.Ordinal
        );
    }

    // leqno rendering option should differ from default
    [Fact]
    public void LeqnoRenderingOptionShouldDifferFromDefault()
    {
        // In the table row, read the left cell instead of the right cell.
        var node = Build(
            @"\tag{hi}x+y",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                DisplayMode = true,
                Leqno = true,
            }
        )[0]["children"][0]["children"][0]["children"][0];
        Assert.Contains("tml-tag", node["classes"].Strings);
    }

    // \@binrel automatic bin/rel/ord should generate proper class
    [Fact]
    public void BinrelAutomaticBinRelOrdShouldGenerateProperClass()
    {
        Assert.Equal("mbin", Parse(@"L\@binrel+xR")[1]["mclass"].Text);
        Assert.Equal("mrel", Parse(@"L\@binrel=xR")[1]["mclass"].Text);
        Assert.Equal("mord", Parse(@"L\@binrel xxR")[1]["mclass"].Text);
        Assert.Equal("mrel", Parse(@"L\@binrel=xR")[1]["mclass"].Text);
        Assert.Equal("mbin", Parse(@"L\@binrel{+}{x}R")[1]["mclass"].Text);
        Assert.Equal("mrel", Parse(@"L\@binrel{=}{x}R")[1]["mclass"].Text);
        Assert.Equal("mord", Parse(@"L\@binrel{z}{x}R")[1]["mclass"].Text);
    }
}
