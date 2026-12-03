// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "An includegraphics builder should work".
/// </summary>
public sealed class ExtensionsTests
{
    // An includegraphics builder should work
    [Fact]
    public void AnIncludegraphicsBuilderShouldWork()
    {
        var img =
            @"\includegraphics[height=0.9em, totalheight=0.9em, width=0.9em, alt=KA logo]{https://cdn.kastatic.org/images/apple-touch-icon-57x57-precomposed.new.png}";
        Expect.ToNotParse(img);
        // no trust
        Expect.ToNotBuild(img);
        Expect.ToParse(img, TrustSettings());
        // no trust
        var markup = StripMathTags(TemmlRenderer.RenderToString(img, TrustSettings()));
        Assert.Equal(
            "<mtext><img src='https://cdn.kastatic.org/images/apple-touch-icon-57x57-precomposed.new.png' alt='KA logo' style=\"height:0.9em;width:0.9em;\"></mtext>",
            markup
        );
    }

    // An HTML extension builder should work
    [Fact]
    public void AnHTMLExtensionBuilderShouldWork()
    {
        var html = @"\id{bar}{x}\class{foo}{x}\style{color: red;}{x}\data{foo=a, bar=b}{x}";
        Expect.ToParse(html, TrustSettings());
        Expect.ToBuild(html, TrustSettings());
        var built = Build(html, TrustSettings())[0]["children"][0]["children"];
        Assert.Equal("bar", built[0]["attributes"]["id"].Text);
        Assert.Contains("foo", built[1]["classes"].Strings);
        Assert.Equal("color: red;", built[2]["attributes"]["style"].Text);
    }

    // A bin parser should work
    [Fact]
    public void ABinParserShouldWork()
    {
        Assert.Equal("bin", Parse("x + y")[1]["family"].Text);
        Assert.Equal("open", Parse("+ x")[0]["family"].Text);
        Assert.Equal("textord", Parse("x + + 2")[3]["type"].Text);
        Assert.Equal("textord", Parse("( + 2")[2]["type"].Text);
        Assert.Equal("textord", Parse("= + 2")[2]["type"].Text);
        Assert.Equal("textord", Parse(@"\sin + 2")[2]["type"].Text);
        Assert.Equal("textord", Parse(", + 2")[2]["type"].Text);
        Assert.Equal("bin", Parse(@"\textcolor{blue}{x}+y")[1]["family"].Text);
        Assert.Equal("mathord", Parse(@"\textcolor{blue}{x+}+y")[2]["type"].Text);
    }

    // A phantom and smash parser should work
    [Fact]
    public void APhantomAndSmashParserShouldWork()
    {
        Assert.Equal("hphantom", Parse(@"\hphantom{a}")[0]["type"].Text);
        Assert.Equal("mathord", Parse(@"a\hphantom{=}b")[2]["type"].Text);
        Assert.Equal("smash", Parse(@"\smash{a}")[0]["type"].Text);
        Assert.Equal("mathord", Parse(@"a\smash{+}b")[2]["type"].Text);
    }

    // A markup generator should work
    [Fact]
    public void AMarkupGeneratorShouldWork()
    {
        // Just a few quick sanity checks here...
        var markup = TemmlRenderer.RenderToString(@"\sigma^2");
        Assert.Equal(-1, markup.IndexOf("<span", StringComparison.Ordinal));
        Assert.Contains("σ", markup, StringComparison.Ordinal);
        // sigma
        Assert.Contains("<math", markup, StringComparison.Ordinal);
    }
}
