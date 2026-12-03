// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using AngleSharp.Html.Parser;
using Temml;
using Temml.Dom;

var parser = new HtmlParser();

#region render-element
var document = parser.ParseDocument("<!DOCTYPE html><body><div id=\"math\"></div></body>");
var element = document.GetElementById("math")!;

TemmlDom.Render(@"x = \frac{-b \pm \sqrt{b^2 - 4ac}}{2a}", element);

Console.WriteLine(element.InnerHtml);
#endregion

#region post-process
var page = parser.ParseDocument(
    "<!DOCTYPE html><body><div id=\"equation\"></div><p>See <span id=\"link\"></span>.</p></body>"
);

TemmlDom.Render(
    @"\begin{equation} E = mc^2 \label{energy} \end{equation}",
    page.GetElementById("equation")!,
    new TemmlOptions { DisplayMode = true }
);
TemmlDom.Render(@"\eqref{energy}", page.GetElementById("link")!);

// Call it once, after every expression has been rendered.
TemmlDom.PostProcess(page.Body!);

Console.WriteLine(page.Body!.InnerHtml);
#endregion
