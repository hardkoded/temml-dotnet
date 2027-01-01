// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A font tree-builder should work".
/// </summary>
public sealed class FontTreeBuilderTests
{
    // A font tree-builder should work
    [Fact]
    public void AFontTreeBuilderShouldWork()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbb{R}"));
        Assert.Equal("<mi>ℝ</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{R}"));
        Assert.Equal("<mrow><mi mathvariant=\"normal\">R</mi><mspace></mspace></mrow>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\nabla"));
        Assert.Equal(
            "<mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">∇</mo>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathord\nabla"));
        Assert.Equal("<mi mathvariant=\"normal\">∇</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathcal{R}"));
        Assert.Equal("<mi class=\"mathcal\">ℛ</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathfrak{R}"));
        Assert.Equal("<mi>ℜ</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\text{R}"));
        Assert.Equal("<mtext>R</mtext>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\textit{R}"));
        Assert.Equal("<mtext>𝑅</mtext>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\text{\textit{R}}"));
        Assert.Equal("<mtext>𝑅</mtext>", markup);
        var markup1 = StripMathTags(TemmlRenderer.RenderToString(@"\textup{R}"));
        Assert.Equal("<mtext>R</mtext>", markup1);
        var markup2 = StripMathTags(TemmlRenderer.RenderToString(@"\textit{\textup{R}}"));
        Assert.Equal("<mtext>R</mtext>", markup2);
        var markup3 = StripMathTags(TemmlRenderer.RenderToString(@"\textup{\textit{R}}"));
        Assert.Equal("<mtext>𝑅</mtext>", markup3);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\text{R\textit{S}T}"));
        Assert.Equal("<mtext>R𝑆T</mtext>", markup);
        markup1 = StripMathTags(TemmlRenderer.RenderToString(@"\textmd{R}"));
        Assert.Equal("<mtext>R</mtext>", markup1);
        markup2 = StripMathTags(TemmlRenderer.RenderToString(@"\textbf{\textmd{R}}"));
        Assert.Equal("<mtext>R</mtext>", markup2);
        markup3 = StripMathTags(TemmlRenderer.RenderToString(@"\textmd{\textbf{R}}"));
        Assert.Equal("<mtext>𝐑</mtext>", markup3);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\textsf{R}"));
        Assert.Equal("<mtext>𝖱</mtext>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\textsf{\textit{R}G\textbf{B}}"));
        Assert.Equal("<mtext>𝘙𝖦𝗕</mtext>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\texttt{R}"));
        Assert.Equal("<mtext>𝚁</mtext>", markup);
    }

    // A font tree-builder should render a combination of font and color changes
    [Fact]
    public void AFontTreeBuilderShouldRenderACombinationOfFontAndColorChanges()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\textcolor{blue}{\mathbb R}"));
        Assert.Equal("<mrow><mi style=\"color:#0000FF;\">ℝ</mi></mrow>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbb{\textcolor{blue}{R}}"));
        Assert.Equal("<mrow><mi style=\"color:#0000FF;\">ℝ</mi></mrow>", markup);
    }

    // A font tree-builder should render wide characters with <mi> and with the correct font
    [Fact]
    public void AFontTreeBuilderShouldRenderWideCharactersWithMiAndWithTheCorrectFont()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString("𝐀"));
        Assert.Equal("<mi>𝐀</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathord{\text{abc}}"));
        Assert.Equal("<mi>abc</mi>", markup);
    }

    // A parser should throw an error when the expression is of the wrong type
    [Fact]
    public void AParserShouldThrowAnErrorWhenTheExpressionIsOfTheWrongType()
    {
        //  undefined and null
        Expect.ToNotParse(null!);
    }

    // A parser should work when the expression is of the correct type
    [Fact]
    public void AParserShouldWorkWhenTheExpressionIsOfTheCorrectType()
    {
        Expect.ToParse(@"\sqrt{123}");
        Expect.ToParse(@"\sqrt{123}");
    }

    // A font tree-builder should render the correct mathvariants
    [Fact]
    public void AFontTreeBuilderShouldRenderTheCorrectMathvariants()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"Ax2k\omega\Omega\imath+"));
        Assert.Contains("<mi>A</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi>x</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mn>2</mn>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi>ω</mi>", markup, StringComparison.Ordinal);
        // \omega
        Assert.Contains("<mi mathvariant=\"normal\">Ω</mi>", markup, StringComparison.Ordinal);
        // \Omega
        Assert.Contains("<mi>ı</mi>", markup, StringComparison.Ordinal);
        // \imath
        Assert.Contains("<mo>+</mo>", markup, StringComparison.Ordinal);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbb{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi>𝔸</mi><mi>𝕩</mi><mn>𝟚</mn><mi>𝕜</mi><mi>ω</mi><mi>Ω</mi><mi>ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{Ax2k\omega\Omega\imath}"));
        Assert.Equal("<mpadded lspace=\"0\"><mi>Ax2kωΩı</mi></mpadded>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{IC50}"));
        Assert.Equal("<mpadded lspace=\"0\"><mi>IC50</mi></mpadded>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"{\rm C12H22O11}"));
        Assert.Equal("<mpadded lspace=\"0\"><mi>C12H22O11</mi></mpadded>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{x123}_1"));
        Assert.Equal(
            "<msub><mpadded lspace=\"0\"><mi>x123</mi></mpadded><mn>1</mn></msub>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathit{ID123}"));
        Assert.Equal("<mi>𝐼𝐷123</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{Ax2k\omega\Omega\imath+}"));
        Assert.Contains("<mi mathvariant=\"normal\">A</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi mathvariant=\"normal\">x</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mn>2</mn>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi mathvariant=\"normal\">ω</mi>", markup, StringComparison.Ordinal);
        // \omega
        Assert.Contains("<mi mathvariant=\"normal\">Ω</mi>", markup, StringComparison.Ordinal);
        // \Omega
        Assert.Contains("<mi mathvariant=\"normal\">ı</mi>", markup, StringComparison.Ordinal);
        // \imath
        Assert.Contains(
            "<mo lspace=\"0em\" rspace=\"0em\">+</mo>",
            markup,
            StringComparison.Ordinal
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathit{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi>A</mi><mi>x</mi><mstyle style=\"font-style:italic;font-family:Cambria, 'Times New Roman', serif;\"><mn>2</mn></mstyle><mi>k</mi><mi>ω</mi><mi>Ω</mi><mi>ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathit{aaAA2\omega\Omega\imath}"));
        Assert.Equal("<mi>𝑎𝑎𝐴𝐴2𝜔𝛺ı</mi>", markup);
        markup = StripMathTags(
            TemmlRenderer.RenderToString(@"\mathnormal{Ax2k\omega\Omega\imath+}")
        );
        Assert.Contains("<mi>A</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi>x</mi>", markup, StringComparison.Ordinal);
        Assert.Contains("<mn>2</mn>", markup, StringComparison.Ordinal);
        Assert.Contains("<mi>ω</mi>", markup, StringComparison.Ordinal);
        // \omega
        Assert.Contains("<mi mathvariant=\"normal\">Ω</mi>", markup, StringComparison.Ordinal);
        // \Omega
        Assert.Contains("<mi>ı</mi>", markup, StringComparison.Ordinal);
        // \imath
        Assert.Contains(
            "<mo lspace=\"0em\" rspace=\"0em\">+</mo>",
            markup,
            StringComparison.Ordinal
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbf{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi>𝐀</mi><mi>𝐱</mi><mn>𝟐</mn><mi>𝐤</mi><mi>𝛚</mi><mi>𝛀</mi><mi>ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathcal{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi class=\"mathcal\">𝒜</mi><mi class=\"mathcal\">𝓍</mi><mn>2</mn><mi class=\"mathcal\">𝓀</mi><mi class=\"mathcal\">ω</mi><mi class=\"mathcal\">Ω</mi><mi class=\"mathcal\">ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathfrak{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi>𝔄</mi><mi>𝔵</mi><mn>2</mn><mi>𝔨</mi><mi>ω</mi><mi>Ω</mi><mi>ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathscr{A}"));
        Assert.Equal("<mi class=\"mathscr\">𝒜</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathsf{Ax2k\omega\Omega\imath+}"));
        Assert.Equal(
            "<mrow><mi>𝖠</mi><mi>𝗑</mi><mn>𝟤</mn><mi>𝗄</mi><mi>𝞈</mi><mi>𝝮</mi><mi>ı</mi><mo lspace=\"0em\" rspace=\"0em\">+</mo></mrow>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathsfit{Ab}"));
        Assert.Equal("<mrow><mi>𝘈</mi><mi>𝘣</mi></mrow>", markup);
    }

    // A font tree-builder should map \phi (U+03D5) to the matching phi symbol
    [Fact]
    public void AFontTreeBuilderShouldMapPhiToTheMatchingPhiSymbol()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbf{\phi}"));
        Assert.Equal("<mi>𝛟</mi>", markup); // U+1D6DF MATHEMATICAL BOLD PHI SYMBOL
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathsf{\phi}"));
        Assert.Equal("<mi>𝞍</mi>", markup); // U+1D78D MATHEMATICAL SANS-SERIF BOLD PHI SYMBOL
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\textsf{\textbf{$\phi$}}"));
        Assert.Contains("<mi>𝞍</mi>", markup, StringComparison.Ordinal);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\textsf{\textbf{\textit{$\phi$}}}"));
        Assert.Contains("<mi>𝟇</mi>", markup, StringComparison.Ordinal); // U+1D7C7
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathit{\phi\alpha}"));
        Assert.Equal("<mi>𝜙𝛼</mi>", markup); // U+1D719 MATHEMATICAL ITALIC PHI SYMBOL
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\phi}"));
        Assert.Equal("<mi>𝝓</mi>", markup); // U+1D753 MATHEMATICAL BOLD ITALIC PHI SYMBOL
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbf{\varphi}\mathsf{\varphi}"));
        Assert.Equal("<mrow><mi>𝛗</mi><mi>𝞅</mi></mrow>", markup);
    }

    // A font tree-builder should keep the letter of \varGamma, \varDelta, etc.
    [Fact]
    public void AFontTreeBuilderShouldKeepTheLetterOfVarGammaVarDeltaEtc()
    {
        var markup = StripMathTags(
            TemmlRenderer.RenderToString(
                @"\mathbf{\varGamma\varDelta\varTheta\varLambda\varXi\varPi}"
            )
        );
        Assert.Equal(
            "<mrow><mi>𝚪</mi><mi>𝚫</mi><mi>𝚯</mi><mi>𝚲</mi><mi>𝚵</mi><mi>𝚷</mi></mrow>",
            markup
        );
        markup = StripMathTags(
            TemmlRenderer.RenderToString(@"\mathbf{\varSigma\varUpsilon\varPhi\varPsi\varOmega}")
        );
        Assert.Equal(
            "<mrow><mi>𝚺</mi><mi>𝚼</mi><mi>𝚽</mi><mi>𝚿</mi><mi>𝛀</mi></mrow>",
            markup
        );
    }

    // A font tree-builder should not elide a function whose sole argument is an operator
    [Fact]
    public void AFontTreeBuilderShouldNotElideAFunctionWhoseSoleArgumentIsAnOperator()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbf{\sqrt{+}}"));
        Assert.Equal(
            "<msqrt><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">+</mo></msqrt>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathbf{\overline{+}}"));
        Assert.Matches(
            "^<mrow><mover accent=\"true\"[^>]*><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">\\+</mo>.*</mover></mrow>$",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\mathrm{\sqrt{-}}"));
        Assert.Equal(
            "<msqrt><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">−</mo></msqrt>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\bm{\sqrt{+}}"));
        Assert.Equal(
            "<msqrt style=\"font-weight:bold;\"><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">+</mo></msqrt>",
            markup
        );
    }

    // A \boldsymbol tree-builder should bold the outer element, but not a lone Unicode bold character
    [Fact]
    public void ABoldsymbolTreeBuilderShouldBoldTheOuterElementButNotALoneUnicodeBoldCharacter()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{x}"));
        Assert.Equal("<mi>𝒙</mi>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{+}"));
        Assert.Equal(
            "<mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\" style=\"font-weight:bold;\">+</mo>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\frac{+}{-}}"));
        Assert.Equal(
            "<mfrac style=\"font-weight:bold;\"><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">+</mo><mo form=\"prefix\" stretchy=\"false\" lspace=\"0em\" rspace=\"0em\">−</mo></mfrac>",
            markup
        );
    }

    // A \boldsymbol tree-builder should bold an accent without double-bolding its Unicode bold base
    [Fact]
    public void ABoldsymbolTreeBuilderShouldBoldAnAccentWithoutDoubleBoldingItsUnicodeBoldBase()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\hat{x}}"));
        Assert.Equal(
            "<mover style=\"font-weight:bold;\"><mi style=\"font-weight:normal;\">𝒙</mi><mo stretchy=\"false\" class=\"chr-sml wbk-sml-acc\" style=\"math-depth:0;\">ˆ</mo></mover>",
            markup
        );
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\vec{v}}"));
        Assert.Equal(
            "<mover style=\"font-weight:bold;\"><mi style=\"font-weight:normal;\">𝒗</mi><mo stretchy=\"false\" class=\"tml-vec chr-sml wbk-sml-vec\">→</mo></mover>",
            markup
        );
    }

    // A \boldsymbol tree-builder should leave bold on a base that has no Unicode bold character
    [Fact]
    public void ABoldsymbolTreeBuilderShouldLeaveBoldOnABaseThatHasNoUnicodeBoldCharacter()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\hat{\imath}}"));
        Assert.Equal(
            "<mover style=\"font-weight:bold;\"><mi>ı</mi><mo stretchy=\"false\" class=\"wbk-acc\" style=\"math-depth:0;\">ˆ</mo></mover>",
            markup
        );
    }

    // A \boldsymbol tree-builder should bold a radical
    [Fact]
    public void ABoldsymbolTreeBuilderShouldBoldARadical()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\sqrt{b}}"));
        Assert.Equal(
            "<msqrt style=\"font-weight:bold;\"><mi style=\"font-weight:normal;\">𝒃</mi></msqrt>",
            markup
        );
    }

    // A \boldsymbol tree-builder should not double-bold the Unicode bold children of a row
    [Fact]
    public void ABoldsymbolTreeBuilderShouldNotDoubleBoldTheUnicodeBoldChildrenOfARow()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{x+y}"));
        Assert.Equal(
            "<mrow style=\"font-weight:bold;\"><mi style=\"font-weight:normal;\">𝒙</mi><mo>+</mo><mi style=\"font-weight:normal;\">𝒚</mi></mrow>",
            markup
        );
    }

    // A \boldsymbol tree-builder should render digits upright bold, like \mathbf
    [Fact]
    public void ABoldsymbolTreeBuilderShouldRenderDigitsUprightBoldLikeMathbf()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{1}"));
        Assert.Equal("<mn>𝟏</mn>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{12}"));
        Assert.Equal("<mn>𝟏𝟐</mn>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\hat{1}}"));
        Assert.Equal(
            "<mover style=\"font-weight:bold;\"><mn style=\"font-weight:normal;\">𝟏</mn><mo stretchy=\"false\" class=\"wbk-acc\" style=\"math-depth:0;\">ˆ</mo></mover>",
            markup
        );
    }

    // A \boldsymbol tree-builder should leave a row of Unicode bold characters unstyled
    [Fact]
    public void ABoldsymbolTreeBuilderShouldLeaveARowOfUnicodeBoldCharactersUnstyled()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{ab12}"));
        Assert.Equal("<mrow><mi>𝒂</mi><mi>𝒃</mi><mn>𝟏𝟐</mn></mrow>", markup);
        markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{a\imath}"));
        Assert.Equal(
            "<mrow style=\"font-weight:bold;\"><mi style=\"font-weight:normal;\">𝒂</mi><mi>ı</mi></mrow>",
            markup
        );
    }

    // A \boldsymbol tree-builder should style the children of a document fragment
    [Fact]
    public void ABoldsymbolTreeBuilderShouldStyleTheChildrenOfADocumentFragment()
    {
        var markup = StripMathTags(TemmlRenderer.RenderToString(@"\boldsymbol{\operatorname{f}}"));
        Assert.Contains(
            "<mi mathvariant=\"normal\" style=\"font-weight:bold;\">f</mi>",
            markup,
            StringComparison.Ordinal
        );
    }

    // A font tree-builder should render text as <mtext>
    [Fact]
    public void AFontTreeBuilderShouldRenderTextAsMtext()
    {
        var markup = TemmlRenderer.RenderToString(@"\text{for }");
        Assert.Contains("<mtext>for\u00A0</mtext>", markup, StringComparison.Ordinal);
    }

    // A font tree-builder should render math within text as side-by-side children
    [Fact]
    public void AFontTreeBuilderShouldRenderMathWithinTextAsSideBySideChildren()
    {
        var markup = TemmlRenderer.RenderToString(@"\text{graph: $y = mx + b$}");
        Assert.Contains(
            "<mi>y</mi><mo>=</mo><mi>m</mi><mi>x</mi><mo>+</mo><mi>b</mi>",
            markup,
            StringComparison.Ordinal
        );
    }
}
