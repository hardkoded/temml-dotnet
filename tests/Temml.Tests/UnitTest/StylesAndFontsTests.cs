// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A style change parser should work".
/// </summary>
public sealed class StylesAndFontsTests
{
    // A style change parser should work
    [Fact]
    public void AStyleChangeParserShouldWork()
    {
        Expect.ToParse(@"\displaystyle x");
        Expect.ToParse(@"\textstyle x");
        Expect.ToParse(@"\scriptstyle x");
        Expect.ToParse(@"\scriptscriptstyle x");
        var displayParse = Parse(@"\displaystyle x")[0];
        Assert.Equal("display", displayParse["scriptLevel"].Text);
        var scriptscriptParse = Parse(@"\scriptscriptstyle x")[0];
        Assert.Equal("scriptscript", scriptscriptParse["scriptLevel"].Text);
        var text = @"a b { c d \displaystyle e f } g h";
        var displayNode = Parse(text)[2]["body"][2];
        Assert.Equal("styling", displayNode["type"].Text);
        var displayBody = displayNode["body"];
        Assert.Equal(2, displayBody.Length);
        Assert.Equal("e", displayBody[0]["text"].Text);
    }

    // A font parser should work
    [Fact]
    public void AFontParserShouldWork()
    {
        Expect.ToParse(@"\mathrm x");
        Expect.ToParse(@"\mathbb x");
        Expect.ToParse(@"\mathit x");
        Expect.ToParse(@"\mathnormal x");
        Expect.ToParse(@"\mathrm {x + 1}");
        Expect.ToParse(@"\mathbb {x + 1}");
        Expect.ToParse(@"\mathit {x + 1}");
        Expect.ToParse(@"\mathnormal {x + 1}");
        Expect.ToParse(@"\mathcal{ABC123}");
        Expect.ToParse(@"\mathfrak{abcABC123}");
        var mathbbParse = Parse(@"\mathbb x")[0];
        Assert.Equal("mathbb", mathbbParse["font"].Text);
        Assert.Equal("font", mathbbParse["type"].Text);
        var mathrmParse = Parse(@"\mathrm x")[0];
        Assert.Equal("mathrm", mathrmParse["font"].Text);
        Assert.Equal("font", mathrmParse["type"].Text);
        var mathitParse = Parse(@"\mathit x")[0];
        Assert.Equal("mathit", mathitParse["font"].Text);
        Assert.Equal("font", mathitParse["type"].Text);
        var mathnormalParse = Parse(@"\mathnormal x")[0];
        Assert.Equal("mathnormal", mathnormalParse["font"].Text);
        Assert.Equal("font", mathnormalParse["type"].Text);
        var mathcalParse = Parse(@"\mathcal C")[0];
        Assert.Equal("mathcal", mathcalParse["font"].Text);
        Assert.Equal("font", mathcalParse["type"].Text);
        var mathfrakParse = Parse(@"\mathfrak C")[0];
        Assert.Equal("mathfrak", mathfrakParse["font"].Text);
        Assert.Equal("font", mathfrakParse["type"].Text);
        var nestedParse = Parse(@"\mathbb{R \neq \mathrm{R}}")[0];
        Assert.Equal("mathbb", nestedParse["font"].Text);
        Assert.Equal("font", nestedParse["type"].Text);
        var bbBody = nestedParse["body"]["body"];
        Assert.Equal(3, bbBody.Length);
        Assert.Equal("mathord", bbBody[0]["type"].Text);
        Assert.Equal("font", bbBody[2]["type"].Text);
        Assert.Equal("mathrm", bbBody[2]["font"].Text);
        Assert.Equal("font", bbBody[2]["type"].Text);
        var colorMathbbParse = Parse(@"\textcolor{blue}{\mathbb R}")[0];
        Assert.Equal("color", colorMathbbParse["type"].Text);
        Assert.Equal("#0000FF", colorMathbbParse["color"].Text);
        var cbody = colorMathbbParse["body"];
        Assert.Equal(1, cbody.Length);
        Assert.Equal("font", cbody[0]["type"].Text);
        Assert.Equal("mathbb", cbody[0]["font"].Text);
        var bf = Parse(@"\mathbf{a\mathrm{b}c}")[0];
        Assert.Equal("font", bf["type"].Text);
        Assert.Equal("mathbf", bf["font"].Text);
        Assert.Equal(3, bf["body"]["body"].Length);
        Assert.Equal("a", bf["body"]["body"][0]["text"].Text);
        Assert.Equal("font", bf["body"]["body"][1]["type"].Text);
        Assert.Equal("mathrm", bf["body"]["body"][1]["font"].Text);
        Assert.Equal("c", bf["body"]["body"][2]["text"].Text);
        Expect.ToParse(@"e^\mathbf{x}");
        Expect.ToParseLike(@"\rm xyz", @"\mathrm{xyz}");
        Expect.ToParseLike(@"\sf xyz", @"\mathsf{xyz}");
        Expect.ToParseLike(@"\tt xyz", @"\mathtt{xyz}");
        Expect.ToParseLike(@"\bf xyz", @"\mathbf{xyz}");
        Expect.ToParseLike(@"\it xyz", @"\mathit{xyz}");
        Expect.ToParseLike(@"\cal xyz", @"\mathcal{xyz}");
        Expect.ToParse(@"\uptheta\varDelta", StrictSettings());
        Expect.ToBuild(@"\uptheta\varDelta");
        Expect.ToBuild(@"\mathrm{rπh}");
        Expect.ToBuild(@"\mathrm{μs}");
    }

    // A \boldsymbol builder should work
    [Fact]
    public void ABoldsymbolBuilderShouldWork()
    {
        Assert.Contains(
            "𝑨",
            TemmlRenderer.RenderToString(@"\boldsymbol{A}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "style=\"font-weight:bold;\"",
            TemmlRenderer.RenderToString(@"\boldsymbol{\mathrm{b}}"),
            StringComparison.Ordinal
        );
    }

    // A \pmb builder should work
    [Fact]
    public void APmbBuilderShouldWork()
    {
        Expect.ToParse(@"\pmb{\mu}");
        Expect.ToParse(@"\pmb{=}");
        Expect.ToParse(@"\pmb{+}");
        Expect.ToParse(@"\pmb{\frac{x^2}{x_1}}");
        Expect.ToParse(@"\pmb{}");
        Expect.ToBuild(@"\pmb{\mu}");
        Expect.ToBuild(@"\pmb{=}");
        Expect.ToBuild(@"\pmb{+}");
        Expect.ToBuild(@"\pmb{\frac{x^2}{x_1}}");
        Expect.ToBuild(@"\pmb{}");
        Expect.ToParseLike(@"\def\x{1}\pmb{\x\def\x{2}}", @"\pmb{1}");
    }

    // A raise parser should work
    [Fact]
    public void ARaiseParserShouldWork()
    {
        Expect.ToParse(@"\raisebox{5pt}{text}", StrictSettings());
        Expect.ToParse(@"\raisebox{-5pt}{text}", StrictSettings());
        Expect.ToParse(@"\vcenter{\frac a b}");
        Expect.ToBuild(@"\raisebox{5pt}{text}", StrictSettings());
        Expect.ToBuild(@"\raisebox{-5pt}{text}", StrictSettings());
        Expect.ToBuild(@"\vcenter{\frac a b}");
        Expect.ToNotParse(@"\raisebox{5pt}{\frac a b}");
        Expect.ToNotParse(@"\raisebox{-5pt}{\frac a b}");
        Expect.ToNotParse(@"\hbox{\frac a b}");
        Expect.ToNotParse(@"\raisebox5pt{text}");
        Expect.ToNotParse(@"\raisebox5pt{text}");
        Expect.ToNotParse(@"\raisebox-5pt{text}");
    }

    // A comment parser should work
    [Fact]
    public void ACommentParserShouldWork()
    {
        Expect.ToParse("a^2 + b^2 = c^2 % Pythagoras' Theorem\n");
        Expect.ToParse("% comment\n");
        Expect.ToParse("% comment 1\n% comment 2\n");
        Expect.ToParseLike("x_3 %comment\n^2", "x_3^2");
        Expect.ToParseLike("x^ %comment\n{2}", "x^{2}");
        Expect.ToParseLike("x^ %comment\n\\frac{1}{2}", @"x^\frac{1}{2}");
        Expect.ToParse("\\kern{1 %kern\nem}");
        Expect.ToParse("\\kern1 %kern\nem");
        Expect.ToParse("\\color{#f00%red\n}");
        Expect.ToParseLike("%comment\n{2}", "{2}");
        Expect.ToParse("\\begin{matrix}a&b\\\\ %hline\n\\hline %hline\n\\hline c&d\\end{matrix}");
        Expect.ToParseLike("\\def\\foo{a %}\nb}\n\\foo", "ab");
        Expect.ToParseLike("\\def\\foo{1\n2}\nx %\\foo\n", "x");
        Expect.ToNotParse("x%y", StrictSettings());
        Expect.ToParse("x%y");
        Expect.ToParseLike("\\text{hello% comment 1\nworld}", @"\text{helloworld}");
        Expect.ToParseLike("\\text{hello% comment\n\nworld}", @"\text{hello world}");
        Expect.ToParseLike("5 % comment\n", "5");
    }
}
