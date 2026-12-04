---
title: "TemmlMacroDictionary"
description: "Macro name to definition, in insertion order. Maps to upstream's prototype-less macros objects. A name may be present with a null value, which is upstream's..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TemmlMacroDictionary"
  hidden: true
---

<a id="Temml_TemmlMacroDictionary"></a>

Namespace: [Temml](/api/Temml/)


```csharp
public sealed class TemmlMacroDictionary : IDictionary<string, TemmlMacro?>, ICollection<KeyValuePair<string, TemmlMacro?>>, IReadOnlyDictionary<string, TemmlMacro?>, IReadOnlyCollection<KeyValuePair<string, TemmlMacro?>>, IEnumerable<KeyValuePair<string, TemmlMacro?>>, IEnumerable
```


Macro name to definition, in insertion order. Maps to upstream's prototype-less macros objects. A name
may be present with a null value, which is upstream's explicit undefined. An instance passed in
TemmlOptions.Macros is written to by definitions such as \gdef, so do not share one between threads.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDictionary&lt;string, TemmlMacro&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2), [ICollection&lt;KeyValuePair&lt;string, TemmlMacro&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1), [IReadOnlyDictionary&lt;string, TemmlMacro&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, TemmlMacro&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, TemmlMacro&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L14)

## Properties

<a id="Temml_TemmlMacroDictionary_Count_"></a>
<a id="Temml_TemmlMacroDictionary_Count"></a>

### Count


```csharp
public int Count { get; }
```


Gets the number of elements contained in the `ICollection%601`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32) — The number of elements contained in the `ICollection%601`.

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L24)

<a id="Temml_TemmlMacroDictionary_Item_"></a>
<a id="Temml_TemmlMacroDictionary_Item_System_String_"></a>

### this[string]


```csharp
public TemmlMacro? this[string key] { get; set; }
```


Gets or sets a definition. Reading a name that is not present returns null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Value:** [TemmlMacro](/api/Temml/TemmlMacro/)

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L39)

<a id="Temml_TemmlMacroDictionary_Keys_"></a>
<a id="Temml_TemmlMacroDictionary_Keys"></a>

### Keys


```csharp
public ICollection<string> Keys { get; }
```


Gets an `ICollection%601` containing the keys of the `IDictionary%602`.

**Value:** [ICollection&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1) — An `ICollection%601` containing the keys of the object that implements `IDictionary%602`.

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L27)

<a id="Temml_TemmlMacroDictionary_Values_"></a>
<a id="Temml_TemmlMacroDictionary_Values"></a>

### Values


```csharp
public ICollection<TemmlMacro?> Values { get; }
```


Gets an `ICollection%601` containing the values in the `IDictionary%602`.

**Value:** [ICollection&lt;TemmlMacro&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1) — An `ICollection%601` containing the values in the object that implements `IDictionary%602`.

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L30)

## Methods

<a id="Temml_TemmlMacroDictionary_Add_"></a>
<a id="Temml_TemmlMacroDictionary_Add_System_String_Temml_TemmlMacro_"></a>

### Add(string, TemmlMacro?)


```csharp
public void Add(string key, TemmlMacro? value)
```


Adds an element with the provided key and value to the `IDictionary%602`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The object to use as the key of the element to add. |
| `value` | [TemmlMacro](/api/Temml/TemmlMacro/) | The object to use as the value of the element to add. |

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | &lt;code class="paramref"&gt;key&lt;/code&gt; is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | An element with the same key already exists in the `IDictionary%602`. |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception) | The `IDictionary%602` is read-only. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L58)

<a id="Temml_TemmlMacroDictionary_Clear_"></a>
<a id="Temml_TemmlMacroDictionary_Clear"></a>

### Clear()


```csharp
public void Clear()
```


Removes all items from the `ICollection%601`.

**Exceptions**

| Type | Condition |
| --- | --- |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception) | The `ICollection%601` is read-only. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L97)

<a id="Temml_TemmlMacroDictionary_ContainsKey_"></a>
<a id="Temml_TemmlMacroDictionary_ContainsKey_System_String_"></a>

### ContainsKey(string)


```csharp
public bool ContainsKey(string key)
```


Determines whether the `IDictionary%602` contains an element with the specified key.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key to locate in the `IDictionary%602`. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the `IDictionary%602` contains an element with the key; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | &lt;code class="paramref"&gt;key&lt;/code&gt; is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L69)

<a id="Temml_TemmlMacroDictionary_GetEnumerator_"></a>
<a id="Temml_TemmlMacroDictionary_GetEnumerator"></a>

### GetEnumerator()


```csharp
public IEnumerator<KeyValuePair<string, TemmlMacro?>> GetEnumerator()
```


Returns an enumerator that iterates through the collection.

**Returns:** [IEnumerator&lt;KeyValuePair&lt;string, TemmlMacro&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1) — An enumerator that can be used to iterate through the collection.

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L104)

<a id="Temml_TemmlMacroDictionary_Remove_"></a>
<a id="Temml_TemmlMacroDictionary_Remove_System_String_"></a>

### Remove(string)


```csharp
public bool Remove(string key)
```


Removes the element with the specified key from the `IDictionary%602`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key of the element to remove. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the element is successfully removed; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.  This method also returns &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt; if &lt;code class="paramref"&gt;key&lt;/code&gt; was not found in the original `IDictionary%602`.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | &lt;code class="paramref"&gt;key&lt;/code&gt; is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception) | The `IDictionary%602` is read-only. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L72)

<a id="Temml_TemmlMacroDictionary_TryGetValue_"></a>
<a id="Temml_TemmlMacroDictionary_TryGetValue_System_String_Temml_TemmlMacro__"></a>

### TryGetValue(string, out TemmlMacro?)


```csharp
public bool TryGetValue(string key, out TemmlMacro? value)
```


Gets the value associated with the specified key.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key whose value to get. |
| `value` | [TemmlMacro](/api/Temml/TemmlMacro/) | When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the &lt;code class="paramref"&gt;value&lt;/code&gt; parameter. This parameter is passed uninitialized. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the object that implements `IDictionary%602` contains an element with the specified key; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | &lt;code class="paramref"&gt;key&lt;/code&gt; is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |

[View source](https://github.com/hardkoded/temml-dotnet/blob/main/src/Temml/TemmlMacroDictionary.cs#L84)
