---
title: "TemmlTrustContext"
description: "What a trust function is asked about. Maps to the context object passed to upstream's settings.trust."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlTrustContext"
  hidden: true
---

<a id="Temml_TemmlTrustContext"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TemmlTrustContext
```


What a trust function is asked about. Maps to the context object passed to upstream's settings.trust.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L10)

## Constructors

<a id="Temml_TemmlTrustContext__ctor_"></a>
<a id="Temml_TemmlTrustContext__ctor_System_String_"></a>

### TemmlTrustContext(string)


```csharp
public TemmlTrustContext(string command)
```


Initializes a new instance of the [TemmlTrustContext](./) class.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `command` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L13)

## Properties

<a id="Temml_TemmlTrustContext_Attributes_"></a>
<a id="Temml_TemmlTrustContext_Attributes"></a>

### Attributes


```csharp
public IReadOnlyDictionary<string, string>? Attributes { get; set; }
```


The attributes of \data.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L37)

<a id="Temml_TemmlTrustContext_Class_"></a>
<a id="Temml_TemmlTrustContext_Class"></a>

### Class


```csharp
public string? Class { get; set; }
```


The value of \class.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L28)

<a id="Temml_TemmlTrustContext_Command_"></a>
<a id="Temml_TemmlTrustContext_Command"></a>

### Command


```csharp
public string Command { get; }
```


The command, such as \includegraphics.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L19)

<a id="Temml_TemmlTrustContext_Id_"></a>
<a id="Temml_TemmlTrustContext_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


The value of \id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L31)

<a id="Temml_TemmlTrustContext_Protocol_"></a>
<a id="Temml_TemmlTrustContext_Protocol"></a>

### Protocol


```csharp
public string? Protocol { get; set; }
```


The protocol of the URL, or "_relative". It is filled in before the trust function runs.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L25)

<a id="Temml_TemmlTrustContext_Style_"></a>
<a id="Temml_TemmlTrustContext_Style"></a>

### Style


```csharp
public string? Style { get; set; }
```


The value of \style.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L34)

<a id="Temml_TemmlTrustContext_Url_"></a>
<a id="Temml_TemmlTrustContext_Url"></a>

### Url


```csharp
public string? Url { get; set; }
```


The URL, for a command that loads one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlTrustContext.cs#L22)
