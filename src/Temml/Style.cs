// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// The style that the MathML builders carry around. Do not modify a style; call a With method. Maps to
/// src/Style.js.
/// </summary>
internal sealed class Style
{
    private static readonly int[] SubOrSupLevel = [2, 2, 3, 3];

    private DomPropertyMap? _asDomStyle;

    private double _fontSize = 1.0;

    internal Style(int level, double[] maxSize, bool strict = false)
    {
        Level = level;
        MaxSize = maxSize;
        Strict = strict;
    }

    /// <summary>0 to 3: displaystyle, textstyle, scriptstyle and scriptscriptstyle.</summary>
    internal int Level { get; private set; }

    internal string? Color { get; private set; }

    internal string Font { get; private set; } = string.Empty;

    internal string FontFamily { get; private set; } = string.Empty;

    internal double FontSize
    {
        get => _fontSize;
        private set => _fontSize = value == 0 || double.IsNaN(value) ? 1.0 : value;
    }

    internal string FontWeight { get; private set; } = string.Empty;

    internal string FontShape { get; private set; } = string.Empty;

    /// <summary>The em and point limits.</summary>
    internal double[] MaxSize { get; }

    /// <summary>True when the strict option is set.</summary>
    internal bool Strict { get; }

    internal Style WithLevel(int n) => Extend(style => style.Level = n);

    internal Style IncrementLevel() => WithLevel(Math.Min(Level + 1, 3));

    internal Style InSubOrSup() => WithLevel(SubOrSupLevel[Level]);

    internal Style WithColor(string? color) => Extend(style => style.Color = color);

    internal Style WithFont(string? font) => Extend(style => style.Font = font ?? string.Empty);

    internal Style WithTextFontFamily(string? fontFamily) =>
        Extend(style =>
        {
            style.FontFamily = fontFamily ?? string.Empty;
            style.Font = string.Empty;
        });

    internal Style WithFontSize(double num) => Extend(style => style.FontSize = num);

    internal Style WithTextFontWeight(string? fontWeight) =>
        Extend(style =>
        {
            style.FontWeight = fontWeight ?? string.Empty;
            style.Font = string.Empty;
        });

    internal Style WithTextFontShape(string? fontShape) =>
        Extend(style =>
        {
            style.FontShape = fontShape ?? string.Empty;
            style.Font = string.Empty;
        });

    internal string? GetColor() => Color;

    /// <summary>
    /// Upstream sometimes passes a Style object where a node expects a style map (the empty cells of an
    /// array). The properties are then printed, and writes to the map are shared by every node that got the
    /// same Style object. This returns that one shared map.
    /// </summary>
    internal DomPropertyMap AsDomStyle() =>
        _asDomStyle ??= new DomPropertyMap
        {
            ["level"] = JsNumber.ToString(Level),
            ["color"] = Color,
            ["font"] = Font,
            ["fontFamily"] = FontFamily,
            ["fontSize"] = JsNumber.ToString(FontSize),
            ["fontWeight"] = FontWeight,
            ["fontShape"] = FontShape,
            ["maxSize"] = string.Join(",", MaxSize.Select(JsNumber.ToString)),
            ["strict"] = Strict ? "true" : "false",
        };

    private Style Extend(Action<Style> extension)
    {
        var style = new Style(Level, MaxSize, Strict)
        {
            Color = Color,
            Font = Font,
            FontFamily = FontFamily,
            FontSize = FontSize,
            FontWeight = FontWeight,
            FontShape = FontShape,
        };
        extension(style);
        return style;
    }
}
