// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The style sheets and the font that upstream ships in dist, as embedded resources.</summary>
public static class TemmlAssets
{
    private const string Prefix = "Temml.Assets.";

    private static readonly string[] AssetNames =
    [
        "Temml-Asana.css",
        "Temml-Latin-Modern.css",
        "Temml-Libertinus.css",
        "Temml-Local.css",
        "Temml-NotoSans.css",
        "Temml-STIX2.css",
        "Temml.woff2",
    ];

    /// <summary>The file names of the assets.</summary>
    public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(AssetNames);

    /// <summary>Opens an asset for reading.</summary>
    /// <param name="name">One of the <see cref="Names"/>.</param>
    /// <exception cref="ArgumentException">There is no asset with that name.</exception>
    public static Stream Open(string name)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        return (
            AssetNames.Contains(name)
                ? typeof(TemmlAssets).Assembly.GetManifestResourceStream(Prefix + name)
                : null
        ) ?? throw new ArgumentException("Unknown asset: " + name, nameof(name));
    }
}
