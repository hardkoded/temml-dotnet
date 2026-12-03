// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Checks on parse node types. Maps to src/parseNode.js.</summary>
internal static class ParseNodeAsserts
{
    /// <summary>Maps to assertNodeType: returns the node as T or throws.</summary>
    internal static T AssertNodeType<T>(ParseNode? node)
        where T : ParseNode =>
        node as T
        ?? throw new InvalidOperationException(
            "Expected node of type "
                + typeof(T).Name
                + ", but got "
                + (node is null ? "null" : "node of type " + node.Type)
        );

    /// <summary>Maps to assertSymbolNodeType.</summary>
    internal static ParseNode AssertSymbolNodeType(ParseNode? node) =>
        CheckSymbolNodeType(node)
        ?? throw new InvalidOperationException(
            "Expected node of symbol group type, but got "
                + (node is null ? "null" : "node of type " + node.Type)
        );

    /// <summary>
    /// Returns the node when it is an atom, a delimiter or one of the non-atom symbol types. A delimiter
    /// node has no text.
    /// </summary>
    internal static ParseNode? CheckSymbolNodeType(ParseNode? node) =>
        node is not null
        && (node.Type is "atom" or "delimiter" || Symbols.NonAtoms.Contains(node.Type))
            ? node
            : null;
}
