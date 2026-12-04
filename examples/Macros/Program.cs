// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

#region macros-option
var options = new TemmlOptions
{
    Macros = new TemmlMacroDictionary
    {
        [@"\RR"] = @"\mathbb{R}",
        [@"\norm"] = @"\lVert #1 \rVert",
    },
};

Console.WriteLine(TemmlRenderer.RenderToString(@"\norm{x} \in \RR", options));
#endregion

#region shared-macros
// \gdef writes into the dictionary you pass, so later renders see the macro.
var shared = new TemmlOptions { Macros = new TemmlMacroDictionary() };

TemmlRenderer.RenderToString(@"\gdef\half{\frac{1}{2}}", shared);
Console.WriteLine(TemmlRenderer.RenderToString(@"\half + \half = 1", shared));
#endregion

#region define-preamble
var preamble = TemmlRenderer.DefinePreamble(
    @"\newcommand\d[0]{\operatorname{d}\!}
      \def\foo{x^2}
      \definecolor{sortaGreen}{RGB}{128,128,0}"
);

var withPreamble = new TemmlOptions { Macros = preamble };
Console.WriteLine(
    TemmlRenderer.RenderToString(@"\color{sortaGreen} \int \foo \, \d x", withPreamble)
);
#endregion

#region define-macro
// Adds a built-in macro for every later render in the process. Do this once, at startup.
TemmlRenderer.DefineMacro(@"\QQ", @"\mathbb{Q}");

Console.WriteLine(TemmlRenderer.RenderToString(@"\sqrt{2} \notin \QQ"));
#endregion

#region define-symbol
// Adds a symbol to the built-in table, also for the whole process.
TemmlRenderer.DefineSymbol(TemmlMode.Math, "mathord", "☺", @"\smiley");

Console.WriteLine(TemmlRenderer.RenderToString(@"x = \smiley"));
#endregion

#region extensions
// mhchem, physics, and texvc are always available.
Console.WriteLine(TemmlRenderer.RenderToString(@"\ce{2H2 + O2 -> 2H2O}"));
Console.WriteLine(TemmlRenderer.RenderToString(@"\pdv{f}{x}"));
Console.WriteLine(TemmlRenderer.RenderToString(@"\R^n"));
#endregion
