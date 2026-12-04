// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml.Tests.UnitTest;

namespace Temml.Tests;

/// <summary>Rendering from several threads, and what one render leaves for the next.</summary>
[Collection(SymbolTableSnapshot.Collection)]
public sealed class ThreadSafetyTests : IDisposable
{
    private readonly SymbolTableSnapshot _symbols = new();

    public void Dispose() => _symbols.Dispose();

    [Fact]
    public void ATokenListGivenToDefineMacroIsNotRewrittenByRendering()
    {
        // \global\def\y{1}, in reverse order. \global rewrites the \def token it reads to \gdef.
        var tokens = new[] { "}", "1", "{", "\\y", "\\def", "\\global" }
            .Select(text => new TemmlToken(text))
            .ToList();
        TemmlRenderer.DefineMacro("\\threadSafetyTokens", new TemmlMacroExpansion(tokens));

        var markup = TemmlRenderer.RenderToString(@"\threadSafetyTokens\y");

        Assert.Equal("<math><mn>1</mn></math>", markup);
        Assert.Equal("\\def", tokens[4].Text);

        // Later changes of the caller's list do not reach the macro.
        tokens.Clear();
        Assert.Equal(markup, TemmlRenderer.RenderToString(@"\threadSafetyTokens\y"));
    }

    [Fact]
    public void RendersOnManyThreadsMatchASingleThread()
    {
        string[] inputs =
        [
            @"\ce{2H2 + O2 -> 2H2O} \pu{1.2e3 kJ//mol}",
            @"\def\f#1{#1^2}\f{a} + \gdef\g{b}\g",
            @"\begin{align} a &= b \label{x} \\ c &= d \tag{y} \end{align}",
            @"\left( \frac{1}{\sqrt{x}} \right) \textcolor{red}{\sum_{i=0}^n i} \ref{x}",
            @"\definecolor{tml}{HTML}{ff0000}\color{tml} \bra{x} \dv{y}{x} \undefinedcommand",
        ];
        var options = new TemmlOptions { DisplayMode = true, Annotate = true };
        var expected = inputs.Select(tex => TemmlRenderer.RenderToString(tex, options)).ToArray();

        Parallel.For(0, 2000, new ParallelOptions { MaxDegreeOfParallelism = 16 }, i =>
        {
            TemmlRenderer.DefineMacro("\\threadSafetyMacro", "z");
            TemmlRenderer.DefineSymbol(TemmlMode.Math, "mathord", "★", "\\threadSafetyStar");
            var n = i % inputs.Length;
            Assert.Equal(expected[n], TemmlRenderer.RenderToString(inputs[n], options));
            Assert.Equal(
                "<math><mrow><mi>z</mi><mi>★</mi></mrow></math>",
                TemmlRenderer.RenderToString(@"\threadSafetyMacro\threadSafetyStar")
            );
        });

        // Nothing defined inside a render is left behind.
        foreach (var name in new[] { @"\f", @"\g" })
        {
            Assert.Throws<ParseError>(() =>
                TemmlRenderer.RenderToString(name, new TemmlOptions { ThrowOnError = true })
            );
        }
    }
}
