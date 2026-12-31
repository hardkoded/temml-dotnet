// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A boxed builder should work".
/// </summary>
public sealed class EnclosuresAndPhantomsTests
{
    // A boxed builder should work
    [Fact]
    public void ABoxedBuilderShouldWork()
    {
        Expect.ToParse(@"\boxed{x}");
        Expect.ToParse(@"\boxed{x^2}");
        Expect.ToParse(@"\boxed{x}^2");
        Expect.ToParse(@"\boxed x");
        Expect.ToBuild(@"\boxed{x}");
        Expect.ToBuild(@"\boxed{x^2}");
        Expect.ToBuild(@"\boxed{x}^2");
        Expect.ToBuild(@"\boxed x");
    }

    // A boxed parser should produce enclose
    [Fact]
    public void ABoxedParserShouldProduceEnclose()
    {
        Assert.Equal("enclose", Parse(@"\boxed{x^2}")[0]["type"].Text);
    }

    // An fbox parser, unlike a boxed parser, should fail when given math
    [Fact]
    public void AnFboxParserUnlikeABoxedParserShouldFailWhenGivenMath()
    {
        Expect.ToNotParse(@"\fbox{\frac a b}", StrictSettings());
    }

    // A colorbox parser should not fail, given a text argument
    [Fact]
    public void AColorboxParserShouldNotFailGivenATextArgument()
    {
        Expect.ToParse(@"\colorbox{red}{a b}");
        Expect.ToParse(@"\colorbox{red}{x}^2");
        Expect.ToParse(@"\colorbox{red} x");
    }

    // A colorbox parser should fail, given math
    [Fact]
    public void AColorboxParserShouldFailGivenMath()
    {
        Expect.ToNotParse(@"\colorbox{red}{\frac a b}", StrictSettings());
    }

    // A colorbox parser should parse a color
    [Fact]
    public void AColorboxParserShouldParseAColor()
    {
        Expect.ToParse(@"\colorbox{red}{a b}");
        Expect.ToParse(@"\colorbox{Periwinkle}{a b}");
        Expect.ToParse(@"\colorbox{#197}{a b}");
        Expect.ToParse(@"\colorbox{#1a9b7c}{a b}");
        Expect.ToParse(@"\colorbox{1a9b7c}{a b}");
    }

    // A colorbox parser should produce enclose
    [Fact]
    public void AColorboxParserShouldProduceEnclose()
    {
        Assert.Equal("enclose", Parse(@"\colorbox{red}{a b}")[0]["type"].Text);
    }

    // An fcolorbox parser should not fail, given a text argument
    [Fact]
    public void AnFcolorboxParserShouldNotFailGivenATextArgument()
    {
        Expect.ToParse(@"\fcolorbox{red}{yellow}{a b}");
    }

    // An fcolorbox parser should read both colors when given a color model
    [Fact]
    public void AnFcolorboxParserShouldReadBothColorsWhenGivenAColorModel()
    {
        var node = Parse(@"\fcolorbox[rgb]{1,0,0}{0.8,1,0.8}{a b}")[0];
        Assert.Equal("#ff0000", node["borderColor"].Text);
        Assert.Equal("#ccffcc", node["backgroundColor"].Text);
    }

    // A strike-through builder should work
    [Fact]
    public void AStrikeThroughBuilderShouldWork()
    {
        Expect.ToParse(@"\cancel{x}");
        Expect.ToParse(@"\cancel{x^2}");
        Expect.ToParse(@"\cancel{x}^2");
        Expect.ToParse(@"\cancel x");
        Expect.ToBuild(@"\cancel{x}");
        Expect.ToBuild(@"\cancel{x^2}");
        Expect.ToBuild(@"\cancel{x}^2");
        Expect.ToBuild(@"\cancel x");
    }

    // A strike-through parser should produce enclose
    [Fact]
    public void AStrikeThroughParserShouldProduceEnclose()
    {
        Assert.Equal("enclose", Parse(@"\cancel{a b}")[0]["type"].Text);
    }

    // A strike-through parser should be grouped more tightly than supsubs
    [Fact]
    public void AStrikeThroughParserShouldBeGroupedMoreTightlyThanSupsubs()
    {
        Assert.Equal("supsub", Parse(@"\cancel x^2")[0]["type"].Text);
        Expect.ToParse(@"\cancelto{5}{4}");
        Expect.ToBuild(@"\cancelto{5}{4}");
    }

    // \cancelto should color all its parts, but only if there is a color
    [Fact]
    public void CanceltoShouldColorAllItsPartsButOnlyIfThereIsAColor()
    {
        Assert.DoesNotContain("undefined", TemmlRenderer.RenderToString(@"\cancelto{5}{4}"));
        var markup = TemmlRenderer.RenderToString(@"\textcolor{blue}{\cancelto{5}{4}}");
        Assert.Contains("class=\"ff-narrow\" style=\"color:#0000FF;\"><mn>4</mn>", markup);
        Assert.Contains("class=\"tml-cancelto\" style=\"color:#0000FF;", markup);
        Assert.Contains("<mn style=\"color:#0000FF;\">5</mn>", markup);
    }

    // An actuarial angle parser should not fail in math mode
    [Fact]
    public void AnActuarialAngleParserShouldNotFailInMathMode()
    {
        Expect.ToParse(@"a_{\angl{n}}");
    }

    // An actuarial angle parser should fail in text mode
    [Fact]
    public void AnActuarialAngleParserShouldFailInTextMode()
    {
        Expect.ToNotParse(@"\text{a_{\angl{n}}}");
    }

    // An actuarial angle builder should work
    [Fact]
    public void AnActuarialAngleBuilderShouldWork()
    {
        Expect.ToParse(@"a_{\angl{n}}");
    }

    // A phase parser should not fail in math mode
    [Fact]
    public void APhaseParserShouldNotFailInMathMode()
    {
        Expect.ToParse(@"\phase{-78.2^\circ}");
    }

    // A phase parser should fail in text mode
    [Fact]
    public void APhaseParserShouldFailInTextMode()
    {
        Expect.ToNotParse(@"\text{\phase{-78.2^\circ}}");
    }

    // A phase builder should work
    [Fact]
    public void APhaseBuilderShouldWork()
    {
        Expect.ToParse(@"\phase{-78.2^\circ}");
    }

    // A phantom builder should work
    [Fact]
    public void APhantomBuilderShouldWork()
    {
        Expect.ToParse(@"\phantom{x}");
        Expect.ToParse(@"\phantom{x^2}");
        Expect.ToParse(@"\phantom{x}^2");
        Expect.ToParse(@"\phantom x");
        Expect.ToParse(@"\hphantom{x}");
        Expect.ToParse(@"\hphantom{x^2}");
        Expect.ToParse(@"\hphantom{x}^2");
        Expect.ToParse(@"\hphantom x");
        Expect.ToBuild(@"\phantom{x}");
        Expect.ToBuild(@"\phantom{x^2}");
        Expect.ToBuild(@"\phantom{x}^2");
        Expect.ToBuild(@"\phantom x");
        Expect.ToBuild(@"\hphantom{x}");
        Expect.ToBuild(@"\hphantom{x^2}");
        Expect.ToBuild(@"\hphantom{x}^2");
        Expect.ToBuild(@"\hphantom x");
    }

    // A phantom parser should produce phantom
    [Fact]
    public void APhantomParserShouldProducePhantom()
    {
        Assert.Equal("phantom", Parse(@"\phantom{x^2}")[0]["type"].Text);
    }

    // A smash builder should work
    [Fact]
    public void ASmashBuilderShouldWork()
    {
        Expect.ToParse(@"\smash{x}");
        Expect.ToParse(@"\smash{x^2}");
        Expect.ToParse(@"\smash{x}^2");
        Expect.ToParse(@"\smash x");
        Expect.ToParse(@"\smash[b]{x}");
        Expect.ToParse(@"\smash[b]{x^2}");
        Expect.ToParse(@"\smash[b]{x}^2");
        Expect.ToParse(@"\smash[b] x");
        Expect.ToParse(@"\smash[]{x}");
        Expect.ToParse(@"\smash[]{x^2}");
        Expect.ToParse(@"\smash[]{x}^2");
        Expect.ToParse(@"\smash[] x");
        Expect.ToBuild(@"\smash{x}");
        Expect.ToBuild(@"\smash{x^2}");
        Expect.ToBuild(@"\smash{x}^2");
        Expect.ToBuild(@"\smash x");
        Expect.ToBuild(@"\smash[b]{x}");
        Expect.ToBuild(@"\smash[b]{x^2}");
        Expect.ToBuild(@"\smash[b]{x}^2");
        Expect.ToBuild(@"\smash[b] x");
        Expect.ToBuild(@"\smash[]{x}");
        Expect.ToBuild(@"\smash[]{x^2}");
        Expect.ToBuild(@"\smash[]{x}^2");
        Expect.ToBuild(@"\smash[] x");
    }

    // A smash parser should produce smash
    [Fact]
    public void ASmashParserShouldProduceSmash()
    {
        Assert.Equal("smash", Parse(@"\smash{x^2}")[0]["type"].Text);
    }
}
