// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Html.Parser;
using Temml.Dom;

var parser = new HtmlParser();

#region auto-render
var document = parser.ParseDocument(
    @"<!DOCTYPE html><body><p>Euler: \(e^{i\pi} + 1 = 0\)</p><p>$$\int_0^1 x^2\,dx$$</p></body>"
);

TemmlDom.RenderMathInElement(document.Body!);

Console.WriteLine(document.Body!.InnerHtml);
#endregion

#region auto-render-options
var article = parser.ParseDocument(
    @"<!DOCTYPE html><body><p>Inline $a^2$.</p><p class=""no-math"">Costs $5 or $6.</p></body>"
);

TemmlDom.RenderMathInElement(
    article.Body!,
    new TemmlAutoRenderOptions
    {
        Fences = "$+", // $...$, $$...$$, and the AMS environments
        IgnoredClasses = ["no-math"],
        PreProcess = math => math.Trim(),
        ErrorCallback = (message, error) => Console.Error.WriteLine(message + error.Message),
        ThrowOnError = true, // report failures to ErrorCallback and keep the source text
    }
);

Console.WriteLine(article.Body!.InnerHtml);
#endregion
