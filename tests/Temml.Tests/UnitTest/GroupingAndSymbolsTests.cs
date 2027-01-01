// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "Macro arguments do not generate groups".
/// </summary>
public sealed class GroupingAndSymbolsTests
{
    // Macro arguments do not generate groups
    [Fact]
    public void MacroArgumentsDoNotGenerateGroups()
    {
        Expect.ToParseLike(@"\def\x{a}\x\def\foo#1{#1}\foo{\x\def\x{b}\x}\x", "aabb");
    }

    // \gdef or \xdef should produce an error
    [Fact]
    public void GdefOrXdefShouldProduceAnError()
    {
        Assert.Contains(
            "#b22222",
            TemmlRenderer.RenderToString("gdef\u000Coo{Nope}"),
            StringComparison.Ordinal
        );
        // color of error message
        Assert.Contains(
            "#b22222",
            TemmlRenderer.RenderToString("Þf\u000Coo{Nope}"),
            StringComparison.Ordinal
        );
    }

    // A preamble should capture viable macros and definecolor.
    [Fact]
    public void APreambleShouldCaptureViableMacrosAndDefinecolor()
    {
        var macros = TemmlRenderer.DefinePreamble(@"\definecolor{sortaGreen}{RGB}{128,128,0}");
        Expect.ToParse(
            @"\color{sortaGreen} F=ma",
            new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros }
        );
        macros = TemmlRenderer.DefinePreamble(@"\def\foo{x^2}");
        var markup = TemmlRenderer.RenderToString(
            @"\foo + \foo",
            new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros }
        );
        Assert.Contains("<math>", markup, StringComparison.Ordinal);
        macros = TemmlRenderer.DefinePreamble(@"\newcommand\d[0]{\operatorname{d}\!}");
        markup = TemmlRenderer.RenderToString(
            @"\d x",
            new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros }
        );
        Assert.Contains("<math>", markup, StringComparison.Ordinal);
    }

    // \textbf arguments do generate groups
    [Fact]
    public void TextbfArgumentsDoGenerateGroups()
    {
        Expect.ToParseLike(@"\def\x{a}\x\textbf{\x\def\x{b}\x}\x", @"a\textbf{ab}a");
    }

    // \sqrt optional arguments only lose braces that enclose the whole argument
    [Fact]
    public void SqrtOptionalArgumentsOnlyLoseBracesThatEncloseTheWholeArgument()
    {
        Expect.ToParseLike(@"\sqrt[{3}]{2}", @"\sqrt[3]{2}");
        Expect.ToParseLike(@"\sqrt[{a}^{b}]{x}", @"\sqrt[{{a}^{b}}]{x}");
        Expect.ToParseLike(@"\sqrt[{a}{b}]{x}", @"\sqrt[{{a}{b}}]{x}");
        Expect.ToParseLike(@"\sqrt[{a}+{b}]{x}", @"\sqrt[{{a}+{b}}]{x}");
    }

    // \sqrt optional arguments generate groups
    [Fact]
    public void SqrtOptionalArgumentsGenerateGroups()
    {
        Expect.ToParseLike(
            @"\def\x{a}\def\y{a}\x\y" + @"\sqrt[\def\x{b}\x]{\def\y{b}\y}\x\y",
            @"aa\sqrt[b]{b}aa"
        );
    }

    // Array cells generate groups
    [Fact]
    public void ArrayCellsGenerateGroups()
    {
        Expect.ToParseLike(
            @"\def\x{a}\begin{matrix}\x&\def\x{b}\x&\x\end{matrix}\x",
            @"\begin{matrix}a&b&a\end{matrix}a"
        );
        Expect.ToParseLike(
            @"\def\x{1}\begin{matrix}\def\x{2}\x&\x\end{matrix}\x",
            @"\begin{matrix}2&1\end{matrix}1"
        );
    }

    // \char produces literal characters
    [Fact]
    public void CharProducesLiteralCharacters()
    {
        Expect.ToParseLike(@"\char`a", @"\char`\a");
        Expect.ToParseLike(@"\char`\%", @"\char37");
        Expect.ToParseLike(@"\char`\%", @"\char'45");
        Expect.ToParseLike(@"\char`\%", @"\char""25");
        Expect.ToNotParse(@"\char");
        Expect.ToNotParse(@"\char`");
        Expect.ToNotParse(@"\char'");
        Expect.ToNotParse(@"\char""");
        Expect.ToNotParse(@"\char'a");
        Expect.ToNotParse(@"\char""g");
        Expect.ToNotParse(@"\char""g");
    }

    // Unicode private area characters should build
    [Fact]
    public void UnicodePrivateAreaCharactersShouldBuild()
    {
        Expect.ToParse(@"\gvertneqq\lvertneqq\ngeqq\ngeqslant\nleqq");
        Expect.ToParse(@"\nleqslant\nshortmid\nshortparallel\varsubsetneq");
        Expect.ToParse(@"\varsubsetneqq\varsupsetneq\varsupsetneqq");
        Expect.ToBuild(@"\gvertneqq\lvertneqq\ngeqq\ngeqslant\nleqq");
        Expect.ToBuild(@"\nleqslant\nshortmid\nshortparallel\varsubsetneq");
        Expect.ToBuild(@"\varsubsetneqq\varsupsetneq\varsupsetneqq");
    }

    // \overset and \underset should work
    [Fact]
    public void OversetAndUndersetShouldWork()
    {
        Expect.ToParse(@"\overset{f}{\rightarrow} Y");
        Expect.ToParse(@"\underset{f}{\rightarrow} Y");
        Expect.ToBuild(@"\overset{f}{\rightarrow} Y");
        Expect.ToBuild(@"\underset{f}{\rightarrow} Y");
        Assert.Contains(
            "<mover><mrow><mi>A</mi><mi>B</mi></mrow><mi>x</mi></mover>",
            TemmlRenderer.RenderToString(@"\overset{x}{AB}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mover><mrow><mi>A</mi><mi>B</mi></mrow><mo",
            TemmlRenderer.RenderToString(@"\overset{\frown}{AB}"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            "<msup>",
            TemmlRenderer.RenderToString(@"\overset{x}{AB}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<munder><mrow><mi>A</mi><mi>B</mi></mrow><mi>x</mi></munder>",
            TemmlRenderer.RenderToString(@"\underset{x}{AB}"),
            StringComparison.Ordinal
        );
    }

    // \iff, \implies, and \impliedby should work
    [Fact]
    public void IffImpliesAndImpliedbyShouldWork()
    {
        Expect.ToParse(@"X \iff Y");
        Expect.ToParse(@"X \implies Y");
        Expect.ToParse(@"X \impliedby Y");
        Expect.ToBuild(@"X \iff Y");
        Expect.ToBuild(@"X \implies Y");
        Expect.ToBuild(@"X \impliedby Y");
    }
}
