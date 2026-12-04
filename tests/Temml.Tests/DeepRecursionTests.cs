// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Text;

namespace Temml.Tests;

/// <summary>How deep input can nest must not end the process, whatever the caller's thread.</summary>
public class DeepRecursionTests
{
    private const int SmallStack = 256 * 1024;

    [Fact]
    public void DefinePreambleShouldStartOverWhenItRetriesOnALargerStack()
    {
        var preamble = @"\newcommand\q{1}" + new string('{', 1000) + new string('}', 1000);

        var macros = OnThread(SmallStack, () => TemmlRenderer.DefinePreamble(preamble));

        Assert.True(macros.ContainsKey(@"\q"));
    }

    [Theory]
    [InlineData(@"\frac{", "x", "}{y}")]
    [InlineData(@"\text{", "x", "}")]
    [InlineData(@"\textbf{", "x", "}")]
    [InlineData(@"\text{$\text{", "x", "}$}")]
    public void HopelesslyDeepArgumentsShouldFailQuickly(string open, string middle, string close)
    {
        const int depth = 100_000;
        var tex =
            new StringBuilder().Insert(0, open, depth).ToString()
            + middle
            + new StringBuilder().Insert(0, close, depth);
        var clock = Stopwatch.StartNew();

        var error = Assert.Throws<ParseError>(() =>
            TemmlRenderer.RenderToString(tex, new TemmlOptions { ThrowOnError = true })
        );

        Assert.Contains("Maximum nesting depth exceeded", error.Message);
        // Scanning the argument again at every level took more than 15 seconds.
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(10), clock.Elapsed.ToString());
    }

    private static T OnThread<T>(int stackSize, Func<T> work)
    {
        var result = default(T);
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    result = work();
                }
                catch (Exception exception)
                {
                    failure = ExceptionDispatchInfo.Capture(exception);
                }
            },
            stackSize
        );
        thread.Start();
        thread.Join();
        failure?.Throw();
        return result!;
    }
}
