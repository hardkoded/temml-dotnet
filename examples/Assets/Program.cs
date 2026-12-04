// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

var directory = Path.Combine(Path.GetTempPath(), "temml-assets");

#region write-assets
Directory.CreateDirectory(directory);

// Keep a stylesheet and Temml.woff2 in the same folder.
foreach (var name in TemmlAssets.Names)
{
    using var source = TemmlAssets.Open(name);
    using var target = File.Create(Path.Combine(directory, name));
    source.CopyTo(target);
    Console.WriteLine(name);
}
#endregion
