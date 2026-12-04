// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Dom;

namespace Temml.Dom;

/// <summary>
/// The parts of Temml that work on a document, on AngleSharp. Maps to render in temml.js, to
/// src/auto-render.js and to src/postProcess.js.
/// </summary>
public static class TemmlDom
{
    private const string QuirksMessage = "Temml doesn't work in quirks mode.";

    /// <summary>
    /// Parses and builds an expression, and replaces the content of an element with the result. A
    /// math element is populated instead of getting a nested one, and its math gets no soft line
    /// breaks. Maps to render.
    /// </summary>
    /// <param name="expression">The TeX source.</param>
    /// <param name="baseNode">The element to fill. Its document must not be in quirks mode.</param>
    /// <param name="options">The options, or null for the defaults. The object is not changed.</param>
    /// <exception cref="ParseError">
    /// The source is invalid and ThrowOnError is set, or the document is in quirks mode.
    /// </exception>
    public static void Render(string expression, IElement baseNode, TemmlOptions? options = null)
    {
        if (baseNode is null)
        {
            throw new ArgumentNullException(nameof(baseNode));
        }

        var document = baseNode.Owner!;

        // Temml's styles don't work properly in quirks mode.
        if (document.CompatMode != "CSS1Compat")
        {
            throw new ParseError(QuirksMessage);
        }

        baseNode.TextContent = string.Empty;
        var alreadyInMathElement = string.Equals(
            baseNode.TagName,
            "math",
            StringComparison.OrdinalIgnoreCase
        );
        if (alreadyInMathElement)
        {
            options = options?.Clone() ?? new TemmlOptions();
            options.Wrap = TemmlWrap.None;
        }

        var math = TemmlRenderer.RenderToMathMLTree(expression, options);
        if (alreadyInMathElement || math.Children.Count > 1)
        {
            // When the <math> element already exists, populate it.
            baseNode.TextContent = string.Empty;
            foreach (var child in math.Children)
            {
                baseNode.AppendChild(DomNodeBuilder.ToNode(child, document));
            }
        }
        else
        {
            baseNode.AppendChild(DomNodeBuilder.ToNode(math, document));
        }
    }

    /// <summary>
    /// Finds the math delimiters in the text under an element, renders each expression in place, and
    /// then runs <see cref="PostProcess"/> on the element. Maps to renderMathInElement.
    /// </summary>
    /// <param name="block">The element to search.</param>
    /// <param name="options">The options, or null for the defaults.</param>
    /// <exception cref="InvalidOperationException">A reference has no matching label.</exception>
    public static void RenderMathInElement(IElement block, TemmlAutoRenderOptions? options = null)
    {
        if (block is null)
        {
            throw new ArgumentNullException(nameof(block), "No element provided to render");
        }

        AutoRender.RenderMathInElement(block, options);
    }

    /// <summary>
    /// Numbers the AMS equations of the document and fills each \ref and \eqref under the element.
    /// Call it once, after every expression has been rendered. Maps to postProcess.
    /// </summary>
    /// <param name="block">The element whose references are filled. Labels come from its whole document.</param>
    /// <exception cref="InvalidOperationException">A reference has no matching label.</exception>
    public static void PostProcess(IElement block)
    {
        if (block is null)
        {
            throw new ArgumentNullException(nameof(block));
        }

        ReferencePostProcess.Run(block);
    }
}
