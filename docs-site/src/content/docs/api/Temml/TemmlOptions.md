---
title: "TemmlOptions"
description: "The rendering options. Maps to the options object of upstream's Settings."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlOptions"
  hidden: true
---

<a id="Temml_TemmlOptions"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public class TemmlOptions
```


The rendering options. Maps to the options object of upstream's Settings.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [TemmlAutoRenderOptions](/api/Temml.Dom/TemmlAutoRenderOptions/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L8)

## Properties

<a id="Temml_TemmlOptions_Annotate_"></a>
<a id="Temml_TemmlOptions_Annotate"></a>

### Annotate


```csharp
public bool Annotate { get; set; }
```


Include the TeX source in an annotation element.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L14)

<a id="Temml_TemmlOptions_ColorIsTextColor_"></a>
<a id="Temml_TemmlOptions_ColorIsTextColor"></a>

### ColorIsTextColor


```csharp
public bool ColorIsTextColor { get; set; }
```


Make \color behave like \textcolor.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L38)

<a id="Temml_TemmlOptions_DisplayMode_"></a>
<a id="Temml_TemmlOptions_DisplayMode"></a>

### DisplayMode


```csharp
public bool DisplayMode { get; set; }
```


Render in display style.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L11)

<a id="Temml_TemmlOptions_ErrorColor_"></a>
<a id="Temml_TemmlOptions_ErrorColor"></a>

### ErrorColor


```csharp
public string ErrorColor { get; set; }
```


The color of rendered errors.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L23)

<a id="Temml_TemmlOptions_Leqno_"></a>
<a id="Temml_TemmlOptions_Leqno"></a>

### Leqno


```csharp
public bool Leqno { get; set; }
```


Put equation tags on the left.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L17)

<a id="Temml_TemmlOptions_Macros_"></a>
<a id="Temml_TemmlOptions_Macros"></a>

### Macros


```csharp
public TemmlMacroDictionary? Macros { get; set; }
```


Custom macros. Rendering writes to this dictionary: \gdef, and also \def at the top level, as
upstream does. So do not share one between threads, and give untrusted input a dictionary of its own.

**Value:** [TemmlMacroDictionary](/api/Temml/TemmlMacroDictionary/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L29)

<a id="Temml_TemmlOptions_MaxExpand_"></a>
<a id="Temml_TemmlOptions_MaxExpand"></a>

### MaxExpand


```csharp
public int MaxExpand { get; set; }
```


The largest number of macro expansions.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L53)

<a id="Temml_TemmlOptions_MaxSize_"></a>
<a id="Temml_TemmlOptions_MaxSize"></a>

### MaxSize


```csharp
public (double Em, double Pt)? MaxSize { get; set; }
```


The largest user-specified size, in ems and in points. Unlimited when null.

**Value:** [(double Em, double Pt)?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L50)

<a id="Temml_TemmlOptions_Strict_"></a>
<a id="Temml_TemmlOptions_Strict"></a>

### Strict


```csharp
public bool Strict { get; set; }
```


Throw on input that LaTeX would reject.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L41)

<a id="Temml_TemmlOptions_ThrowOnError_"></a>
<a id="Temml_TemmlOptions_ThrowOnError"></a>

### ThrowOnError


```csharp
public bool ThrowOnError { get; set; }
```


Throw a [ParseError](/api/Temml/ParseError/) instead of rendering the error.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L20)

<a id="Temml_TemmlOptions_Trust_"></a>
<a id="Temml_TemmlOptions_Trust"></a>

### Trust


```csharp
public bool Trust { get; set; }
```


Trust every command that needs trust.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L44)

<a id="Temml_TemmlOptions_TrustHandler_"></a>
<a id="Temml_TemmlOptions_TrustHandler"></a>

### TrustHandler


```csharp
public Func<TemmlTrustContext, bool>? TrustHandler { get; set; }
```


Decides trust per command. When set, [Trust](#Temml_TemmlOptions_Trust) is ignored.

**Value:** [Func&lt;TemmlTrustContext, bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L47)

<a id="Temml_TemmlOptions_Wrap_"></a>
<a id="Temml_TemmlOptions_Wrap"></a>

### Wrap


```csharp
public TemmlWrap Wrap { get; set; }
```


Soft line breaking in inline math.

**Value:** [TemmlWrap](/api/Temml/TemmlWrap/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L32)

<a id="Temml_TemmlOptions_Xml_"></a>
<a id="Temml_TemmlOptions_Xml"></a>

### Xml


```csharp
public bool Xml { get; set; }
```


Add the MathML xmlns attribute.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlOptions.cs#L35)
