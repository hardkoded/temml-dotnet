// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml.Tests;

/// <summary>
/// Where the port is stricter than upstream: trusted values that would leave their place in the markup.
/// </summary>
public class TrustTests
{
    [Fact]
    public void AnImageUrlCannotLeaveItsAttribute()
    {
        var options = new TemmlOptions
        {
            // A handler that checks the protocol only.
            TrustHandler = context => context.Protocol == "https",
        };

        var markup = TemmlRenderer.RenderToString(
            @"\includegraphics{https://a.test/x.png' onerror='alert(1)}",
            options
        );

        Assert.Contains(
            "<img src='https://a.test/x.png&#x27; onerror=&#x27;alert(1)' alt=",
            markup,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void AnImageAltCannotLeaveItsAttribute()
    {
        var markup = TemmlRenderer.RenderToString(
            @"\includegraphics[alt=a' onerror']{https://a.test/x.png?a=1&b=2}",
            new TemmlOptions { Trust = true }
        );

        // Only the apostrophes differ from upstream; the ampersand is written as upstream writes it.
        Assert.Contains(
            "<img src='https://a.test/x.png?a=1&b=2' alt='a&#x27; onerror&#x27;' style=",
            markup,
            StringComparison.Ordinal
        );
    }

    [Theory]
    [InlineData(@"\data{a onclick=alert(1)}{x}")]
    [InlineData(@"\data{a><script>alert(1)</script>=1}{x}")]
    [InlineData(@"\data{a/onclick=1}{x}")]
    [InlineData(@"\data{a""=1}{x}")]
    [InlineData(@"\data{a'=1}{x}")]
    [InlineData("\\data{a\tonclick=1}{x}")]
    public void ADataNameThatWouldEndTheAttributeNameIsAnError(string tex)
    {
        var error = Assert.Throws<ParseError>(() =>
            TemmlRenderer.RenderToString(
                tex,
                new TemmlOptions { Trust = true, ThrowOnError = true }
            )
        );

        Assert.Equal("Error parsing key-value for \\data", error.RawMessage);
    }

    [Fact]
    public void AnOrdinaryDataNameIsWritten()
    {
        var markup = TemmlRenderer.RenderToString(
            @"\data{ a-b.c:d_é = 1 2}{x}",
            new TemmlOptions { Trust = true }
        );

        Assert.Contains("data-a-b.c:d_é=\"1 2\"", markup, StringComparison.Ordinal);
    }
}
