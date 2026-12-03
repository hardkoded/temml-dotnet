# Temml.AngleSharp

Renders TeX math as MathML into an [AngleSharp](https://github.com/AngleSharp/AngleSharp) document. It is part of
[Temml for .NET](https://github.com/hardkoded/temml-dotnet), an unofficial community port of
[Temml](https://github.com/ronkok/Temml) by Ron Kok.

The namespace is `Temml.Dom`.

| Method | What it does |
| --- | --- |
| `TemmlDom.Render` | Replaces the content of an element with the rendered expression. |
| `TemmlDom.RenderMathInElement` | Finds the math delimiters in the text under an element and renders them. |
| `TemmlDom.PostProcess` | Fills `\ref` and `\eqref` after every expression has been rendered. |

The document needs the HTML5 doctype. See [DOM and auto-render](https://www.hardkoded.com/temml-dotnet/dom/).

## License

MIT. Temml is Copyright (c) 2020 Ron Kok. The .NET port is Copyright (c) 2026 Darío Kondratiuk.
