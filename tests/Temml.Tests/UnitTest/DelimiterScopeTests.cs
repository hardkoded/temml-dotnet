// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A delimiter size command should consume only its delimiter"
/// up to "\\pdv should keep its whole numerator".
/// </summary>
public sealed class DelimiterScopeTests
{
    private static int FenceCount(string tex) =>
        Expect.CountOf(TemmlRenderer.RenderToString(tex), "fence=\"true\"");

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
        var big = TemmlRenderer.RenderToString(@"\big(a)");
        Assert.Contains(
            "<mrow><mo fence=\"true\" form=\"prefix\" symmetric=\"true\" minsize=\"1.2em\"",
            big,
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mo fence=\"true\" form=\"postfix\" stretchy=\"false\">)</mo></mrow>",
            big,
            StringComparison.Ordinal
        );
        Assert.Equal(2, FenceCount(@"\bigl(a\bigr)"));
        Assert.Contains(
            "<mo fence=\"true\" form=\"postfix\" symmetric=\"true\" minsize=\"1.8em\"",
            TemmlRenderer.RenderToString(@"(a\Big)"),
            StringComparison.Ordinal
        );
        Assert.Equal(2, FenceCount(@"\bigl\langle a \bigr\rangle"));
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
        Assert.StartsWith(
            "<math><msup><mrow><mo fence=\"true\" form=\"prefix\"",
            pair,
            StringComparison.Ordinal
        );
        Assert.Contains(
            "form=\"postfix\" symmetric=\"true\" minsize=\"1.8em\" maxsize=\"1.8em\">)</mo></mrow><mn>2</mn></msup>",
            pair,
            StringComparison.Ordinal
        );
        Assert.StartsWith(
            "<math><msub><mrow><mo fence=\"true\"",
            TemmlRenderer.RenderToString(@"\big(x\big)_i"),
            StringComparison.Ordinal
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
        Assert.StartsWith(
            "<math><mfrac>",
            TemmlRenderer.RenderToString(@"f(1\over2)"),
            StringComparison.Ordinal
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
        Assert.Equal(4, FenceCount("a[(b)]"));
        Assert.Contains(
            "<mn>0,1</mn>",
            TemmlRenderer.RenderToString("[0,1)"),
            StringComparison.Ordinal
        );
        Assert.Equal(2, FenceCount("[0,1)+(x)"));
        Assert.Equal(4, FenceCount(@"f(x)\over g(y)"));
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

    // \pdv should keep its whole numerator
    [Fact]
    public void PdvShouldKeepItsWholeNumerator()
    {
        Expect.ToParseLike(@"\pdv{f}{x}", @"\frac{\partial f}{\partial x}");
        Expect.ToParseLike(@"\pdv{xy}{t}", @"\frac{\partial xy}{\partial t}");
        Expect.ToParseLike(@"\pdv{f(x)}{x}", @"\frac{\partial f(x)}{\partial x}");
        Expect.ToParseLike(@"\pdv{\mathbf{B}}{t}", @"\frac{\partial \mathbf{B}}{\partial t}");
        Expect.ToParseLike(@"\pdv*{\mathbf{B}}{t}", @"\frac{\partial}{\partial t} \mathbf{B}");
        Expect.ToParseLike(@"\pdv{f}{x,y}", @"\frac{\partial^2 f}{\partial x\,\partial y}");
    }
}
