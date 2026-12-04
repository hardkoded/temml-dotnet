---
title: "TemmlAssets"
description: "The style sheets and the font that upstream ships in dist, as embedded resources."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlAssets"
  hidden: true
---

<a id="Temml_TemmlAssets"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public static class TemmlAssets
```


The style sheets and the font that upstream ships in dist, as embedded resources.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlAssets.cs#L8)

## Properties

<a id="Temml_TemmlAssets_Names_"></a>
<a id="Temml_TemmlAssets_Names"></a>

### Names


```csharp
public static IReadOnlyList<string> Names { get; }
```


The file names of the assets.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlAssets.cs#L24)

## Methods

<a id="Temml_TemmlAssets_Open_"></a>
<a id="Temml_TemmlAssets_Open_System_String_"></a>

### Open(string)


```csharp
public static Stream Open(string name)
```


Opens an asset for reading.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | One of the [Names](#Temml_TemmlAssets_Names). |

**Returns:** [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | There is no asset with that name. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlAssets.cs#L29)
