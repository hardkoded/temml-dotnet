// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Where soft line breaks go. Maps to the wrap setting.</summary>
public enum TemmlWrap
{
    /// <summary>No soft line breaks.</summary>
    None,

    /// <summary>Break after each top-level binary or relational operator, as TeX does.</summary>
    Tex,

    /// <summary>Break before each top-level equals sign after the first.</summary>
    Equals,
}
