// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;
using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// The actions and the definitions of the state machines. Maps to mhchemParser.actions,
/// mhchemParser.createTransitions and mhchemParser.stateMachines in mhchem.js.
/// </summary>
internal static partial class MhchemParser
{
    private static readonly Regex FractionRegex = JsRegex.Create(
        @"\A([0-9]+|\$[a-z]\$|[a-z])/([0-9]+)(\$[a-z]\$|[a-z])?\z"
    );

    private static readonly Regex DigitsOnlyRegex = JsRegex.Create(@"\A[0-9]+\z");

    private static readonly Regex DegreeCelsiusRegex = JsRegex.Create(@"\u00B0C|\^oC|\^\{o}C");

    private static readonly Regex DegreeFahrenheitRegex = JsRegex.Create(@"\u00B0F|\^oF|\^\{o}F");

    /// <summary>Generic state machine actions. Maps to mhchemParser.actions.</summary>
    private static readonly Dictionary<string, MhchemAction> Actions = new(StringComparer.Ordinal)
    {
        ["a="] = (buffer, m, _, _) => buffer.A = MhchemBuffer.Append(buffer.A, m.Text),
        ["b="] = (buffer, m, _, _) => buffer.B = MhchemBuffer.Append(buffer.B, m.Text),
        ["p="] = (buffer, m, _, _) => buffer.P = MhchemBuffer.Append(buffer.P, m.Text),
        ["o="] = (buffer, m, _, _) => AppendO(buffer, m),
        ["q="] = (buffer, m, _, _) => buffer.Q = MhchemBuffer.Append(buffer.Q, m.Text),
        ["d="] = (buffer, m, _, _) => AppendD(buffer, m),
        ["rm="] = (buffer, m, _, _) => buffer.Rm = MhchemBuffer.Append(buffer.Rm, m.Text),
        ["text="] = (buffer, m, _, _) => buffer.Text = MhchemBuffer.Append(buffer.Text, m.Text),
        ["insert"] = (_, _, a, output) => output.Add(MhchemOutput.Of(a.Option!)),
        ["insert+p1"] = (_, m, a, output) => output.Add(MhchemOutput.Of(a.Option!, m.Text)),
        ["insert+p1+p2"] = (_, m, a, output) =>
            output.Add(MhchemOutput.Of(a.Option!, m.Parts![0], m.Parts![1])),
        ["copy"] = (_, m, _, output) =>
        {
            if (!string.IsNullOrEmpty(m.Text))
            {
                output.Add(MhchemOutput.String(m.Text!));
            }
        },
        ["rm"] = (_, m, _, output) => output.Add(MhchemOutput.Of("rm", m.Text ?? string.Empty)),
        ["text"] = (buffer, m, _, output) => output.AddRange(Inner(buffer, m.Text, "text")),
        ["{text}"] = (buffer, m, _, output) =>
        {
            output.Add(MhchemOutput.String("{"));
            output.AddRange(Inner(buffer, m.Text, "text"));
            output.Add(MhchemOutput.String("}"));
        },
        ["tex-math"] = (buffer, m, _, output) => output.AddRange(Inner(buffer, m.Text, "tex-math")),
        ["tex-math tight"] = (buffer, m, _, output) =>
            output.AddRange(Inner(buffer, m.Text, "tex-math tight")),
        ["bond"] = (_, m, a, output) => Bond(m, a.Option, output),
        // As upstream, the color is the first character of the match.
        ["color0-output"] = (_, m, _, output) =>
            output.Add(
                MhchemOutput.Of(
                    "color0",
                    string.IsNullOrEmpty(m.Text) ? "undefined" : m.Text!.Substring(0, 1)
                )
            ),
        ["ce"] = (buffer, m, _, output) => output.AddRange(Inner(buffer, m.Text, "ce")),
        ["1/2"] = (_, m, _, output) => Half(m.Text!, output),
        ["9,9"] = (buffer, m, _, output) => output.AddRange(Inner(buffer, m.Text, "9,9")),
    };

    // Declared after the fields that building the machines uses.
    private static readonly Dictionary<string, MhchemStateMachine> StateMachines =
        CreateStateMachines();

    private static MhchemStateMachine CreateCeMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                (
                    "else",
                    [("0|1|2", new("beginsWithBond=false") { Revisit = true, ToContinue = true })]
                ),
                ("oxidation$", [("0", new("oxidation-output"))]),
                (
                    "CMT",
                    [
                        ("r", new("rdt=") { NextState = "rt" }),
                        ("rd", new("rqt=") { NextState = "rdt" }),
                    ]
                ),
                (
                    "arrowUpDown",
                    [("0|1|2|as", new("sb=false", "output", "operator") { NextState = "1" })]
                ),
                ("uprightEntities", [("0|1|2", new("o=", "output") { NextState = "1" })]),
                ("orbital", [("0|1|2|3", new("o=") { NextState = "o" })]),
                (
                    "->",
                    [
                        ("0|1|2|3", new("r=") { NextState = "r" }),
                        ("a|as", new("output", "r=") { NextState = "r" }),
                        ("*", new("output", "r=") { NextState = "r" }),
                    ]
                ),
                (
                    "+",
                    [
                        ("3", new("sb=false", "output", "operator") { NextState = "0" }),
                        ("o", new("d= kv") { NextState = "d" }),
                        ("d|D", new("d=") { NextState = "d" }),
                        ("q", new("d=") { NextState = "qd" }),
                        ("qd|qD", new("d=") { NextState = "qd" }),
                        ("dq", new("output", "d=") { NextState = "d" }),
                    ]
                ),
                ("amount", [("0|2", new("a=") { NextState = "a" })]),
                (
                    "pm-operator",
                    [
                        (
                            "0|1|2|a|as",
                            new("sb=false", "output", OperatorOf("\\pm")) { NextState = "0" }
                        ),
                    ]
                ),
                (
                    "operator",
                    [("0|1|2|a|as", new("sb=false", "output", "operator") { NextState = "0" })]
                ),
                (
                    "-$",
                    [
                        ("o|q", new("charge or bond", "output") { NextState = "qd" }),
                        ("d", new("d=") { NextState = "d" }),
                        ("D", new("output", BondOf("-")) { NextState = "3" }),
                        ("q", new("d=") { NextState = "qd" }),
                        ("qd", new("d=") { NextState = "qd" }),
                        ("qD|dq", new("output", BondOf("-")) { NextState = "3" }),
                    ]
                ),
                ("-9", [("3|o", new("output", Insert("hyphen")) { NextState = "3" })]),
                (
                    "- orbital overlap",
                    [
                        ("o", new("output", Insert("hyphen")) { NextState = "2" }),
                        ("d", new("output", Insert("hyphen")) { NextState = "2" }),
                    ]
                ),
                (
                    "-",
                    [
                        ("3", new(BondOf("-"))),
                        (
                            "0|1|2",
                            new(Output(1), "beginsWithBond=true", BondOf("-")) { NextState = "3" }
                        ),
                        ("a", new("output", Insert("hyphen")) { NextState = "2" }),
                        ("as", new(Output(2), BondOf("-")) { NextState = "3" }),
                        ("b", new("b=")),
                        ("o", new(AfterOD(false)) { NextState = "2" }),
                        ("q", new(AfterOD(false)) { NextState = "2" }),
                        ("d|qd|dq", new(AfterOD(true)) { NextState = "2" }),
                        ("D|qD|p", new("output", BondOf("-")) { NextState = "3" }),
                    ]
                ),
                ("amount2", [("1|3", new("a=") { NextState = "a" })]),
                (
                    "letters",
                    [
                        ("0|1|2|3|a|as|b|p|bp|o", new("o=") { NextState = "o" }),
                        ("q|dq", new("output", "o=") { NextState = "o" }),
                        ("d|D|qd|qD", new("o after d") { NextState = "o" }),
                    ]
                ),
                (
                    "digits",
                    [
                        ("o", new("q=") { NextState = "q" }),
                        ("d|D", new("q=") { NextState = "dq" }),
                        ("q", new("output", "o=") { NextState = "o" }),
                        ("a", new("o=") { NextState = "o" }),
                    ]
                ),
                ("space A", [("b|p|bp", new())]),
                (
                    "space",
                    [
                        ("0", new("sb=false")),
                        ("a", new() { NextState = "as" }),
                        ("1|2", new("sb=true")),
                        ("r|rt|rd|rdt|rdq", new("output") { NextState = "0" }),
                        ("*", new("output", "sb=true") { NextState = "1" }),
                    ]
                ),
                (
                    "1st-level escape",
                    [
                        ("1|2", new("output", InsertP1("1st-level escape"))),
                        ("*", new("output", InsertP1("1st-level escape")) { NextState = "0" }),
                    ]
                ),
                (
                    "[(...)]",
                    [
                        ("r|rt", new("rd=") { NextState = "rd" }),
                        ("rd|rdt", new("rq=") { NextState = "rdq" }),
                    ]
                ),
                (
                    "...",
                    [
                        ("o|d|D|dq|qd|qD", new("output", BondOf("...")) { NextState = "3" }),
                        ("*", new(Output(1), Insert("ellipsis")) { NextState = "1" }),
                    ]
                ),
                (". |* ", [("*", new("output", Insert("addition compound")) { NextState = "1" })]),
                (
                    "state of aggregation $",
                    [("*", new("output", "state of aggregation") { NextState = "1" })]
                ),
                (
                    "{[(",
                    [
                        ("a|as|o", new("o=", "output", "parenthesisLevel++") { NextState = "2" }),
                        ("0|1|2|3", new("o=", "output", "parenthesisLevel++") { NextState = "2" }),
                        (
                            "*",
                            new("output", "o=", "output", "parenthesisLevel++") { NextState = "2" }
                        ),
                    ]
                ),
                (
                    ")]}",
                    [
                        ("0|1|2|3|b|p|bp|o", new("o=", "parenthesisLevel--") { NextState = "o" }),
                        (
                            "a|as|d|D|q|qd|qD|dq",
                            new("output", "o=", "parenthesisLevel--") { NextState = "o" }
                        ),
                    ]
                ),
                (", ", [("*", new("output", "comma") { NextState = "0" })]),
                ("^_", [("*", new())]),
                (
                    "^{(...)}|^($...$)",
                    [
                        ("0|1|2|as", new("b=") { NextState = "b" }),
                        ("p", new("b=") { NextState = "bp" }),
                        ("3|o", new("d= kv") { NextState = "D" }),
                        ("q", new("d=") { NextState = "qD" }),
                        ("d|D|qd|qD|dq", new("output", "d=") { NextState = "D" }),
                    ]
                ),
                (
                    "^a|^\\x{}{}|^\\x{}|^\\x|'",
                    [
                        ("0|1|2|as", new("b=") { NextState = "b" }),
                        ("p", new("b=") { NextState = "bp" }),
                        ("3|o", new("d= kv") { NextState = "d" }),
                        ("q", new("d=") { NextState = "qd" }),
                        ("d|qd|D|qD", new("d=")),
                        ("dq", new("output", "d=") { NextState = "d" }),
                    ]
                ),
                (
                    "_{(state of aggregation)}$",
                    [("d|D|q|qd|qD|dq", new("output", "q=") { NextState = "q" })]
                ),
                (
                    "_{(...)}|_($...$)|_9|_\\x{}{}|_\\x{}|_\\x",
                    [
                        ("0|1|2|as", new("p=") { NextState = "p" }),
                        ("b", new("p=") { NextState = "bp" }),
                        ("3|o", new("q=") { NextState = "q" }),
                        ("d|D", new("q=") { NextState = "dq" }),
                        ("q|qd|qD|dq", new("output", "q=") { NextState = "q" }),
                    ]
                ),
                (
                    "=<>",
                    [("0|1|2|3|a|as|o|q|d|D|qd|qD|dq", new(Output(2), "bond") { NextState = "3" })]
                ),
                ("#", [("0|1|2|3|a|as|o", new(Output(2), BondOf("#")) { NextState = "3" })]),
                ("{}", [("*", new(Output(1)) { NextState = "1" })]),
                (
                    "{...}",
                    [
                        ("0|1|2|3|a|as|b|p|bp", new("o=") { NextState = "o" }),
                        ("o|d|D|q|qd|qD|dq", new("output", "o=") { NextState = "o" }),
                    ]
                ),
                (
                    "$...$",
                    [
                        ("a", new("a=")),
                        ("0|1|2|3|as|b|p|bp|o", new("o=") { NextState = "o" }),
                        ("as|o", new("o=")),
                        ("q|d|D|qd|qD|dq", new("output", "o=") { NextState = "o" }),
                    ]
                ),
                ("\\bond{(...)}", [("*", new(Output(2), "bond") { NextState = "3" })]),
                ("\\frac{(...)}", [("*", new(Output(1), "frac-output") { NextState = "3" })]),
                ("\\overset{(...)}", [("*", new(Output(2), "overset-output") { NextState = "3" })]),
                (
                    "\\underset{(...)}",
                    [("*", new(Output(2), "underset-output") { NextState = "3" })]
                ),
                (
                    "\\underbrace{(...)}",
                    [("*", new(Output(2), "underbrace-output") { NextState = "3" })]
                ),
                (
                    "\\color{(...)}{(...)}1|\\color(...){(...)}2",
                    [("*", new(Output(2), "color-output") { NextState = "3" })]
                ),
                ("\\color{(...)}0", [("*", new(Output(2), "color0-output"))]),
                ("\\ce{(...)}", [("*", new(Output(2), "ce") { NextState = "3" })]),
                ("\\,", [("*", new(Output(1), "copy") { NextState = "1" })]),
                (
                    "\\x{}{}|\\x{}|\\x",
                    [
                        ("0|1|2|3|a|as|b|p|bp|o|c0", new("o=", "output") { NextState = "3" }),
                        ("*", new("output", "o=", "output") { NextState = "3" }),
                    ]
                ),
                ("others", [("*", new(Output(1), "copy") { NextState = "3" })]),
                (
                    "else2",
                    [
                        ("a", new("a to o") { NextState = "o", Revisit = true }),
                        ("as", new("output", "sb=true") { NextState = "1", Revisit = true }),
                        ("r|rt|rd|rdt|rdq", new("output") { NextState = "0", Revisit = true }),
                        ("*", new("output", "copy") { NextState = "3" }),
                    ]
                )
            ),
            ("o after d", (buffer, m, a, output) =>
            {
                if (DigitsOnlyRegex.IsMatch(Value(buffer.D)))
                {
                    var tmp = buffer.D;
                    buffer.D = null;
                    CeOutput(buffer, 0, output);
                    buffer.B = tmp;
                }
                else
                {
                    CeOutput(buffer, 0, output);
                }

                AppendO(buffer, m);
            }),
            ("d= kv", (buffer, m, _, _) =>
            {
                buffer.D = new StringBuilder(m.Text);
                buffer.DType = "kv";
            }),
            ("charge or bond", (buffer, m, _, output) =>
            {
                if (buffer.BeginsWithBond)
                {
                    CeOutput(buffer, 0, output);
                    Bond(m, "-", output);
                }
                else
                {
                    buffer.D = new StringBuilder(m.Text);
                }
            }),
            ("- after o/d", (buffer, m, a, output) =>
                AfterElementOrCharge(buffer, m, a.IsAfterD, output)
            ),
            ("a to o", (buffer, _, _, _) =>
            {
                buffer.O = buffer.A;
                buffer.A = null;
            }),
            ("sb=true", (buffer, _, _, _) => buffer.Sb = true),
            ("sb=false", (buffer, _, _, _) => buffer.Sb = false),
            ("beginsWithBond=true", (buffer, _, _, _) => buffer.BeginsWithBond = true),
            ("beginsWithBond=false", (buffer, _, _, _) => buffer.BeginsWithBond = false),
            ("parenthesisLevel++", (buffer, _, _, _) => buffer.ParenthesisLevel++),
            ("parenthesisLevel--", (buffer, _, _, _) => buffer.ParenthesisLevel--),
            ("state of aggregation", (buffer, m, _, output) =>
                output.Add(Wrapped("state of aggregation", Inner(buffer, m.Text, "o")))
            ),
            ("comma", (buffer, m, _, output) =>
            {
                var a = TrimEndSpace(m.Text!);
                var withSpace = a.Length != m.Text!.Length;
                output.Add(
                    MhchemOutput.Of(
                        withSpace && buffer.ParenthesisLevel == 0
                            ? "comma enumeration L"
                            : "comma enumeration M",
                        a
                    )
                );
            }),
            ("output", (buffer, _, a, output) => CeOutput(buffer, a.EntityFollows, output)),
            ("oxidation-output", (buffer, m, _, output) =>
            {
                output.Add(MhchemOutput.String("{"));
                output.AddRange(Inner(buffer, m.Text, "oxidation"));
                output.Add(MhchemOutput.String("}"));
            }),
            ("frac-output", (buffer, m, _, output) => Pair("frac-ce", buffer, m, output)),
            ("overset-output", (buffer, m, _, output) => Pair("overset", buffer, m, output)),
            ("underset-output", (buffer, m, _, output) => Pair("underset", buffer, m, output)),
            ("underbrace-output", (buffer, m, _, output) => Pair("underbrace", buffer, m, output)),
            ("color-output", (buffer, m, _, output) => Color(buffer, m, "ce", output)),
            ("r=", (buffer, m, _, _) => buffer.R = m.Text),
            ("rdt=", (buffer, m, _, _) => buffer.Rdt = m.Text),
            ("rd=", (buffer, m, _, _) => buffer.Rd = m.Text),
            ("rqt=", (buffer, m, _, _) => buffer.Rqt = m.Text),
            ("rq=", (buffer, m, _, _) => buffer.Rq = m.Text),
            ("operator", (_, m, a, output) => Operator(m, a, output))
        );

    private static MhchemStateMachine CreateAMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                ("1/2$", [("0", new("1/2"))]),
                ("else", [("0", new() { NextState = "1", Revisit = true })]),
                ("$(...)$", [("*", new("tex-math tight") { NextState = "1" })]),
                (",", [("*", new(Insert("commaDecimal")))]),
                ("else2", [("*", new("copy"))])
            )
        );

    private static MhchemStateMachine CreateOMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                ("1/2$", [("0", new("1/2"))]),
                ("else", [("0", new() { NextState = "1", Revisit = true })]),
                ("letters", [("*", new("rm"))]),
                ("\\ca", [("*", new(Insert("circa")))]),
                ("\\x{}{}|\\x{}|\\x", [("*", new("copy"))]),
                ("${(...)}$|$(...)$", [("*", new("tex-math"))]),
                ("{(...)}", [("*", new("{text}"))]),
                ("else2", [("*", new("copy"))])
            )
        );

    private static MhchemStateMachine CreateTextMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                ("{...}", [("*", new("text="))]),
                ("${(...)}$|$(...)$", [("*", new("tex-math"))]),
                ("\\greek", [("*", new("output", "rm"))]),
                ("\\,|\\x{}{}|\\x{}|\\x", [("*", new("output", "copy"))]),
                ("else", [("*", new("text="))])
            ),
            ("output", (buffer, _, _, output) =>
            {
                if (MhchemBuffer.IsTruthy(buffer.Text))
                {
                    output.Add(MhchemOutput.Of("text", buffer.Text!.ToString()));
                    buffer.Clear();
                }
            })
        );

    private static MhchemStateMachine CreatePqMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                ("state of aggregation $", [("*", new("state of aggregation"))]),
                ("i$", [("0", new() { NextState = "!f", Revisit = true })]),
                ("(KV letters),", [("0", new("rm") { NextState = "0" })]),
                ("formula$", [("0", new() { NextState = "f", Revisit = true })]),
                ("1/2$", [("0", new("1/2"))]),
                ("else", [("0", new() { NextState = "!f", Revisit = true })]),
                ("${(...)}$|$(...)$", [("*", new("tex-math"))]),
                ("{(...)}", [("*", new("text"))]),
                ("a-z", [("f", new("tex-math"))]),
                ("letters", [("*", new("rm"))]),
                ("-9.,9", [("*", new("9,9"))]),
                (",", [("*", new(InsertP1("comma enumeration S")))]),
                ("\\color{(...)}{(...)}1|\\color(...){(...)}2", [("*", new("color-output"))]),
                ("\\color{(...)}0", [("*", new("color0-output"))]),
                ("\\ce{(...)}", [("*", new("ce"))]),
                ("\\,|\\x{}{}|\\x{}|\\x", [("*", new("copy"))]),
                ("else2", [("*", new("copy"))])
            ),
            ("state of aggregation", (buffer, m, _, output) =>
                output.Add(Wrapped("state of aggregation subscript", Inner(buffer, m.Text, "o")))
            ),
            ("color-output", (buffer, m, _, output) => Color(buffer, m, "pq", output))
        );

    private static MhchemStateMachine CreateBdMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                ("x$", [("0", new() { NextState = "!f", Revisit = true })]),
                ("formula$", [("0", new() { NextState = "f", Revisit = true })]),
                ("else", [("0", new() { NextState = "!f", Revisit = true })]),
                ("-9.,9 no missing 0", [("*", new("9,9"))]),
                (".", [("*", new(Insert("electron dot")))]),
                ("a-z", [("f", new("tex-math"))]),
                ("x", [("*", new(Insert("KV x")))]),
                ("letters", [("*", new("rm"))]),
                ("'", [("*", new(Insert("prime")))]),
                ("${(...)}$|$(...)$", [("*", new("tex-math"))]),
                ("{(...)}", [("*", new("text"))]),
                ("\\color{(...)}{(...)}1|\\color(...){(...)}2", [("*", new("color-output"))]),
                ("\\color{(...)}0", [("*", new("color0-output"))]),
                ("\\ce{(...)}", [("*", new("ce"))]),
                ("\\,|\\x{}{}|\\x{}|\\x", [("*", new("copy"))]),
                ("else2", [("*", new("copy"))])
            ),
            ("color-output", (buffer, m, _, output) => Color(buffer, m, "bd", output))
        );

    private static MhchemStateMachine CreateOxidationMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                ("roman numeral", [("*", new("roman-numeral"))]),
                ("${(...)}$|$(...)$", [("*", new("tex-math"))]),
                ("else", [("*", new("copy"))])
            ),
            ("roman-numeral", (_, m, _, output) =>
                output.Add(MhchemOutput.Of("roman numeral", m.Text ?? string.Empty))
            )
        );

    private static MhchemStateMachine CreateTexMathMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                ("\\ce{(...)}", [("*", new("output", "ce"))]),
                ("{...}|\\,|\\x{}{}|\\x{}|\\x", [("*", new("o="))]),
                ("else", [("*", new("o="))])
            ),
            ("output", (buffer, _, _, output) => TexMathOutput(buffer, output))
        );

    private static MhchemStateMachine CreateTexMathTightMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                ("\\ce{(...)}", [("*", new("output", "ce"))]),
                ("{...}|\\,|\\x{}{}|\\x{}|\\x", [("*", new("o="))]),
                ("-|+", [("*", new("tight operator"))]),
                ("else", [("*", new("o="))])
            ),
            ("tight operator", (buffer, m, _, _) =>
                buffer.O = MhchemBuffer.Append(buffer.O, "{" + m.Text + "}")
            ),
            ("output", (buffer, _, _, output) => TexMathOutput(buffer, output))
        );

    private static MhchemStateMachine CreateDecimalMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new())]),
                (",", [("*", new("comma"))]),
                ("else", [("*", new("copy"))])
            ),
            ("comma", (_, _, _, output) => output.Add(MhchemOutput.Of("commaDecimal")))
        );

    private static MhchemStateMachine CreatePuMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                ("space$", [("*", new("output", "space"))]),
                ("{[(|)]}", [("0|a", new("copy"))]),
                ("(-)(9)^(-9)", [("0", new("number^") { NextState = "a" })]),
                ("(-)(9.,9)(e)(99)", [("0", new("enumber") { NextState = "a" })]),
                ("space", [("0|a", new())]),
                ("pm-operator", [("0|a", new(OperatorOf("\\pm")) { NextState = "0" })]),
                ("operator", [("0|a", new("copy") { NextState = "0" })]),
                ("//", [("d", new("o=") { NextState = "/" })]),
                ("/", [("d", new("o=") { NextState = "/" })]),
                (
                    "{...}|else",
                    [
                        ("0|d", new("d=") { NextState = "d" }),
                        ("a", new("space", "d=") { NextState = "d" }),
                        ("/|q", new("q=") { NextState = "q" }),
                    ]
                )
            ),
            ("enumber", (buffer, m, _, output) => ENumber(buffer, m.Parts!, output)),
            ("number^", (buffer, m, _, output) =>
            {
                var parts = m.Parts!;
                Sign(parts[0], output);
                output.AddRange(Inner(buffer, parts[1], "pu-9,9"));
                output.Add(MhchemOutput.String("^{" + parts[2] + "}"));
            }),
            ("operator", (_, m, a, output) => Operator(m, a, output)),
            ("space", (_, _, _, output) => output.Add(MhchemOutput.Of("pu-space-1"))),
            ("output", (buffer, _, _, output) => PuOutput(buffer, output))
        );

    private static MhchemStateMachine CreatePu2Machine() =>
        Machine(
            CreateTransitions(
                ("empty", [("*", new("output"))]),
                ("*", [("*", new("output", "cdot") { NextState = "0" })]),
                ("\\x", [("*", new("rm="))]),
                ("space", [("*", new("output", "space") { NextState = "0" })]),
                ("^{(...)}|^(-1)", [("1", new("^(-1)"))]),
                (
                    "-9.,9",
                    [("0", new("rm=") { NextState = "0" }), ("1", new("^(-1)") { NextState = "0" })]
                ),
                ("{...}|else", [("*", new("rm=") { NextState = "1" })])
            ),
            ("cdot", (_, _, _, output) => output.Add(MhchemOutput.Of("tight cdot"))),
            ("^(-1)", (buffer, m, _, _) =>
                buffer.Rm = (buffer.Rm ?? new StringBuilder("undefined"))
                    .Append("^{")
                    .Append(m.Text)
                    .Append('}')
            ),
            ("space", (_, _, _, output) => output.Add(MhchemOutput.Of("pu-space-2"))),
            ("output", (buffer, _, _, output) => Pu2Output(buffer, output))
        );

    private static MhchemStateMachine CreatePuDecimalMachine() =>
        Machine(
            CreateTransitions(
                ("empty", [("0", new("output-0")), ("o", new("output-o"))]),
                (",", [("0", new("output-0", "comma") { NextState = "o" })]),
                (".", [("0", new("output-0", "copy") { NextState = "o" })]),
                ("else", [("*", new("text="))])
            ),
            ("comma", (_, _, _, output) => output.Add(MhchemOutput.Of("commaDecimal"))),
            ("output-0", (buffer, _, _, output) => DigitsBeforeSeparator(buffer, output)),
            ("output-o", (buffer, _, _, output) => DigitsAfterSeparator(buffer, output))
        );

    private static MhchemOutput Wrapped(string type, List<MhchemOutput> p1) =>
        new() { Type = type, Items1 = p1 };

    private static void Pair(
        string type,
        MhchemBuffer buffer,
        MhchemMatch m,
        List<MhchemOutput> output
    ) =>
        output.Add(
            new MhchemOutput
            {
                Type = type,
                Items1 = Inner(buffer, m.Parts![0], "ce"),
                Items2 = Inner(buffer, m.Parts![1], "ce"),
            }
        );

    private static void Color(
        MhchemBuffer buffer,
        MhchemMatch m,
        string machine,
        List<MhchemOutput> output
    ) =>
        output.Add(
            new MhchemOutput
            {
                Type = "color",
                P1 = m.Parts![0],
                Items1 = Inner(buffer, m.Parts![1], machine),
            }
        );

    private static void Operator(MhchemMatch m, MhchemActionRef a, List<MhchemOutput> output) =>
        output.Add(MhchemOutput.Of("operator", a.Option ?? m.Text));

    // Maps to replace(/\s*$/, '').
    private static string TrimEndSpace(string text)
    {
        var end = text.Length;
        while (end > 0 && JsString.IsWhiteSpace(text[end - 1]))
        {
            end--;
        }

        return text.Substring(0, end);
    }

    // Maps to the action '- after o/d' of the ce state machine.
    private static void AfterElementOrCharge(
        MhchemBuffer buffer,
        MhchemMatch m,
        bool isAfterD,
        List<MhchemOutput> output
    )
    {
        var o = Value(buffer.O);
        var c1 = MhchemPatterns.Match("orbital", o);
        var c2 = MhchemPatterns.Match("one lowercase greek letter $", o);
        var c3 = MhchemPatterns.Match("one lowercase latin letter $", o);
        var c4 = MhchemPatterns.Match("$one lowercase latin letter$ $", o);
        var hyphenFollows =
            m.Text == "-"
            && (
                (c1 is { } orbital && orbital.End == o.Length)
                || c2 is not null
                || c3 is not null
                || c4 is not null
            );
        if (
            hyphenFollows
            && !MhchemBuffer.IsTruthy(buffer.A)
            && !MhchemBuffer.IsTruthy(buffer.B)
            && !MhchemBuffer.IsTruthy(buffer.P)
            && !MhchemBuffer.IsTruthy(buffer.D)
            && !MhchemBuffer.IsTruthy(buffer.Q)
            && c1 is null
            && c3 is not null
        )
        {
            buffer.O = new StringBuilder("$").Append(o).Append('$');
        }

        if (hyphenFollows)
        {
            CeOutput(buffer, 0, output);
            output.Add(MhchemOutput.Of("hyphen"));
        }
        else
        {
            var d = Value(buffer.D);
            if (
                isAfterD
                && MhchemPatterns.Match("digits", d) is { } digits
                && digits.End == d.Length
            )
            {
                AppendD(buffer, m);
                CeOutput(buffer, 0, output);
            }
            else
            {
                CeOutput(buffer, 0, output);
                Bond(m, "-", output);
            }
        }
    }

    // Maps to the action 'output' of the ce state machine. entityFollows is:
    //   0 (undefined) = if we have nothing else to output, also ignore the just read space (buffer.sb)
    //   1 = an entity follows, never omit the space if there was one just read before (can only apply to state 1)
    //   2 = 1 + the entity can have an amount, so output a\, instead of converting it to o (can only apply to states a|as)
    private static void CeOutput(MhchemBuffer buffer, int entityFollows, List<MhchemOutput> output)
    {
        if (string.IsNullOrEmpty(buffer.R))
        {
            var hasA = MhchemBuffer.IsTruthy(buffer.A);
            var hasB = MhchemBuffer.IsTruthy(buffer.B);
            var hasP = MhchemBuffer.IsTruthy(buffer.P);
            var hasO = MhchemBuffer.IsTruthy(buffer.O);
            var hasQ = MhchemBuffer.IsTruthy(buffer.Q);
            var hasD = MhchemBuffer.IsTruthy(buffer.D);
            if (hasA || hasB || hasP || hasO || hasQ || hasD || entityFollows != 0)
            {
                if (buffer.Sb)
                {
                    output.Add(MhchemOutput.Of("entitySkip"));
                }

                if (!hasO && !hasQ && !hasD && !hasB && !hasP && entityFollows != 2)
                {
                    buffer.O = buffer.A;
                    buffer.A = null;
                }
                else if (!hasO && !hasQ && !hasD && (hasB || hasP))
                {
                    buffer.O = buffer.A;
                    buffer.D = buffer.B;
                    buffer.Q = buffer.P;
                    buffer.A = buffer.B = buffer.P = null;
                }
                else if (hasO && buffer.DType == "kv")
                {
                    if (MhchemPatterns.Match("d-oxidation$", Value(buffer.D)) is not null)
                    {
                        buffer.DType = "oxidation";
                    }
                    else if (!hasQ)
                    {
                        buffer.DType = null;
                    }
                }

                var a = Inner(buffer, buffer.A?.ToString(), "a");
                var b = Inner(buffer, buffer.B?.ToString(), "bd");
                var p = Inner(buffer, buffer.P?.ToString(), "pq");
                var o = Inner(buffer, buffer.O?.ToString(), "o");
                var q = Inner(buffer, buffer.Q?.ToString(), "pq");
                var d = Inner(
                    buffer,
                    buffer.D?.ToString(),
                    buffer.DType == "oxidation" ? "oxidation" : "bd"
                );
                output.Add(
                    new MhchemOutput
                    {
                        Type = "chemfive",
                        ChemFive = new MhchemChemFive(a, b, p, o, q, d, buffer.DType),
                    }
                );
            }
        }
        else
        {
            // r
            var rd = ArrowScript(buffer, buffer.Rdt, buffer.Rd);
            var rq = ArrowScript(buffer, buffer.Rqt, buffer.Rq);
            output.Add(
                new MhchemOutput
                {
                    Type = "arrow",
                    P1 = buffer.R,
                    Items1 = rd,
                    Items2 = rq,
                }
            );
        }

        buffer.Clear();
    }

    private static List<MhchemOutput> ArrowScript(
        MhchemBuffer buffer,
        string? type,
        string? script
    ) =>
        type switch
        {
            "M" => Inner(buffer, script, "tex-math"),
            "T" => [MhchemOutput.Of("text", script ?? string.Empty)],
            _ => Inner(buffer, script, "ce"),
        };

    private static void TexMathOutput(MhchemBuffer buffer, List<MhchemOutput> output)
    {
        if (MhchemBuffer.IsTruthy(buffer.O))
        {
            output.Add(MhchemOutput.Of("tex-math", buffer.O!.ToString()));
            buffer.Clear();
        }
    }

    private static void Sign(string? sign, List<MhchemOutput> output)
    {
        if (sign == "+-" || sign == "+/-")
        {
            output.Add(MhchemOutput.String(@"\pm "));
        }
        else if (!string.IsNullOrEmpty(sign))
        {
            output.Add(MhchemOutput.String(sign!));
        }
    }

    // Maps to the action 'enumber' of the pu state machine. The groups are sign, number, uncertainty,
    // exponent marker, times sign and exponent.
    private static void ENumber(MhchemBuffer buffer, string?[] m, List<MhchemOutput> output)
    {
        Sign(m[0], output);
        var marker = m[3];
        if (!string.IsNullOrEmpty(m[1]))
        {
            output.AddRange(Inner(buffer, m[1], "pu-9,9"));
            if (m[2] is { Length: > 0 } uncertainty)
            {
                if (uncertainty.IndexOf(',') >= 0 || uncertainty.IndexOf('.') >= 0)
                {
                    output.AddRange(Inner(buffer, uncertainty, "pu-9,9"));
                }
                else
                {
                    output.Add(MhchemOutput.String(uncertainty));
                }
            }

            marker = string.IsNullOrEmpty(m[4]) ? m[3] : m[4];
            if (!string.IsNullOrEmpty(marker))
            {
                marker = JsString.Trim(marker!);
                output.Add(
                    MhchemOutput.Of(
                        marker == "e" || JsString.CharAt(marker, 0) == "*" ? "cdot" : "times"
                    )
                );
            }
        }

        if (!string.IsNullOrEmpty(marker))
        {
            output.Add(MhchemOutput.String("10^{" + m[5] + "}"));
        }
    }

    private static string? Unbrace(StringBuilder? field)
    {
        var text = field?.ToString();
        return
            MhchemPatterns.Match("{(...)}", text ?? string.Empty) is { } braced
            && braced.End == text!.Length
            ? braced.Text
            : text;
    }

    private static string Degrees(string text) =>
        DegreeFahrenheitRegex.Replace(
            DegreeCelsiusRegex.Replace(text, @"{}^{\circ}C"),
            @"{}^{\circ}F"
        );

    // Maps to the action 'output' of the pu state machine.
    private static void PuOutput(MhchemBuffer buffer, List<MhchemOutput> output)
    {
        var d = Unbrace(buffer.D);
        var q = Unbrace(buffer.Q);
        if (!string.IsNullOrEmpty(d))
        {
            d = Degrees(d!);
        }

        if (!string.IsNullOrEmpty(q))
        {
            // fraction
            q = Degrees(q!);
            var numerator = Inner(buffer, d, "pu");
            var denominator = Inner(buffer, q, "pu");
            if (Value(buffer.O) == "//")
            {
                output.Add(
                    new MhchemOutput
                    {
                        Type = "pu-frac",
                        Items1 = numerator,
                        Items2 = denominator,
                    }
                );
            }
            else
            {
                var slash = numerator.Count > 1 || denominator.Count > 1 ? " / " : "/";
                output.AddRange(numerator);
                output.Add(MhchemOutput.Of(slash));
                output.AddRange(denominator);
            }
        }
        else
        {
            // no fraction
            output.AddRange(Inner(buffer, d, "pu-2"));
        }

        buffer.Clear();
    }

    // Maps to the action 'output' of the pu-2 state machine.
    private static void Pu2Output(MhchemBuffer buffer, List<MhchemOutput> output)
    {
        if (MhchemBuffer.IsTruthy(buffer.Rm))
        {
            var rm = buffer.Rm!.ToString();
            if (MhchemPatterns.Match("{(...)}", rm) is { } braced && braced.End == rm.Length)
            {
                output.AddRange(Inner(buffer, braced.Text, "pu"));
            }
            else
            {
                output.Add(MhchemOutput.Of("rm", rm));
            }
        }

        buffer.Clear();
    }

    // Maps to the action 'output-0' of the pu-9,9 state machine: digits grouped from the right.
    private static void DigitsBeforeSeparator(MhchemBuffer buffer, List<MhchemOutput> output)
    {
        var text = Value(buffer.Text);
        if (text.Length > 4)
        {
            var a = text.Length % 3;
            if (a == 0)
            {
                a = 3;
            }

            var ret = new List<MhchemOutput>();
            for (var i = text.Length - 3; i > 0; i -= 3)
            {
                ret.Add(MhchemOutput.String(JsString.Slice(text, i, i + 3)));
                ret.Add(MhchemOutput.Of("1000 separator"));
            }

            ret.Add(MhchemOutput.String(JsString.Slice(text, 0, a)));
            ret.Reverse();
            output.AddRange(ret);
        }
        else
        {
            output.Add(MhchemOutput.String(text));
        }

        buffer.Clear();
    }

    // Maps to the action 'output-o' of the pu-9,9 state machine: digits grouped from the left.
    private static void DigitsAfterSeparator(MhchemBuffer buffer, List<MhchemOutput> output)
    {
        var text = Value(buffer.Text);
        if (text.Length > 4)
        {
            var a = text.Length - 3;
            int i;
            for (i = 0; i < a; i += 3)
            {
                output.Add(MhchemOutput.String(text.Substring(i, 3)));
                output.Add(MhchemOutput.Of("1000 separator"));
            }

            output.Add(MhchemOutput.String(JsString.Slice(text, i)));
        }
        else
        {
            output.Add(MhchemOutput.String(text));
        }

        buffer.Clear();
    }

    private static List<MhchemOutput> Inner(MhchemBuffer buffer, string? input, string machine) =>
        Go(input, machine, buffer.Depth + 1);

    private static void AppendO(MhchemBuffer buffer, MhchemMatch m) =>
        buffer.O = MhchemBuffer.Append(buffer.O, m.Text);

    private static void AppendD(MhchemBuffer buffer, MhchemMatch m) =>
        buffer.D = MhchemBuffer.Append(buffer.D, m.Text);

    private static void Bond(MhchemMatch m, string? kind, List<MhchemOutput> output) =>
        output.Add(MhchemOutput.Of("bond", string.IsNullOrEmpty(kind) ? m.Text : kind));

    private static void Half(string m, List<MhchemOutput> output)
    {
        if (m.Length > 0 && (m[0] == '+' || m[0] == '-'))
        {
            output.Add(MhchemOutput.String(m.Substring(0, 1)));
            m = m.Substring(1);
        }

        var n = FractionRegex.Match(m);
        output.Add(
            MhchemOutput.Of("frac", n.Groups[1].Value.Replace("$", string.Empty), n.Groups[2].Value)
        );
        if (n.Groups[3].Length > 0)
        {
            output.Add(MhchemOutput.Of("tex-math", n.Groups[3].Value.Replace("$", string.Empty)));
        }
    }

    private static string Value(StringBuilder? field) => field?.ToString() ?? string.Empty;

    /// <summary>
    /// Converts { 'letter': { 'state': { action_: 'output' } } } to
    /// { 'state' => [ { pattern: 'letter', task: { action_: [{type_: 'output'}] } } ] }, with expansion of
    /// 'a|b' to 'a' and 'b' (at 2 places). Maps to createTransitions. The entries of a pattern are listed
    /// as JavaScript enumerates them: keys that look like array indexes, such as "3", come first.
    /// </summary>
    private static Dictionary<string, List<MhchemTransition>> CreateTransitions(
        params (string Patterns, (string States, MhchemTask Task)[] Entries)[] table
    )
    {
        // 1. Collect all states
        var transitions = new Dictionary<string, List<MhchemTransition>>(StringComparer.Ordinal);
        foreach (var (_, entries) in table)
        {
            foreach (var (states, _) in entries)
            {
                foreach (var state in states.Split('|'))
                {
                    transitions[state] = [];
                }
            }
        }

        // 2. Fill states
        foreach (var (patterns, entries) in table)
        {
            foreach (var (states, task) in entries)
            {
                foreach (var state in states.Split('|'))
                {
                    foreach (var pattern in patterns.Split('|'))
                    {
                        var transition = new MhchemTransition(pattern, task);
                        if (state == "*")
                        {
                            // insert into all
                            foreach (var list in transitions.Values)
                            {
                                list.Add(transition);
                            }
                        }
                        else
                        {
                            transitions[state].Add(transition);
                        }
                    }
                }
            }
        }

        return transitions;
    }

    private static MhchemActionRef Output(int entityFollows) =>
        new("output") { EntityFollows = entityFollows };

    private static MhchemActionRef BondOf(string kind) => new("bond") { Option = kind };

    private static MhchemActionRef Insert(string type) => new("insert") { Option = type };

    private static MhchemActionRef InsertP1(string type) => new("insert+p1") { Option = type };

    private static MhchemActionRef OperatorOf(string kind) => new("operator") { Option = kind };

    private static MhchemActionRef AfterOD(bool isAfterD) =>
        new("- after o/d") { IsAfterD = isAfterD };

    private static MhchemStateMachine Machine(
        Dictionary<string, List<MhchemTransition>> transitions,
        params (string Name, MhchemAction Action)[] actions
    ) => new(transitions, actions.ToDictionary(a => a.Name, a => a.Action, StringComparer.Ordinal));

    // Definition of state machines
    private static Dictionary<string, MhchemStateMachine> CreateStateMachines() =>
        new(StringComparer.Ordinal)
        {
            // \ce state machines
            ["ce"] = CreateCeMachine(), // main parser
            ["a"] = CreateAMachine(),
            ["o"] = CreateOMachine(),
            ["text"] = CreateTextMachine(),
            ["pq"] = CreatePqMachine(),
            ["bd"] = CreateBdMachine(),
            ["oxidation"] = CreateOxidationMachine(),
            ["tex-math"] = CreateTexMathMachine(),
            ["tex-math tight"] = CreateTexMathTightMachine(),
            ["9,9"] = CreateDecimalMachine(),
            // \pu state machines
            ["pu"] = CreatePuMachine(),
            ["pu-2"] = CreatePu2Machine(),
            ["pu-9,9"] = CreatePuDecimalMachine(),
        };
}
