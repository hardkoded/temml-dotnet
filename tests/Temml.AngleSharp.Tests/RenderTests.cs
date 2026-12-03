// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Html.Parser;
using static Temml.Dom.Tests.TestDocument;

namespace Temml.Dom.Tests;

public class RenderTests
{
    [Fact]
    public void ReplacesTheContentWithMath()
    {
        var root = Root("<b>old</b> text");

        TemmlDom.Render("x^2", root);

        Assert.Equal(
            "<math><msup><mi>x</mi><mn class=\"tml-sml-pad\">2</mn></msup></math>",
            root.InnerHtml
        );
        Assert.Equal(MathMLNamespace, root.FirstElementChild!.NamespaceUri);
        Assert.All(root.QuerySelectorAll("*"), node =>
            Assert.Equal(MathMLNamespace, node.NamespaceUri)
        );
    }

    [Fact]
    public void PopulatesAnExistingMathElement()
    {
        var root = Root("<math><mi>old</mi></math>");
        var math = root.FirstElementChild!;
        var options = new TemmlOptions { Wrap = TemmlWrap.Tex };

        TemmlDom.Render("a = b", math, options);

        Assert.Empty(math.QuerySelectorAll("math"));
        Assert.Equal(MathMLNamespace, math.FirstElementChild!.NamespaceUri);
        Assert.Equal("a=b", math.TextContent);
        // Upstream turns soft line breaks off here. The caller's options keep theirs.
        Assert.Equal(TemmlWrap.Tex, options.Wrap);
    }

    [Fact]
    public void WritesDisplayModeAttributes()
    {
        var root = Root();

        TemmlDom.Render("x", root, new TemmlOptions { DisplayMode = true });

        var math = root.FirstElementChild!;
        Assert.Equal("block", math.GetAttribute("display"));
        Assert.Equal("tml-display", math.GetAttribute("class"));
        Assert.Equal("display:block math;", math.GetAttribute("style"));
    }

    [Fact]
    public void RendersAnErrorSpanByDefault()
    {
        var root = Root("old");

        TemmlDom.Render(@"\sqrt{", root);

        var span = root.FirstElementChild!;
        Assert.Equal("temml-error", span.ClassName);
        Assert.Equal("color:#b22222;white-space:pre-line;", span.GetAttribute("style"));
        Assert.StartsWith("\\sqrt{\n\nParseError: ", span.TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void ThrowsAndLeavesTheElementEmptyWithThrowOnError()
    {
        var root = Root("old");

        Assert.Throws<ParseError>(() =>
            TemmlDom.Render(@"\sqrt{", root, new TemmlOptions { ThrowOnError = true })
        );
        Assert.Equal(string.Empty, root.InnerHtml);
    }

    [Fact]
    public void RefusesADocumentInQuirksMode()
    {
        var body = new HtmlParser().ParseDocument("<body>old</body>").Body!;

        var error = Assert.Throws<ParseError>(() => TemmlDom.Render("x", body));

        Assert.Equal(" Temml doesn't work in quirks mode.", error.Message);
        Assert.Equal("old", body.InnerHtml);
    }

    [Fact]
    public void RejectsNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => TemmlDom.Render("x", null!));
        Assert.Throws<ArgumentNullException>(() => TemmlDom.RenderMathInElement(null!));
        Assert.Throws<ArgumentNullException>(() => TemmlDom.PostProcess(null!));
    }

    [Theory]
    [InlineData(@"\frac{a}{b} + \sqrt[3]{x}")]
    [InlineData(@"\ce{2H2 + O2 -> 2H2O} \quad \pdv{f}{x}")]
    [InlineData(@"\begin{pmatrix} a & b \\ c & d \end{pmatrix}")]
    [InlineData(@"\text{a < b & c > ""d""} \color{red}{x} \cancel{y}")]
    public void SerializesToTheSameDocumentAsTheMarkup(string tex)
    {
        var rendered = Root();
        TemmlDom.Render(tex, rendered, new TemmlOptions { Annotate = true });
        var parsed = Root(TemmlRenderer.RenderToString(tex, new TemmlOptions { Annotate = true }));

        Assert.Equal(parsed.TextContent, rendered.TextContent);
        Assert.Equal(
            parsed.QuerySelectorAll("*").Select(node => node.LocalName),
            rendered.QuerySelectorAll("*").Select(node => node.LocalName)
        );
    }

    [Fact]
    public void SharesGlobalMacrosThroughTheOptions()
    {
        var root = Root();
        var options = new TemmlOptions { Macros = new TemmlMacroDictionary(), Annotate = true };

        TemmlDom.Render(@"\gdef\half{h}", root, options);
        TemmlDom.Render(@"\half", root, options);

        Assert.Contains("<mi>h</mi>", root.InnerHtml, StringComparison.Ordinal);
    }
}
