// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;
using AngleSharp.Dom;

namespace Temml.Dom;

/// <summary>
/// Turns a build tree into document nodes. Maps to the toNode methods of src/tree.js, src/domTree.js
/// and src/mathMLTree.js. It does not recurse, because the tree is as deep as the TeX nests.
/// </summary>
internal static class DomNodeBuilder
{
    internal const string MathMLNamespace = "http://www.w3.org/1998/Math/MathML";

    private const string HtmlNamespace = "http://www.w3.org/1999/xhtml";

    internal static INode ToNode(MathDomNode tree, IDocument document)
    {
        var root = Create(tree, document);
        var open = new Stack<(MathDomNode Source, INode Node, int Next)>();
        open.Push((tree, root, 0));
        while (open.Count > 0)
        {
            var (source, node, next) = open.Pop();
            if (next < source.Children.Count)
            {
                open.Push((source, node, next + 1));
                var child = source.Children[next];
                open.Push((child, Create(child, document), 0));
            }
            else if (open.Count > 0)
            {
                // A node is attached once it is complete, so that appending never walks a long ancestor chain.
                open.Peek().Node.AppendChild(node);
            }
        }

        return root;
    }

    // Creates a node without its children.
    private static INode Create(MathDomNode source, IDocument document)
    {
        switch (source)
        {
            case TextNode text:
                return document.CreateTextNode(text.Text);
            case HtmlTextNode text:
                return document.CreateTextNode(text.Text);
            case DocumentFragment:
                return document.CreateDocumentFragment();
            case MathNode math:
            {
                var element = document.CreateElement(MathMLNamespace, math.Type!);
                SetAttributes(element, math.Attributes);
                if (math.Classes.Count > 0)
                {
                    element.SetAttribute("class", CreateClass(math.Classes));
                }

                SetStyle(element, math.Style);
                return element;
            }

            case Span span:
            {
                var element = document.CreateElement(HtmlNamespace, "span");
                element.SetAttribute("class", CreateClass(span.Classes));
                SetStyle(element, span.Style);
                SetAttributes(element, span.Attributes);
                return element;
            }

            case AnchorNode anchor:
            {
                var element = document.CreateElement(HtmlNamespace, "a");
                element.SetAttribute("href", anchor.Href);
                if (anchor.Classes.Count > 0)
                {
                    element.SetAttribute("class", CreateClass(anchor.Classes));
                }

                return element;
            }

            case Img image:
            {
                var element = document.CreateElement(HtmlNamespace, "img");
                element.SetAttribute("src", image.Src);
                element.SetAttribute("alt", image.Alt);
                element.SetAttribute("class", "mord");
                SetStyle(element, image.Style);
                return element;
            }

            default:
                throw new InvalidOperationException("Unknown node: " + source.GetType().Name);
        }
    }

    private static string CreateClass(List<string> classes) => MathDomNode.CreateClass(classes);

    private static void SetAttributes(IElement element, DomPropertyMap attributes)
    {
        foreach (var attribute in attributes)
        {
            element.SetAttribute(attribute.Key, attribute.Value ?? "undefined");
        }
    }

    // Upstream assigns to node.style. AngleSharp has no CSS object model here, so the declarations are
    // written to the style attribute, in the form of the markup. As in a browser, an empty value is dropped.
    private static void SetStyle(IElement element, DomPropertyMap style)
    {
        var declarations = new StringBuilder();
        foreach (var entry in style)
        {
            if (!string.IsNullOrEmpty(entry.Value))
            {
                declarations
                    .Append(Utils.Hyphenate(entry.Key))
                    .Append(':')
                    .Append(entry.Value)
                    .Append(';');
            }
        }

        if (declarations.Length == 0)
        {
            return;
        }

        var existing = element.GetAttribute("style");
        if (!string.IsNullOrEmpty(existing))
        {
            declarations.Insert(
                0,
                existing!.TrimEnd().EndsWith(";", StringComparison.Ordinal)
                    ? existing
                    : existing + ";"
            );
        }

        element.SetAttribute("style", declarations.ToString());
    }
}
