---
title: "TemmlMacro"
description: "A macro definition: a string body, a token list, or a function. Maps to the values of upstream's macros objects."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlMacro"
  hidden: true
---

<a id="Temml_TemmlMacro"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TemmlMacro
```


A macro definition: a string body, a token list, or a function. Maps to the values of upstream's
macros objects.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L11)

## Constructors

<a id="Temml_TemmlMacro__ctor_"></a>
<a id="Temml_TemmlMacro__ctor_System_Func_Temml_ITemmlMacroContext_Temml_TemmlMacro__"></a>

### `TemmlMacro(Func<ITemmlMacroContext, TemmlMacro?>)`


```csharp
public TemmlMacro(Func<ITemmlMacroContext, TemmlMacro?> function)
```


Initializes a new instance of the [TemmlMacro](./) class from a function. The function
returns a string or token list macro, or null to leave the command unexpanded.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `function` | [Func&lt;ITemmlMacroContext, TemmlMacro&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L31)

<a id="Temml_TemmlMacro__ctor_System_String_"></a>

### TemmlMacro(string)


```csharp
public TemmlMacro(string body)
```


Initializes a new instance of the [TemmlMacro](./) class from TeX source.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `body` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L16)

<a id="Temml_TemmlMacro__ctor_Temml_TemmlMacroExpansion_"></a>

### TemmlMacro(TemmlMacroExpansion)


```csharp
public TemmlMacro(TemmlMacroExpansion expansion)
```


Initializes a new instance of the [TemmlMacro](./) class from a token list.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expansion` | [TemmlMacroExpansion](/api/Temml/TemmlMacroExpansion/) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L22)

## Properties

<a id="Temml_TemmlMacro_Body_"></a>
<a id="Temml_TemmlMacro_Body"></a>

### Body


```csharp
public string? Body { get; }
```


The TeX source, for a string macro.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L48)

<a id="Temml_TemmlMacro_Expansion_"></a>
<a id="Temml_TemmlMacro_Expansion"></a>

### Expansion


```csharp
public TemmlMacroExpansion? Expansion { get; }
```


The token list, for a token list macro.

**Value:** [TemmlMacroExpansion](/api/Temml/TemmlMacroExpansion/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L51)

<a id="Temml_TemmlMacro_IsFunction_"></a>
<a id="Temml_TemmlMacro_IsFunction"></a>

### IsFunction


```csharp
public bool IsFunction { get; }
```


Whether this macro is a function.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L54)

## Methods

<a id="Temml_TemmlMacro_ToString_"></a>
<a id="Temml_TemmlMacro_ToString"></a>

### ToString()


```csharp
public override string ToString()
```


Returns the TeX source of a string macro.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L66)

## Operators

<a id="Temml_TemmlMacro_op_Implicit_"></a>
<a id="Temml_TemmlMacro_op_Implicit_System_String__Temml_TemmlMacro"></a>

### implicit operator TemmlMacro(string)


```csharp
public static implicit operator TemmlMacro(string body)
```


Converts TeX source to a macro.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `body` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [TemmlMacro](./)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L60)

<a id="Temml_TemmlMacro_op_Implicit_Temml_TemmlMacroExpansion__Temml_TemmlMacro"></a>

### implicit operator TemmlMacro(TemmlMacroExpansion)


```csharp
public static implicit operator TemmlMacro(TemmlMacroExpansion expansion)
```


Converts a token list to a macro.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expansion` | [TemmlMacroExpansion](/api/Temml/TemmlMacroExpansion/) |  |

**Returns:** [TemmlMacro](./)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacro.cs#L63)
