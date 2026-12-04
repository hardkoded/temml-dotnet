// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Dom.Tests.TestDocument;

namespace Temml.Dom.Tests;

public class PostProcessTests
{
    [Fact]
    public void FillsReferencesToNumberedEquations()
    {
        var root = TextRoot(
            @"\ref{b} \eqref{b} \begin{equation} a \end{equation} \begin{equation} b \label{b} \end{equation}"
        );

        TemmlDom.RenderMathInElement(root);

        Assert.Equal(
            ["2", "(2)"],
            root.QuerySelectorAll(".tml-ref").Select(node => node.TextContent)
        );
        Assert.Equal(
            ["tml-eqn-1", "tml-eqn-2"],
            root.QuerySelectorAll(".tml-eqn").Select(node => node.Id)
        );
        var mtext = root.QuerySelector(".tml-ref")!.FirstElementChild!.FirstElementChild!;
        Assert.Equal("mtext", mtext.LocalName);
        Assert.Equal(MathMLNamespace, mtext.NamespaceUri);
    }

    [Fact]
    public void FillsReferencesToTags()
    {
        var root = TextRoot(
            @"\begin{equation*} E \tag{x.1} \label{e} \end{equation*} \ref{e} \eqref{e}"
        );

        TemmlDom.RenderMathInElement(root);

        Assert.Equal(
            ["x.1", "(x.1)"],
            root.QuerySelectorAll(".tml-ref").Select(node => node.TextContent)
        );
    }

    [Fact]
    public void FillsOnlyTheReferencesUnderTheElementFromLabelsOfTheDocument()
    {
        var root = Root("<div></div><p></p><p></p>");
        TemmlDom.Render(
            @"\begin{equation} b \label{b} \end{equation}",
            root.Children[0],
            new TemmlOptions { DisplayMode = true }
        );
        TemmlDom.Render(@"\ref{b}", root.Children[1]);
        TemmlDom.Render(@"\ref{b}", root.Children[2]);

        TemmlDom.PostProcess(root.Children[1]);

        Assert.Equal("1", root.Children[1].TextContent);
        Assert.Equal(string.Empty, root.Children[2].TextContent);
    }

    [Fact]
    public void ThrowsForAReferenceWithoutALabel()
    {
        var root = Root();
        TemmlDom.Render(@"\ref{nowhere}", root);

        var error = Assert.Throws<InvalidOperationException>(() => TemmlDom.PostProcess(root));

        Assert.Contains("\"nowhere\"", error.Message, StringComparison.Ordinal);
        Assert.Throws<InvalidOperationException>(() =>
            TemmlDom.RenderMathInElement(TextRoot(@"\eqref{nowhere}"))
        );
    }

    [Fact]
    public void AcceptsATaggedEquationWhoseLabelLeavesNoId()
    {
        // An id keeps only letters, digits, _ and -, so this label is empty. Upstream renders it.
        var root = TextRoot(@"\begin{equation*} E \tag{1} \label{!} \end{equation*}");

        TemmlDom.RenderMathInElement(root);

        Assert.Single(root.QuerySelectorAll(".tml-label"));
    }

    [Fact]
    public void CanRunTwice()
    {
        var root = TextRoot(@"\begin{equation} b \label{b} \end{equation} \ref{b}");
        TemmlDom.RenderMathInElement(root);
        var once = root.InnerHtml;

        TemmlDom.PostProcess(root);

        Assert.Equal(once, root.InnerHtml);
    }
}
