// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Tests;

/// <summary>
/// Inputs on which upstream throws something other than a ParseError, such as a TypeError. The error escapes
/// even when ThrowOnError is false, and the port does the same with an InvalidOperationException. The first
/// group is listed under skipped in Fixtures/manifest.json.
/// </summary>
public class UpstreamFailureTests
{
    [Theory]
    [InlineData(@"\@char{a}{b}{c}")]
    [InlineData(@"\char""")]
    [InlineData("x^")]
    [InlineData("x_")]
    [InlineData(@"\frac2^34")]
    [InlineData(@"\frac^234")]
    [InlineData(@"\def\x#1#{y}\x{b}")]
    [InlineData(@"\widehat{^2}")]
    [InlineData(@"\utilde{_x}")]
    public void ShouldThrowWhereUpstreamThrowsSomethingElse(string expression)
    {
        foreach (var throwOnError in new[] { false, true })
        {
            var options = new TemmlOptions { ThrowOnError = throwOnError };
            Assert.Throws<InvalidOperationException>(() =>
                TemmlRenderer.RenderToString(expression, options)
            );
        }

        // Nothing is left behind.
        Assert.Equal("<math><mi>x</mi></math>", TemmlRenderer.RenderToString("x"));
    }
}
