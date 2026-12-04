---
title: "HtmlTextNode"
description: "A text node of the HTML tree. Maps to TextNode in src/domTree.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "HtmlTextNode"
  hidden: true
---

<a id="Temml_HtmlTextNode"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class HtmlTextNode : MathDomNode
```


A text node of the HTML tree. Maps to TextNode in src/domTree.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L60)

## Constructors

<a id="Temml_HtmlTextNode__ctor_"></a>
<a id="Temml_HtmlTextNode__ctor_System_String_"></a>

### HtmlTextNode(string)


```csharp
public HtmlTextNode(string text)
```


Initializes a new instance of the [HtmlTextNode](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L63)

## Properties

<a id="Temml_HtmlTextNode_Text_"></a>
<a id="Temml_HtmlTextNode_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L69)
