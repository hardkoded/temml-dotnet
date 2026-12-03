// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>TeX dimensions for textstyle, scriptstyle and scriptscriptstyle. Maps to metrics in src/constants.js.</summary>
internal static class Metrics
{
    internal static readonly double[] Quad = [1.0, 1.171, 1.472];

    internal static readonly double[] DefaultRuleThickness = [0.06, 0.074, 0.074];

    internal static readonly double[] DoubleRuleSep = [0.3, 0.3, 0.3];

    internal static readonly double[] ArrayRuleWidth = [0.06, 0.06, 0.04];
}

/// <summary>Math style, which is not quite the same as script level. Maps to StyleLevel in src/constants.js.</summary>
internal static class StyleLevel
{
    internal const int Display = 0;

    internal const int Text = 1;

    internal const int Script = 2;

    internal const int ScriptScript = 3;
}
