// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>Maps to src/functions/char.js.</summary>
internal static class CharFunction
{
    // \@char is an internal function that takes a grouped decimal argument like
    // {123} and converts into symbol with code 123.  It is used by the *macro*
    // \char defined in macros.js.
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction(
            "textord",
            ["\\@char"],
            new FunctionProps { NumArgs = 1, AllowedInText = true },
            (context, args, optArgs) =>
            {
                var group = ParseNodeAsserts.AssertNodeType<OrdGroupParseNode>(args[0]).Body;
                var digits = new StringBuilder();
                foreach (var item in group)
                {
                    digits.Append(ParseNodeAsserts.AssertNodeType<TextOrdParseNode>(item).Text);
                }

                var number = digits.ToString();
                var code = ParseInt(number);
                if (double.IsNaN(code))
                {
                    throw new ParseError(
                        "\\@char has non-numeric argument " + number,
                        context.Token
                    );
                }

                return new TextOrdParseNode
                {
                    Mode = context.Parser.Mode,
                    Text = JsString.FromCodePoint(code),
                };
            }
        );

    // parseInt without a radix also reads a hexadecimal prefix.
    private static double ParseInt(string text)
    {
        var s = JsString.Trim(text);
        var start = s.Length > 0 && s[0] is '+' or '-' ? 1 : 0;
        var isHex = s.Length > start + 1 && s[start] == '0' && s[start + 1] is 'x' or 'X';
        return JsNumber.ParseInt(s, isHex ? 16 : 10);
    }
}
