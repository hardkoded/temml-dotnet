// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;

namespace Temml;

/// <summary>
/// A space of nameable macros, which can be set locally to a group or globally, using an undo stack. Maps
/// to src/Namespace.js.
/// </summary>
internal sealed class Namespace(
    ConcurrentDictionary<string, TemmlMacro> builtins,
    TemmlMacroDictionary globalMacros
)
{
    private readonly List<Dictionary<string, TemmlMacro?>> _undefStack = [];

    /// <summary>The global-level mappings. This is the caller's macros dictionary.</summary>
    internal TemmlMacroDictionary Current { get; } = globalMacros;

    /// <summary>Start a new nested group, affecting future local sets.</summary>
    internal void BeginGroup() =>
        _undefStack.Add(new Dictionary<string, TemmlMacro?>(StringComparer.Ordinal));

    /// <summary>End the current nested group, restoring values from before the group began.</summary>
    internal void EndGroup()
    {
        if (_undefStack.Count == 0)
        {
            throw new ParseError(
                "Unbalanced namespace destruction: attempt to pop global namespace; please report this as a bug"
            );
        }

        var undefs = _undefStack[_undefStack.Count - 1];
        _undefStack.RemoveAt(_undefStack.Count - 1);
        foreach (var undef in undefs)
        {
            if (undef.Value is null)
            {
                Current.Remove(undef.Key);
            }
            else
            {
                Current[undef.Key] = undef.Value;
            }
        }
    }

    /// <summary>Detect whether a name has a definition, even an explicitly undefined one.</summary>
    internal bool Has(string name) => Current.ContainsKey(name) || builtins.ContainsKey(name);

    /// <summary>
    /// The current value of a name, or null. An empty string macro is a definition: test for null, not for
    /// truthiness.
    /// </summary>
    internal TemmlMacro? Get(string name)
    {
        if (Current.TryGetValue(name, out var value))
        {
            return value;
        }

        return builtins.TryGetValue(name, out var builtin) ? builtin : null;
    }

    /// <summary>Set the current value of a name, locally or globally.</summary>
    internal void Set(string name, TemmlMacro? value, bool global = false)
    {
        if (global)
        {
            // Global set is equivalent to setting in all groups: destroy any undos for this name, and
            // add an undo with the new value in case it is later locally reset within this group.
            for (var i = 0; i < _undefStack.Count; i++)
            {
                _undefStack[i].Remove(name);
            }

            if (_undefStack.Count > 0)
            {
                _undefStack[_undefStack.Count - 1][name] = value;
            }
        }
        else if (_undefStack.Count > 0)
        {
            // Undo this set at the end of this group, unless an older undo is already in place.
            var top = _undefStack[_undefStack.Count - 1];
            if (!top.ContainsKey(name))
            {
                top[name] = Current[name];
            }
        }

        Current[name] = value;
    }
}
