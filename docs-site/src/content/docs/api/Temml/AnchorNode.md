---
title: "AnchorNode"
description: "An a element. Maps to AnchorNode in src/domTree.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnchorNode"
  hidden: true
---

<a id="Temml_AnchorNode"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class AnchorNode : MathDomNode
```


An a element. Maps to AnchorNode in src/domTree.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L75)

## Constructors

<a id="Temml_AnchorNode__ctor_"></a>
<a id="Temml_AnchorNode__ctor_System_String_System_Collections_Generic_List_System_String__System_Collections_Generic_List_Temml_MathDomNode__"></a>

### `AnchorNode(string, List<string>, List<MathDomNode>?)`


```csharp
public AnchorNode(string href, List<string> classes, List<MathDomNode>? children = null)
```


Initializes a new instance of the [AnchorNode](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `href` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `classes` | [List&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |
| `children` | [List&lt;MathDomNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L78)

## Properties

<a id="Temml_AnchorNode_Href_"></a>
<a id="Temml_AnchorNode_Href"></a>

### Href


```csharp
public string Href { get; set; }
```


The link target.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomTree.cs#L86)
