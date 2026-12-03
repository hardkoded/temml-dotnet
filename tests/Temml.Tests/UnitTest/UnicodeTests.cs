// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A parser taking String objects should not fail on an empty String object".
/// </summary>
public sealed class UnicodeTests
{
    // A parser taking String objects should not fail on an empty String object
    [Fact]
    public void AParserTakingStringObjectsShouldNotFailOnAnEmptyStringObject()
    {
        Expect.ToParse("");
        Expect.ToBuild("");
    }

    // A parser taking String objects should parse the same as a regular string
    [Fact]
    public void AParserTakingStringObjectsShouldParseTheSameAsARegularString()
    {
        Expect.ToParseLike("xy", "xy");
        Expect.ToParseLike(@"\div", @"\div");
        Expect.ToParseLike(@"\frac 1 2", @"\frac 1 2");
    }

    // Unicode accents should parse Latin-1 letters in math mode
    [Fact]
    public void UnicodeAccentsShouldParseLatin1LettersInMathMode()
    {
        Expect.ToBuildLike(
            "ÀÁÂÃÄÅÈÉÊËÌÍÎÏÑÒÓÔÕÖÙÚÛÜÝàáâãäåèéêëìíîïñòóôõöùúûüýÿ",
            @"\grave A\acute A\hat A\tilde A\ddot A\mathring A"
                + @"\grave E\acute E\hat E\ddot E"
                + @"\grave I\acute I\hat I\ddot I"
                + @"\tilde N"
                + @"\grave O\acute O\hat O\tilde O\ddot O"
                + @"\grave U\acute U\hat U\ddot U"
                + @"\acute Y"
                + @"\grave a\acute a\hat a\tilde a\ddot a\mathring a"
                + @"\grave e\acute e\hat e\ddot e"
                + @"\grave ı\acute ı\hat ı\ddot ı"
                + @"\tilde n"
                + @"\grave o\acute o\hat o\tilde o\ddot o"
                + @"\grave u\acute u\hat u\ddot u"
                + @"\acute y\ddot y"
        );
        Expect.ToBuild(@"\AA\AE\DH\O\TH\ss\aa\ae\dh\o\th\DJ\dj\L\l\NG\ng\OE\oe");
        Expect.ToBuild(@"\text{\AA\AE\DH\O\TH\ss\aa\ae\dh\o\DJ\dj\L\l\NG\ng\OE\oe}");
    }

    // Unicode accents should parse Latin-1 letters in text mode
    [Fact]
    public void UnicodeAccentsShouldParseLatin1LettersInTextMode()
    {
        Assert.Contains(
            "ÀÁÂÃÄÅÈÉÊËÌÍÎÏÑÒÓÔÕÖÙÚÛÜÝàáâãäåèéêëìíîïñòóôõöùúûüýÿ",
            TemmlRenderer.RenderToString(
                @"\text{ÀÁÂÃÄÅÈÉÊËÌÍÎÏÑÒÓÔÕÖÙÚÛÜÝàáâãäåèéêëìíîïñòóôõöùúûüýÿ}"
            ),
            StringComparison.Ordinal
        );
    }

    // Unicode accents should parse combining characters
    [Fact]
    public void UnicodeAccentsShouldParseCombiningCharacters()
    {
        Expect.ToBuildLike("ÁĆ", @"Á\acute C");
    }

    // Unicode accents should build multi-accented characters
    [Fact]
    public void UnicodeAccentsShouldBuildMultiAccentedCharacters()
    {
        Expect.ToParse("ấā́ắ\text{ấā́ắ}");
        Expect.ToBuild("ấā́ắ\text{ấā́ắ}");
    }

    // Unicode accents should parse accented i's and j's
    [Fact]
    public void UnicodeAccentsShouldParseAccentedIsAndJs()
    {
        Expect.ToBuildLike("íȷ́", @"\acute ı\acute ȷ");
        Expect.ToParse("ấā́ắ\text{ấā́ắ}");
        Expect.ToBuild("ấā́ắ\text{ấā́ắ}");
    }

    // Temml should build Unicode relations
    [Fact]
    public void TemmlShouldBuildUnicodeRelations()
    {
        Expect.ToParse(
            "∈∋∝∼∽≂≃≅≈≊≍≎≏≐≑≒≓≖⩵≗≜≡≤≥≦≧≪≫≬≳≷≺≻≼≽≾≿∴∵∣≔≕⩴⋘⋙⟂⊨∌⊶⊷⊂⊃⊆⊇⊏⊐⊑⊒⊢⊣⊩⊪⊸⋈⋍⋐⋑⋔⋛⋞⋟⌢⌣⩾⪆⪌⪕⪖⪯⪰⪷⪸⫅⫆≘≙≚≛≝≞≟≲⩽⪅≶⋚⪋"
        );
        Expect.ToBuild(
            "∈∋∝∼∽≂≃≅≈≊≍≎≏≐≑≒≓≖⩵≗≜≡≤≥≦≧≪≫≬≳≷≺≻≼≽≾≿∴∵∣≔≕⩴⋘⋙⟂⊨∌⊶⊷⊂⊃⊆⊇⊏⊐⊑⊒⊢⊣⊩⊪⊸⋈⋍⋐⋑⋔⋛⋞⋟⌢⌣⩾⪆⪌⪕⪖⪯⪰⪷⪸⫅⫆≘≙≚≛≝≞≟≲⩽⪅≶⋚⪋"
        );
    }

    // Temml should build Unicode negated relations
    [Fact]
    public void TemmlShouldBuildUnicodeNegatedRelations()
    {
        Expect.ToParse("∉∤∦≁≆≠≨≩≮≯≰≱⊀⊁⊈⊉⊊⊋⊬⊭⊮⊯⋠⋡⋦⋧⋨⋩⋬⋭⪇⪈⪉⪊⪵⪶⪹⪺⫋⫌");
        Expect.ToBuild("∉∤∦≁≆≠≨≩≮≯≰≱⊀⊁⊈⊉⊊⊋⊬⊭⊮⊯⋠⋡⋦⋧⋨⋩⋬⋭⪇⪈⪉⪊⪵⪶⪹⪺⫋⫌");
    }

    // Temml should build Unicode big operators
    [Fact]
    public void TemmlShouldBuildUnicodeBigOperators()
    {
        Expect.ToParse("∏∐∑∫∬∭∮⋀⋁⋂⋃⨀⨁⨂⨄⨆");
        Expect.ToBuild("∏∐∑∫∬∭∮⋀⋁⋂⋃⨀⨁⨂⨄⨆");
    }

    // Temml should build Unicode symbols
    [Fact]
    public void TemmlShouldBuildUnicodeSymbols()
    {
        Expect.ToParse("£¥ℂℍℑℎℓℕ℘ℙℚℜℝℤℲℵðℶℷℸ⅁∀∁∂∃∇∞∠∡∢♠♡♢♣♭♮♯✓°¬‼⋮·©\\text{£¥ℂℍℎ©®\uFE0F}");
        Expect.ToBuild("£¥ℂℍℑℎℓℕ℘ℙℚℜℝℤℲℵðℶℷℸ⅁∀∁∂∃∇∞∠∡∢♠♡♢♣♭♮♯✓°¬‼⋮·©\\text{£¥ℂℍℎ©®\uFE0F}");
        Assert.Contains("ℓ", TemmlRenderer.RenderToString("ℓ"), StringComparison.Ordinal);
    }

    // Temml should build capital Greek letters
    [Fact]
    public void TemmlShouldBuildCapitalGreekLetters()
    {
        Expect.ToParse("ΑΒΕΖΗΙΚΜΝΟΡΤΧϝ", StrictSettings());
        Expect.ToBuild("ΑΒΕΖΗΙΚΜΝΟΡΤΧϝ", StrictSettings());
    }

    // Temml should build Unicode arrows
    [Fact]
    public void TemmlShouldBuildUnicodeArrows()
    {
        Expect.ToParse("←↑→↓↔↕↖↗↘↙↚↛↞↠↢↣↦↩↪↫↬↭↮↰↱↶↷↼↽↾↾↿⇀⇁⇂⇃⇄⇆⇇⇈⇉⇊⇋⇌⇍⇎⇏⇐⇑⇒⇓⇔⇕⇚⇛⇝⟵⟶⟷⟸⟹⟺⟼");
        Expect.ToBuild("←↑→↓↔↕↖↗↘↙↚↛↞↠↢↣↦↩↪↫↬↭↮↰↱↶↷↼↽↾↾↿⇀⇁⇂⇃⇄⇆⇇⇈⇉⇊⇋⇌⇍⇎⇏⇐⇑⇒⇓⇔⇕⇚⇛⇝⟵⟶⟷⟸⟹⟺⟼");
    }

    // Temml should build Unicode binary operators
    [Fact]
    public void TemmlShouldBuildUnicodeBinaryOperators()
    {
        Expect.ToParse("±×÷∓∔∧∨∩∪≀⊎⊓⊔⊕⊖⊗⊘⊙⊚⊛⊝◯⊞⊟⊠⊡⊺⊻⊼⋇⋉⋊⋋⋌⋎⋏⋒⋓⩞⋅∖∘∙");
        Expect.ToBuild("±×÷∓∔∧∨∩∪≀⊎⊓⊔⊕⊖⊗⊘⊙⊚⊛⊝◯⊞⊟⊠⊡⊺⊻⊼⋇⋉⋊⋋⋌⋎⋏⋒⋓⩞⋅∖∘∙");
    }

    // Temml should build Unicode delimiters
    [Fact]
    public void TemmlShouldBuildUnicodeDelimiters()
    {
        Expect.ToParse(@"\left⌊\frac{a}{b}\right⌋");
        Expect.ToParse(@"\left⌈\frac{a}{b}\right⌈");
        Expect.ToParse(@"\left⟮\frac{a}{b}\right⟯");
        Expect.ToParse(@"\left⟨\frac{a}{b}\right⟩");
        Expect.ToParse(@"\left⎰\frac{a}{b}\right⎱");
        Expect.ToParse("┌x┐ └x┘");
        Expect.ToParse("⌜x⌝ ⌞x⌟");
        Expect.ToParse("⟦x⟧");
        Expect.ToParse(@"\llbracket \rrbracket");
        Expect.ToParse(@"\lBrace \rBrace");
        Expect.ToBuild(@"\left⌊\frac{a}{b}\right⌋");
        Expect.ToBuild(@"\left⌈\frac{a}{b}\right⌈");
        Expect.ToBuild(@"\left⟮\frac{a}{b}\right⟯");
        Expect.ToBuild(@"\left⟨\frac{a}{b}\right⟩");
        Expect.ToBuild(@"\left⎰\frac{a}{b}\right⎱");
        Expect.ToBuild("┌x┐ └x┘");
        Expect.ToBuild("⌜x⌝ ⌞x⌟");
        Expect.ToBuild("⟦x⟧");
        Expect.ToBuild(@"\llbracket \rrbracket");
        Expect.ToBuild(@"\lBrace \rBrace");
    }

    // Temml should build some Unicode surrogate pairs
    [Fact]
    public void TemmlShouldBuildSomeUnicodeSurrogatePairs()
    {
        var wideCharStr = "";
        wideCharStr += "\uD835\uDC00";
        // bold A
        wideCharStr += "\uD835\uDC68";
        // bold italic A
        wideCharStr += "\uD835\uDD04";
        // Fraktur A
        wideCharStr += "\uD835\uDD38";
        // double-struck
        wideCharStr += "\uD835\uDC9C";
        // script A
        wideCharStr += "\uD835\uDDA0";
        // sans serif A
        wideCharStr += "\uD835\uDDD4";
        // bold sans A
        wideCharStr += "\uD835\uDE08";
        // italic sans A
        wideCharStr += "\uD835\uDE70";
        // monospace A
        wideCharStr += "\uD835\uDFCE";
        // bold zero
        wideCharStr += "\uD835\uDFE2";
        // sans serif zero
        wideCharStr += "\uD835\uDFEC";
        // bold sans zero
        wideCharStr += "\uD835\uDFF6";
        // monospace zero
        Expect.ToParse(wideCharStr, StrictSettings());
        Expect.ToBuild(wideCharStr, StrictSettings());
        var wideCharText = "\text{";
        wideCharText += "\uD835\uDC00";
        // bold A
        wideCharText += "\uD835\uDC68";
        // bold italic A
        wideCharText += "\uD835\uDD04";
        // Fraktur A
        wideCharText += "\uD835\uDD38";
        // double-struck
        wideCharText += "\uD835\uDC9C";
        // script A
        wideCharText += "\uD835\uDDA0";
        // sans serif A
        wideCharText += "\uD835\uDDD4";
        // bold sans A
        wideCharText += "\uD835\uDE08";
        // italic sans A
        wideCharText += "\uD835\uDE70";
        // monospace A
        wideCharText += "\uD835\uDFCE";
        // bold zero
        wideCharText += "\uD835\uDFE2";
        // sans serif zero
        wideCharText += "\uD835\uDFEC";
        // bold sans zero
        wideCharText += "\uD835\uDFF6";
        // monospace zero
        wideCharText += "}";
        Expect.ToParse(wideCharText, StrictSettings());
        Expect.ToBuild(wideCharText, StrictSettings());
    }

    // Unicode script characters should parse correctly.
    [Fact]
    public void UnicodeScriptCharactersShouldParseCorrectly()
    {
        var wideCharText = "\uD835\uDCAA";
        // Script O
        var markup = TemmlRenderer.RenderToString(wideCharText);
        Assert.Contains("class=\"mathcal\"", markup, StringComparison.Ordinal);
        wideCharText = "\uD835\uDCAA\uFE01";
        // Trailing U_FE01 per Unicode 14
        markup = TemmlRenderer.RenderToString(wideCharText);
        Assert.Contains("class=\"mathscr\"", markup, StringComparison.Ordinal);
    }
}
