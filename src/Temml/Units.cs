// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>A magnitude and a unit. Maps to upstream's { number, unit } size values, which are mutable.</summary>
internal sealed class Measurement(double number, string unit)
{
    internal double Number { get; set; } = number;

    internal string Unit { get; set; } = unit;

    /// <summary>Maps to number + unit.</summary>
    public override string ToString() => JsNumber.ToString(Number) + Unit;
}

/// <summary>Conversion between units. Maps to src/units.js.</summary>
internal static class Units
{
    // Convert to CSS (Postscript) points, not TeX points
    private static readonly Dictionary<string, double> PtPerUnit = new(StringComparer.Ordinal)
    {
        ["pt"] = 800.0 / 803, // TeX point
        ["pc"] = 12.0 * 800 / 803, // pica
        ["dd"] = 1238.0 / 1157 * 800 / 803, // didot
        ["cc"] = 14856.0 / 1157 * 800 / 803, // cicero (12 didot)
        ["nd"] = 685.0 / 642 * 800 / 803, // new didot
        ["nc"] = 1370.0 / 107 * 800 / 803, // new cicero (12 new didot)
        ["sp"] = 1.0 / 65536 * 800 / 803, // scaled point
        ["mm"] = 25.4 / 72,
        ["cm"] = 2.54 / 72,
        ["in"] = 1.0 / 72,
        ["px"] = 96.0 / 72,
    };

    private static readonly HashSet<string> ValidUnits = new(StringComparer.Ordinal)
    {
        "em",
        "ex",
        "mu",
        "pt",
        "mm",
        "cm",
        "in",
        "px",
        "bp",
        "pc",
        "dd",
        "cc",
        "nd",
        "nc",
        "sp",
    };

    internal static bool ValidUnit(string unit) => ValidUnits.Contains(unit);

    internal static bool ValidUnit(Measurement size) => ValidUnit(size.Unit);

    internal static double EmScale(int styleLevel)
    {
        var scriptLevel = Math.Max(styleLevel - 1, 0);
        return scriptLevel == 0 ? 1
            : scriptLevel == 1 ? 0.7
            : 0.5;
    }

    /// <summary>Converts a parsed size into a CSS value.</summary>
    internal static Measurement CalculateSize(Measurement sizeValue, Style style)
    {
        var number = sizeValue.Number;
        if (style.MaxSize[0] < 0 && number > 0)
        {
            return new Measurement(0, "em");
        }

        var unit = sizeValue.Unit;
        switch (unit)
        {
            case "mm":
            case "cm":
            case "in":
            case "px":
                return number * PtPerUnit[unit] > style.MaxSize[1]
                    ? new Measurement(style.MaxSize[1], "pt")
                    : new Measurement(number, unit); // absolute CSS units.
            case "em":
            case "ex":
                // In TeX, em and ex do not change size in \scriptstyle.
                if (unit == "ex")
                {
                    number *= 0.431;
                }

                number = Math.Min(number / EmScale(style.Level), style.MaxSize[0]);
                return new Measurement(Utils.Round(number), "em");
            case "bp":
                if (number > style.MaxSize[1])
                {
                    number = style.MaxSize[1];
                }

                return new Measurement(number, "pt"); // TeX bp is a CSS pt.
            case "pt":
            case "pc":
            case "dd":
            case "cc":
            case "nd":
            case "nc":
            case "sp":
                number = Math.Min(number * PtPerUnit[unit], style.MaxSize[1]);
                return new Measurement(Utils.Round(number), "pt");
            case "mu":
                number = Math.Min(number / 18, style.MaxSize[0]);
                return new Measurement(Utils.Round(number), "em");
            default:
                throw new ParseError("Invalid unit: '" + unit + "'");
        }
    }
}
