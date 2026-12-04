// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections;

namespace Temml;

/// <summary>
/// Macro name to definition, in insertion order. Maps to upstream's prototype-less macros objects. A name
/// may be present with a null value, which is upstream's explicit undefined. An instance passed in
/// TemmlOptions.Macros is written to by definitions such as \gdef, so do not share one between threads.
/// </summary>
public sealed class TemmlMacroDictionary
    : IDictionary<string, TemmlMacro?>,
        IReadOnlyDictionary<string, TemmlMacro?>
{
    private readonly Dictionary<string, LinkedListNode<KeyValuePair<string, TemmlMacro?>>> _index =
        new(StringComparer.Ordinal);

    private readonly LinkedList<KeyValuePair<string, TemmlMacro?>> _entries = new();

    /// <inheritdoc cref="ICollection{T}.Count"/>
    public int Count => _index.Count;

    /// <inheritdoc/>
    public ICollection<string> Keys => _entries.Select(entry => entry.Key).ToList();

    /// <inheritdoc/>
    public ICollection<TemmlMacro?> Values => _entries.Select(entry => entry.Value).ToList();

    IEnumerable<string> IReadOnlyDictionary<string, TemmlMacro?>.Keys => Keys;

    IEnumerable<TemmlMacro?> IReadOnlyDictionary<string, TemmlMacro?>.Values => Values;

    bool ICollection<KeyValuePair<string, TemmlMacro?>>.IsReadOnly => false;

    /// <summary>Gets or sets a definition. Reading a name that is not present returns null.</summary>
    public TemmlMacro? this[string key]
    {
        get => _index.TryGetValue(key, out var node) ? node.Value.Value : null;
        set
        {
            var entry = new KeyValuePair<string, TemmlMacro?>(key, value);
            if (_index.TryGetValue(key, out var node))
            {
                // Assigning to an existing key keeps its position.
                node.Value = entry;
            }
            else
            {
                _index[key] = _entries.AddLast(entry);
            }
        }
    }

    /// <inheritdoc/>
    public void Add(string key, TemmlMacro? value)
    {
        if (_index.ContainsKey(key))
        {
            throw new ArgumentException("The macro is already defined: " + key, nameof(key));
        }

        this[key] = value;
    }

    /// <inheritdoc cref="IDictionary{TKey, TValue}.ContainsKey"/>
    public bool ContainsKey(string key) => _index.ContainsKey(key);

    /// <inheritdoc/>
    public bool Remove(string key)
    {
        if (!_index.TryGetValue(key, out var node))
        {
            return false;
        }

        _entries.Remove(node);
        return _index.Remove(key);
    }

    /// <inheritdoc cref="IDictionary{TKey, TValue}.TryGetValue"/>
    public bool TryGetValue(string key, out TemmlMacro? value)
    {
        if (_index.TryGetValue(key, out var node))
        {
            value = node.Value.Value;
            return true;
        }

        value = null;
        return false;
    }

    /// <inheritdoc/>
    public void Clear()
    {
        _index.Clear();
        _entries.Clear();
    }

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<string, TemmlMacro?>> GetEnumerator() =>
        _entries.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    void ICollection<KeyValuePair<string, TemmlMacro?>>.Add(
        KeyValuePair<string, TemmlMacro?> item
    ) => Add(item.Key, item.Value);

    bool ICollection<KeyValuePair<string, TemmlMacro?>>.Contains(
        KeyValuePair<string, TemmlMacro?> item
    ) => TryGetValue(item.Key, out var value) && ReferenceEquals(value, item.Value);

    void ICollection<KeyValuePair<string, TemmlMacro?>>.CopyTo(
        KeyValuePair<string, TemmlMacro?>[] array,
        int arrayIndex
    ) => _entries.CopyTo(array, arrayIndex);

    bool ICollection<KeyValuePair<string, TemmlMacro?>>.Remove(
        KeyValuePair<string, TemmlMacro?> item
    ) => ((ICollection<KeyValuePair<string, TemmlMacro?>>)this).Contains(item) && Remove(item.Key);
}
