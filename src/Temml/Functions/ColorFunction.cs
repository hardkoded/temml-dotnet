// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Maps to src/functions/color.js.</summary>
internal static class ColorFunction
{
    private static readonly Regex HtmlRegEx = JsRegex.Create(
        @"^(#[a-fA-F0-9]{3}|#?[a-fA-F0-9]{6})\z"
    );

    private static readonly Regex HtmlOrNameRegEx = JsRegex.Create(
        @"^(#[a-fA-F0-9]{3}|#?[a-fA-F0-9]{6}|[a-zA-Z]+)\z"
    );

    private static readonly Regex RgbIntegerRegEx = JsRegex.Create(
        @"^ *[0-9]{1,3} *(?:, *[0-9]{1,3} *){2}\z"
    );

    private static readonly Regex RgbDecimalRegEx = JsRegex.Create(
        @"^ *[10](?:\.[0-9]*)? *(?:, *[10](?:\.[0-9]*)? *){2}\z"
    );

    private static readonly Regex XColorHtmlRegEx = JsRegex.Create(@"^[a-fA-F0-9]{6}\z");

    // Colors from Tables 4.1 and 4.2 of the xcolor package. The last entries are what upstream's plain
    // object inherits, which a color name can reach.
    private static readonly Dictionary<string, string> XColors = new(StringComparer.Ordinal)
    {
        ["Apricot"] = "#ffb484",
        ["Aquamarine"] = "#08b4bc",
        ["Bittersweet"] = "#c84c14",
        ["blue"] = "#0000FF",
        ["Blue"] = "#303494",
        ["BlueGreen"] = "#08b4bc",
        ["BlueViolet"] = "#503c94",
        ["BrickRed"] = "#b8341c",
        ["brown"] = "#BF8040",
        ["Brown"] = "#802404",
        ["BurntOrange"] = "#f8941c",
        ["CadetBlue"] = "#78749c",
        ["CarnationPink"] = "#f884b4",
        ["Cerulean"] = "#08a4e4",
        ["CornflowerBlue"] = "#40ace4",
        ["cyan"] = "#00FFFF",
        ["Cyan"] = "#08acec",
        ["Dandelion"] = "#ffbc44",
        ["darkgray"] = "#404040",
        ["DarkOrchid"] = "#a8548c",
        ["Emerald"] = "#08ac9c",
        ["ForestGreen"] = "#089c54",
        ["Fuchsia"] = "#90348c",
        ["Goldenrod"] = "#ffdc44",
        ["gray"] = "#808080",
        ["Gray"] = "#98949c",
        ["green"] = "#00FF00",
        ["Green"] = "#08a44c",
        ["GreenYellow"] = "#e0e474",
        ["JungleGreen"] = "#08ac9c",
        ["Lavender"] = "#f89cc4",
        ["lightgray"] = "#c0c0c0",
        ["lime"] = "#BFFF00",
        ["LimeGreen"] = "#90c43c",
        ["magenta"] = "#FF00FF",
        ["Magenta"] = "#f0048c",
        ["Mahogany"] = "#b0341c",
        ["Maroon"] = "#b03434",
        ["Melon"] = "#f89c7c",
        ["MidnightBlue"] = "#086494",
        ["Mulberry"] = "#b03c94",
        ["NavyBlue"] = "#086cbc",
        ["olive"] = "#7F7F00",
        ["OliveGreen"] = "#407c34",
        ["orange"] = "#FF8000",
        ["Orange"] = "#f8843c",
        ["OrangeRed"] = "#f0145c",
        ["Orchid"] = "#b074ac",
        ["Peach"] = "#f8945c",
        ["Periwinkle"] = "#8074bc",
        ["PineGreen"] = "#088c74",
        ["pink"] = "#ff7f7f",
        ["Plum"] = "#98248c",
        ["ProcessBlue"] = "#08b4ec",
        ["purple"] = "#BF0040",
        ["Purple"] = "#a0449c",
        ["RawSienna"] = "#983c04",
        ["red"] = "#ff0000",
        ["Red"] = "#f01c24",
        ["RedOrange"] = "#f86434",
        ["RedViolet"] = "#a0246c",
        ["Rhodamine"] = "#f0549c",
        ["Royallue"] = "#0874bc",
        ["RoyalPurple"] = "#683c9c",
        ["RubineRed"] = "#f0047c",
        ["Salmon"] = "#f8948c",
        ["SeaGreen"] = "#30bc9c",
        ["Sepia"] = "#701404",
        ["SkyBlue"] = "#48c4dc",
        ["SpringGreen"] = "#c8dc64",
        ["Tan"] = "#e09c74",
        ["teal"] = "#007F7F",
        ["TealBlue"] = "#08acb4",
        ["Thistle"] = "#d884b4",
        ["Turquoise"] = "#08b4cc",
        ["violet"] = "#800080",
        ["Violet"] = "#60449c",
        ["VioletRed"] = "#f054a4",
        ["WildStrawberry"] = "#f0246c",
        ["yellow"] = "#FFFF00",
        ["Yellow"] = "#fff404",
        ["YellowGreen"] = "#98cc6c",
        ["YellowOrange"] = "#ffa41c",
        ["constructor"] = "function Object() { [native code] }",
        ["toString"] = "function toString() { [native code] }",
        ["toLocaleString"] = "function toLocaleString() { [native code] }",
        ["valueOf"] = "function valueOf() { [native code] }",
        ["hasOwnProperty"] = "function hasOwnProperty() { [native code] }",
        ["isPrototypeOf"] = "function isPrototypeOf() { [native code] }",
        ["propertyIsEnumerable"] = "function propertyIsEnumerable() { [native code] }",
    };

    /// <summary>Converts a color of the HTML, RGB or rgb model into a CSS color. Maps to colorFromSpec.</summary>
    internal static string ColorFromSpec(string model, string spec)
    {
        var color = string.Empty;
        if (model == "HTML")
        {
            if (!HtmlRegEx.IsMatch(spec))
            {
                throw new ParseError("Invalid HTML input.");
            }

            color = spec;
        }
        else if (model == "RGB")
        {
            if (!RgbIntegerRegEx.IsMatch(spec))
            {
                throw new ParseError("Invalid RGB input.");
            }

            foreach (var e in spec.Split(','))
            {
                color += ToHex(JsNumber.Parse(JsString.Trim(e)));
            }
        }
        else
        {
            if (!RgbDecimalRegEx.IsMatch(spec))
            {
                throw new ParseError("Invalid rbg input.");
            }

            foreach (var e in spec.Split(','))
            {
                var num = JsNumber.Parse(JsString.Trim(e));
                if (num > 1)
                {
                    throw new ParseError("Color rgb input must be < 1.");
                }

                color += ToHex(JsNumber.Parse(JsNumber.ToFixed(num * 255, 0)));
            }
        }

        if (JsString.CharAt(color, 0) != "#")
        {
            color = "#" + color;
        }

        return color;
    }

    /// <summary>Checks a color and resolves a color name. Maps to validateColor.</summary>
    internal static string ValidateColor(string color, Namespace macros, TemmlToken? token = null)
    {
        var macroName = "\\\\color@" + color; // from \defineColor.
        if (!HtmlOrNameRegEx.IsMatch(color))
        {
            throw new ParseError("Invalid color: '" + color + "'", token);
        }

        // We allow a 6-digit HTML color spec without a leading "#".
        // This follows the xcolor package's HTML color model.
        // Predefined color names are all missed by this RegEx pattern.
        if (XColorHtmlRegEx.IsMatch(color))
        {
            return "#" + color;
        }

        if (JsString.CharAt(color, 0) == "#")
        {
            return color;
        }

        if (macros.Has(macroName))
        {
            var expansion = macros.Get(macroName)?.Expansion;
            return expansion?.Tokens[0].Text
                ?? throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading '0')"
                );
        }

        return XColors.TryGetValue(color, out var named) ? named : color;
    }

    private static string ToHex(double num)
    {
        var str = Convert.ToString((long)num, 16);
        return str.Length == 1 ? "0" + str : str;
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // To be ported from src/functions/color.js.
    }
}
