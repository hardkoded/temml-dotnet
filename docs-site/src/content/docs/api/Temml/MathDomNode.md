---
title: "MathDomNode"
description: "The base of the nodes of a build tree. Maps to the node classes of src/tree.js, src/domTree.js and src/mathMLTree.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "MathDomNode"
  hidden: true
---

<a id="Temml_MathDomNode"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public abstract class MathDomNode
```


The base of the nodes of a build tree. Maps to the node classes of src/tree.js, src/domTree.js and
src/mathMLTree.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AnchorNode](/api/Temml/AnchorNode/), [DocumentFragment](/api/Temml/DocumentFragment/), [HtmlTextNode](/api/Temml/HtmlTextNode/), [Img](/api/Temml/Img/), [MathNode](/api/Temml/MathNode/), [Span](/api/Temml/Span/), [TextNode](/api/Temml/TextNode/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L13)

## Properties

<a id="Temml_MathDomNode_Attributes_"></a>
<a id="Temml_MathDomNode_Attributes"></a>

### Attributes


```csharp
public DomPropertyMap Attributes { get; set; }
```


The attributes.

**Value:** [DomPropertyMap](/api/Temml/DomPropertyMap/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L27)

<a id="Temml_MathDomNode_Children_"></a>
<a id="Temml_MathDomNode_Children"></a>

### Children


```csharp
public List<MathDomNode> Children { get; set; }
```


The child nodes.

**Value:** [List&lt;MathDomNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L21)

<a id="Temml_MathDomNode_Classes_"></a>
<a id="Temml_MathDomNode_Classes"></a>

### Classes


```csharp
public List<string> Classes { get; set; }
```


The CSS classes.

**Value:** [List&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L24)

<a id="Temml_MathDomNode_Style_"></a>
<a id="Temml_MathDomNode_Style"></a>

### Style


```csharp
public DomPropertyMap Style { get; set; }
```


The inline style, with camel case names.

**Value:** [DomPropertyMap](/api/Temml/DomPropertyMap/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L30)

<a id="Temml_MathDomNode_Type_"></a>
<a id="Temml_MathDomNode_Type"></a>

### Type


```csharp
public string? Type { get; set; }
```


The tag name of a [MathNode](/api/Temml/MathNode/); null for other nodes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L18)

## Methods

<a id="Temml_MathDomNode_GetAttribute_"></a>
<a id="Temml_MathDomNode_GetAttribute_System_String_"></a>

### GetAttribute(string)


```csharp
public string? GetAttribute(string name)
```


Gets an attribute, or null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L37)

<a id="Temml_MathDomNode_HasClass_"></a>
<a id="Temml_MathDomNode_HasClass_System_String_"></a>

### HasClass(string)


```csharp
public bool HasClass(string className)
```


Whether the node has the CSS class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `className` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L40)

<a id="Temml_MathDomNode_SetAttribute_"></a>
<a id="Temml_MathDomNode_SetAttribute_System_String_System_String_"></a>

### SetAttribute(string, string?)


```csharp
public virtual void SetAttribute(string name, string? value)
```


Sets an attribute.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L33)

<a id="Temml_MathDomNode_ToMarkup_"></a>
<a id="Temml_MathDomNode_ToMarkup"></a>

### ToMarkup()


```csharp
public string ToMarkup()
```


Converts the node and its children into markup.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L43)

<a id="Temml_MathDomNode_ToText_"></a>
<a id="Temml_MathDomNode_ToText"></a>

### ToText()


```csharp
public virtual string ToText()
```


The text of the node and its children, similar to innerText.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/MathDomNode.cs#L51)
