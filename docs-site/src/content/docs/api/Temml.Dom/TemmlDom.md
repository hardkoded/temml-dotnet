---
title: "TemmlDom"
description: "The parts of Temml that work on a document, on AngleSharp. Maps to render in temml.js, to src/auto-render.js and to src/postProcess.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlDom"
  hidden: true
---

<a id="Temml_Dom_TemmlDom"></a>

Namespace: [Temml.Dom](/api/Temml.Dom/)


```csharp
public static class TemmlDom
```


The parts of Temml that work on a document, on AngleSharp. Maps to render in temml.js, to
src/auto-render.js and to src/postProcess.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDom.cs#L13)

## Methods

<a id="Temml_Dom_TemmlDom_PostProcess_"></a>
<a id="Temml_Dom_TemmlDom_PostProcess_AngleSharp_Dom_IElement_"></a>

### PostProcess(IElement)


```csharp
public static void PostProcess(IElement block)
```


Numbers the AMS equations of the document and fills each \ref and \eqref under the element.
Call it once, after every expression has been rendered. Maps to postProcess.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `block` | `IElement` | The element whose references are filled. Labels come from its whole document. |

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | A reference has no matching label. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDom.cs#L94)

<a id="Temml_Dom_TemmlDom_Render_"></a>
<a id="Temml_Dom_TemmlDom_Render_System_String_AngleSharp_Dom_IElement_Temml_TemmlOptions_"></a>

### Render(string, IElement, TemmlOptions?)


```csharp
public static void Render(string expression, IElement baseNode, TemmlOptions? options = null)
```


Parses and builds an expression, and replaces the content of an element with the result. A
math element is populated instead of getting a nested one, and its math gets no soft line
breaks. Maps to render.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expression` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The TeX source. |
| `baseNode` | `IElement` | The element to fill. Its document must not be in quirks mode. |
| `options` | [TemmlOptions](/api/Temml/TemmlOptions/) | The options, or null for the defaults. The object is not changed. |

**Exceptions**

| Type | Condition |
| --- | --- |
| [ParseError](/api/Temml/ParseError/) | The source is invalid and ThrowOnError is set, or the document is in quirks mode. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDom.cs#L28)

<a id="Temml_Dom_TemmlDom_RenderMathInElement_"></a>
<a id="Temml_Dom_TemmlDom_RenderMathInElement_AngleSharp_Dom_IElement_Temml_Dom_TemmlAutoRenderOptions_"></a>

### RenderMathInElement(IElement, TemmlAutoRenderOptions?)


```csharp
public static void RenderMathInElement(IElement block, TemmlAutoRenderOptions? options = null)
```


Finds the math delimiters in the text under an element, renders each expression in place, and
then runs [PostProcess(IElement)](#Temml_Dom_TemmlDom_PostProcess_AngleSharp_Dom_IElement_) on the element. Maps to renderMathInElement.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `block` | `IElement` | The element to search. |
| `options` | [TemmlAutoRenderOptions](/api/Temml.Dom/TemmlAutoRenderOptions/) | The options, or null for the defaults. |

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | A reference has no matching label. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDom.cs#L78)
