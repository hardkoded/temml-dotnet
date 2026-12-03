// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>Maps to src/functions/environment.js.</summary>
internal static class EnvironmentFunction
{
    // Environment delimiters. HTML/MathML rendering is defined in the corresponding
    // defineEnvironment definitions.
    internal static void Register(BuiltinRegistrar registrar) =>
        registrar.DefineFunction(
            "environment",
            ["\\begin", "\\end"],
            new FunctionProps { NumArgs = 1, ArgTypes = [ArgType.Text] },
            Handler
        );

    private static ParseNode Handler(
        FunctionContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var parser = context.Parser;
        var nameGroup = args[0];
        if (nameGroup is not OrdGroupParseNode group)
        {
            throw new ParseError("Invalid environment name", nameGroup);
        }

        var name = new StringBuilder();
        foreach (var item in group.Body)
        {
            name.Append(ParseNodeAsserts.AssertNodeType<TextOrdParseNode>(item).Text);
        }

        var envName = name.ToString();

        if (context.FuncName != "\\begin")
        {
            return new EnvironmentParseNode
            {
                Mode = parser.Mode,
                Name = envName,
                NameGroup = nameGroup,
            };
        }

        // begin...end is similar to left...right
        if (!BuiltinRegistry.Environments.TryGetValue(envName, out var env))
        {
            throw new ParseError("No such environment: " + envName, nameGroup);
        }

        // Build the environment object. Arguments and other information will
        // be made available to the begin and end methods using properties.
        var (envArgs, envOptArgs) = parser.ParseArguments("\\begin{" + envName + "}", env);
        var result = env.Handler(
            new EnvironmentContext(parser.Mode, envName, parser),
            envArgs,
            envOptArgs
        );
        parser.Expect("\\end", false);
        var endNameToken = parser.NextToken;
        var end = ParseNodeAsserts.AssertNodeType<EnvironmentParseNode>(parser.ParseFunction());
        if (end.Name != envName)
        {
            throw new ParseError(
                "Mismatch: \\begin{" + envName + "} matched by \\end{" + end.Name + "}",
                endNameToken
            );
        }

        return result;
    }
}
