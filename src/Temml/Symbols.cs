// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;

namespace Temml;

/// <summary>A symbol table entry: the parse node group and the replacement character.</summary>
internal sealed class SymbolEntry(string group, string? replace)
{
    internal string Group { get; } = group;

    internal string? Replace { get; } = replace;
}

/// <summary>
/// All no-argument commands and single character symbols, per mode. Maps to src/symbols.js. The tables are
/// concurrent because TemmlRenderer.DefineSymbol changes them while other threads render.
/// </summary>
internal static partial class Symbols
{
    private static readonly ConcurrentDictionary<string, SymbolEntry> MathSymbols = new(
        StringComparer.Ordinal
    );

    private static readonly ConcurrentDictionary<string, SymbolEntry> TextSymbols = new(
        StringComparer.Ordinal
    );

    static Symbols()
    {
        DefineBuiltins();
    }

    /// <summary>The groups that make atom nodes. Maps to ATOMS.</summary>
    internal static HashSet<string> Atoms { get; } =
        new(StringComparer.Ordinal) { "bin", "close", "inner", "open", "punct", "rel" };

    /// <summary>Maps to NON_ATOMS.</summary>
    internal static HashSet<string> NonAtoms { get; } =
        new(StringComparer.Ordinal) { "accent-token", "mathord", "op-token", "spacing", "textord" };

    /// <summary>The ligatures made by the parser in text mode.</summary>
    internal static HashSet<string> Ligatures { get; } =
        new(StringComparer.Ordinal) { "--", "---", "``", "''" };

    /// <summary>Maps to symbols[mode][name].</summary>
    internal static SymbolEntry? Get(TemmlMode mode, string? name) =>
        name is not null && Table(mode).TryGetValue(name, out var entry) ? entry : null;

    internal static IEnumerable<KeyValuePair<string, SymbolEntry>> All(TemmlMode mode) =>
        Table(mode);

    internal static void DefineSymbol(
        TemmlMode mode,
        string group,
        string? replace,
        string name,
        bool acceptUnicodeChar = false
    )
    {
        var table = Table(mode);
        var entry = new SymbolEntry(group, replace);
        table[name] = entry;

        // acceptUnicodeChar is only applicable if replace is set.
        if (acceptUnicodeChar && !string.IsNullOrEmpty(replace))
        {
            table[replace!] = entry;
        }
    }

    private static ConcurrentDictionary<string, SymbolEntry> Table(TemmlMode mode) =>
        mode switch
        {
            TemmlMode.Math => MathSymbols,
            TemmlMode.Text => TextSymbols,
            _ => throw new ArgumentOutOfRangeException(
                nameof(mode),
                "Invalid mode: " + mode + " called in defineSymbol"
            ),
        };
}
