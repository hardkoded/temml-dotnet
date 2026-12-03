// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The parsing mode. Maps to the "math" and "text" mode strings.</summary>
public enum TemmlMode
{
    /// <summary>Math mode.</summary>
    Math,

    /// <summary>Text mode.</summary>
    Text,
}

internal static class TemmlModeExtensions
{
    /// <summary>The upstream spelling of the mode.</summary>
    internal static string ToJs(this TemmlMode mode) => mode == TemmlMode.Math ? "math" : "text";
}
