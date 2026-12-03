// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Temml.Dom.Tests;

internal static class TestDocument
{
    internal const string MathMLNamespace = "http://www.w3.org/1998/Math/MathML";

    // A div with the id "root" in a standards mode document.
    internal static IElement Root(string html = "") =>
        new HtmlParser()
            .ParseDocument("<!DOCTYPE html><body><div id=\"root\">" + html + "</div></body>")
            .GetElementById("root")!;

    // The body of a standards mode document with this content.
    internal static IElement Body(string html) =>
        new HtmlParser().ParseDocument("<!DOCTYPE html><body>" + html + "</body>").Body!;

    // A root whose content is one text node with exactly this text.
    internal static IElement TextRoot(string text)
    {
        var root = Root();
        root.TextContent = text;
        return root;
    }

    // The TeX of each annotated formula under the element, in document order.
    internal static string[] Sources(IElement element) =>
        element.QuerySelectorAll("annotation").Select(node => node.TextContent).ToArray();
}
