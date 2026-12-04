---
title: "TemmlAutoRenderOptions"
description: "The options of TemmlAutoRenderOptions): the rendering options, and those of src/auto-render.js. The delimiter that matched decides DisplayMode."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlAutoRenderOptions"
  hidden: true
---

<a id="Temml_Dom_TemmlAutoRenderOptions"></a>

Namespace: [Temml.Dom](/api/Temml.Dom/)


```csharp
public sealed class TemmlAutoRenderOptions : TemmlOptions
```


The options of `TemmlAutoRenderOptions)`: the rendering options, and those of
src/auto-render.js. The delimiter that matched decides DisplayMode.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TemmlOptions](/api/Temml/TemmlOptions/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L11)

## Properties

<a id="Temml_Dom_TemmlAutoRenderOptions_Delimiters_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_Delimiters"></a>

### Delimiters


```csharp
public IReadOnlyList<TemmlDelimiter>? Delimiters { get; set; }
```


The delimiters, tried in this order. Null means the defaults: $$, \(, the AMS environments,
\ref, \eqref and \[. Maps to delimiters.

**Value:** [IReadOnlyList&lt;TemmlDelimiter&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L17)

<a id="Temml_Dom_TemmlAutoRenderOptions_ErrorCallback_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_ErrorCallback"></a>

### ErrorCallback


```csharp
public Action<string, ParseError>? ErrorCallback { get; set; }
```


Called with a message and the error when an expression throws a [ParseError](/api/Temml/ParseError/). Null
writes both to the standard error stream. Maps to errorCallback.

**Value:** [Action&lt;string, ParseError&gt;](https://learn.microsoft.com/dotnet/api/system.action-2)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L41)

<a id="Temml_Dom_TemmlAutoRenderOptions_Fences_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_Fences"></a>

### Fences


```csharp
public string? Fences { get; set; }
```


A key for a preset list of delimiters, used instead of [Delimiters](#Temml_Dom_TemmlAutoRenderOptions_Delimiters): "$", "$+", "(",
"(+", "ams" or "all". Any other non-empty value means the defaults. Maps to fences.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L23)

<a id="Temml_Dom_TemmlAutoRenderOptions_IgnoredClasses_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_IgnoredClasses"></a>

### IgnoredClasses


```csharp
public IReadOnlyList<string>? IgnoredClasses { get; set; }
```


Elements with one of these classes are not searched. Maps to ignoredClasses.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L32)

<a id="Temml_Dom_TemmlAutoRenderOptions_IgnoredTags_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_IgnoredTags"></a>

### IgnoredTags


```csharp
public IReadOnlyList<string>? IgnoredTags { get; set; }
```


Lowercase element names that are not searched. Null means script, noscript, style, textarea,
pre, code and option. Maps to ignoredTags.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L29)

<a id="Temml_Dom_TemmlAutoRenderOptions_PreProcess_"></a>
<a id="Temml_Dom_TemmlAutoRenderOptions_PreProcess"></a>

### PreProcess


```csharp
public Func<string, string>? PreProcess { get; set; }
```


Changes each expression before it is rendered. Maps to preProcess.

**Value:** [Func&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlAutoRenderOptions.cs#L35)
