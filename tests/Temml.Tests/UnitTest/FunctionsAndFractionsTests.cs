// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A function parser should work".
/// </summary>
public sealed class FunctionsAndFractionsTests
{
    // A function parser should work
    [Fact]
    public void AFunctionParserShouldWork()
    {
        Expect.ToParse(@"\div");
        Expect.ToParse(@"\blue x");
        Expect.ToParse(@"\frac 1 2");
        Expect.ToNotParse(@"\tilde");
        Expect.ToNotParse(@"\frac");
        Expect.ToNotParse(@"\frac 1");
        Assert.Equal("#b22222", Parse(@"\tildex")[0]["color"].Text);
        Expect.ToParse(@"\frac12");
        Expect.ToParse(@"\;x");
    }

    // A frac parser should work
    [Fact]
    public void AFracParserShouldWork()
    {
        var expression = @"\frac{x}{y}";
        var dfracExpression = @"\dfrac{x}{y}";
        var tfracExpression = @"\tfrac{x}{y}";
        var cfracExpression = @"\cfrac{x}{y}";
        var genfrac1 = @"\genfrac ( ] {0.06em}{0}{a}{b+c}";
        var genfrac2 = @"\genfrac ( ] {0.8pt}{}{a}{b+c}";
        Expect.ToParse(expression);
        var node = Parse(expression)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        Expect.ToParse(cfracExpression);
        Expect.ToParse(dfracExpression);
        Expect.ToParse(tfracExpression);
        Expect.ToParse(genfrac1);
        Expect.ToParse(genfrac2);
        var dfracParse = Parse(dfracExpression)[0];
        Assert.Equal("genfrac", dfracParse["type"].Text);
        Assert.True(dfracParse["numer"].IsDefined);
        Assert.True(dfracParse["denom"].IsDefined);
        var tfracParse = Parse(tfracExpression)[0];
        Assert.Equal("genfrac", tfracParse["type"].Text);
        Assert.True(tfracParse["numer"].IsDefined);
        Assert.True(tfracParse["denom"].IsDefined);
        var cfracParse = Parse(cfracExpression)[0];
        Assert.Equal("genfrac", cfracParse["type"].Text);
        Assert.True(cfracParse["numer"].IsDefined);
        Assert.True(cfracParse["denom"].IsDefined);
        var genfracParse = Parse(genfrac1)[0];
        Assert.Equal("genfrac", genfracParse["type"].Text);
        Assert.True(genfracParse["numer"].IsDefined);
        Assert.True(genfracParse["denom"].IsDefined);
        Assert.True(genfracParse["leftDelim"].IsDefined);
        Assert.True(genfracParse["rightDelim"].IsDefined);
        var badGenFrac = @"\genfrac ( ] {b+c}{0}{a}{b+c}";
        Expect.ToNotParse(badGenFrac);
        badGenFrac = @"\genfrac ( ] {0.06em}{0}{a}";
        Expect.ToNotParse(badGenFrac);
        node = Parse(@"x \atop y")[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        Assert.False(node["hasBarLine"].Bool);
        Expect.ToParse(@"2\,\sfrac 3 8");
        Expect.ToBuild(@"2\,\sfrac 3 8");
    }

    // A fraction builder should not over-shrink its  contents
    [Fact]
    public void AFractionBuilderShouldNotOverShrinkItsContents()
    {
        var nodes = Build(@"\frac{2}{c +\frac{2}{d +\frac{2}{\frac 2 2}}}");
        Assert.Equal(
            "2",
            nodes[0]["children"][1]["children"][2]["children"][1]["children"][2]["children"][1][
                "style"
            ]["mathDepth"].Text
        );
        var markup = TemmlRenderer.RenderToString(@"x_{y_{\dfrac{a}{b}}}");
        Assert.Contains("scriptlevel=\"0\"", markup, StringComparison.Ordinal);
        Assert.DoesNotContain("scriptlevel=\"2\"", markup, StringComparison.Ordinal);
    }

    // An over/brace/brack parser should work
    [Fact]
    public void AnOverBraceBrackParserShouldWork()
    {
        var simpleOver = @"1 \over x";
        var complexOver = @"1+2i \over 3+4i";
        var braceFrac = @"a+b \brace c+d";
        var brackFrac = @"a+b \brack c+d";
        Expect.ToParse(simpleOver);
        Expect.ToParse(complexOver);
        Expect.ToParse(braceFrac);
        Expect.ToParse(brackFrac);
        var node = Parse(simpleOver)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        node = Parse(complexOver)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        var parseBraceFrac = Parse(braceFrac)[0];
        Assert.Equal("genfrac", parseBraceFrac["type"].Text);
        Assert.True(parseBraceFrac["numer"].IsDefined);
        Assert.True(parseBraceFrac["denom"].IsDefined);
        Assert.True(parseBraceFrac["leftDelim"].IsDefined);
        Assert.True(parseBraceFrac["rightDelim"].IsDefined);
        var parseBrackFrac = Parse(brackFrac)[0];
        Assert.Equal("genfrac", parseBrackFrac["type"].Text);
        Assert.True(parseBrackFrac["numer"].IsDefined);
        Assert.True(parseBrackFrac["denom"].IsDefined);
        Assert.True(parseBrackFrac["leftDelim"].IsDefined);
        Assert.True(parseBrackFrac["rightDelim"].IsDefined);
        node = Parse(complexOver)[0];
        var numer = node["numer"];
        Assert.Equal(4, numer["body"].Length);
        node = Parse(complexOver)[0];
        var denom = node["denom"];
        Assert.Equal(4, denom["body"].Length);
        var emptyNumerator = @"\over x";
        node = Parse(emptyNumerator)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        var emptyDenominator = @"1 \over";
        node = Parse(emptyDenominator)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.True(node["numer"].IsDefined);
        Assert.True(node["denom"].IsDefined);
        var displaystyleExpression = @"\displaystyle 1 \over 2";
        node = Parse(displaystyleExpression)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.Equal("styling", node["numer"]["body"][0]["type"].Text);
        Assert.True(node["denom"].IsDefined);
        Expect.ToParseLike(@"\textstyle 1 \over 2", @"\frac{\textstyle 1}{2}");
        Expect.ToParseLike(@"{\textstyle 1} \over 2", @"\frac{\textstyle 1}{2}");
        var nestedOverExpression = @"{1 \over 2} \over 3";
        node = Parse(nestedOverExpression)[0];
        Assert.Equal("genfrac", node["type"].Text);
        Assert.Equal("genfrac", node["numer"]["body"][0]["type"].Text);
        Assert.Equal("1", node["numer"]["body"][0]["numer"]["body"][0]["text"].Text);
        Assert.Equal("2", node["numer"]["body"][0]["denom"]["body"][0]["text"].Text);
        Assert.True(node["denom"].IsDefined);
        Assert.Equal("3", node["denom"]["body"][0]["text"].Text);
        var badMultipleOvers = @"1 \over 2 + 3 \over 4";
        Expect.ToNotParse(badMultipleOvers);
        var badOverChoose = @"1 \over 2 \choose 3";
        Expect.ToNotParse(badOverChoose);
    }

    // A genfrac builder should work
    [Fact]
    public void AGenfracBuilderShouldWork()
    {
        Expect.ToParse(@"\frac{x}{y}");
        Expect.ToParse(@"\dfrac{x}{y}");
        Expect.ToParse(@"\tfrac{x}{y}");
        Expect.ToParse(@"\cfrac{x}{y}");
        Expect.ToParse(@"\genfrac ( ] {0.06em}{0}{a}{b+c}");
        Expect.ToParse(@"\genfrac ( ] {0.8pt}{}{a}{b+c}");
        Expect.ToParse(@"\genfrac {} {} {0.8pt}{}{a}{b+c}");
        Expect.ToParse(@"\genfrac [ {} {0.8pt}{}{a}{b+c}");
        Expect.ToBuild(@"\frac{x}{y}");
        Expect.ToBuild(@"\dfrac{x}{y}");
        Expect.ToBuild(@"\tfrac{x}{y}");
        Expect.ToBuild(@"\cfrac{x}{y}");
        Expect.ToBuild(@"\genfrac ( ] {0.06em}{0}{a}{b+c}");
        Expect.ToBuild(@"\genfrac ( ] {0.8pt}{}{a}{b+c}");
        Expect.ToBuild(@"\genfrac {} {} {0.8pt}{}{a}{b+c}");
        Expect.ToBuild(@"\genfrac [ {} {0.8pt}{}{a}{b+c}");
    }

    // A infix builder should not fail
    [Fact]
    public void AInfixBuilderShouldNotFail()
    {
        Expect.ToParse(@"a \over b");
        Expect.ToParse(@"a \atop b");
        Expect.ToParse(@"a \choose b");
        Expect.ToParse(@"a \brace b");
        Expect.ToParse(@"a \brack b");
        Expect.ToBuild(@"a \over b");
        Expect.ToBuild(@"a \atop b");
        Expect.ToBuild(@"a \choose b");
        Expect.ToBuild(@"a \brace b");
        Expect.ToBuild(@"a \brack b");
    }
}
