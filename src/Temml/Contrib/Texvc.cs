// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The macros of texvc.sty, available in mediawiki pages. Maps to contrib/texvc/texvc.js.</summary>
internal static class Texvc
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        //////////////////////////////////////////////////////////////////////
        // texvc.sty

        // The texvc package contains macros available in mediawiki pages.
        // We omit the functions deprecated at
        // https://en.wikipedia.org/wiki/Help:Displaying_a_formula#Deprecated_syntax

        // We also omit texvc's \O, which conflicts with \text{\O}

        registrar.DefineMacro("\\darr", "\\downarrow");
        registrar.DefineMacro("\\dArr", "\\Downarrow");
        registrar.DefineMacro("\\Darr", "\\Downarrow");
        registrar.DefineMacro("\\lang", "\\langle");
        registrar.DefineMacro("\\rang", "\\rangle");
        registrar.DefineMacro("\\uarr", "\\uparrow");
        registrar.DefineMacro("\\uArr", "\\Uparrow");
        registrar.DefineMacro("\\Uarr", "\\Uparrow");
        registrar.DefineMacro("\\N", "\\mathbb{N}");
        registrar.DefineMacro("\\R", "\\mathbb{R}");
        registrar.DefineMacro("\\Z", "\\mathbb{Z}");
        registrar.DefineMacro("\\alef", "\\aleph");
        registrar.DefineMacro("\\alefsym", "\\aleph");
        registrar.DefineMacro("\\bull", "\\bullet");
        registrar.DefineMacro("\\clubs", "\\clubsuit");
        registrar.DefineMacro("\\cnums", "\\mathbb{C}");
        registrar.DefineMacro("\\Complex", "\\mathbb{C}");
        registrar.DefineMacro("\\Dagger", "\\ddagger");
        registrar.DefineMacro("\\diamonds", "\\diamondsuit");
        registrar.DefineMacro("\\empty", "\\emptyset");
        registrar.DefineMacro("\\exist", "\\exists");
        registrar.DefineMacro("\\harr", "\\leftrightarrow");
        registrar.DefineMacro("\\hArr", "\\Leftrightarrow");
        registrar.DefineMacro("\\Harr", "\\Leftrightarrow");
        registrar.DefineMacro("\\hearts", "\\heartsuit");
        registrar.DefineMacro("\\image", "\\Im");
        registrar.DefineMacro("\\infin", "\\infty");
        registrar.DefineMacro("\\isin", "\\in");
        registrar.DefineMacro("\\larr", "\\leftarrow");
        registrar.DefineMacro("\\lArr", "\\Leftarrow");
        registrar.DefineMacro("\\Larr", "\\Leftarrow");
        registrar.DefineMacro("\\lrarr", "\\leftrightarrow");
        registrar.DefineMacro("\\lrArr", "\\Leftrightarrow");
        registrar.DefineMacro("\\Lrarr", "\\Leftrightarrow");
        registrar.DefineMacro("\\natnums", "\\mathbb{N}");
        registrar.DefineMacro("\\plusmn", "\\pm");
        registrar.DefineMacro("\\rarr", "\\rightarrow");
        registrar.DefineMacro("\\rArr", "\\Rightarrow");
        registrar.DefineMacro("\\Rarr", "\\Rightarrow");
        registrar.DefineMacro("\\real", "\\Re");
        registrar.DefineMacro("\\reals", "\\mathbb{R}");
        registrar.DefineMacro("\\Reals", "\\mathbb{R}");
        registrar.DefineMacro("\\sdot", "\\cdot");
        registrar.DefineMacro("\\sect", "\\S");
        registrar.DefineMacro("\\spades", "\\spadesuit");
        registrar.DefineMacro("\\sub", "\\subset");
        registrar.DefineMacro("\\sube", "\\subseteq");
        registrar.DefineMacro("\\supe", "\\supseteq");
        registrar.DefineMacro("\\thetasym", "\\vartheta");
        registrar.DefineMacro("\\weierp", "\\wp");
    }
}
