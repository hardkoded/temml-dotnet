// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Dom;
using static Temml.Dom.Tests.TestDocument;

namespace Temml.Dom.Tests;

public class SecurityTests
{
    private const string Script = "<script>alert(1)</script><img src=x onerror=alert(1)>";

    [Fact]
    public void TextAroundTheMathIsNotParsedAsMarkup()
    {
        var root = TextRoot(Script + " $$x$$ " + Script);

        TemmlDom.RenderMathInElement(root);

        Assert.Empty(root.QuerySelectorAll("script, img"));
        Assert.StartsWith(Script, root.TextContent, StringComparison.Ordinal);
        Assert.EndsWith(Script, root.TextContent, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(@"\text{<script>alert(1)</script>}")]
    [InlineData("</math><script>alert(1)</script>")]
    [InlineData("\\foo{\"><script>alert(1)</script>")]
    [InlineData(@"\href{javascript:alert(1)}{<script>}")]
    [InlineData(@"\includegraphics{x' onerror='alert(1)}")]
    [InlineData(@"\style{x:y}{<img src=x onerror=alert(1)>}")]
    [InlineData(@"\color{red;x}{<script>}")]
    public void HostileTeXCreatesNoElementsOrHandlers(string tex)
    {
        var root = Root();

        TemmlDom.Render(tex, root, new TemmlOptions { Annotate = true });
        AssertHarmless(root);

        var page = TextRoot("$$" + tex + "$$");
        TemmlDom.RenderMathInElement(page, new TemmlAutoRenderOptions { Annotate = true });
        AssertHarmless(page);
    }

    [Fact]
    public void AnUntrustedUrlIsNotLinked()
    {
        var root = Root();

        TemmlDom.Render(
            @"\href{javascript:alert(1)}{x} \includegraphics{https://example.com/a.png}",
            root
        );

        Assert.Empty(root.QuerySelectorAll("img"));
    }

    [Fact]
    public void TrustHandlerDecidesInAutoRender()
    {
        var root = TextRoot(@"$$\includegraphics{https://example.com/a.png}$$ $$\id{q}{x}$$");

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions
            {
                TrustHandler = context => context.Command == @"\includegraphics",
            }
        );

        Assert.Equal("https://example.com/a.png", root.QuerySelector("img")!.GetAttribute("src"));
        Assert.Null(root.QuerySelector("#q"));
    }

    [Fact]
    public void ATrustedAttributeValueStaysAValue()
    {
        var root = Root();

        TemmlDom.Render(
            @"\includegraphics[alt=a' onerror='x]{https://example.com/a.png}",
            root,
            new TemmlOptions { Trust = true }
        );

        AssertHarmless(root);
    }

    [Fact]
    public void ADeeplyNestedDocumentDoesNotOverflowTheStack()
    {
        var root = Root();
        IElement inner = root;
        for (var i = 0; i < 5000; i++)
        {
            var child = root.Owner!.CreateElement("div");
            inner.AppendChild(child);
            inner = child;
        }

        inner.TextContent = @"\begin{equation} b \label{b} \end{equation} \ref{b}";
        Exception? failure = null;
        var thread = new Thread(
            () => failure = Record.Exception(() => TemmlDom.RenderMathInElement(root)),
            256 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.Null(failure);
        Assert.Equal("1", inner.QuerySelector(".tml-ref")!.TextContent);
    }

    [Theory]
    [InlineData("{", "}")]
    [InlineData(@"\sqrt{", "}")]
    [InlineData(@"\frac{1}{", "}")]
    public void DeeplyNestedTeXDoesNotOverflowTheStack(string open, string close)
    {
        var tex =
            string.Concat(Enumerable.Repeat(open, 3000))
            + "x"
            + string.Concat(Enumerable.Repeat(close, 3000));
        var root = Root();

        // Either the math or an error is rendered; the process survives.
        TemmlDom.Render(tex, root);

        Assert.NotNull(root.FirstElementChild);
    }

    [Fact]
    public void SelfRecursiveMacrosStop()
    {
        var root = Root();

        var error = Assert.Throws<ParseError>(() =>
            TemmlDom.Render(@"\def\a{\a\a}\a", root, new TemmlOptions { ThrowOnError = true })
        );

        Assert.Contains("Too many expansions", error.Message, StringComparison.Ordinal);
    }

    // The time limit is generous. Quadratic work on this input takes far longer.
    [Fact]
    public void ManyFormulasInOneTextNodeRenderInLinearTime()
    {
        var root = TextRoot(string.Concat(Enumerable.Repeat("$$x$$ ", 20000)));
        var watch = System.Diagnostics.Stopwatch.StartNew();

        TemmlDom.RenderMathInElement(root);

        Assert.Equal(20000, root.ChildNodes.OfType<IElement>().Count());
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(15), watch.Elapsed.ToString());
    }

    [Theory]
    [InlineData("$$ ")]
    [InlineData(@"\ref{")]
    [InlineData(@"\( {")]
    public void ManyUnmatchedDelimitersStayAsText(string unit)
    {
        var text = string.Concat(Enumerable.Repeat(unit, 20001));
        var root = TextRoot(unit == "$$ " ? "$$ " + new string('{', 100000) : text);

        TemmlDom.RenderMathInElement(root);

        Assert.Empty(root.Children);
    }

    private static void AssertHarmless(IElement root)
    {
        Assert.Empty(root.QuerySelectorAll("script"));
        Assert.All(root.QuerySelectorAll("*"), node =>
            Assert.DoesNotContain(node.Attributes, attribute =>
                attribute.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase)
            )
        );
        Assert.DoesNotContain(root.QuerySelectorAll("[href]"), node =>
            node.GetAttribute("href")!.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)
        );
    }
}
