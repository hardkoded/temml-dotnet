---
title: "MathNode"
description: "A MathML element, such as mo or mspace. Maps to MathNode."
editUrl: false
prev: false
next: false
sidebar:
  label: "MathNode"
  hidden: true
---

<a id="Temml_MathNode"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class MathNode : MathDomNode
```


A MathML element, such as mo or mspace. Maps to MathNode.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L12)

## Constructors

<a id="Temml_MathNode__ctor_"></a>
<a id="Temml_MathNode__ctor_System_String_System_Collections_Generic_List_Temml_MathDomNode__System_Collections_Generic_List_System_String__Temml_DomPropertyMap_"></a>

### `MathNode(string, List<MathDomNode>?, List<string>?, DomPropertyMap?)`


```csharp
public MathNode(string type, List<MathDomNode>? children = null, List<string>? classes = null, DomPropertyMap? style = null)
```


Initializes a new instance of the [MathNode](./) class. The lists and the style are used as
they are, not copied, as in upstream.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `children` | [List&lt;MathDomNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |
| `classes` | [List&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) |  |
| `style` | [DomPropertyMap](/api/Temml/DomPropertyMap/) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L18)

## Properties

<a id="Temml_MathNode_Label_"></a>
<a id="Temml_MathNode_Label"></a>

### Label


```csharp
public string Label { get; set; }
```


The label set by \label.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L32)

## Methods

<a id="Temml_MathNode_SetAttribute_"></a>
<a id="Temml_MathNode_SetAttribute_System_String_System_String_"></a>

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

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L35)
