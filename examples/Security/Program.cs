// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

#region untrusted-input
var options = new TemmlOptions
{
    Trust = false, // the default
    MaxSize = (10, 100), // cap user-specified sizes: 10 em, 100 pt
    MaxExpand = 100, // cap macro expansions
};

Console.WriteLine(TemmlRenderer.RenderToString(@"\rule{500em}{500em}", options));
#endregion

#region trust-handler
var selective = new TemmlOptions
{
    // Allow images over https only. Every other command that needs trust stays blocked.
    TrustHandler = context => context.Command == @"\includegraphics" && context.Protocol == "https",
};

Console.WriteLine(
    TemmlRenderer.RenderToString(@"\includegraphics{https://example.com/plot.png}", selective)
);
#endregion
