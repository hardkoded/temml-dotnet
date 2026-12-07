// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A delimiter parser should wrap paired delimiters in a mrow".
/// </summary>
public sealed class DelimitersTests
{
    // A delimiter parser should wrap paired delimiters in a mrow
    [Fact]
    public void ADelimiterParserShouldWrapPairedDelimitersInAMrow()
    {
        var pairedDelimMathML = TemmlRenderer.RenderToString("( x + y ) + z");
        Assert.Contains("</mrow><mo>+</mo><mi>z</mi>", pairedDelimMathML, StringComparison.Ordinal);
        var nestedPairedDelimMathML = TemmlRenderer.RenderToString("(( x + y ) + z)^2");
        Assert.Contains(
            "</mrow><mo>+</mo><mi>z</mi><mo fence=\"true\" form=\"postfix\" stretchy=\"false\">)</mo></mrow><mn>2</mn>",
            nestedPairedDelimMathML,
            StringComparison.Ordinal
        );
    }

    // A delimiter parser should work with an unpaired delimiter
    [Fact]
    public void ADelimiterParserShouldWorkWithAnUnpairedDelimiter()
    {
        Expect.ToParse("( x + y");
        Expect.ToParse("(a, b]");
        Expect.ToParse(@"\langle \phi \vert");
    }

    // A delimiter sizing parser should work
    [Fact]
    public void ADelimiterSizingParserShouldWork()
    {
        var normalDelim = @"\bigl |";
        var notDelim = @"\bigl x";
        var bigDelim = @"\Biggr \langle";
        Expect.ToParse(normalDelim);
        Expect.ToParse(bigDelim);
        Expect.ToNotParse(notDelim);
        var node = Parse(normalDelim)[0];
        Assert.Equal("delimsizing", node["type"].Text);
        var leftParse = Parse(normalDelim)[0];
        var rightParse = Parse(bigDelim)[0];
        Assert.Equal("mopen", leftParse["mclass"].Text);
        Assert.Equal("mclose", rightParse["mclass"].Text);
        var smallParse = Parse(normalDelim)[0];
        var bigParse = Parse(bigDelim)[0];
        Assert.Equal(1, smallParse["size"].Number);
        Assert.Equal(4, bigParse["size"].Number);
        var subBaseDelimParseNode = Parse(@"\Big)^2")[0];
        Assert.Equal("ordgroup", subBaseDelimParseNode["base"]["type"].Text);
        // not 'delimisizing'
        Expect.ToParse(@"\bigg{(}");
        // Delimiter sizing works with argument inside braces
        Expect.ToParseLike(@"\bigg{(}", @"\bigg(");
    }

    // An overline parser should work
    [Fact]
    public void AnOverlineParserShouldWork()
    {
        var overline = @"\overline{x}";
        Expect.ToParse(overline);
        var node = Parse(overline)[0];
        Assert.Equal("enclose", node["type"].Text);
    }

    // Overlines and underlines should draw a rule around the base
    [Fact]
    public void OverlinesAndUnderlinesShouldDrawARuleAroundTheBase()
    {
        var markup = TemmlRenderer.RenderToString(@"1234\overline{5}");
        Assert.Matches(
            "<mover accent=\"true\" style=\"border-top:[^\"]+\"><mn>5</mn><mo stretchy=\"true\" style=\"display:none;\">‾</mo></mover>",
            markup
        );
        markup = TemmlRenderer.RenderToString(@"\underline{678}");
        Assert.Matches(
            "<munder accentunder=\"true\" style=\"border-bottom:[^\"]+\"><mn>678</mn><mo stretchy=\"true\" style=\"display:none;\">_</mo></munder>",
            markup
        );
        markup = TemmlRenderer.RenderToString(@"\underbar{gap}");
        Assert.Matches("<munder accentunder=\"true\"[^>]*><mtext>gap</mtext>", markup);
        Assert.Equal("<math><mrow></mrow></math>", TemmlRenderer.RenderToString(@"\overline{}"));
        Assert.Equal("<math><mrow></mrow></math>", TemmlRenderer.RenderToString(@"\underline{}"));
        markup = TemmlRenderer.RenderToString(@"a\varlimsup b");
        Assert.Matches(
            "<mspace width=\"0.1667em\"></mspace>.*<mover accent=\"true\"[^>]*><mtext>lim</mtext>.*<mspace width=\"0.1667em\"></mspace>",
            markup
        );
    }

    // A lap parser should work
    [Fact]
    public void ALapParserShouldWork()
    {
        Expect.ToParse(@"\rlap{\,/}{=}");
        Expect.ToParse(@"\mathrlap{\,/}{=}");
        Expect.ToParse(@"{=}\llap{/\,}");
        Expect.ToParse(@"{=}\mathllap{/\,}");
        Expect.ToParse(@"\sum_{\clap{ABCDEFG}}");
        Expect.ToParse(@"\sum_{\mathclap{ABCDEFG}}");
        Expect.ToParse(@"\mathrlap{\frac{a}{b}}{=}");
        Expect.ToParse(@"{=}\mathllap{\frac{a}{b}}");
        Expect.ToParse(@"\sum_{\mathclap{\frac{a}{b}}}");
        Expect.ToNotParse(@"\rlap{\frac{a}{b}}{=}", StrictSettings());
        Expect.ToNotParse(@"{=}\llap{\frac{a}{b}}", StrictSettings());
        Expect.ToNotParse(@"\sum_{\clap{\frac{a}{b}}}", StrictSettings());
        var node = Parse(@"\mathrlap{\,/}")[0];
        Assert.Equal("lap", node["type"].Text);
    }
}
