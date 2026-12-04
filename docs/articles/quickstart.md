# Quickstart

Temml for .NET converts TeX math to [MathML](https://www.w3.org/TR/mathml-core/) in C#. Browsers display MathML themselves, so a page needs a stylesheet and, for a few glyphs, a small font, but no script. This package is an unofficial community port of [Temml](https://github.com/ronkok/Temml) by Ron Kok.

## Install

The package targets `net10.0` and `netstandard2.0`.

```bash
dotnet add package Temml
```

## Render to a string

`TemmlRenderer.RenderToString` takes a TeX expression, without `$` delimiters, and returns MathML markup. In C#, write TeX in a verbatim string (`@"..."`) or a raw string literal, so backslashes stay as written.

<!-- snippet: render-to-string -->
<a id='snippet-render-to-string'></a>
```cs
var mathml = TemmlRenderer.RenderToString(@"c = \pm\sqrt{a^2 + b^2}");

Console.WriteLine(mathml); // <math>...</math>
```
<sup><a href='/examples/Quickstart/Program.cs#L7-L11' title='Snippet source file'>snippet source</a> | <a href='#snippet-render-to-string' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A browser shows that expression like this:

<!-- math: inline -->
```tex
c = \pm\sqrt{a^2 + b^2}
```

## Display mode

Set `DisplayMode` for an equation on its own line, with large operators and limits above and below.

<!-- snippet: display-mode -->
<a id='snippet-display-mode'></a>
```cs
var display = TemmlRenderer.RenderToString(
    @"\sum_{k=1}^{n} k = \frac{n(n+1)}{2}",
    new TemmlOptions { DisplayMode = true }
);

Console.WriteLine(display); // <math display="block" ...>...</math>
```
<sup><a href='/examples/Quickstart/Program.cs#L13-L20' title='Snippet source file'>snippet source</a> | <a href='#snippet-display-mode' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

<!-- math: display -->
```tex
\sum_{k=1}^{n} k = \frac{n(n+1)}{2}
```

## Work with the tree

`RenderToMathMLTree` returns the build tree before it becomes a string. Change it, then call `ToMarkup`.

<!-- snippet: mathml-tree -->
<a id='snippet-mathml-tree'></a>
```cs
var tree = TemmlRenderer.RenderToMathMLTree(@"e^{i\pi} + 1 = 0");
tree.Classes.Add("euler");

Console.WriteLine(tree.ToMarkup()); // <math class="euler">...</math>
```
<sup><a href='/examples/Quickstart/Program.cs#L22-L27' title='Snippet source file'>snippet source</a> | <a href='#snippet-mathml-tree' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Show it on a page

Serve one of the Temml stylesheets together with `Temml.woff2`, and write the markup into an HTML5 page. The files are embedded in the package. See [Styles and fonts](styles-and-fonts.md).

```html
<!DOCTYPE html>
<html>
  <head>
    <link rel="stylesheet" href="/css/Temml-Local.css">
  </head>
  <body>
    <!-- the string RenderToString returned -->
  </body>
</html>
```

## Next

- [Options](options.md) lists every setting.
- [Errors](errors.md) explains what happens with invalid TeX.
- [DOM and auto-render](dom.md) renders into an AngleSharp document, or finds the math in a whole page.
- [Security](security.md) covers TeX from users.
