// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A left/right parser should work".
/// </summary>
public sealed class LeftRightAndMatricesTests
{
    // A left/right parser should work
    [Fact]
    public void ALeftRightParserShouldWork()
    {
        var normalLeftRight = @"\left( \dfrac{x}{y} \right)";
        var emptyRight = @"\left( \dfrac{x}{y} \right.";
        Expect.ToParse(normalLeftRight);
        var node = Parse(normalLeftRight)[0];
        Assert.Equal("leftright", node["type"].Text);
        Assert.Equal("(", node["left"].Text);
        Assert.Equal(")", node["right"].Text);
        var unmatchedLeft = @"\left( \dfrac{x}{y}";
        var unmatchedRight = @"\dfrac{x}{y} \right)";
        Expect.ToNotParse(unmatchedLeft);
        Expect.ToNotParse(unmatchedRight);
        var unmatched = @"{ \left( \dfrac{x}{y} } \right)";
        Expect.ToNotParse(unmatched);
        var nonDelimiter = @"\left$ \dfrac{x}{y} \right)";
        Expect.ToNotParse(nonDelimiter);
        Expect.ToParse(emptyRight);
        var normalEmpty = @"\Bigl .";
        Expect.ToParse(normalEmpty);
        var normalMiddle = @"\left( \dfrac{x}{y} \middle| \dfrac{y}{z} \right)";
        Expect.ToParse(normalMiddle);
        var multiMiddle =
            @"\left( \dfrac{x}{y} \middle| \dfrac{y}{z} \middle/ \dfrac{z}{q} \right)";
        Expect.ToParse(multiMiddle);
        var nestedMiddle = @"\left( a^2 \middle| \left( b \middle/ c \right) \right)";
        Expect.ToParse(nestedMiddle);
        var unmatchedMiddle = @"(\middle|\dfrac{x}{y})";
        Expect.ToNotParse(unmatchedMiddle);
        Expect.ToBuildLike(@"\left\langle \right\rangle", @"\left< \right>");
        Expect.ToBuildLike(@"\left\langle \right\rangle", @"\left⟨ \right⟩");
        Expect.ToBuildLike(@"\left\lparen \right\rparen", @"\left( \right)");
        Assert.Contains(
            "<mfrac><mi>a</mi><mn>2</mn>",
            TemmlRenderer.RenderToString(@"\left\{a\over2\middle|b\right\}"),
            StringComparison.Ordinal
        );
    }

    // A begin/end parser should work
    [Fact]
    public void ABeginEndParserShouldWork()
    {
        Expect.ToParse(@"\begin{matrix}a&b\\c&d\end{matrix}");
        Expect.ToParse(@"\begin{array}{cc}a&b\\c&d\end{array}");
        Expect.ToParse(@"\begin{aligned}\end{aligned}");
        Expect.ToParse(@"\begin{matrix}\hline a&b\\ \hline c&d\end{matrix}");
        Expect.ToParse(@"\begin{matrix}\hdashline a&b\\ \hdashline c&d\end{matrix}");
        Expect.ToNotParse(@"\hline");
        Expect.ToNotParse(@"\begin{matrix}a&b\\c&d\end{pmatrix}");
        Expect.ToNotParse(@"\begin{matrix}a&b\\c&d\right{pmatrix}");
        Expect.ToNotParse(@"\begin{matrix}a&b\\c&d");
        Expect.ToNotParse(@"{\begin{matrix}a&b\\c&d}\end{matrix}");
        Expect.ToParse(@"\begin{matrix}0&1\over2&3\\4&5&6\end{matrix}");
        var m1 = @"\begin{pmatrix}1&2\\3&4\end{pmatrix}";
        var m2 = @"\begin{array}{rl}" + m1 + @"&0\\0&" + m1 + @"\end{array}";
        Expect.ToParse(m2);
        Expect.ToParse(@"\begin{matrix}a&b\cr c&d\end{matrix}");
        Expect.ToParse(@"\begin{matrix}a&b\\c&d\end{matrix}");
        Expect.ToParse(@"\begin{matrix}a&b\cr[c]&d\end{matrix}");
        var m3 = Parse(@"\begin{matrix}a&b\\ c&d \\ \end{matrix}")[0];
        Assert.Equal(2, m3["body"].Length);
        Expect.ToParse(@"\begin{matrix*}[r] a & -1 \\ -1 & d \end{matrix*}");
        Expect.ToParse(@"\begin{pmatrix*}[r] a & -1 \\ -1 & d \end{pmatrix*}");
        Expect.ToParse(@"\begin{bmatrix*}[r] a & -1 \\ -1 & d \end{bmatrix*}");
        Expect.ToParse(@"\begin{Bmatrix*}[r] a & -1 \\ -1 & d \end{Bmatrix*}");
        Expect.ToParse(@"\begin{vmatrix*}[r] a & -1 \\ -1 & d \end{vmatrix*}");
        Expect.ToParse(@"\begin{Vmatrix*}[r] a & -1 \\ -1 & d \end{Vmatrix*}");
        Expect.ToParse(@"\begin{matrix*} a & -1 \\ -1 & d \end{matrix*}");
        Expect.ToBuild(@"\begin{matrix*}[r] a & -1 \\ -1 & d \end{matrix*}");
        Expect.ToBuild(@"\begin{pmatrix*}[r] a & -1 \\ -1 & d \end{pmatrix*}");
        Expect.ToBuild(@"\begin{bmatrix*}[r] a & -1 \\ -1 & d \end{bmatrix*}");
        Expect.ToBuild(@"\begin{Bmatrix*}[r] a & -1 \\ -1 & d \end{Bmatrix*}");
        Expect.ToBuild(@"\begin{vmatrix*}[r] a & -1 \\ -1 & d \end{vmatrix*}");
        Expect.ToBuild(@"\begin{Vmatrix*}[r] a & -1 \\ -1 & d \end{Vmatrix*}");
        Expect.ToBuild(@"\begin{matrix*} a & -1 \\ -1 & d \end{matrix*}");
        Expect.ToNotParse(@"\begin{matrix*}[] a & -1 \\ -1 & d \end{matrix*}");
        Expect.ToParse(@"\begin{matrix}a&b\\ [c]&d\end{matrix}");
        Expect.ToParse(@"a\\ [b]");
    }

    // A \bordermatrix parser should work
    [Fact]
    public void ABordermatrixParserShouldWork()
    {
        Expect.ToParse(@"\bordermatrix{ &1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToBuild(@"\bordermatrix{ &1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToParse(@"\bordermatrix[{[]}]{ &1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToBuild(@"\bordermatrix[{[]}]{ &1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToParse(@"\bordermatrix{X&1&2 \cr 1&A&B\cr 2&C&D}");
        var markup = TemmlRenderer.RenderToString(@"\bordermatrix{X&1&2 \cr 1&A&B\cr 2&C&D}");
        Assert.Contains("<mi>X</mi>", markup, StringComparison.Ordinal);
        Assert.DoesNotContain("<mover><mo>", markup, StringComparison.Ordinal);
        Expect.ToBuild(@"\bordermatrix[{[]}]{X&1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToParse(@"\matrix{ &1&2 \cr 1&A&B\cr 2&C&D}");
        Expect.ToBuild(@"\matrix{ &1&2 \cr 1&A&B\cr 2&C&D}");
    }
}
