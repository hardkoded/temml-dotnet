// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

namespace ArticleDocs;

internal static class OptionsDocs
{
    public static string AllOptions(string tex)
    {
        #region all-options
        var options = new TemmlOptions
        {
            DisplayMode = true,
            Annotate = true,
            Leqno = false,
            ThrowOnError = false,
            ErrorColor = "#b22222",
            Macros = new TemmlMacroDictionary(),
            Wrap = TemmlWrap.None,
            Xml = false,
            ColorIsTextColor = false,
            Strict = false,
            Trust = false,
            MaxExpand = 1000,
        };

        var markup = TemmlRenderer.RenderToString(tex, options);
        #endregion

        return markup;
    }

    public static string SoftLineBreaks()
    {
        #region wrap
        var options = new TemmlOptions { Wrap = TemmlWrap.Tex };
        var markup = TemmlRenderer.RenderToString(@"y = a + b = c + d", options);
        #endregion

        return markup;
    }

    public static string Annotated()
    {
        #region annotate
        var options = new TemmlOptions { Annotate = true, Xml = true };
        var markup = TemmlRenderer.RenderToString(@"x^2", options);
        #endregion

        return markup;
    }
}
