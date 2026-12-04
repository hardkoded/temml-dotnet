# Temml for .NET

[![NuGet](https://img.shields.io/nuget/v/Temml.svg)](https://www.nuget.org/packages/Temml)

Convert TeX math to MathML, in C#.

It is an unofficial community port of [Temml](https://github.com/ronkok/Temml) by Ron Kok. It ports upstream 0.14.0. The output is [MathML](https://www.w3.org/TR/mathml-core/), which browsers display without any script.

To learn more, read the [documentation](https://www.hardkoded.com/temml-dotnet/).

Preview the docs site locally:

```shell
cd docs-site && npm ci && npm run api && npm run dev
```

Open http://localhost:4321/temml-dotnet/ . That URL is the marketing page. Documentation starts at http://localhost:4321/temml-dotnet/docs/ . Article sources stay in `docs/articles/`. See [docs-site/README.md](docs-site/README.md).

## Installation

The packages target `net10.0` and `netstandard2.0`.

| Package | What it has |
| --- | --- |
| `Temml` | TeX to MathML, macros, the stylesheets and font. No third-party runtime dependencies. |
| `Temml.AngleSharp` | Rendering into an AngleSharp document, auto-render, and `\ref` post-processing. |

Run `dotnet add package Temml`. To render into an HTML document, run `dotnet add package Temml.AngleSharp`.

## Usage

### Rendering to a string

<!-- snippet: render-to-string -->
<a id='snippet-render-to-string'></a>
```cs
var mathml = TemmlRenderer.RenderToString(@"c = \pm\sqrt{a^2 + b^2}");

Console.WriteLine(mathml); // <math>...</math>
```
<sup><a href='/examples/Quickstart/Program.cs#L7-L11' title='Snippet source file'>snippet source</a> | <a href='#snippet-render-to-string' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Display mode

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

### Handling errors

Invalid TeX comes back as error markup unless you set `ThrowOnError`. See [Errors](docs/articles/errors.md).

<!-- snippet: throw-on-error -->
<a id='snippet-throw-on-error'></a>
```cs
try
{
    TemmlRenderer.RenderToString(@"\sqrt{", new TemmlOptions { ThrowOnError = true });
}
catch (ParseError error)
{
    Console.WriteLine(error.Message); // the message upstream Temml reports
    Console.WriteLine(error.RawMessage);
    Console.WriteLine(error.Position); // 6, the offset in the input
}
```
<sup><a href='/examples/ErrorHandling/Program.cs#L14-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-throw-on-error' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Macros

<!-- snippet: macros-option -->
<a id='snippet-macros-option'></a>
```cs
var options = new TemmlOptions
{
    Macros = new TemmlMacroDictionary
    {
        [@"\RR"] = @"\mathbb{R}",
        [@"\norm"] = @"\lVert #1 \rVert",
    },
};

Console.WriteLine(TemmlRenderer.RenderToString(@"\norm{x} \in \RR", options));
```
<sup><a href='/examples/Macros/Program.cs#L7-L18' title='Snippet source file'>snippet source</a> | <a href='#snippet-macros-option' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See [Macros and extensions](docs/articles/macros-and-extensions.md). `mhchem`, `physics`, and `texvc` are built in.

### Rendering the math in an HTML page

With `Temml.AngleSharp`:

<!-- snippet: auto-render -->
<a id='snippet-auto-render'></a>
```cs
var document = parser.ParseDocument(
    @"<!DOCTYPE html><body><p>Euler: \(e^{i\pi} + 1 = 0\)</p><p>$$\int_0^1 x^2\,dx$$</p></body>"
);

TemmlDom.RenderMathInElement(document.Body!);

Console.WriteLine(document.Body!.InnerHtml);
```
<sup><a href='/examples/AutoRender/Program.cs#L10-L18' title='Snippet source file'>snippet source</a> | <a href='#snippet-auto-render' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See [DOM and auto-render](docs/articles/dom.md).

## Styles and fonts

Include one Temml stylesheet and serve `Temml.woff2` next to it. Both are embedded in the package. See [Styles and fonts](docs/articles/styles-and-fonts.md).

## Security

Commands that load resources or set HTML attributes are blocked by default. Read [Security](docs/articles/security.md) before rendering TeX from users.

## Coming from JavaScript

[Migrating from upstream](docs/articles/migrating.md) maps the JavaScript names to the C# ones. [Compatibility](COMPATIBILITY.md) records the ported version.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

MIT. Temml is Copyright (c) 2020 Ron Kok. The .NET port is Copyright (c) 2026 Darío Kondratiuk. See [LICENSE](LICENSE) and [NOTICE](NOTICE).
