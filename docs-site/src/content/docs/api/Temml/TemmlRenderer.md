---
title: "TemmlRenderer"
description: "Converts TeX math to MathML. Maps to temml.js, the main entry point of Temml."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlRenderer"
  hidden: true
---

<a id="Temml_TemmlRenderer"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public static class TemmlRenderer
```


Converts TeX math to MathML. Maps to temml.js, the main entry point of Temml.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L8)

## Fields

<a id="Temml_TemmlRenderer_Version"></a>

### Version


```csharp
public const string Version = "0.14.0"
```


The version of Temml that this library ports.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L11)

## Methods

<a id="Temml_TemmlRenderer_DefineMacro_"></a>
<a id="Temml_TemmlRenderer_DefineMacro_System_String_Temml_TemmlMacro_"></a>

### DefineMacro(string, TemmlMacro)


```csharp
public static void DefineMacro(string name, TemmlMacro macro)
```


Adds or replaces a builtin macro, for every later call in the process. Maps to __defineMacro.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The command, such as "\RR". |
| `macro` | [TemmlMacro](/api/Temml/TemmlMacro/) | The definition; a string converts implicitly. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L65)

<a id="Temml_TemmlRenderer_DefinePreamble_"></a>
<a id="Temml_TemmlRenderer_DefinePreamble_System_String_Temml_TemmlOptions_"></a>

### DefinePreamble(string, TemmlOptions?)


```csharp
public static TemmlMacroDictionary DefinePreamble(string expression, TemmlOptions? options = null)
```


Parses a preamble and returns its macros, to be passed to later calls as TemmlOptions.Macros. Maps
to definePreamble.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expression` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The TeX source of the preamble. |
| `options` | [TemmlOptions](/api/Temml/TemmlOptions/) | The options, or null for the defaults. Its macros are not used. |

**Returns:** [TemmlMacroDictionary](/api/Temml/TemmlMacroDictionary/)

**Exceptions**

| Type | Condition |
| --- | --- |
| [ParseError](/api/Temml/ParseError/) | The source is invalid. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L36)

<a id="Temml_TemmlRenderer_DefineSymbol_"></a>
<a id="Temml_TemmlRenderer_DefineSymbol_Temml_TemmlMode_System_String_System_String_System_String_System_Boolean_"></a>

### DefineSymbol(TemmlMode, string, string?, string, bool)


```csharp
public static void DefineSymbol(TemmlMode mode, string group, string? replace, string name, bool acceptUnicodeChar = false)
```


Adds or replaces a symbol, for every later call in the process. Maps to __defineSymbol.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mode` | [TemmlMode](/api/Temml/TemmlMode/) | The mode in which the symbol exists. |
| `group` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The parse node group, such as "mathord" or "rel". |
| `replace` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The character the symbol stands for, or null. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The command or character that makes the symbol. |
| `acceptUnicodeChar` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Also accept the replacement character as input. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L90)

<a id="Temml_TemmlRenderer_RenderToMathMLTree_"></a>
<a id="Temml_TemmlRenderer_RenderToMathMLTree_System_String_Temml_TemmlOptions_"></a>

### RenderToMathMLTree(string, TemmlOptions?)


```csharp
public static MathDomNode RenderToMathMLTree(string expression, TemmlOptions? options = null)
```


Parses and builds an expression, and returns the build tree. Maps to __renderToMathMLTree.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expression` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The TeX source. |
| `options` | [TemmlOptions](/api/Temml/TemmlOptions/) | The options, or null for the defaults. |

**Returns:** [MathDomNode](/api/Temml/MathDomNode/)

**Exceptions**

| Type | Condition |
| --- | --- |
| [ParseError](/api/Temml/ParseError/) | The source is invalid and ThrowOnError is set. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L26)

<a id="Temml_TemmlRenderer_RenderToString_"></a>
<a id="Temml_TemmlRenderer_RenderToString_System_String_Temml_TemmlOptions_"></a>

### RenderToString(string, TemmlOptions?)


```csharp
public static string RenderToString(string expression, TemmlOptions? options = null)
```


Parses and builds an expression, and returns the markup. Maps to renderToString.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `expression` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The TeX source. |
| `options` | [TemmlOptions](/api/Temml/TemmlOptions/) | The options, or null for the defaults. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

**Exceptions**

| Type | Condition |
| --- | --- |
| [ParseError](/api/Temml/ParseError/) | The source is invalid and ThrowOnError is set. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlRenderer.cs#L17)
