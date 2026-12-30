// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "Newlines via \\ and \newline should build \\ without the optional argument and \newline the same".
/// </summary>
public sealed class NewlinesAndWrappingTests
{
    // Newlines via \\ and \newline should build \\ without the optional argument and \newline the same
    [Fact]
    public void NewlinesViaDoubleBackslashAndNewlineShouldBuildDoubleBackslashWithoutTheOptionalArgumentAndNewlineTheSame()
    {
        Expect.ToBuildLike(@"hello \\ world", @"hello \newline world");
    }

    // Newlines via \\ and \newline should not allow \newline to scan for an optional size argument
    [Fact]
    public void NewlinesViaDoubleBackslashAndNewlineShouldNotAllowNewlineToScanForAnOptionalSizeArgument()
    {
        Expect.ToParse(@"hello \newline[w]orld");
        Expect.ToBuild(@"hello \newline[w]orld");
    }

    // Newlines via \\ and \newline should not allow \cr at top level
    [Fact]
    public void NewlinesViaDoubleBackslashAndNewlineShouldNotAllowCrAtTopLevel()
    {
        Assert.Contains(
            "#b22222",
            TemmlRenderer.RenderToString(@"hello \cr world"),
            StringComparison.Ordinal
        );
    }

    // Newlines via \\ and \newline: \\ causes newline, even after mrel and mop
    [Fact]
    public void NewlinesViaDoubleBackslashAndNewlineDoubleBackslashCausesNewlineEvenAfterMrelAndMop()
    {
        var markup = TemmlRenderer.RenderToString(@"M = \\ a + \\ b \\ c");
        Assert.Matches(
            Expect.Pattern(@"=.+mo linebreak.+\+.+mo linebreak.+b.+mo linebreak"),
            markup
        );
    }

    // Newlines should cause left-justified lines.
    [Fact]
    public void NewlinesShouldCauseLeftJustifiedLines()
    {
        var markup = TemmlRenderer.RenderToString(@"a + b \\ c + d");
        Assert.Equal(2, Expect.CountOf(markup, "text-align:left"));
    }

    // Symbols should build
    [Fact]
    public void SymbolsShouldBuild()
    {
        Expect.ToParse(@"\text{\i\j}", StrictSettings());
        Expect.ToParse(@"A\;B\,C\nobreakspace \text{A\;B\,C\nobreakspace}", StrictSettings());
        Expect.ToParse(@"\standardstate", StrictSettings());
        Expect.ToBuild(@"\text{\i\j}", StrictSettings());
        Expect.ToBuild(@"A\;B\,C\nobreakspace \text{A\;B\,C\nobreakspace}", StrictSettings());
        Expect.ToBuild(@"\standardstate", StrictSettings());
        Expect.ToBuildLike(@"\text{\ae\AE\oe\OE\o\O\ss}", @"\text{æÆœŒøØß}", StrictSettings());
    }

    // \AA should render upright in text mode and italic in math mode
    [Fact]
    public void AAShouldRenderUprightInTextModeAndItalicInMathMode()
    {
        Assert.Contains("Å", TemmlRenderer.RenderToString(@"\text{\AA}"), StringComparison.Ordinal);
        Assert.Contains(
            "<mi>A</mi>",
            TemmlRenderer.RenderToString(@"\AA"),
            StringComparison.Ordinal
        );
    }

    // Settings should allow unicode text when not strict
    [Fact]
    public void SettingsShouldAllowUnicodeTextWhenNotStrict()
    {
        Expect.ToParse("é");
        Expect.ToParse("試");
    }

    // Settings should forbid math-mode unicode text when strict
    [Fact]
    public void SettingsShouldForbidMathModeUnicodeTextWhenStrict()
    {
        Expect.ToNotParse("é", StrictSettings());
        Expect.ToNotParse("試", StrictSettings());
    }

    // Unicode characters inside \text{} should parse
    [Fact]
    public void UnicodeCharactersInsideTextShouldParse()
    {
        Expect.ToParse("\text{é}");
        Expect.ToParse("\text{試}");
    }

    // Line-wrapping should work
    [Fact]
    public void LineWrappingShouldWork()
    {
        var wrapExpression = @"x = a \textcolor{blue}{+ a + a} = b + b + b";
        Expect.ToParse(wrapExpression);
        Expect.ToBuild(wrapExpression);
        Expect.ToBuild(wrapExpression, WrapSettings(TemmlWrap.None));
        Expect.ToBuild(wrapExpression, WrapSettings(TemmlWrap.Tex));
        Expect.ToBuild(wrapExpression, WrapSettings(TemmlWrap.Equals));
        // Line wrapping works by creating a series of <mrow> elements.
        // We check for regression by counting the number of elements.
        Assert.Equal(6, Build(wrapExpression, WrapSettings(TemmlWrap.Tex))[0]["children"].Length);
        Assert.Equal(
            2,
            Build(wrapExpression, WrapSettings(TemmlWrap.Equals))[0]["children"].Length
        );
        Assert.Equal(2, Build(@"x^{\textcolor{red}{-yz}}")[0]["children"].Length);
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

    // An error in mhchem should give a ParseError
    [Fact]
    public void AnErrorInMhchemShouldGiveAParseError()
    {
        foreach (
            var (expr, message) in new[]
            {
                (@"\ce{A\bond{?}B}", "mhchem bug T"),
                (@"\ce{A->[\bond{?}]B}", "mhchem bug T"),
                (@"\ce{A->[\}]B}", "Extra close brace"),
            }
        )
        {
            string markup;
            try
            {
                markup = TemmlRenderer.RenderToString(expr);
            }
            catch (Exception e)
            {
                markup = e.ToString();
            }

            Assert.Contains("ParseError:  " + message, markup);
            var error = Record.Exception(() =>
                TemmlRenderer.RenderToString(expr, new TemmlOptions { ThrowOnError = true })
            );
            Assert.IsType<ParseError>(error);
        }
    }
}
