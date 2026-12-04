// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Dom.Tests;

public class AutoRenderTests
{
    [Fact]
    public void RendersTheDefaultDelimiters()
    {
        var body = TestDocument.Body(@"<p>a \(x\) b $$y$$ c \[z\] costs $5 or $6</p>");

        TemmlDom.RenderMathInElement(body);

        Assert.Equal(3, body.QuerySelectorAll("math").Length);
        Assert.Equal(2, body.QuerySelectorAll("math[display=block]").Length);
        Assert.EndsWith("costs $5 or $6", body.TextContent);
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("$", 2)]
    [InlineData("$+", 2)]
    [InlineData("(", 1)]
    [InlineData("all", 3)]
    public void FencesChooseTheDelimiters(string? fences, int expected)
    {
        var body = TestDocument.Body(@"<p>$a$ $`b`$ \(c\)</p>");

        TemmlDom.RenderMathInElement(body, new TemmlAutoRenderOptions { Fences = fences });

        // Without fences only \( \) is a default delimiter.
        Assert.Equal(fences is null ? 1 : expected, body.QuerySelectorAll("math").Length);
    }

    [Fact]
    public void UsesCustomDelimiters()
    {
        var body = TestDocument.Body("<p>[[x]] $$y$$</p>");

        TemmlDom.RenderMathInElement(
            body,
            new TemmlAutoRenderOptions { Delimiters = [new("[[", "]]", true)] }
        );

        Assert.Single(body.QuerySelectorAll("math[display=block]"));
        Assert.EndsWith(" $$y$$", body.TextContent);
    }

    [Fact]
    public void SkipsIgnoredTagsAndClasses()
    {
        var body = TestDocument.Body(
            "<pre>$$a$$</pre><code>$$b$$</code><p class=\"x no-math\">$$c$$</p><p>$$d$$</p>"
        );

        TemmlDom.RenderMathInElement(
            body,
            new TemmlAutoRenderOptions { IgnoredClasses = ["no-math"] }
        );

        Assert.Single(body.QuerySelectorAll("math"));
    }

    [Fact]
    public void SharesGlobalMacrosWithinACallWithoutChangingTheOptions()
    {
        var body = TestDocument.Body(@"<p>\(\gdef\q{Q}\)</p><p>\(\q\)</p>");
        var options = new TemmlAutoRenderOptions { ThrowOnError = true };

        TemmlDom.RenderMathInElement(body, options);

        Assert.Equal("Q", body.LastElementChild!.TextContent);
        Assert.Null(options.Macros);
        Assert.Null(options.Delimiters);
        Assert.False(options.DisplayMode);
    }

    [Fact]
    public void KeepsTheSourceAndReportsAParseError()
    {
        var body = TestDocument.Body(@"<p>a \(\sqrt{x\) b</p><p>\(\frac\) c</p>");
        var messages = new List<string>();

        TemmlDom.RenderMathInElement(
            body,
            new TemmlAutoRenderOptions
            {
                ThrowOnError = true,
                ErrorCallback = (message, _) => messages.Add(message),
            }
        );

        Assert.Equal(@"a \(\sqrt{x\) b", body.FirstElementChild!.TextContent);
        Assert.Equal(@"Temml auto-render: Failed to parse `\frac` with ", Assert.Single(messages));
    }

    [Fact]
    public void PreProcessesEachExpression()
    {
        var body = TestDocument.Body("<p>$$x$$</p>");

        TemmlDom.RenderMathInElement(
            body,
            new TemmlAutoRenderOptions { PreProcess = math => math + "+1" }
        );

        Assert.Equal("x+1", body.TextContent);
    }

    [Fact]
    public void FillsReferences()
    {
        var body = TestDocument.Body(
            @"<p>\begin{align} a &amp;= b \label{one} \end{align}</p><p>\ref{one} \eqref{one}</p>"
        );

        TemmlDom.RenderMathInElement(body);

        Assert.Equal(
            ["1", "(1)"],
            body.QuerySelectorAll(".tml-ref").Select(reference => reference.TextContent)
        );
        Assert.NotNull(body.Owner!.GetElementById("one"));
    }

    [Fact]
    public void ThrowsForAReferenceWithoutALabel()
    {
        var body = TestDocument.Body(@"<p>\ref{nowhere}</p>");

        var error = Assert.Throws<InvalidOperationException>(() =>
            TemmlDom.RenderMathInElement(body)
        );

        Assert.Contains("nowhere", error.Message);
    }

    [Fact]
    public void RejectsANullElement() =>
        Assert.Throws<ArgumentNullException>(() => TemmlDom.RenderMathInElement(null!));
}
