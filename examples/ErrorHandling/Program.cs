// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

#region error-markup
// ThrowOnError is false by default: the result shows the source and the error.
var markup = TemmlRenderer.RenderToString(@"\sqrt{", new TemmlOptions { ErrorColor = "#cc0000" });

Console.WriteLine(markup); // <span class="temml-error" ...>...</span>
#endregion

#region throw-on-error
try
{
    TemmlRenderer.RenderToString(@"\sqrt{", new TemmlOptions { ThrowOnError = true });
}
catch (ParseError error)
{
    Console.WriteLine(error.Message); // the message upstream Temml reports
    Console.WriteLine(error.RawMessage);
    Console.WriteLine(error.Position); // 6, the offset in the input
}
#endregion
