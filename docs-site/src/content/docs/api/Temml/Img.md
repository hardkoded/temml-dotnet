---
title: "Img"
description: "An img element. Maps to Img in src/domTree.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "Img"
  hidden: true
---

<a id="Temml_Img"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class Img : MathDomNode
```


An img element. Maps to Img in src/domTree.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L103)

## Constructors

<a id="Temml_Img__ctor_"></a>
<a id="Temml_Img__ctor_System_String_System_String_Temml_DomPropertyMap_"></a>

### Img(string, string, DomPropertyMap)


```csharp
public Img(string src, string alt, DomPropertyMap style)
```


Initializes a new instance of the [Img](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `src` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `alt` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `style` | [DomPropertyMap](/api/Temml/DomPropertyMap/) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L106)

## Properties

<a id="Temml_Img_Alt_"></a>
<a id="Temml_Img_Alt"></a>

### Alt


```csharp
public string Alt { get; set; }
```


The alternative text, written like [Src](#Temml_Img_Src).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L118)

<a id="Temml_Img_Src_"></a>
<a id="Temml_Img_Src"></a>

### Src


```csharp
public string Src { get; set; }
```


The image source. In markup only its apostrophes are escaped, so that it stays in its attribute.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L115)
