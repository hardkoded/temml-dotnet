// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>The input from an index on.</summary>
internal readonly record struct MhchemInput(string Source, int Start)
{
    internal bool IsEmpty => Start >= Source.Length;
}

/// <summary>Returns null, or the match and where the remainder starts.</summary>
internal delegate MhchemMatch? MhchemPattern(MhchemInput input);

/// <summary>
/// Matching patterns: either regexps or functions. Maps to mhchemParser.patterns in mhchem.js. A regex
/// starts with \G where upstream's starts with ^, since it is matched at an index of the whole input.
/// </summary>
internal static class MhchemPatterns
{
    private const string LowerGreekNames =
        "(?:alpha|beta|gamma|delta|epsilon|zeta|eta|theta|iota|kappa|lambda|mu|nu|xi|omicron|pi|rho|sigma|tau|upsilon|phi|chi|psi|omega)";

    private const string GreekNames =
        "(?:alpha|beta|gamma|delta|epsilon|zeta|eta|theta|iota|kappa|lambda|mu|nu|xi|omicron|pi|rho|sigma|tau|upsilon|phi|chi|psi|omega|Gamma|Delta|Theta|Lambda|Xi|Pi|Sigma|Upsilon|Phi|Psi|Omega)";

    private static readonly Regex ENumberRegex = JsRegex.Create(
        @"\G(\+\-|\+/\-|\+|\-|\\pm["
            + JsRegex.Space
            + @"]?)?([0-9]+(?:[,.][0-9]+)?|[0-9]*(?:\.[0-9]+))?(\((?:[0-9]+(?:[,.][0-9]+)?|[0-9]*(?:\.[0-9]+))\))?(?:([eE]|["
            + JsRegex.Space
            + @"]*(\*|x|\\times|\u00D7)["
            + JsRegex.Space
            + @"]*10\^)([+\-]?[0-9]+|\{[+\-]?[0-9]+\}))?"
    );

    private static readonly Regex NumberPowerRegex = JsRegex.Create(
        @"\G(\+\-|\+/\-|\+|\-|\\pm["
            + JsRegex.Space
            + @"]?)?([0-9]+(?:[,.][0-9]+)?|[0-9]*(?:\.[0-9]+)?)\^([+\-]?[0-9]+|\{[+\-]?[0-9]+\})"
    );

    private static readonly Regex AggregationOpenRegex = JsRegex.Create(@"\G\([a-z]{1,3}(?=[\),])");

    private static readonly Regex AggregationEndRegex = JsRegex.Create(
        @"\G(?:\z|[" + JsRegex.Space + @",;\)\]\}])"
    );

    private static readonly Regex CrystalSystemRegex = JsRegex.Create(
        @"\G(?:\((?:\\ca[" + JsRegex.Space + @"]?)?\$[amothc]\$\))"
    );

    private static readonly Regex CommandBraceRegex = JsRegex.Create(@"\G\\[a-zA-Z]+\{");

    private static readonly Regex OpenBraceAheadRegex = JsRegex.Create(@"\G(?=\{)");

    // e.g. 2, 0.5, 1/2, -2, n/2, +;  $a$ could be added later in parsing
    private static readonly Regex AmountRegex = JsRegex.Create(
        @"\G(?:(?:(?:\([+\-]?[0-9]+/[0-9]+\)|[+\-]?(?:[0-9]+|\$[a-z]\$|[a-z])/[0-9]+|[+\-]?[0-9]+[.,][0-9]+|[+\-]?\.[0-9]+|[+\-]?[0-9]+)(?:[a-z](?=["
            + JsRegex.Space
            + @"]*[A-Z]))?)|[+\-]?[a-z](?=["
            + JsRegex.Space
            + @"]*[A-Z])|\+(?!["
            + JsRegex.Space
            + @"]))"
    );

    // e.g. $2n-1$, $-$
    private static readonly Regex AmountMathRegex = JsRegex.Create(
        @"\A\$(?:\(?[+\-]?(?:[0-9]*[a-z]?[+\-])?[0-9]*[a-z](?:[+\-][0-9]*[a-z]?)?\)?|\+|-)\$\z"
    );

    private static readonly Regex AggregationOnlyRegex = JsRegex.Create(@"\G\([a-z]+\)\z");

    private static readonly Regex FormulaRegex = JsRegex.Create(
        @"\G(?:[a-z]|(?:[0-9 +\-,.()]+[a-z])+[0-9 +\-,.()]*|(?:[a-z][0-9 +\-,.()]+)+[a-z]?)\z"
    );

    // Declared after the regexes it uses.
    private static readonly Dictionary<string, MhchemPattern> Patterns = CreatePatterns();

    /// <summary>Matches the pattern called name. Maps to match_.</summary>
    internal static MhchemMatch? Match(string name, MhchemInput input) =>
        Patterns.TryGetValue(name, out var pattern)
            ? pattern(input)
            : throw MhchemParser.Bug("MhchemBugP", "mhchem bug P. Please report. (" + name + ")");

    /// <summary>Matches the pattern called name against a whole string.</summary>
    internal static MhchemMatch? Match(string name, string input) =>
        Match(name, new MhchemInput(input, 0));

    private static Dictionary<string, MhchemPattern> CreatePatterns() =>
        new(StringComparer.Ordinal)
        {
            // property names must not look like integers ("2") for correct property traversal order, later on
            ["empty"] = Pattern(@"\G\z"),
            ["else"] = Pattern(@"\G[^\n\r\u2028\u2029]"),
            ["else2"] = Pattern(@"\G[^\n\r\u2028\u2029]"),
            ["space"] = Pattern(@"\G[" + JsRegex.Space + @"]"),
            ["space A"] = Pattern(@"\G[" + JsRegex.Space + @"](?=[A-Z\\$])"),
            ["space$"] = Pattern(@"\G[" + JsRegex.Space + @"]\z"),
            ["a-z"] = Pattern(@"\G[a-z]"),
            ["x"] = Pattern(@"\Gx"),
            ["x$"] = Pattern(@"\Gx\z"),
            ["i$"] = Pattern(@"\Gi\z"),
            ["letters"] = Pattern(
                @"\G(?:[a-zA-Z\u03B1-\u03C9\u0391-\u03A9?@]|(?:\\"
                    + GreekNames
                    + @"(?:["
                    + JsRegex.Space
                    + @"]+|\{\}|(?![a-zA-Z]))))+"
            ),
            [@"\greek"] = Pattern(
                @"\G\\" + GreekNames + @"(?:[" + JsRegex.Space + @"]+|\{\}|(?![a-zA-Z]))"
            ),
            ["one lowercase latin letter $"] = Pattern(@"\G(?:([a-z])(?:\z|[^a-zA-Z]))\z"),
            ["$one lowercase latin letter$ $"] = Pattern(@"\G\$(?:([a-z])(?:\z|[^a-zA-Z]))\$\z"),
            ["one lowercase greek letter $"] = Pattern(
                @"\G(?:\$?[\u03B1-\u03C9]\$?|\$?\\"
                    + LowerGreekNames
                    + @"["
                    + JsRegex.Space
                    + @"]*\$?)(?:["
                    + JsRegex.Space
                    + @"]+|\{\}|(?![a-zA-Z]))\z"
            ),
            ["digits"] = Pattern(@"\G[0-9]+"),
            ["-9.,9"] = Pattern(@"\G[+\-]?(?:[0-9]+(?:[,.][0-9]+)?|[0-9]*(?:\.[0-9]+))"),
            ["-9.,9 no missing 0"] = Pattern(@"\G[+\-]?[0-9]+(?:[.,][0-9]+)?"),
            ["(-)(9.,9)(e)(99)"] = input => Captures(ENumberRegex, input),
            ["(-)(9)^(-9)"] = input => Captures(NumberPowerRegex, input),
            ["state of aggregation $"] = StateOfAggregation,
            ["_{(state of aggregation)}$"] = Pattern(@"\G_\{(\([a-z]{1,3}\))\}"),
            ["{[("] = Pattern(@"\G(?:\\\{|\[|\()"),
            [")]}"] = Pattern(@"\G(?:\)|\]|\\\})"),
            [", "] = Pattern(@"\G[,;][" + JsRegex.Space + @"]*"),
            [","] = Pattern(@"\G[,;]"),
            ["."] = Pattern(@"\G[.]"),
            [". "] = Pattern(@"\G([.\u22C5\u00B7\u2022])[" + JsRegex.Space + @"]*"),
            ["..."] = Pattern(@"\G\.\.\.(?=\z|[^.])"),
            ["* "] = Pattern(@"\G([*])[" + JsRegex.Space + @"]*"),
            ["^{(...)}"] = input => FindObserveGroups(input, "^{", "", "", "}"),
            ["^($...$)"] = input => FindObserveGroups(input, "^", "$", "$", ""),
            ["^a"] = Pattern(@"\G\^([0-9]+|[^\\_])"),
            [@"^\x{}{}"] = input =>
                FindObserveGroups(
                    input,
                    "^",
                    CommandBraceRegex,
                    "}",
                    "",
                    "",
                    "{",
                    "}",
                    "",
                    combine: true
                ),
            [@"^\x{}"] = input => FindObserveGroups(input, "^", CommandBraceRegex, "}", ""),
            [@"^\x"] = Pattern(@"\G\^(\\[a-zA-Z]+)[" + JsRegex.Space + @"]*"),
            ["^(-1)"] = Pattern(@"\G\^(-?[0-9]+)"),
            ["'"] = Pattern(@"\G'"),
            ["_{(...)}"] = input => FindObserveGroups(input, "_{", "", "", "}"),
            ["_($...$)"] = input => FindObserveGroups(input, "_", "$", "$", ""),
            ["_9"] = Pattern(@"\G_([+\-]?[0-9]+|[^\\])"),
            [@"_\x{}{}"] = input =>
                FindObserveGroups(
                    input,
                    "_",
                    CommandBraceRegex,
                    "}",
                    "",
                    "",
                    "{",
                    "}",
                    "",
                    combine: true
                ),
            [@"_\x{}"] = input => FindObserveGroups(input, "_", CommandBraceRegex, "}", ""),
            [@"_\x"] = Pattern(@"\G_(\\[a-zA-Z]+)[" + JsRegex.Space + @"]*"),
            ["^_"] = Pattern(@"\G(?:\^(?=_)|_(?=\^)|[\^_]\z)"),
            ["{}"] = Pattern(@"\G\{\}"),
            ["{...}"] = input => FindObserveGroups(input, "", "{", "}", ""),
            ["{(...)}"] = input => FindObserveGroups(input, "{", "", "", "}"),
            ["$...$"] = input => FindObserveGroups(input, "", "$", "$", ""),
            ["${(...)}$"] = input => FindObserveGroups(input, "${", "", "", "}$"),
            ["$(...)$"] = input => FindObserveGroups(input, "$", "", "", "$"),
            ["=<>"] = Pattern(@"\G[=<>]"),
            ["#"] = Pattern(@"\G[#\u2261]"),
            ["+"] = Pattern(@"\G\+"),
            ["-$"] = Pattern(@"\G-(?=[" + JsRegex.Space + @"_},;\]/]|\z|\([a-z]+\))"),
            ["-9"] = Pattern(@"\G-(?=[0-9])"),
            ["- orbital overlap"] = Pattern(
                @"\G-(?=(?:[spd]|sp)(?:\z|[" + JsRegex.Space + @",;\)\]\}]))"
            ),
            ["-"] = Pattern(@"\G-"),
            ["pm-operator"] = Pattern(@"\G(?:\\pm|\$\\pm\$|\+-|\+/-)"),
            ["operator"] = Pattern(
                @"\G(?:\+|(?:[\-=<>]|<<|>>|\\approx|\$\\approx\$)(?=["
                    + JsRegex.Space
                    + @"]|\z|-?[0-9]))"
            ),
            ["arrowUpDown"] = Pattern(
                @"\G(?:v|\(v\)|\^|\(\^\))(?=\z|[" + JsRegex.Space + @",;\)\]\}])"
            ),
            [@"\bond{(...)}"] = input => FindObserveGroups(input, @"\bond{", "", "", "}"),
            ["->"] = Pattern(@"\G(?:<->|<-->|->|<-|<=>>|<<=>|<=>|[\u2192\u27F6\u21CC])"),
            ["CMT"] = Pattern(@"\G[CMT](?=\[)"),
            ["[(...)]"] = input => FindObserveGroups(input, "[", "", "", "]"),
            ["1st-level escape"] = Pattern(@"\G(&|\\\\|\\hline)[" + JsRegex.Space + @"]*"),
            [@"\,"] = Pattern(@"\G(?:\\[, ;:])"),
            [@"\x{}{}"] = input =>
                FindObserveGroups(
                    input,
                    "",
                    CommandBraceRegex,
                    "}",
                    "",
                    "",
                    "{",
                    "}",
                    "",
                    combine: true
                ),
            [@"\x{}"] = input => FindObserveGroups(input, "", CommandBraceRegex, "}", ""),
            [@"\ca"] = Pattern(@"\G\\ca(?:[" + JsRegex.Space + @"]+|(?![a-zA-Z]))"),
            [@"\x"] = Pattern(@"\G(?:\\[a-zA-Z]+[" + JsRegex.Space + @"]*|\\[_&{}%])"),
            ["orbital"] = Pattern(@"\G(?:[0-9]{1,2}[spdfgh]|[0-9]{0,2}sp)(?=\z|[^a-zA-Z])"),
            ["others"] = Pattern(@"\G[/~|]"),
            [@"\frac{(...)}"] = input =>
                FindObserveGroups(input, @"\frac{", "", "", "}", "{", "", "", "}"),
            [@"\overset{(...)}"] = input =>
                FindObserveGroups(input, @"\overset{", "", "", "}", "{", "", "", "}"),
            [@"\underset{(...)}"] = input =>
                FindObserveGroups(input, @"\underset{", "", "", "}", "{", "", "", "}"),
            [@"\underbrace{(...)}"] = input =>
                FindObserveGroups(input, @"\underbrace{", "", "", "}_", "{", "", "", "}"),
            [@"\color{(...)}0"] = input => FindObserveGroups(input, @"\color{", "", "", "}"),
            [@"\color{(...)}{(...)}1"] = input =>
                FindObserveGroups(input, @"\color{", "", "", "}", "{", "", "", "}"),
            [@"\color(...){(...)}2"] = input =>
                FindObserveGroups(
                    input,
                    @"\color",
                    @"\",
                    "",
                    OpenBraceAheadRegex,
                    "{",
                    "",
                    "",
                    "}"
                ),
            [@"\ce{(...)}"] = input => FindObserveGroups(input, @"\ce{", "", "", "}"),
            ["oxidation$"] = Pattern(
                @"\G(?:[+-][IVX]+|\\pm["
                    + JsRegex.Space
                    + @"]*0|\$\\pm\$["
                    + JsRegex.Space
                    + @"]*0)\z"
            ),
            ["d-oxidation$"] = Pattern(
                @"\G(?:[+-]?["
                    + JsRegex.Space
                    + @"]?[IVX]+|\\pm["
                    + JsRegex.Space
                    + @"]*0|\$\\pm\$["
                    + JsRegex.Space
                    + @"]*0)\z"
            ),
            ["roman numeral"] = Pattern(@"\G[IVX]+"),
            ["1/2$"] = Pattern(@"\G[+\-]?(?:[0-9]+|\$[a-z]\$|[a-z])/[0-9]+(?:\$[a-z]\$|[a-z])?\z"),
            ["amount"] = Amount,
            ["amount2"] = Amount,
            ["(KV letters),"] = Pattern(@"\G(?:[A-Z][a-z]{0,2}|i)(?=,)"),
            ["formula$"] = Formula,
            ["uprightEntities"] = Pattern(@"\G(?:pH|pOH|pC|pK|iPr|iBu)(?=\z|[^a-zA-Z])"),
            ["/"] = Pattern(@"\G[" + JsRegex.Space + @"]*(/)[" + JsRegex.Space + @"]*"),
            ["//"] = Pattern(@"\G[" + JsRegex.Space + @"]*(//)[" + JsRegex.Space + @"]*"),
            ["*"] = Pattern(@"\G[" + JsRegex.Space + @"]*[*.][" + JsRegex.Space + @"]*"),
        };

    private static MhchemPattern Pattern(string pattern)
    {
        var regex = JsRegex.Create(pattern);
        return input =>
        {
            var match = regex.Match(input.Source, input.Start);
            if (!match.Success)
            {
                return null;
            }

            // No pattern here has a second group.
            var first = match.Groups[1].Value;
            return new MhchemMatch(
                first.Length > 0 ? first : match.Value,
                match.Index + match.Length
            );
        };
    }

    private static MhchemMatch? Captures(Regex regex, MhchemInput input)
    {
        var match = regex.Match(input.Source, input.Start);
        if (!match.Success || match.Length == 0)
        {
            return null;
        }

        var parts = new string?[match.Groups.Count - 1];
        for (var i = 0; i < parts.Length; i++)
        {
            var group = match.Groups[i + 1];
            parts[i] = group.Success ? group.Value : null;
        }

        return new MhchemMatch(parts, match.Index + match.Length);
    }

    private static MhchemMatch? Whole(Regex regex, MhchemInput input)
    {
        var match = regex.Match(input.Source, input.Start);
        return match.Success ? new MhchemMatch(match.Value, match.Index + match.Length) : null;
    }

    // ... or crystal system
    private static MhchemMatch? StateOfAggregation(MhchemInput input)
    {
        // (aq), (aq,$\infty$), (aq, sat)
        var a = FindObserveGroups(input, "", AggregationOpenRegex, ")", "");
        if (a is { } found && AggregationEndRegex.Match(input.Source, found.End).Success)
        {
            return a; // AND end of 'phrase'
        }

        return Whole(CrystalSystemRegex, input); // OR crystal system ($o$) (\ca$c$)
    }

    // e.g. 2, 0.5, 1/2, -2, n/2, +
    private static MhchemMatch? Amount(MhchemInput input)
    {
        if (Whole(AmountRegex, input) is { } amount)
        {
            return amount;
        }

        if (FindObserveGroups(input, "", "$", "$", "") is { } a)
        {
            var match = AmountMathRegex.Match(a.Text!);
            if (match.Success)
            {
                return new MhchemMatch(match.Value, input.Start + match.Length);
            }
        }

        return null;
    }

    private static MhchemMatch? Formula(MhchemInput input) =>
        AggregationOnlyRegex.Match(input.Source, input.Start).Success
            ? null // state of aggregation = no formula
            : Whole(FormulaRegex, input);

    private static MhchemMatch? FindObserveGroups(
        MhchemInput input,
        string begExcl,
        Delimiter begIncl,
        Delimiter endIncl,
        Delimiter endExcl,
        string beg2Excl = "",
        Delimiter beg2Incl = default,
        Delimiter end2Incl = default,
        Delimiter end2Excl = default,
        bool combine = false
    )
    {
        var source = input.Source;
        var length = ((Delimiter)begExcl).Match(source, input.Start);
        if (length < 0)
        {
            return null;
        }

        var start = input.Start + length;
        length = begIncl.Match(source, start);
        if (length < 0)
        {
            return null;
        }

        if (FindEnd(source, start + length, endIncl.IsTruthy ? endIncl : endExcl) is not { } end)
        {
            return null;
        }

        var match1 = source.Substring(start, (endIncl.IsTruthy ? end.End : end.Begin) - start);
        if (!(beg2Excl.Length > 0 || beg2Incl.IsTruthy))
        {
            return new MhchemMatch(match1, end.End);
        }

        var rest = new MhchemInput(source, end.End);
        if (FindObserveGroups(rest, beg2Excl, beg2Incl, end2Incl, end2Excl) is not { } group2)
        {
            return null;
        }

        return combine
            ? new MhchemMatch(match1 + group2.Text, group2.End)
            : new MhchemMatch([match1, group2.Text], group2.End);
    }

    /// <summary>Finds the end of a group, skipping nested braces. Maps to _findObserveGroups.</summary>
    private static (int Begin, int End)? FindEnd(string input, int i, Delimiter endChars)
    {
        var braces = 0;
        while (i < input.Length)
        {
            var a = input[i];
            var length = endChars.Match(input, i);
            if (length >= 0 && braces == 0)
            {
                return (i, i + length);
            }
            else if (a == '{')
            {
                braces++;
            }
            else if (a == '}')
            {
                if (braces == 0)
                {
                    throw MhchemParser.Bug(
                        "ExtraCloseMissingOpen",
                        "Extra close brace or missing open brace"
                    );
                }

                braces--;
            }

            i++;
        }

        return null;
    }

    /// <summary>A string or a regex to look for. Maps to the string | RegExp arguments.</summary>
    private readonly struct Delimiter
    {
        private readonly string? _text;
        private readonly Regex? _regex;

        private Delimiter(string? text, Regex? regex)
        {
            _text = text;
            _regex = regex;
        }

        internal bool IsTruthy => _regex is not null || !string.IsNullOrEmpty(_text);

        public static implicit operator Delimiter(string text) => new(text, null);

        public static implicit operator Delimiter(Regex regex) => new(null, regex);

        /// <summary>The length of the match at the index, or -1. Maps to _match.</summary>
        internal int Match(string input, int index)
        {
            if (_regex is not null)
            {
                var match = _regex.Match(input, index);
                return match.Success ? match.Length : -1;
            }

            var text = _text ?? string.Empty;
            return
                input.Length - index >= text.Length
                && string.CompareOrdinal(input, index, text, 0, text.Length) == 0
                ? text.Length
                : -1;
        }
    }
}
