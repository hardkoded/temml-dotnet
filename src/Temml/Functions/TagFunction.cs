// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// Maps to src/functions/tag.js, which registers the "tag" type without a builder: the work is done in
/// BuildMathML, which takes the tag out of the tree and wraps the outer node.
/// </summary>
internal static class TagFunction
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        // There is nothing to register.
    }
}
