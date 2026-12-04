---
title: "Span"
description: "A span element. Maps to Span in src/domTree.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "Span"
  hidden: true
---

<a id="Temml_Span"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class Span : MathDomNode
```


A span element. Maps to Span in src/domTree.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L12)

## Constructors

<a id="Temml_Span__ctor_"></a>
<a id="Temml_Span__ctor_System_Collections_Generic_List_System_String__System_Collections_Generic_List_Temml_MathDomNode__Temml_DomPropertyMap_"></a>

### `Span(List<string>?, List<MathDomNode>?, DomPropertyMap?)`


```csharp
public Span(List<string>? classes = null, List<MathDomNode>? children = null, DomPropertyMap? style = null)
```


Initializes a new instance of the [Span](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `classes` | [List&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |
| `children` | [List&lt;MathDomNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |
| `style` | [DomPropertyMap](/api/Temml/DomPropertyMap/) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L15)

## Methods

<a id="Temml_Span_SetAttribute_"></a>
<a id="Temml_Span_SetAttribute_System_String_System_String_"></a>

### SetAttribute(string, string?)


```csharp
public override void SetAttribute(string name, string? value)
```


Sets an attribute.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L27)
