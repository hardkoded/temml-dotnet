// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections;

namespace Temml;

/// <summary>
/// The attributes or the style of a node: names to values in the order JavaScript enumerates object keys. A
/// null value is upstream's undefined and prints as "undefined".
/// </summary>
public sealed class DomPropertyMap : IEnumerable<KeyValuePair<string, string?>>
{
    private readonly List<KeyValuePair<string, string?>> _entries = [];

    /// <summary>The number of entries.</summary>
    public int Count => _entries.Count;

    /// <summary>Gets or sets a value. Reading a name that is not present returns null.</summary>
    public string? this[string name]
    {
        get
        {
            var index = IndexOf(name);
            return index < 0 ? null : _entries[index].Value;
        }
        set
        {
            var index = IndexOf(name);
            var entry = new KeyValuePair<string, string?>(name, value);
            if (index < 0)
            {
                _entries.Add(entry);
            }
            else
            {
                _entries[index] = entry;
            }
        }
    }

    /// <summary>Whether the name is present.</summary>
    public bool ContainsKey(string name) => IndexOf(name) >= 0;

    /// <summary>Removes a name. Maps to the delete operator.</summary>
    public bool Remove(string name)
    {
        var index = IndexOf(name);
        if (index < 0)
        {
            return false;
        }

        _entries.RemoveAt(index);
        return true;
    }

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<string, string?>> GetEnumerator() => _entries.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private int IndexOf(string name)
    {
        for (var i = 0; i < _entries.Count; i++)
        {
            if (string.Equals(_entries[i].Key, name, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }
}
