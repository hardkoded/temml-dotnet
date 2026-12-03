// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A sizing parser should work".
/// </summary>
public sealed class TextTests
{
    // A sizing parser should work
    [Fact]
    public void ASizingParserShouldWork()
    {
        var sizeExpression = @"\Huge{x}\small{x}";
        Expect.ToParse(sizeExpression);
        var node = Parse(sizeExpression)[0];
        Assert.Equal("sizing", node["type"].Text);
        Assert.True(node["body"].IsDefined);
    }

    // A text parser should work
    [Fact]
    public void ATextParserShouldWork()
    {
        var textExpression = @"\text{a b}";
        var noBraceTextExpression = @"\text x";
        var nestedTextExpression = @"\text{a {b} \blue{c} \textcolor{#fff}{x} \llap{x}}";
        var spaceTextExpression = @"\text{  a \ }";
        var leadingSpaceTextExpression = @"\text {moo}";
        var badTextExpression = @"\text{a b%}";
        var badFunctionExpression = @"\text{\sqrt{x}}";
        var mathTokenAfterText = @"\text{sin}^2";
        Expect.ToParse(textExpression);
        var node = Parse(textExpression)[0];
        Assert.Equal("text", node["type"].Text);
        Assert.True(node["body"].IsDefined);
        Assert.Equal("textord", Parse(textExpression)[0]["body"][0]["type"].Text);
        Expect.ToNotParse(badTextExpression);
        Expect.ToNotParse(badFunctionExpression);
        Expect.ToParse(noBraceTextExpression);
        Expect.ToParse(nestedTextExpression);
        node = Parse(spaceTextExpression)[0];
        Assert.Equal("spacing", node["body"][0]["type"].Text);
        Assert.Equal("textord", node["body"][1]["type"].Text);
        Assert.Equal("spacing", node["body"][2]["type"].Text);
        Assert.Equal("spacing", node["body"][3]["type"].Text);
        Expect.ToParse(mathTokenAfterText);
        node = Parse(leadingSpaceTextExpression)[0];
        // [m, o, o]
        Assert.Equal(3, node["body"].Length);
        Assert.Equal("moo", string.Concat(node["body"].Items.Select(n => n["text"].Text)));
        Expect.ToParse(@"\text{graph: $y = mx + b$}");
        Expect.ToParse(@"\text{graph: \(y = mx + b\)}");
        Expect.ToParse(@"\text{hello $x + \text{world $y$} + z$}");
        Expect.ToParse(@"\text{hello \(x + \text{world $y$} + z\)}");
        Expect.ToParse(@"\text{hello $x + \text{world \(y\)} + z$}");
        Expect.ToParse(@"\text{hello \(x + \text{world \(y\)} + z\)}");
        Expect.ToNotParse(@"\(");
        Expect.ToNotParse(@"\text{$\(x\)$}");
        Expect.ToNotParse("$x$");
        Expect.ToNotParse(@"\text{\($x$\)}");
        Expect.ToNotParse(@"\)");
        Expect.ToNotParse(@"\text{\)}");
        Expect.ToNotParse("$");
        Expect.ToNotParse(@"\text{$}");
        Expect.ToNotParse(@"\text{$x\)}");
        Expect.ToNotParse(@"\text{\(x$}");
        Expect.ToParse(@"a b\, \; \! \: \> ~ \thinspace \medspace \quad \ ");
        Expect.ToParse(@"\enspace \thickspace \qquad \space \nobreakspace");
        Expect.ToBuild(@"a b\, \; \! \: \> ~ \thinspace \medspace \quad \ ");
        Expect.ToBuild(@"\enspace \thickspace \qquad \space \nobreakspace");
        Expect.ToParseLike(@"\text{\textellipsis !}", @"\text{\textellipsis!}");
        Expect.ToParse(@"\:_*");
        Expect.ToBuild(@"\:_*");
        // Check for duplication of text. Prevent reoccurence of issue #9.
        node = Parse(@"\text{MMö}")[0];
        Assert.Equal("M", node["body"][0]["text"].Text);
        Expect.ToParse(@"\text{a \vdots b ⋮ d}");
    }

    // A texvc builder should not fail
    [Fact]
    public void ATexvcBuilderShouldNotFail()
    {
        Expect.ToParse(@"\lang\N\darr\R\dArr\Z\Darr\alef\rang");
        Expect.ToParse(@"\alefsym\uarr\Alpha\uArr\Beta\Uarr\Chi");
        Expect.ToParse(@"\clubs\diamonds\hearts\spades\cnums\Complex");
        Expect.ToParse(@"\Dagger\empty\harr\Epsilon\hArr\Eta\Harr\exist");
        Expect.ToParse(@"\image\larr\infin\lArr\Iota\Larr\isin\Kappa");
        Expect.ToParse(@"\Mu\lrarr\natnums\lrArr\Nu\Lrarr\Omicron");
        Expect.ToParse(@"\real\rarr\plusmn\rArr\reals\Rarr\Reals\Rho");
        Expect.ToParse(@"\text{\sect}\sdot\sub\sube\supe");
        Expect.ToParse(@"\Tau\thetasym\weierp\Zeta");
        Expect.ToBuild(@"\lang\N\darr\R\dArr\Z\Darr\alef\rang");
        Expect.ToBuild(@"\alefsym\uarr\Alpha\uArr\Beta\Uarr\Chi");
        Expect.ToBuild(@"\clubs\diamonds\hearts\spades\cnums\Complex");
        Expect.ToBuild(@"\Dagger\empty\harr\Epsilon\hArr\Eta\Harr\exist");
        Expect.ToBuild(@"\image\larr\infin\lArr\Iota\Larr\isin\Kappa");
        Expect.ToBuild(@"\Mu\lrarr\natnums\lrArr\Nu\Lrarr\Omicron");
        Expect.ToBuild(@"\real\rarr\plusmn\rArr\reals\Rarr\Reals\Rho");
        Expect.ToBuild(@"\text{\sect}\sdot\sub\sube\supe");
        Expect.ToBuild(@"\Tau\thetasym\weierp\Zeta");
    }

    // A tie parser should work
    [Fact]
    public void ATieParserShouldWork()
    {
        var mathTie = "a~b";
        var textTie = @"\text{a~ b}";
        Expect.ToParse(mathTie);
        Expect.ToParse(textTie);
        Assert.Equal("spacing", Parse(mathTie)[1]["type"].Text);
        var node = Parse(textTie)[0];
        Assert.Equal("spacing", node["body"][1]["type"].Text);
        node = Parse(textTie)[0];
        Assert.Equal("spacing", node["body"][2]["type"].Text);
    }
}
