// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/functions/mclass.js.</summary>
internal static class MclassFunction
{
    /// <summary>The class, mbin, mrel or mord, that follows from an argument. Maps to binrelClass.</summary>
    internal static string BinrelClass(ParseNode arg)
    {
        // \binrel@ spacing varies with (bin|rel|ord) of the atom in the argument.
        var atom = arg is OrdGroupParseNode { Body.Count: 1 } group ? group.Body[0] : arg;
        if (atom is not AtomParseNode atomNode)
        {
            return "mord";
        }

        var body = arg.BodyList
            ?? throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'length')"
            );

        // BIN args are sometimes changed to OPEN, so check the original family.
        var family =
            body.Count > 0 && Symbols.Get(TemmlMode.Math, body[0].Text) is { } entry
                ? entry.Group
                : atomNode.Family;
        return family is "bin" or "rel" ? "m" + family : "mord";
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/mclass.js.
    }
}
