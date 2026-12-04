// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Dom.Tests.TestDocument;

namespace Temml.Dom.Tests;

public class RenderMathInElementTests
{
    private const string AllForms =
        @"$$a$$ \(b\) \[c\] $d$ $`e`$ \begin{equation*}f\end{equation*}";

    private const string Equation = @"\begin{equation*}f\end{equation*}";

    [Fact]
    public void RendersEachFormulaInASpanAndKeepsTheText()
    {
        var root = TextRoot(@"before \(x\) between $$y$$ after");

        TemmlDom.RenderMathInElement(root);

        Assert.Equal(
            ["#text", "SPAN", "#text", "SPAN", "#text"],
            root.ChildNodes.Select(node => node.NodeName)
        );
        Assert.Equal(
            "<math><mi>x</mi></math>",
            ((AngleSharp.Dom.IElement)root.ChildNodes[1]).InnerHtml
        );
        Assert.Equal("block", root.Children[1].FirstElementChild!.GetAttribute("display"));
        Assert.Equal(" after", root.ChildNodes[4].TextContent);
    }

    [Theory]
    [InlineData(null, new[] { "a", "b", "c", Equation })]
    [InlineData("bogus", new[] { "a", "b", "c", Equation })]
    [InlineData("$", new[] { "a", "d", "e" })]
    [InlineData("$+", new[] { "a", "d", "e", Equation })]
    [InlineData("(", new[] { "b", "c" })]
    [InlineData("(+", new[] { "b", "c", Equation })]
    [InlineData("ams", new[] { Equation })]
    [InlineData("all", new[] { "a", "b", "c", "d", "e", Equation })]
    public void FencesSelectTheDelimiters(string? fences, string[] expected)
    {
        var root = TextRoot(AllForms);

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions { Fences = fences, Annotate = true }
        );

        Assert.Equal(expected, Sources(root));
    }

    [Fact]
    public void UsesCustomDelimitersInOrder()
    {
        var root = TextRoot("<<a>> and $b$");

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions
            {
                Delimiters = [new TemmlDelimiter("<<", ">>", true)],
                Annotate = true,
            }
        );

        Assert.Equal(["a"], Sources(root));
        Assert.EndsWith(" and $b$", root.TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void SkipsAClosingDelimiterInsideBraces()
    {
        var root = TextRoot(@"\({a\)} b\) after");

        TemmlDom.RenderMathInElement(root);

        // The whole of {a\)} b is one formula, which TeX then rejects.
        Assert.StartsWith(
            @"{a\)} b",
            root.QuerySelector(".temml-error")!.TextContent,
            StringComparison.Ordinal
        );
        Assert.EndsWith(" after", root.TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsEmptyDelimiters()
    {
        Assert.Throws<ArgumentException>(() => new TemmlDelimiter("", "$", false));
        Assert.Throws<ArgumentException>(() => new TemmlDelimiter("$", "", false));
    }

    [Theory]
    [InlineData(@"\(\{a\)", @"\{a")]
    public void SkipsTheClosingDelimiterInsideBracesAndEscapes(string text, string source)
    {
        var root = TextRoot(text);

        TemmlDom.RenderMathInElement(root, new TemmlAutoRenderOptions { Annotate = true });

        Assert.Equal([source], Sources(root));
    }

    [Theory]
    [InlineData(@"an unmatched \( x")]
    [InlineData("costs $5 and $6")]
    [InlineData("")]
    public void LeavesTextWithoutAFormula(string text)
    {
        var root = TextRoot(text);

        TemmlDom.RenderMathInElement(root);

        Assert.Equal(text, root.TextContent);
        Assert.Empty(root.Children);
    }

    [Fact]
    public void SkipsIgnoredTagsAndClasses()
    {
        var root = Root(
            "<pre>$$a$$</pre><code><b>$$b$$</b></code><textarea>$$c$$</textarea>"
                + "<p class=\"x skip\">$$d$$</p><p class=\"skipper\">$$e$$</p><!-- $$f$$ -->"
        );

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions { IgnoredClasses = ["skip"], Annotate = true }
        );

        Assert.Equal(["e"], Sources(root));
        Assert.Contains("<!-- $$f$$ -->", root.InnerHtml, StringComparison.Ordinal);
    }

    [Fact]
    public void IgnoredTagsReplaceTheDefaults()
    {
        var root = Root("<pre>$$a$$</pre><em>$$b$$</em>");

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions { IgnoredTags = ["em"], Annotate = true }
        );

        Assert.Equal(["a"], Sources(root));
    }

    [Fact]
    public void SharesGlobalMacrosBetweenFormulasWithoutChangingTheOptions()
    {
        var root = Root("<p>$$\\gdef\\half{h}$$</p><p>$$\\half$$</p>");
        var options = new TemmlAutoRenderOptions { ThrowOnError = true };

        TemmlDom.RenderMathInElement(root, options);

        Assert.Equal("h", root.Children[1].TextContent);
        Assert.Null(options.Macros);
        Assert.Null(options.Delimiters);
        Assert.Null(options.IgnoredTags);
        Assert.Null(options.IgnoredClasses);
        Assert.Null(options.ErrorCallback);
        Assert.False(options.DisplayMode);
    }

    [Fact]
    public void WritesGlobalMacrosIntoTheCallersDictionary()
    {
        var macros = new TemmlMacroDictionary();

        TemmlDom.RenderMathInElement(
            TextRoot(@"$$\gdef\half{h}$$"),
            new TemmlAutoRenderOptions { Macros = macros }
        );

        Assert.True(macros.ContainsKey(@"\half"));
    }

    [Fact]
    public void PreProcessChangesTheExpression()
    {
        var root = TextRoot(@"\(x\)");

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions { PreProcess = math => math + "+1", Annotate = true }
        );

        Assert.Equal(["x+1"], Sources(root));
    }

    [Fact]
    public void ReportsParseErrorsAndKeepsTheSourceWithThrowOnError()
    {
        var root = TextRoot(@"a \(\sqrt{x}}\) b \(y\)");
        var messages = new List<string>();

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions
            {
                ThrowOnError = true,
                ErrorCallback = (message, _) => messages.Add(message),
                Annotate = true,
            }
        );

        Assert.Equal(
            @"Temml auto-render: Failed to parse `\sqrt{x}}` with ",
            Assert.Single(messages)
        );
        Assert.StartsWith(@"a \(\sqrt{x}}\) b ", root.TextContent, StringComparison.Ordinal);
        Assert.Equal(["y"], Sources(root));
    }

    [Fact]
    public void RendersErrorMarkupWithoutThrowOnError()
    {
        var root = TextRoot(@"\(\sqrt{\)");

        TemmlDom.RenderMathInElement(
            root,
            new TemmlAutoRenderOptions { ErrorCallback = (_, _) => Assert.Fail("Not expected.") }
        );

        // The unbalanced brace hides the closing delimiter, so this is not a formula at all.
        Assert.Equal(@"\(\sqrt{\)", root.TextContent);

        root.TextContent = @"\(\frac\)";
        TemmlDom.RenderMathInElement(root);
        Assert.NotNull(root.QuerySelector(".temml-error"));
    }

    [Fact]
    public void LetsOtherExceptionsThrough()
    {
        var options = new TemmlAutoRenderOptions
        {
            PreProcess = _ => throw new NotSupportedException(),
        };

        Assert.Throws<NotSupportedException>(() =>
            TemmlDom.RenderMathInElement(TextRoot("$$x$$"), options)
        );
    }

    [Fact]
    public void RendersTheDefaultsInAQuirksDocumentAsErrors()
    {
        var body = new AngleSharp.Html.Parser.HtmlParser()
            .ParseDocument("<body>$$x$$</body>")
            .Body!;
        var errors = new List<ParseError>();

        TemmlDom.RenderMathInElement(
            body,
            new TemmlAutoRenderOptions { ErrorCallback = (_, error) => errors.Add(error) }
        );

        Assert.Single(errors);
        Assert.Equal("$$x$$", body.InnerHtml);
    }
}
