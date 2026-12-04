---
title: "DomPropertyMap"
description: "The attributes or the style of a node: names to values in the order JavaScript enumerates object keys. A null value is upstream's undefined and prints as \"un..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DomPropertyMap"
  hidden: true
---

<a id="Temml_DomPropertyMap"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class DomPropertyMap : IEnumerable<KeyValuePair<string, string?>>, IEnumerable
```


The attributes or the style of a node: names to values in the order JavaScript enumerates object keys. A
null value is upstream's undefined and prints as "undefined".

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEnumerable&lt;KeyValuePair&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L13)

## Properties

<a id="Temml_DomPropertyMap_Count_"></a>
<a id="Temml_DomPropertyMap_Count"></a>

### Count


```csharp
public int Count { get; }
```


The number of entries.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L18)

<a id="Temml_DomPropertyMap_Item_"></a>
<a id="Temml_DomPropertyMap_Item_System_String_"></a>

### this[string]


```csharp
public string? this[string name] { get; set; }
```


Gets or sets a value. Reading a name that is not present returns null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L21)

## Methods

<a id="Temml_DomPropertyMap_ContainsKey_"></a>
<a id="Temml_DomPropertyMap_ContainsKey_System_String_"></a>

### ContainsKey(string)


```csharp
public bool ContainsKey(string name)
```


Whether the name is present.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L44)

<a id="Temml_DomPropertyMap_GetEnumerator_"></a>
<a id="Temml_DomPropertyMap_GetEnumerator"></a>

### GetEnumerator()


```csharp
public IEnumerator<KeyValuePair<string, string?>> GetEnumerator()
```


Returns an enumerator that iterates through the collection.

**Returns:** [IEnumerator&lt;KeyValuePair&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1) — An enumerator that can be used to iterate through the collection.

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L60)

<a id="Temml_DomPropertyMap_Remove_"></a>
<a id="Temml_DomPropertyMap_Remove_System_String_"></a>

### Remove(string)


```csharp
public bool Remove(string name)
```


Removes a name. Maps to the delete operator.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/Tree/DomPropertyMap.cs#L47)
