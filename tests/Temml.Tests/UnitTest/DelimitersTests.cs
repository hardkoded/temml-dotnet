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
        // supsub.js, not the parser, wraps an unpaired sized delimiter for Chromium.
        Assert.Equal("delimsizing", subBaseDelimParseNode["base"]["type"].Text);
        Expect.ToParse(@"\bigg{(}");
        // Delimiter sizing works with argument inside braces
        Expect.ToParseLike(@"\bigg{(}", @"\bigg(");
    }

    // A delimiter size command should consume only its delimiter
    [Fact]
    public void ADelimiterSizeCommandShouldConsumeOnlyItsDelimiter()
    {
        Assert.Contains(
            "minsize=\"1.2em\"",
            TemmlRenderer.RenderToString(@"\big(a)"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "minsize=\"1.8em\"",
            TemmlRenderer.RenderToString(@"\Big[]"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "minsize=\"1.2em\"",
            TemmlRenderer.RenderToString(@"\big{(}x\big{)}"),
            StringComparison.Ordinal
        );
    }

    // A sized delimiter should pair with its partner as a fence
    [Fact]
    public void ASizedDelimiterShouldPairWithItsPartnerAsAFence()
    {
        Assert.Contains(
            "<mrow><mo fence=\"true\" form=\"prefix\" symmetric=\"true\" minsize=\"1.2em\"",
            TemmlRenderer.RenderToString(@"\big(a)"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mo fence=\"true\" form=\"postfix\" stretchy=\"false\">)</mo></mrow>",
            TemmlRenderer.RenderToString(@"\big(a)"),
            StringComparison.Ordinal
        );
        Assert.Equal(
            2,
            Expect.CountOf(TemmlRenderer.RenderToString(@"\bigl(a\bigr)"), "fence=\"true\"")
        );
        Assert.Contains(
            "<mo fence=\"true\" form=\"postfix\" symmetric=\"true\" minsize=\"1.8em\"",
            TemmlRenderer.RenderToString(@"(a\Big)"),
            StringComparison.Ordinal
        );
        Assert.Equal(
            2,
            Expect.CountOf(
                TemmlRenderer.RenderToString(@"\bigl\langle a \bigr\rangle"),
                "fence=\"true\""
            )
        );
        Assert.Contains(
            "fence=\"false\"",
            TemmlRenderer.RenderToString(@"\big(a"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "fence=\"false\"",
            TemmlRenderer.RenderToString(@"\bigm( a)"),
            StringComparison.Ordinal
        );
    }

    // A script on a sized closing delimiter should apply to the pair
    [Fact]
    public void AScriptOnASizedClosingDelimiterShouldApplyToThePair()
    {
        var pair = TemmlRenderer.RenderToString(@"\Bigl( \frac a b \Bigr)^2");
        Assert.Matches(
            Expect.Pattern("^<math><msup><mrow><mo fence=\"true\" form=\"prefix\""),
            pair
        );
        Assert.Contains(
            "form=\"postfix\" symmetric=\"true\" minsize=\"1.8em\" maxsize=\"1.8em\">)</mo></mrow><mn>2</mn></msup>",
            pair,
            StringComparison.Ordinal
        );
        Assert.Matches(
            Expect.Pattern("^<math><msub><mrow><mo fence=\"true\""),
            TemmlRenderer.RenderToString(@"\big(x\big)_i")
        );
        // An unpaired sized delimiter in a supsub base keeps the Chromium workaround.
        Assert.Contains(
            "maxsize=\"1.8em\">)</mo><mrow></mrow></mrow><mn>2</mn></msup>",
            TemmlRenderer.RenderToString(@"\Bigr)^2"),
            StringComparison.Ordinal
        );
    }

    // Ordinary delimiters should preserve TeX scope
    [Fact]
    public void OrdinaryDelimitersShouldPreserveTeXScope()
    {
        Assert.Matches(
            Expect.Pattern("^<math><mfrac>"),
            TemmlRenderer.RenderToString(@"f(1\over2)")
        );
        Assert.Contains(
            "<mi>𝐛</mi>",
            TemmlRenderer.RenderToString(@"(\bf a) b"),
            StringComparison.Ordinal
        );
    }

    // Matched delimiters should group in MathML
    [Fact]
    public void MatchedDelimitersShouldGroupInMathML()
    {
        Assert.Contains(
            "<msup><mrow><mo fence=\"true\"",
            TemmlRenderer.RenderToString("f(x)^2"),
            StringComparison.Ordinal
        );
        Assert.Equal(4, Expect.CountOf(TemmlRenderer.RenderToString("a[(b)]"), "fence=\"true\""));
        Assert.Contains(
            "<mn>0,1</mn>",
            TemmlRenderer.RenderToString("[0,1)"),
            StringComparison.Ordinal
        );
        Assert.Equal(
            2,
            Expect.CountOf(TemmlRenderer.RenderToString("[0,1)+(x)"), "fence=\"true\"")
        );
        Assert.Equal(
            4,
            Expect.CountOf(TemmlRenderer.RenderToString(@"f(x)\over g(y)"), "fence=\"true\"")
        );
    }

    // Unmatched delimiters should not replay macro definitions
    [Fact]
    public void UnmatchedDelimitersShouldNotReplayMacroDefinitions()
    {
        Assert.Equal(
            TemmlRenderer.RenderToString("[0,1) x"),
            TemmlRenderer.RenderToString(@"\newcommand\foo{x} [0,1) \foo")
        );
        Assert.Equal(
            TemmlRenderer.RenderToString(@"\lvert"),
            TemmlRenderer.RenderToString(@"\let\a\lvert \def\lvert{x} \a")
        );
        Assert.Equal(
            TemmlRenderer.RenderToString(@"\langle"),
            TemmlRenderer.RenderToString(@"\let\a\langle \let\langle\rangle \a")
        );
        Assert.Equal(
            TemmlRenderer.RenderToString("(0,1] + f(x) x"),
            TemmlRenderer.RenderToString(@"\newcommand\foo{x} (0,1] + f(x) \foo")
        );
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
            "<mover accent=\"true\" class=\"tml-overline\"><mn>5</mn><mo stretchy=\"true\">‾</mo></mover>",
            markup
        );
        markup = TemmlRenderer.RenderToString(@"\underline{678}");
        Assert.Matches(
            "<munder accentunder=\"true\" class=\"tml-underline\"><mn>678</mn><mo stretchy=\"true\">_</mo></munder>",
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
