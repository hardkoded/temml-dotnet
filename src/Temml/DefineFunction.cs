// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The kind of an argument. Maps to the argTypes strings; null in a list means unspecified.</summary>
internal enum ArgType
{
    Original,
    Math,
    Text,
    Size,
    Url,
    Raw,
    Hbox,
    Primitive,
}

/// <summary>The props of a function. Maps to the props object of defineFunction.</summary>
internal sealed class FunctionProps
{
    internal int NumArgs { get; set; }

    internal ArgType?[]? ArgTypes { get; set; }

    internal bool AllowedInArgument { get; set; }

    internal bool AllowedInText { get; set; }

    internal bool AllowedInMath { get; set; } = true;

    internal int NumOptionalArgs { get; set; }

    internal bool Infix { get; set; }

    internal bool Primitive { get; set; }
}

/// <summary>What parseArguments needs to know about a function or an environment.</summary>
internal abstract class ArgumentSpec(string type, FunctionProps props)
{
    internal string Type { get; } = type;

    internal int NumArgs { get; } = props.NumArgs;

    internal ArgType?[]? ArgTypes { get; } = props.ArgTypes;

    internal int NumOptionalArgs { get; } = props.NumOptionalArgs;

    internal bool Primitive { get; } = props.Primitive;

    internal bool AllowedInText { get; } = props.AllowedInText;
}

/// <summary>The context of a function handler.</summary>
internal sealed class FunctionContext(
    string funcName,
    Parser parser,
    TemmlToken? token,
    string? breakOnTokenText
)
{
    internal string FuncName { get; } = funcName;

    internal Parser Parser { get; } = parser;

    internal TemmlToken? Token { get; } = token;

    internal string? BreakOnTokenText { get; } = breakOnTokenText;
}

/// <summary>
/// Makes the parse node of a function. args has at least NumArgs entries and optArgs at least
/// NumOptionalArgs entries; an argument that was not given is null.
/// </summary>
internal delegate ParseNode FunctionHandler(
    FunctionContext context,
    ParseNode[] args,
    ParseNode?[] optArgs
);

/// <summary>Builds the MathML of a parse node.</summary>
internal delegate MathDomNode MathMLBuilder(ParseNode group, Style style);

/// <summary>A registered function. Maps to the entries of _functions.</summary>
internal sealed class FunctionDefinition(string type, FunctionProps props, FunctionHandler handler)
    : ArgumentSpec(type, props)
{
    internal bool AllowedInArgument { get; } = props.AllowedInArgument;

    internal bool AllowedInMath { get; } = props.AllowedInMath;

    internal bool Infix { get; } = props.Infix;

    internal FunctionHandler Handler { get; } = handler;
}

/// <summary>Helpers of src/defineFunction.js.</summary>
internal static class DefineFunction
{
    /// <summary>Unwraps an ordgroup with a single node. Maps to normalizeArgument.</summary>
    internal static ParseNode NormalizeArgument(ParseNode arg) =>
        arg is OrdGroupParseNode { Body.Count: 1 } group ? group.Body[0] : arg;

    /// <summary>The list of nodes of an argument. Maps to ordargument.</summary>
    internal static List<ParseNode> OrdArgument(ParseNode arg) =>
        arg is OrdGroupParseNode group ? group.Body : [arg];
}

internal sealed partial class BuiltinRegistrar
{
    internal Dictionary<string, FunctionDefinition> Functions { get; } =
        new(StringComparer.Ordinal);

    internal Dictionary<string, MathMLBuilder> GroupBuilders { get; } = new(StringComparer.Ordinal);

    /// <summary>Maps to defineFunction without a mathmlBuilder.</summary>
    internal void DefineFunction(
        string type,
        string[] names,
        FunctionProps props,
        FunctionHandler handler
    )
    {
        var data = new FunctionDefinition(type, props, handler);
        foreach (var name in names)
        {
            Functions[name] = data;
        }
    }

    /// <summary>Maps to defineFunction with a mathmlBuilder for nodes of the type.</summary>
    internal void DefineFunction<TNode>(
        string type,
        string[] names,
        FunctionProps props,
        FunctionHandler handler,
        Func<TNode, Style, MathDomNode> mathmlBuilder
    )
        where TNode : ParseNode
    {
        DefineFunction(type, names, props, handler);
        DefineFunctionBuilders(type, mathmlBuilder);
    }

    /// <summary>Registers only the MathML builder of a node type. Maps to defineFunctionBuilders.</summary>
    internal void DefineFunctionBuilders<TNode>(
        string type,
        Func<TNode, Style, MathDomNode> mathmlBuilder
    )
        where TNode : ParseNode =>
        GroupBuilders[type] = (group, style) => mathmlBuilder((TNode)group, style);
}
