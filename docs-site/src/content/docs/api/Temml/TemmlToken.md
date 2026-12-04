---
title: "TemmlToken"
description: "The token returned by the lexer, with its position. Maps to the Token class in src/Token.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlToken"
  hidden: true
---

<a id="Temml_TemmlToken"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TemmlToken
```


The token returned by the lexer, with its position. Maps to the Token class in src/Token.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlToken.cs#L8)

## Constructors

<a id="Temml_TemmlToken__ctor_"></a>
<a id="Temml_TemmlToken__ctor_System_String_"></a>

### TemmlToken(string)


```csharp
public TemmlToken(string text)
```


Initializes a new instance of the [TemmlToken](./) class without a position.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlToken.cs#L11)

## Properties

<a id="Temml_TemmlToken_NoExpand_"></a>
<a id="Temml_TemmlToken_NoExpand"></a>

### NoExpand


```csharp
public bool NoExpand { get; set; }
```


Set by \noexpand and \let: do not expand this token.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlToken.cs#L26)

<a id="Temml_TemmlToken_Text_"></a>
<a id="Temml_TemmlToken_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The text of this token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlToken.cs#L23)

<a id="Temml_TemmlToken_TreatAsRelax_"></a>
<a id="Temml_TemmlToken_TreatAsRelax"></a>

### TreatAsRelax


```csharp
public bool TreatAsRelax { get; set; }
```


Set by \noexpand: treat this token as \relax once.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlToken.cs#L29)
