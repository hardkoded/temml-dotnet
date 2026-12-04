---
title: "TemmlDelimiter"
description: "A pair of math delimiters. Maps to the objects of auto-render's delimiters option."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlDelimiter"
  hidden: true
---

<a id="Temml_Dom_TemmlDelimiter"></a>

Namespace: [Temml.Dom](/api/Temml.Dom/)


```csharp
public sealed class TemmlDelimiter
```


A pair of math delimiters. Maps to the objects of auto-render's delimiters option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDelimiter.cs#L8)

## Constructors

<a id="Temml_Dom_TemmlDelimiter__ctor_"></a>
<a id="Temml_Dom_TemmlDelimiter__ctor_System_String_System_String_System_Boolean_"></a>

### TemmlDelimiter(string, string, bool)


```csharp
public TemmlDelimiter(string left, string right, bool display)
```


Initializes a new instance of the [TemmlDelimiter](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The text that opens the math. |
| `right` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The text that closes it. |
| `display` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Whether the math is rendered in display style. |

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | A delimiter is empty. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDelimiter.cs#L15)

## Properties

<a id="Temml_Dom_TemmlDelimiter_Display_"></a>
<a id="Temml_Dom_TemmlDelimiter_Display"></a>

### Display


```csharp
public bool Display { get; }
```


Whether the math is rendered in display style.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDelimiter.cs#L39)

<a id="Temml_Dom_TemmlDelimiter_Left_"></a>
<a id="Temml_Dom_TemmlDelimiter_Left"></a>

### Left


```csharp
public string Left { get; }
```


The text that opens the math.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDelimiter.cs#L33)

<a id="Temml_Dom_TemmlDelimiter_Right_"></a>
<a id="Temml_Dom_TemmlDelimiter_Right"></a>

### Right


```csharp
public string Right { get; }
```


The text that closes the math.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml.AngleSharp/TemmlDelimiter.cs#L36)
