// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Puts the symbol tables back as they were. <see cref="TemmlRenderer.DefineSymbol"/> changes them for every test of
/// the process, so classes that use this belong to the collection, which does not run in parallel with others.
/// </summary>
internal sealed class SymbolTableSnapshot : IDisposable
{
    public const string Collection = "Global symbol tables";

    private readonly Dictionary<TemmlMode, KeyValuePair<string, SymbolEntry>[]> _entries = new()
    {
        [TemmlMode.Math] = Symbols.All(TemmlMode.Math).ToArray(),
        [TemmlMode.Text] = Symbols.All(TemmlMode.Text).ToArray(),
    };

    public void Dispose()
    {
        foreach (var saved in _entries)
        {
            var table = (ConcurrentDictionary<string, SymbolEntry>)Symbols.All(saved.Key);
            var names = new HashSet<string>(
                saved.Value.Select(entry => entry.Key),
                StringComparer.Ordinal
            );
            foreach (var added in table.Keys.Where(name => !names.Contains(name)).ToList())
            {
                table.TryRemove(added, out _);
            }

            foreach (var entry in saved.Value)
            {
                table[entry.Key] = entry.Value;
            }
        }
    }
}

[CollectionDefinition(SymbolTableSnapshot.Collection, DisableParallelization = true)]
public sealed class SymbolTableCollection { }
