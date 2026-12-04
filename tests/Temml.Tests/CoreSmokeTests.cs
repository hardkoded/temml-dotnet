// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using System.Text;

namespace Temml.Tests;

/// <summary>Smoke tests of the core. The expected markup is the output of upstream Temml 0.14.0.</summary>
public class CoreSmokeTests
{
    public static TheoryData<string, TemmlOptions?, string> Cases =>
        new()
        {
            { "x", null, "<math><mi>x</mi></math>" },
            {
                "a+b=c",
                null,
                "<math><mrow><mi>a</mi><mo>+</mo><mi>b</mi><mo>=</mo><mi>c</mi></mrow></math>"
            },
            {
                "-x",
                null,
                "<math><mrow><mo form=\"prefix\" stretchy=\"false\">\u2212</mo><mi>x</mi></mrow></math>"
            },
            {
                "x^2_i",
                null,
                "<math><msubsup><mi>x</mi><mi>i</mi><mn class=\"tml-sml-pad\">2</mn></msubsup></math>"
            },
            {
                "{ab}c",
                null,
                "<math><mrow><mrow><mi>a</mi><mi>b</mi></mrow><mi>c</mi></mrow></math>"
            },
            { "1,000.5x", null, "<math><mrow><mn>1,000.5</mn><mi>x</mi></mrow></math>" },
            {
                "\\text{hi -- there}",
                null,
                "<math><mtext>hi\u00A0\u2013\u00A0there</mtext></math>"
            },
            {
                "\\textbf{ab} \\textit{c}",
                null,
                "<math><mrow><mtext>\uD835\uDC1A\uD835\uDC1B</mtext><mtext>\uD835\uDC50</mtext></mrow></math>"
            },
            {
                "\\alpha\\beta\\Gamma",
                null,
                "<math><mrow><mi>\u03B1</mi><mi>\u03B2</mi><mrow><mi mathvariant=\"normal\">\u0393</mi><mspace></mspace></mrow></mrow></math>"
            },
            {
                "(a,b]",
                null,
                "<math><mrow><mo form=\"prefix\" stretchy=\"false\">(</mo><mi>a</mi><mo separator=\"true\">,</mo><mi>b</mi><mo form=\"postfix\" stretchy=\"false\">]</mo></mrow></math>"
            },
            {
                "x:y\\mid z",
                null,
                "<math><mrow><mi>x</mi><mo lspace=\"0.2222em\" rspace=\"0.2222em\">:</mo><mi>y</mi><mo lspace=\"0.22em\" rspace=\"0.22em\" stretchy=\"false\">|</mo><mi>z</mi></mrow></math>"
            },
            {
                "\\scriptstyle x=y",
                null,
                "<math><mstyle scriptlevel=\"1\" displaystyle=\"false\"><mi>x</mi><mo>=</mo><mi>y</mi></mstyle></math>"
            },
            { "\\text{$x$ y}", null, "<math><mrow><mi>x</mi><mtext>\u00A0y</mtext></mrow></math>" },
            {
                "d^{\\prime}",
                null,
                "<math><msup><mi>d</mi><mo lspace=\"0em\" rspace=\"0em\" class=\"tml-prime tml-lrg-pad\">\u2032</mo></msup></math>"
            },
            {
                "x",
                new TemmlOptions
                {
                    DisplayMode = true,
                    Annotate = true,
                    Xml = true,
                },
                "<math xmlns=\"http://www.w3.org/1998/Math/MathML\" display=\"block\" class=\"tml-display\" style=\"display:block math;\"><semantics><mi>x</mi><annotation encoding=\"application/x-tex\">x</annotation></semantics></math>"
            },
            {
                "a=b=c",
                new TemmlOptions { Wrap = TemmlWrap.Equals },
                "<math><mrow><mi>a</mi><mo>=</mo><mi>b</mi></mrow><mrow><mo>=</mo><mi>c</mi></mrow></math>"
            },
            {
                "a+b-c",
                new TemmlOptions { Wrap = TemmlWrap.Tex },
                "<math><mrow><mi>a</mi><mo>+</mo></mrow><mrow><mi>b</mi><mo>\u2212</mo></mrow><mrow><mi>c</mi></mrow></math>"
            },
            {
                "{",
                null,
                "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">{\n\nParseError:  Expected &#x27;}&#x27;, got &#x27;EOF&#x27; at end of input: {</span>"
            },
            {
                "(((a",
                null,
                "<math><mrow><mo form=\"prefix\" stretchy=\"false\">(</mo><mo form=\"prefix\" stretchy=\"false\">(</mo><mo form=\"prefix\" stretchy=\"false\">(</mo><mi>a</mi></mrow></math>"
            },
            {
                "<>&'\"",
                null,
                "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">&lt;&gt;&amp;&#x27;&quot;\n\nParseError:  Expected &#x27;EOF&#x27;, got &#x27;&amp;&#x27; at position 3: \n&lt;&gt;&amp;\u0332&#x27;&quot;</span>"
            },
            {
                "x\u00B2\u2081",
                null,
                "<math><msubsup><mi>x</mi><mn>1</mn><mn class=\"tml-sml-pad\">2</mn></msubsup></math>"
            },
            { "\\relax x", null, "<math><mi>x</mi></math>" },
            {
                "f''x",
                null,
                "<math><mrow><msup><mi>f</mi><mrow class=\"tml-lrg-pad\"><mo lspace=\"0em\" rspace=\"0em\" class=\"tml-prime\">\u2032</mo><mo lspace=\"0em\" rspace=\"0em\" class=\"tml-prime\">\u2032</mo></mrow></msup><mi>x</mi></mrow></math>"
            },
            {
                "a\\nobreak b",
                null,
                "<math><mrow><mi>a</mi><mo linebreak=\"nobreak\"></mo><mi>b</mi></mrow></math>"
            },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void RendersLikeUpstream(string expression, TemmlOptions? options, string expected) =>
        Assert.Equal(expected, TemmlRenderer.RenderToString(expression, options));

    [Theory]
    [InlineData("{", 1610)]
    [InlineData("x^{", 1292)]
    public void AcceptsTheNestingThatUpstreamAccepts(string open, int depth)
    {
        var expression =
            string.Concat(Enumerable.Repeat(open, depth)) + "x" + new string('}', depth);
        Exception? failure = null;
        var options = new TemmlOptions { ThrowOnError = true };
        var thread = new Thread(() =>
            failure = Record.Exception(() => TemmlRenderer.RenderToString(expression, options))
        );
        thread.Start();
        thread.Join();

        Assert.Null(failure);
    }

    [Theory]
    [InlineData(
        "\\a",
        "\\a",
        "\\a",
        "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">\\a\n\nParseError:  Too many expansions: infinite loop or need to increase maxExpand setting</span>"
    )]
    [InlineData(
        "\\a",
        "\\a",
        "x\\a",
        "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">\\a\n\nParseError:  Too many expansions: infinite loop or need to increase maxExpand setting</span>"
    )]
    [InlineData(
        "\\a",
        "\\a",
        "{\\a}",
        "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">\\a\n\nParseError:  Too many expansions: infinite loop or need to increase maxExpand setting</span>"
    )]
    [InlineData(
        "\\a",
        "\\a",
        "\\a\\a",
        "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">\\a\n\nParseError:  Too many expansions: infinite loop or need to increase maxExpand setting</span>"
    )]
    [InlineData("\\R+1", "\\R", "r", "<math><mrow><mi>r</mi><mo>+</mo><mn>1</mn></mrow></math>")]
    [InlineData("\\f{a}{b}", "\\f", "#2#1", "<math><mrow><mi>b</mi><mi>a</mi></mrow></math>")]
    [InlineData(
        "\\a",
        "\\a",
        "^{\\a}",
        "<span class=\"temml-error\" style=\"color:#b22222;white-space:pre-line;\">\\a\n\nParseError:  Too many expansions: infinite loop or need to increase maxExpand setting</span>"
    )]
    [InlineData("x\\e y", "\\e", "", "<math><mrow><mi>x</mi><mi>y</mi></mrow></math>")]
    public void ExpandsCallerMacrosLikeUpstream(
        string expression,
        string name,
        string body,
        string expected
    )
    {
        var options = new TemmlOptions { Macros = new TemmlMacroDictionary { [name] = body } };

        Assert.Equal(expected, TemmlRenderer.RenderToString(expression, options));
    }

    [Fact]
    public void DefineMacroAddsABuiltin()
    {
        TemmlRenderer.DefineMacro("\\coreSmokeMacro", "y");

        Assert.Equal("<math><mi>y</mi></math>", TemmlRenderer.RenderToString("\\coreSmokeMacro"));
    }

    [Fact]
    public void ThrowsParseErrorWithUpstreamMessage()
    {
        var error = Assert.Throws<ParseError>(() =>
            TemmlRenderer.RenderToString("}", new TemmlOptions { ThrowOnError = true })
        );
        Assert.Equal(" Expected 'EOF', got '}' at position 1: \n}\u0332", error.Message);
        Assert.Equal(0, error.Position);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("x^{")]
    [InlineData("x_{")]
    [InlineData("\\text{")]
    [InlineData("\\text{$")]
    [InlineData("\\displaystyle{")]
    [InlineData("\\displaystyle ")]
    [InlineData("\\relax{")]
    [InlineData("(")]
    [InlineData("\\global")]
    [InlineData("x'")]
    public void DeepNestingNeverOverflowsTheStack(string unit)
    {
        var expression = string.Concat(Enumerable.Repeat(unit, 100_000));
        Exception? failure = null;
        var thread = new Thread(() =>
            failure = Record.Exception(() => TemmlRenderer.RenderToString(expression))
        );
        thread.Start();
        thread.Join();

        // Rendering either succeeds or fails with a ParseError, which becomes markup when ThrowOnError is off.
        Assert.Null(failure);
    }

    [Fact]
    public void SymbolTablesMatchUpstream()
    {
        var canonical = string.Join(
            "\n",
            Canonical(TemmlMode.Math, "math"),
            Canonical(TemmlMode.Text, "text")
        );
        using var sha = SHA256.Create();
        var hash = string.Concat(
            sha.ComputeHash(Encoding.Unicode.GetBytes(canonical)).Select(b => b.ToString("x2"))
        );
        Assert.Equal("48cc34685d92c9c527b2b81e5a0dd01722c830b7d93b7b0722c59bc60d1da075", hash);
    }

    [Fact]
    public void AssetsAreEmbedded()
    {
        Assert.Equal(7, TemmlAssets.Names.Count);
        foreach (var name in TemmlAssets.Names)
        {
            using var stream = TemmlAssets.Open(name);
            Assert.True(stream.Length > 0);
        }
    }

    private static string Canonical(TemmlMode mode, string modeName) =>
        string.Join(
            "\n",
            Symbols
                .All(mode)
                .Select(pair =>
                    string.Join(
                        "|",
                        modeName,
                        pair.Key,
                        pair.Value.Group,
                        pair.Value.Replace ?? "<undefined>"
                    )
                )
                .OrderBy(line => line, StringComparer.Ordinal)
        );
}
