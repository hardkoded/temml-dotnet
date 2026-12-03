// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>
/// A pattern match. Maps to the { match_, remainder } objects of mhchem.js. The remainder is always a
/// suffix of the input, so it is kept as the index where it starts.
/// </summary>
internal readonly struct MhchemMatch
{
    internal MhchemMatch(string text, int end)
    {
        Text = text;
        Parts = null;
        End = end;
    }

    internal MhchemMatch(string?[] parts, int end)
    {
        Text = null;
        Parts = parts;
        End = end;
    }

    /// <summary>match_, when it is a string.</summary>
    internal string? Text { get; }

    /// <summary>match_, when it is an array. Unmatched groups are null.</summary>
    internal string?[]? Parts { get; }

    /// <summary>The index in the input where the remainder starts.</summary>
    internal int End { get; }
}

/// <summary>
/// The string buffers of one run of a state machine. Maps to the buffer objects of mhchem.js; a null or
/// empty field is a falsy one.
/// </summary>
internal sealed class MhchemBuffer(int depth)
{
    /// <summary>How many calls of the parser are above this one.</summary>
    internal int Depth { get; } = depth;

    /// <summary>The amount.</summary>
    internal StringBuilder? A { get; set; }

    /// <summary>The left-side superscript.</summary>
    internal StringBuilder? B { get; set; }

    /// <summary>The left-side subscript.</summary>
    internal StringBuilder? P { get; set; }

    /// <summary>The element.</summary>
    internal StringBuilder? O { get; set; }

    /// <summary>The right-side subscript.</summary>
    internal StringBuilder? Q { get; set; }

    /// <summary>The right-side superscript.</summary>
    internal StringBuilder? D { get; set; }

    internal StringBuilder? Rm { get; set; }

    internal StringBuilder? Text { get; set; }

    /// <summary>The arrow.</summary>
    internal string? R { get; set; }

    /// <summary>The type of the script above the arrow.</summary>
    internal string? Rdt { get; set; }

    /// <summary>The script above the arrow.</summary>
    internal string? Rd { get; set; }

    /// <summary>The type of the script below the arrow.</summary>
    internal string? Rqt { get; set; }

    /// <summary>The script below the arrow.</summary>
    internal string? Rq { get; set; }

    /// <summary>null, "kv" or "oxidation".</summary>
    internal string? DType { get; set; }

    /// <summary>Space before.</summary>
    internal bool Sb { get; set; }

    internal int ParenthesisLevel { get; set; }

    internal bool BeginsWithBond { get; set; }

    internal static bool IsTruthy(StringBuilder? field) => field is { Length: > 0 };

    internal static StringBuilder Append(StringBuilder? field, string? text) =>
        (field ?? new StringBuilder()).Append(text);

    /// <summary>Deletes every property except parenthesisLevel and beginsWithBond.</summary>
    internal void Clear()
    {
        A = B = P = O = Q = D = Rm = Text = null;
        R = Rd = Rdt = Rq = Rqt = DType = null;
        Sb = false;
    }
}

/// <summary>
/// An element of the parser's output: a TeX string, or an object with a type. Maps to ParserOutput.
/// </summary>
internal sealed class MhchemOutput
{
    /// <summary>type_, or null for a plain string.</summary>
    internal string? Type { get; set; }

    /// <summary>The string itself, when there is no type.</summary>
    internal string? Literal { get; set; }

    /// <summary>p1 as a string; also kind_, color, color1 and r.</summary>
    internal string? P1 { get; set; }

    /// <summary>p2 as a string.</summary>
    internal string? P2 { get; set; }

    /// <summary>p1 as parser output; also color2 and rd.</summary>
    internal List<MhchemOutput>? Items1 { get; set; }

    /// <summary>p2 as parser output; also rq.</summary>
    internal List<MhchemOutput>? Items2 { get; set; }

    /// <summary>The properties of a chemfive.</summary>
    internal MhchemChemFive? ChemFive { get; set; }

    internal static MhchemOutput String(string text) => new() { Literal = text };

    internal static MhchemOutput Of(string type, string? p1 = null, string? p2 = null) =>
        new()
        {
            Type = type,
            P1 = p1,
            P2 = p2,
        };
}

/// <summary>The properties of a chemfive output.</summary>
internal sealed record MhchemChemFive(
    List<MhchemOutput> A,
    List<MhchemOutput> B,
    List<MhchemOutput> P,
    List<MhchemOutput> O,
    List<MhchemOutput> Q,
    List<MhchemOutput> D,
    string? DType
);

/// <summary>One action of a transition. Maps to { type_, option }.</summary>
internal sealed class MhchemActionRef(string type)
{
    internal string Type { get; } = type;

    /// <summary>The option, when it is a string.</summary>
    internal string? Option { get; set; }

    /// <summary>The option of ce's 'output': 0 where it is undefined, 1 or 2.</summary>
    internal int EntityFollows { get; set; }

    /// <summary>The option of '- after o/d'.</summary>
    internal bool IsAfterD { get; set; }

    public static implicit operator MhchemActionRef(string type) => new(type);
}

/// <summary>What to do when a pattern matches. Maps to the task objects.</summary>
internal sealed class MhchemTask(params MhchemActionRef[] actions)
{
    internal MhchemActionRef[] Actions { get; } = actions;

    internal string? NextState { get; set; }

    internal bool Revisit { get; set; }

    internal bool ToContinue { get; set; }
}

/// <summary>A pattern and the task to run when it matches.</summary>
internal sealed record MhchemTransition(string Pattern, MhchemTask Task);

/// <summary>An action. It appends to the output what upstream's action returns, as concatArray would.</summary>
internal delegate void MhchemAction(
    MhchemBuffer buffer,
    MhchemMatch match,
    MhchemActionRef action,
    List<MhchemOutput> output
);

/// <summary>One state machine. Never changed once built.</summary>
internal sealed record MhchemStateMachine(
    Dictionary<string, List<MhchemTransition>> Transitions,
    Dictionary<string, MhchemAction> Actions
);
