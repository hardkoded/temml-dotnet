---
title: "ParseError"
description: "The main error thrown by Temml when something has gone wrong in the expression. Maps to src/ParseError.js."
editUrl: false
prev: false
next: false
sidebar:
  label: "ParseError"
  hidden: true
---

<a id="Temml_ParseError"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class ParseError : Exception, ISerializable
```


The main error thrown by Temml when something has gone wrong in the expression. Maps to
src/ParseError.js.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/ParseError.cs#L14)

## Constructors

<a id="Temml_ParseError__ctor_"></a>
<a id="Temml_ParseError__ctor_System_String_"></a>

### ParseError(string)


```csharp
public ParseError(string message)
```


Initializes a new instance of the [ParseError](./) class without position information.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/ParseError.cs#L17)

## Properties

<a id="Temml_ParseError_Position_"></a>
<a id="Temml_ParseError_Position"></a>

### Position


```csharp
public int? Position { get; }
```


The zero-based offset of the error in the input, when known. Maps to position.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/ParseError.cs#L35)

<a id="Temml_ParseError_RawMessage_"></a>
<a id="Temml_ParseError_RawMessage"></a>

### RawMessage


```csharp
public string RawMessage { get; }
```


The message without the leading space, position and context.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/ParseError.cs#L38)
