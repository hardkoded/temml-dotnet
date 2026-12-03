// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Runtime.ExceptionServices;

namespace Temml;

/// <summary>
/// How deep a parse can nest must not depend on the caller's thread or on the build configuration, or the
/// result differs from upstream's, where maxExpand stops a self-recursive macro first. So work that runs out
/// of stack is run once more on a thread with a large one. The depth limits still apply there.
/// </summary>
internal static class LargeStack
{
    private const int Size = 32 * 1024 * 1024;

    /// <summary>Runs the work, and again on a large stack if the current one is too small.</summary>
    /// <param name="work">The work. Its argument says whether running out of stack leads to a retry.</param>
    /// <param name="macros">The caller's macros, restored before the retry.</param>
    internal static T Run<T>(Func<bool, T> work, TemmlMacroDictionary? macros = null)
    {
        var snapshot = macros?.ToArray();
        try
        {
            return work(true);
        }
        catch (ParseError error) when (error.IsStackExhausted)
        {
            if (macros is not null)
            {
                macros.Clear();
                foreach (var entry in snapshot!)
                {
                    macros[entry.Key] = entry.Value;
                }
            }
        }

        var result = default(T);
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    result = work(false);
                }
                catch (Exception exception)
                {
                    // Rethrown on the calling thread.
                    failure = ExceptionDispatchInfo.Capture(exception);
                }
            },
            Size
        );
        thread.Start();
        thread.Join();
        failure?.Throw();
        return result!;
    }
}
