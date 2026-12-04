---
title: "TextNode"
description: "A piece of text in the MathML tree. Maps to TextNode."
editUrl: false
prev: false
next: false
sidebar:
  label: "TextNode"
  hidden: true
---

<a id="Temml_TextNode"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TextNode : MathDomNode
```


A piece of text in the MathML tree. Maps to TextNode.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MathDomNode](/api/Temml/MathDomNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L68)

## Constructors

<a id="Temml_TextNode__ctor_"></a>
<a id="Temml_TextNode__ctor_System_String_"></a>

### TextNode(string?)


```csharp
public TextNode(string? text)
```


Initializes a new instance of the [TextNode](./) class. Null prints as "undefined".

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L71)

## Properties

<a id="Temml_TextNode_Text_"></a>
<a id="Temml_TextNode_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L77)

## Methods

<a id="Temml_TextNode_ToText_"></a>
<a id="Temml_TextNode_ToText"></a>

### ToText()


```csharp
public override string ToText()
```


The text of the node and its children, similar to innerText.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/MathMLTree.cs#L80)
