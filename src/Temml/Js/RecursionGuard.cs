// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace Temml;

/// <summary>
/// JavaScript throws a catchable RangeError when it runs out of stack. .NET ends the process, so every
/// recursive path checks here and raises a <see cref="ParseError"/> instead.
/// </summary>
internal static class RecursionGuard
{
    internal const string Message = "Maximum nesting depth exceeded";

    /// <summary>Throws when the current thread is close to the end of its stack.</summary>
    internal static void EnsureStack()
    {
        try
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
        }
        catch (InsufficientExecutionStackException)
        {
            throw new ParseError(Message) { IsStackExhausted = true };
        }
    }

    /// <summary>Throws when the depth passes the limit or the stack is nearly used up.</summary>
    internal static void Check(int depth, int limit)
    {
        if (depth > limit)
        {
            throw new ParseError(Message);
        }

        EnsureStack();
    }
}
