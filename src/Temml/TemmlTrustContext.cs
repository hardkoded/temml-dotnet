// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// What a trust function is asked about. Maps to the context object passed to upstream's settings.trust.
/// </summary>
public sealed class TemmlTrustContext
{
    /// <summary>Initializes a new instance of the <see cref="TemmlTrustContext"/> class.</summary>
    public TemmlTrustContext(string command)
    {
        Command = command;
    }

    /// <summary>The command, such as \includegraphics.</summary>
    public string Command { get; }

    /// <summary>The URL, for a command that loads one.</summary>
    public string? Url { get; set; }

    /// <summary>The protocol of the URL, or "_relative". It is filled in before the trust function runs.</summary>
    public string? Protocol { get; set; }

    /// <summary>The value of \class.</summary>
    public string? Class { get; set; }

    /// <summary>The value of \id.</summary>
    public string? Id { get; set; }

    /// <summary>The value of \style.</summary>
    public string? Style { get; set; }

    /// <summary>The attributes of \data.</summary>
    public IReadOnlyDictionary<string, string>? Attributes { get; set; }
}
