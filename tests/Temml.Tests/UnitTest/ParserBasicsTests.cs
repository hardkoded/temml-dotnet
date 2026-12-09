// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "Parser should work".
/// </summary>
public sealed class ParserBasicsTests
{
    // Parser should work
    [Fact]
    public void ParserShouldWork()
    {
        Expect.ToParse("");
        Expect.ToParse("1234|/@.`abcdefgzABCDEFGZ");
    }

    // Parser should ignore whitespace
    [Fact]
    public void ParserShouldIgnoreWhitespace()
    {
        Expect.ToParseLike("    x    y    ", "xy");
        Expect.ToParseLike("    x   ^ y    ", "x^y");
        Expect.ToParseLike("\u00A0\uFE0E" + "x   ^ y    ", "x^y");
    }

    // Temml should consolidate numbers into a single <mn> element
    [Fact]
    public void TemmlShouldConsolidateNumbersIntoASingleMnElement()
    {
        var markup = TemmlRenderer.RenderToString("12.34");
        Assert.Equal("<math><mn>12.34</mn></math>", markup);
        markup = TemmlRenderer.RenderToString("24^3");
        Assert.Equal("<math><msup><mn>24</mn><mn>3</mn></msup></math>", markup);
        markup = TemmlRenderer.RenderToString("1{,}000.2");
        Assert.Equal("<math><mn>1,000.2</mn></math>", markup);
        markup = TemmlRenderer.RenderToString("1 000.2");
        Assert.Equal("<math><mn>1000.2</mn></math>", markup);
        markup = TemmlRenderer.RenderToString("1\u2008000.2");
        Assert.Equal("<math><mn>1\u2008000.2</mn></math>", markup);
        markup = TemmlRenderer.RenderToString("1,000.2");
        Assert.Equal("<math><mn>1,000.2</mn></math>", markup);
    }

    // Temml should split numbers if a space follows a comma
    [Fact]
    public void TemmlShouldSplitNumbersIfASpaceFollowsAComma()
    {
        var markup = TemmlRenderer.RenderToString("12, 340");
        Assert.Equal(
            "<math><mrow><mn>12</mn><mo separator=\"true\">,</mo><mn>340</mn></mrow></math>",
            markup
        );
    }

    // In strict mode, Temml should treat every bare comma as punctuation, as TeX does
    [Fact]
    public void InStrictModeTemmlShouldTreatEveryBareCommaAsPunctuationAsTeXDoes()
    {
        var options = new TemmlOptions { Strict = true };
        var markup = TemmlRenderer.RenderToString("1,000.2", options);
        Assert.Equal(
            "<math><mrow><mn>1</mn><mo separator=\"true\">,</mo><mn>000.2</mn></mrow></math>",
            markup
        );
        markup = TemmlRenderer.RenderToString("(0,1)", options);
        Assert.Equal(
            "<math><mrow><mo fence=\"true\" form=\"prefix\" stretchy=\"false\">(</mo><mn>0</mn><mo separator=\"true\">,</mo><mn>1</mn><mo fence=\"true\" form=\"postfix\" stretchy=\"false\">)</mo></mrow></math>",
            markup
        );
        markup = TemmlRenderer.RenderToString("x_{1,2}", options);
        Assert.Equal(
            "<math><msub><mi>x</mi><mrow><mn>1</mn><mo separator=\"true\">,</mo><mn>2</mn></mrow></msub></math>",
            markup
        );
    }

    // In strict mode, Temml should still consolidate a braced comma into a number
    [Fact]
    public void InStrictModeTemmlShouldStillConsolidateABracedCommaIntoANumber()
    {
        var markup = TemmlRenderer.RenderToString(
            "1{,}000.2",
            new TemmlOptions { Strict = true }
        );
        Assert.Equal("<math><mn>1,000.2</mn></math>", markup);
    }

    // Parser should build a list of ords
    [Fact]
    public void ParserShouldBuildAListOfOrds()
    {
        var ords = Parse("1234|@.`abcdefgzABCDEFGZ");
        for (var i = 0; i < ords.Length; i++)
        {
            Assert.Equal("ord", ords[i]["type"].Text.Substring(4));
        }
    }

    // Parser should build bins
    [Fact]
    public void ParserShouldBuildBins()
    {
        var nodes = Parse(@"1 + 2 - 3 * 4 \cdot 5 \pm 6 \div 7");
        for (var i = 1; i < nodes.Length; i += 2)
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("bin", nodes[i]["family"].Text);
        }
    }

    // Asterisk, *, should render as U+2217 in math mode
    [Fact]
    public void AsteriskShouldRenderAsU2217InMathMode()
    {
        var markup = TemmlRenderer.RenderToString(@"*, \ast, x^*, x^\ast");
        Assert.Equal(-1, markup.IndexOf("*", StringComparison.Ordinal));
    }

    // Asterisk, *, should render as U+002A in text mode
    [Fact]
    public void AsteriskShouldRenderAsU002AInTextMode()
    {
        var markup = TemmlRenderer.RenderToString(@"\text{*}");
        Assert.True(markup.IndexOf("*", StringComparison.Ordinal) > -1);
    }

    // Parser should change bins to opens when they should be unary
    [Fact]
    public void ParserShouldChangeBinsToOpensWhenTheyShouldBeUnary()
    {
        var nodes = Parse(@"a = -1 \ast (-4) \pm {+5} + \sin -2 x^{-2} \ast 3 \sum -c + \dots + d");
        foreach (var i in new[] { 4, 6, 8, 13, 18, 20 })
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("bin", nodes[i]["family"].Text);
        }
        Assert.Equal("atom", nodes[2]["type"].Text);
        Assert.Equal("open", nodes[2]["family"].Text);
        Assert.Equal("atom", nodes[5]["body"][0]["type"].Text);
        Assert.Equal("open", nodes[5]["body"][0]["family"].Text);
        Assert.Equal("atom", nodes[7]["body"][0]["type"].Text);
        Assert.Equal("open", nodes[7]["body"][0]["family"].Text);
        Assert.Equal("atom", nodes[10]["type"].Text);
        Assert.Equal("open", nodes[10]["family"].Text);
    }

    // Parser should build a list of rels
    [Fact]
    public void ParserShouldBuildAListOfRels()
    {
        var nodes = Parse(@"=<>\leq\geq\neq\nleq\ngeq\cong\in");
        for (var i = 0; i < nodes.Length; i++)
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("rel", nodes[i]["family"].Text);
        }
    }

    // Parser should parse a \mathinner
    [Fact]
    public void ParserShouldParseAMathinner()
    {
        Expect.ToParse(@"\mathinner{\langle{\psi}\rangle}");
        Expect.ToParse(@"\frac 1 {\mathinner{\langle{\psi}\rangle}}");
    }

    // \mathinner should return a group, not a fragment
    [Fact]
    public void MathinnerShouldReturnAGroupNotAFragment()
    {
        Assert.Equal(1, Build(@"\mathinner{\langle{\psi}\rangle}").Length);
    }

    // Parse should build a list of puncts
    [Fact]
    public void ParseShouldBuildAListOfPuncts()
    {
        var nodes = Parse(",;");
        for (var i = 0; i < nodes.Length; i++)
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("punct", nodes[i]["family"].Text);
        }
    }

    // Parser should build a list of opens
    [Fact]
    public void ParserShouldBuildAListOfOpens()
    {
        var nodes = Parse("([");
        for (var i = 0; i < nodes.Length; i++)
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("open", nodes[i]["family"].Text);
        }
    }

    // Parser should build a list of closes
    [Fact]
    public void ParserShouldBuildAListOfCloses()
    {
        var nodes = Parse("])");
        for (var i = 0; i < nodes.Length; i++)
        {
            Assert.Equal("atom", nodes[i]["type"].Text);
            Assert.Equal("close", nodes[i]["family"].Text);
        }
    }

    // \Temml should parse
    [Fact]
    public void TemmlShouldParse()
    {
        Expect.ToParse(@"\Temml");
    }
}
