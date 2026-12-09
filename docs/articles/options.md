# Options

`TemmlOptions` holds the settings of a render. Pass it to `RenderToString`, `RenderToMathMLTree`, `DefinePreamble`, or the methods of [`TemmlDom`](dom.md). Every property is optional.

<!-- snippet: all-options -->
<a id='snippet-all-options'></a>
```cs
var options = new TemmlOptions
{
    DisplayMode = true,
    Annotate = true,
    Leqno = false,
    ThrowOnError = false,
    ErrorColor = "#b22222",
    Macros = new TemmlMacroDictionary(),
    Wrap = TemmlWrap.None,
    Xml = false,
    ColorIsTextColor = false,
    Strict = false,
    Trust = false,
    MaxExpand = 1000,
};

var markup = TemmlRenderer.RenderToString(tex, options);
```
<sup><a href='/examples/ArticleDocs/OptionsDocs.cs#L13-L31' title='Snippet source file'>snippet source</a> | <a href='#snippet-all-options' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Every option

| Property | Type | Default | What it does |
| --- | --- | --- | --- |
| `DisplayMode` | `bool` | `false` | Renders a block equation in display style instead of inline math. |
| `Annotate` | `bool` | `false` | Adds an `<annotation>` element that holds the TeX source. Annotated math gets no soft line breaks. |
| `Leqno` | `bool` | `false` | Puts `\tag`s of display math on the left. |
| `ThrowOnError` | `bool` | `false` | Throws [`ParseError`](errors.md) instead of returning error markup. |
| `ErrorColor` | `string` | `"#b22222"` | Color of unsupported commands and error markup. |
| `Macros` | `TemmlMacroDictionary?` | `null` | Custom [macros](macros-and-extensions.md). `\gdef` writes into this dictionary. |
| `Wrap` | `TemmlWrap` | `None` | Soft line breaks in inline math. See below. |
| `Xml` | `bool` | `false` | Writes the MathML namespace on the `<math>` element, for consumers that need it. |
| `ColorIsTextColor` | `bool` | `false` | Makes `\color` take an argument, like `\textcolor`, as old MathJax and KaTeX did. |
| `Strict` | `bool` | `false` | Rejects conveniences that LaTeX itself does not accept. A bare comma between digits is then punctuation, as in TeX; `{,}` still builds one number. |
| `Trust` | `bool` | `false` | Allows commands that load resources or set HTML attributes. See [Security](security.md). |
| `TrustHandler` | `Func<TemmlTrustContext, bool>?` | `null` | Decides for each such command. When set, it decides instead of `Trust`. |
| `MaxSize` | pair of `double` | unlimited | Caps user-specified sizes: the first number in `em`, the second in `pt`. |
| `MaxExpand` | `int` | `1000` | Limits macro expansions, which stops infinite macro loops. |

## Soft line breaks

`Wrap` lets a browser break long inline math. `TemmlWrap.Tex` allows a break after each top-level relation and binary operator. `TemmlWrap.Equals` allows a break before the second and each later top-level `=`. Display math, annotated math, and expressions with a hard break (`\\` or `\cr`) get no soft breaks. Chromium and Firefox honor them; WebKit does not.

<!-- snippet: wrap -->
<a id='snippet-wrap'></a>
```cs
var options = new TemmlOptions { Wrap = TemmlWrap.Tex };
var markup = TemmlRenderer.RenderToString(@"y = a + b = c + d", options);
```
<sup><a href='/examples/ArticleDocs/OptionsDocs.cs#L38-L41' title='Snippet source file'>snippet source</a> | <a href='#snippet-wrap' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Keep the TeX source

<!-- snippet: annotate -->
<a id='snippet-annotate'></a>
```cs
var options = new TemmlOptions { Annotate = true, Xml = true };
var markup = TemmlRenderer.RenderToString(@"x^2", options);
```
<sup><a href='/examples/ArticleDocs/OptionsDocs.cs#L48-L51' title='Snippet source file'>snippet source</a> | <a href='#snippet-annotate' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Equation tags

In display mode, `\tag` labels an equation. AMS environments such as `equation` and `align` number themselves with a CSS counter from the Temml stylesheet.

<!-- math: display -->
```tex
E = mc^2 \tag{1.1}
```

`\ref` and `\eqref` need a [post-processing pass](dom.md#references).
