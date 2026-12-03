// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The builder of groups. Maps to src/functions/ordgroup.js.</summary>
internal static class OrdGroupFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunctionBuilders<OrdGroupParseNode>("ordgroup", (group, style) =>
            BuildMathML.BuildExpressionRow(group.Body, style, group.Semisimple)
        );
}
