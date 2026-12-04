---
title: "TemmlMacroExpansion"
description: "The token list form of a macro, as \\def produces. Maps to upstream's { tokens, numArgs, delimiters, unexpandable } objects."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlMacroExpansion"
  hidden: true
---

<a id="Temml_TemmlMacroExpansion"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TemmlMacroExpansion
```


The token list form of a macro, as \def produces. Maps to upstream's
{ tokens, numArgs, delimiters, unexpandable } objects.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L11)

## Constructors

<a id="Temml_TemmlMacroExpansion__ctor_"></a>
<a id="Temml_TemmlMacroExpansion__ctor_System_Collections_Generic_List_Temml_TemmlToken__System_Int32_"></a>

### `TemmlMacroExpansion(List<TemmlToken>, int)`


```csharp
public TemmlMacroExpansion(List<TemmlToken> tokens, int numArgs = 0)
```


Initializes a new instance of the [TemmlMacroExpansion](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tokens` | [List&lt;TemmlToken&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) | The body, in reverse order. |
| `numArgs` | [int](https://learn.microsoft.com/dotnet/api/system.int32) | The number of arguments. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L16)

## Properties

<a id="Temml_TemmlMacroExpansion_Delimiters_"></a>
<a id="Temml_TemmlMacroExpansion_Delimiters"></a>

### Delimiters


```csharp
public List<List<string>>? Delimiters { get; set; }
```


The parameter text of \def: the delimiters before the first argument and after each one.

**Value:** [List&lt;List&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L29)

<a id="Temml_TemmlMacroExpansion_NumArgs_"></a>
<a id="Temml_TemmlMacroExpansion_NumArgs"></a>

### NumArgs


```csharp
public int NumArgs { get; }
```


The number of arguments.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L26)

<a id="Temml_TemmlMacroExpansion_Tokens_"></a>
<a id="Temml_TemmlMacroExpansion_Tokens"></a>

### Tokens


```csharp
public List<TemmlToken> Tokens { get; }
```


The body of the macro, in reverse order.

**Value:** [List&lt;TemmlToken&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L23)

<a id="Temml_TemmlMacroExpansion_Unexpandable_"></a>
<a id="Temml_TemmlMacroExpansion_Unexpandable"></a>

### Unexpandable


```csharp
public bool Unexpandable { get; set; }
```


Set by \let for a command that is not expandable.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroExpansion.cs#L32)
