// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// The core parser for mhchem syntax. Maps to mhchemParser in mhchem.js. The state machines are in
/// MhchemStateMachines.cs.
/// </summary>
internal static partial class MhchemParser
{
    // Upstream overflows the JavaScript stack at about 3300 nested \ce. Each level costs a pass over
    // the rest of its argument, so the limit also bounds the work for nested input.
    private const int MaxDepth = 4000;

    private static readonly Regex DashRegex = JsRegex.Create("[\u2212\u2013\u2014\u2010]");

    /// <summary>
    /// Looks through the transitions of a state machine, to execute matching actions. Maps to go.
    /// </summary>
    /// <param name="input">The mhchem source.</param>
    /// <param name="stateMachine">The name of the state machine.</param>
    /// <param name="depth">How many calls of the parser are above this one.</param>
    internal static List<MhchemOutput> Go(string? input, string stateMachine = "ce", int depth = 0)
    {
        var output = new List<MhchemOutput>();
        if (string.IsNullOrEmpty(input))
        {
            return output;
        }

        RecursionGuard.Check(depth, MaxDepth);

        var state = "0";
        var buffer = new MhchemBuffer(depth);
        var source = DashRegex.Replace(input!.Replace('\n', ' '), "-").Replace("\u2026", "...");
        var rest = new MhchemInput(source, 0);

        // Looks through mhchemParser.transitions, to execute a matching action (recursive)
        var lastStart = -1;
        var watchdog = 10;
        var machine = StateMachines[stateMachine];
        while (true)
        {
            if (lastStart != rest.Start)
            {
                watchdog = 10;
                lastStart = rest.Start;
            }
            else
            {
                watchdog--;
            }

            // Find actions in transition table
            if (!machine.Transitions.TryGetValue(state, out var transitions))
            {
                transitions = machine.Transitions["*"];
            }

            foreach (var transition in transitions)
            {
                if (MhchemPatterns.Match(transition.Pattern, rest) is not { } matches)
                {
                    continue;
                }

                // Execute actions
                var task = transition.Task;
                foreach (var action in task.Actions)
                {
                    // Find and execute action
                    if (
                        !machine.Actions.TryGetValue(action.Type, out var execute)
                        && !Actions.TryGetValue(action.Type, out execute)
                    )
                    {
                        // Trying to use non-existing action
                        throw Bug(
                            "MhchemBugA",
                            "mhchem bug A. Please report. (" + action.Type + ")"
                        );
                    }

                    execute(buffer, matches, action, output);
                }

                // Set next state,
                // Shorten input,
                // Continue with next character
                //   (= apply only one transition per position)
                state = task.NextState ?? state;
                if (rest.IsEmpty)
                {
                    return output;
                }

                if (!task.Revisit)
                {
                    rest = new MhchemInput(source, matches.End);
                }

                if (!task.ToContinue)
                {
                    break;
                }
            }

            // Prevent infinite loop
            if (watchdog <= 0)
            {
                throw Bug("MhchemBugU", "mhchem bug U. Please report."); // Unexpected character
            }
        }
    }

    /// <summary>
    /// What the port throws where upstream throws an array of an identifier and a message.
    /// </summary>
    internal static MhchemError Bug(string id, string message) => new(id, message);
}

/// <summary>
/// An error of the mhchem parser. Upstream throws an array, [id, message], and MacroExpander turns it into a
/// ParseError with the same message.
/// </summary>
internal sealed class MhchemError(string id, string message) : Exception(message)
{
    internal string Id { get; } = id;
}
