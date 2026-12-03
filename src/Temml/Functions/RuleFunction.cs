// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>\rule. Maps to src/functions/rule.js.</summary>
internal static class RuleFunction
{
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction<RuleParseNode>(
            "rule",
            ["\\rule"],
            new FunctionProps
            {
                NumArgs = 2,
                NumOptionalArgs = 1,
                AllowedInText = true,
                AllowedInMath = true,
                ArgTypes = [ArgType.Size, ArgType.Size, ArgType.Size],
            },
            (context, args, optArgs) =>
            {
                var shift = optArgs[0];
                var width = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[0]);
                var height = ParseNodeAsserts.AssertNodeType<SizeParseNode>(args[1]);
                return new RuleParseNode
                {
                    Mode = context.Parser.Mode,
                    Shift = shift is null
                        ? null
                        : ParseNodeAsserts.AssertNodeType<SizeParseNode>(shift).Value,
                    Width = width.Value,
                    Height = height.Value,
                };
            },
            MathMLBuilder
        );

    private static MathDomNode MathMLBuilder(RuleParseNode group, Style style)
    {
        var width = Units.CalculateSize(group.Width, style);
        var height = Units.CalculateSize(group.Height, style);
        var shift = group.Shift is null
            ? new Measurement(0, "em")
            : Units.CalculateSize(group.Shift, style);
        var color = string.IsNullOrEmpty(style.Color) ? "black" : style.GetColor();

        var rule = new MathNode("mspace");
        if (width.Number > 0 && height.Number > 0)
        {
            rule.SetAttribute("mathbackground", color);
        }

        rule.SetAttribute("width", width.ToString());
        rule.SetAttribute("height", height.ToString());
        if (shift.Number == 0)
        {
            return rule;
        }

        var wrapper = new MathNode("mpadded", [rule]);
        if (shift.Number >= 0)
        {
            wrapper.SetAttribute("height", "+" + shift);
        }
        else
        {
            wrapper.SetAttribute("height", shift.ToString());
            wrapper.SetAttribute("depth", "+" + JsNumber.ToString(-shift.Number) + shift.Unit);
        }

        wrapper.SetAttribute("voffset", shift.ToString());
        return wrapper;
    }
}
