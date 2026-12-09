// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "Subscripts and superscripts should parse".
/// </summary>
public sealed class SubscriptsAndSuperscriptsTests
{
    // Subscripts and superscripts should parse
    [Fact]
    public void SubscriptsAndSuperscriptsShouldParse()
    {
        Expect.ToParse("x^2");
        Expect.ToParse("x_3");
        Expect.ToParse("x^2_3");
        Expect.ToParse("x_2^3");
        Expect.ToParse("^3");
        Expect.ToParse("^3+");
        Expect.ToParse("_2");
        Expect.ToParse("^3_2");
        Expect.ToParse("_2^3");
        Expect.ToParse(@"\hskip1em\relax^2");
        var node = Parse("x^2")[0];
        Assert.Equal("supsub", node["type"].Text);
        Assert.True(node["base"].IsDefined);
        Assert.True(node["sup"].IsDefined);
        Assert.False(node["sub"].IsDefined);
        node = Parse("x_3")[0];
        Assert.Equal("supsub", node["type"].Text);
        Assert.True(node["base"].IsDefined);
        Assert.True(node["sub"].IsDefined);
        Assert.False(node["sup"].IsDefined);
        node = Parse("x^2_3")[0];
        Assert.Equal("supsub", node["type"].Text);
        Assert.True(node["base"].IsDefined);
        Assert.True(node["sub"].IsDefined);
        Assert.True(node["sup"].IsDefined);
        Expect.ToParseLike("x^2_3", "x_3^2");
    }

    // Double exponents should not parse
    [Fact]
    public void DoubleExponentsShouldNotParse()
    {
        Expect.ToNotParse("x^x^x");
        Expect.ToNotParse("x_x_x");
        Expect.ToNotParse("x_x^x_x");
        Expect.ToNotParse("x_x^x^x");
        Expect.ToNotParse("x^x_x_x");
        Expect.ToNotParse("x^x_x^x");
    }

    // An invalid function name should throw when throwOnError is true
    [Fact]
    public void AnInvalidFunctionNameShouldThrowWhenThrowOnErrorIsTrue()
    {
        Expect.ToNotParse(@"\?", ThrowOnErrorSettings());
        Expect.ToNotParse(@"\notSupported", ThrowOnErrorSettings());
    }

    // A subsup parser should work correctly with {}s
    [Fact]
    public void ASubsupParserShouldWorkCorrectlyWithS()
    {
        Expect.ToParse("x^{2+3}");
        Expect.ToParse("x_{3-2}");
        Expect.ToParse("x^{2+3}_3");
        Expect.ToParse("x^2_{3-2}");
        Expect.ToParse("x^{2+3}_{3-2}");
        Expect.ToParse("x_{3-2}^{2+3}");
        Expect.ToParse("x_3^{2+3}");
        Expect.ToParse("x_{3-2}^2");
    }

    // A subsup parser should work with nested super/subscripts
    [Fact]
    public void ASubsupParserShouldWorkWithNestedSuperSubscripts()
    {
        Expect.ToParse("x^{x^x}");
        Expect.ToParse("x^{x_x}");
        Expect.ToParse("x_{x^x}");
        Expect.ToParse("x_{x_x}");
    }

    // Empty super and subscripts should work
    [Fact]
    public void EmptySuperAndSubscriptsShouldWork()
    {
        Expect.ToBuild("x^{}");
        Expect.ToBuild("x^{}_{}");
        Expect.ToBuild("x^{}_2");
        Expect.ToBuild("x^2_{}");
        Expect.ToBuild("x_{}");
    }

    // A subsup parser should skip \relax in super/subscripts
    [Fact]
    public void ASubsupParserShouldSkipRelaxInSuperSubscripts()
    {
        Expect.ToParseLike(@"x^\relax 2", "x^2");
        Expect.ToParseLike(@"x_\relax 2", "x_2");
    }

    // A missing super/subscript group should give a ParseError, not a TypeError
    [Theory]
    [InlineData("x^")]
    [InlineData("x_")]
    [InlineData("{x^}")]
    [InlineData(@"\frac{x_}{2}")]
    [InlineData(@"x^\relax")]
    public void AMissingSuperSubscriptGroupShouldGiveAParseErrorNotATypeError(string expr)
    {
        string markup;
        try
        {
            markup = TemmlRenderer.RenderToString(expr);
        }
        catch (Exception e)
        {
            markup = e.ToString();
        }

        Assert.Contains("Expected group after", markup);
    }

    // Deeply nested super and subscripts should have explicit scriptlevel
    [Fact]
    public void DeeplyNestedSuperAndSubscriptsShouldHaveExplicitScriptlevel()
    {
        var nodes = Build("2^{2^{2^{^2}}}");
        Assert.Equal(
            "2",
            nodes[0]["children"][1]["children"][1]["children"][1]["attributes"]["scriptlevel"].Text
        );
        Assert.Equal(
            "2",
            nodes[0]["children"][1]["children"][1]["children"][1]["children"][1]["attributes"][
                "scriptlevel"
            ].Text
        );
        nodes = Build("2_{2_{2_{_2}}}");
        Assert.Equal(
            "2",
            nodes[0]["children"][1]["children"][1]["children"][1]["attributes"]["scriptlevel"].Text
        );
        Assert.Equal(
            "2",
            nodes[0]["children"][1]["children"][1]["children"][1]["children"][1]["attributes"][
                "scriptlevel"
            ].Text
        );
    }

    // A row builder should work when given a document fragment
    [Fact]
    public void ARowBuilderShouldWorkWhenGivenADocumentFragment()
    {
        Assert.Equal(2, Build("x^{color{red}{hello}}")[0]["children"].Length);
        Assert.Equal("mrow", Build("x^{color{red}{hello}}")[0]["children"][1]["type"].Text);
    }

    // A subscript and superscript tree-builder should not fail when there is no nucleus
    [Fact]
    public void ASubscriptAndSuperscriptTreeBuilderShouldNotFailWhenThereIsNoNucleus()
    {
        Expect.ToParse("^3");
        Expect.ToParse("_2");
        Expect.ToParse("^3_2");
        Expect.ToParse("_2^3");
        Expect.ToBuild("^3");
        Expect.ToBuild("_2");
        Expect.ToBuild("^3_2");
        Expect.ToBuild("_2^3");
    }

    // A subsup parser should work with Unicode (sub|super)script characters
    [Fact]
    public void ASubsupParserShouldWorkWithUnicodeSubSuperScriptCharacters()
    {
        Expect.ToBuildLike(
            "A² + B²⁺³ + ²C + E₂³ + F₂₊₃",
            "A^{2} + B^{2+3} + ^{2}C + E_{2}^{3} + F_{2+3}"
        );
        Expect.ToParse(@"\text{B²⁺³}");
        Expect.ToBuild(@"\text{B²⁺³}");
    }

    // A text builder should consolidate mtext elements when possible
    [Fact]
    public void ATextBuilderShouldConsolidateMtextElementsWhenPossible()
    {
        var nodes = Build(@"\text{He\'{A} l\textbf{l}ó w{orl}d}");
        Assert.Equal(1, nodes.Length);
        Assert.Equal("mrow", nodes[0]["type"].Text);
        Assert.Equal(3, nodes[0]["children"].Length);
    }

    // A supsub parser should merge a numeric base with a preceding number
    [Fact]
    public void ASupsubParserShouldMergeANumericBaseWithAPrecedingNumber()
    {
        Assert.Contains(
            "<mn>123</mn>",
            TemmlRenderer.RenderToString("123^4"),
            StringComparison.Ordinal
        );
    }

    // A parser with limit controls should fail when the limit control is not preceded by an op node
    [Fact]
    public void AParserWithLimitControlsShouldFailWhenTheLimitControlIsNotPrecededByAnOpNode()
    {
        Expect.ToNotParse(@"3\nolimits_2^2");
        Expect.ToNotParse(@"\sqrt\limits_2^2");
        Expect.ToNotParse(@"45 +\nolimits 45");
    }

    // A parser with limit controls should parse when the limit control directly follows an op node
    [Fact]
    public void AParserWithLimitControlsShouldParseWhenTheLimitControlDirectlyFollowsAnOpNode()
    {
        Expect.ToParse(@"\int\limits_2^2 3");
        Expect.ToParse(@"\sum\nolimits_3^4 4");
    }

    // A parser with limit controls should parse when the limit control is in the sup/sub area of an op node
    [Fact]
    public void AParserWithLimitControlsShouldParseWhenTheLimitControlIsInTheSupSubAreaOfAnOpNode()
    {
        Expect.ToParse(@"\int_2^2\limits");
        Expect.ToParse(@"\int^2\nolimits_2");
        Expect.ToParse(@"\int_2\limits^2");
    }

    // A parser with limit controls should allow multiple limit controls in the sup/sub area of an op node
    [Fact]
    public void AParserWithLimitControlsShouldAllowMultipleLimitControlsInTheSupSubAreaOfAnOpNode()
    {
        Expect.ToParse(@"\int_2\nolimits^2\limits 3");
        Expect.ToParse(@"\int\nolimits\limits_2^2");
        Expect.ToParse(@"\int\limits\limits\limits_2^2");
    }

    // A parser with limit controls should have the rightmost limit control determine the limits property of the preceding op node
    [Fact]
    public void AParserWithLimitControlsShouldHaveTheRightmostLimitControlDetermineTheLimitsPropertyOfThePrecedingOpNode()
    {
        Assert.True(Parse(@"\int\nolimits\limits_2^2")[0]["base"]["limits"].Bool);
        Assert.False(Parse(@"\int\limits_2\nolimits^2")[0]["base"]["limits"].Bool);
    }
}
