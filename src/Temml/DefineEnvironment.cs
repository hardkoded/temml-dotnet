// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The context of an environment handler.</summary>
internal sealed class EnvironmentContext(
    TemmlMode mode,
    string envName,
    Parser parser,
    string[]? delimiters = null
)
{
    internal TemmlMode Mode { get; } = mode;

    internal string EnvName { get; } = envName;

    internal Parser Parser { get; } = parser;

    /// <summary>The delimiters of \bordermatrix.</summary>
    internal string[]? Delimiters { get; } = delimiters;
}

/// <summary>Makes the parse node of an environment. See FunctionHandler for the argument arrays.</summary>
internal delegate ParseNode EnvironmentHandler(
    EnvironmentContext context,
    ParseNode[] args,
    ParseNode?[] optArgs
);

/// <summary>A registered environment. Maps to the entries of _environments.</summary>
internal sealed class EnvironmentDefinition(
    string type,
    FunctionProps props,
    EnvironmentHandler handler
) : ArgumentSpec(type, props)
{
    internal EnvironmentHandler Handler { get; } = handler;
}

internal sealed partial class BuiltinRegistrar
{
    internal Dictionary<string, EnvironmentDefinition> Environments { get; } =
        new(StringComparer.Ordinal);

    /// <summary>Maps to defineEnvironment. Upstream keeps only numArgs of the props.</summary>
    internal void DefineEnvironment<TNode>(
        string type,
        string[] names,
        int numArgs,
        EnvironmentHandler handler,
        Func<TNode, Style, MathDomNode> mathmlBuilder
    )
        where TNode : ParseNode
    {
        var data = new EnvironmentDefinition(
            type,
            new FunctionProps { NumArgs = numArgs },
            handler
        );
        foreach (var name in names)
        {
            Environments[name] = data;
        }

        DefineFunctionBuilders(type, mathmlBuilder);
    }
}
