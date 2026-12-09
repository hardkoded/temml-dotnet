// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>
/// Implements the Physics Package for LaTeX input. Maps to contrib/physics/physics.js.
/// </summary>
/// <remarks>
/// The original version of the upstream file is Copyright (c) 2015-2016 Kolen Cheung
/// &lt;https://github.com/ickc/MathJax-third-party-extensions&gt;, licensed under the Apache License,
/// Version 2.0. Upstream revised it to be called from Temml instead of MathJax and to leave out \Re and
/// \Im and \pdv (which would conflict with \pdv from the LaTeX derivative package), and releases the revision under the MIT license.
/// </remarks>
internal static class Physics
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        registrar.DefineMacro("\\quantity", "{\\left\\{ #1 \\right\\}}");
        registrar.DefineMacro("\\qty", "{\\left\\{ #1 \\right\\}}");
        registrar.DefineMacro("\\pqty", "{\\left( #1 \\right)}");
        registrar.DefineMacro("\\bqty", "{\\left[ #1 \\right]}");
        registrar.DefineMacro("\\vqty", "{\\left\\vert #1 \\right\\vert}");
        registrar.DefineMacro("\\Bqty", "{\\left\\{ #1 \\right\\}}");
        registrar.DefineMacro("\\absolutevalue", "{\\left\\vert #1 \\right\\vert}");
        registrar.DefineMacro("\\abs", "{\\left\\vert #1 \\right\\vert}");
        registrar.DefineMacro("\\norm", "{\\left\\Vert #1 \\right\\Vert}");
        registrar.DefineMacro("\\evaluated", "{\\left.#1 \\right\\vert}");
        registrar.DefineMacro("\\eval", "{\\left.#1 \\right\\vert}");
        registrar.DefineMacro("\\order", "{\\mathcal{O} \\left( #1 \\right)}");
        registrar.DefineMacro("\\commutator", "{\\left[ #1 , #2 \\right]}");
        registrar.DefineMacro("\\comm", "{\\left[ #1 , #2 \\right]}");
        registrar.DefineMacro("\\anticommutator", "{\\left\\{ #1 , #2 \\right\\}}");
        registrar.DefineMacro("\\acomm", "{\\left\\{ #1 , #2 \\right\\}}");
        registrar.DefineMacro("\\poissonbracket", "{\\left\\{ #1 , #2 \\right\\}}");
        registrar.DefineMacro("\\pb", "{\\left\\{ #1 , #2 \\right\\}}");
        registrar.DefineMacro("\\vectorbold", "{\\boldsymbol{ #1 }}");
        registrar.DefineMacro("\\vb", "{\\boldsymbol{ #1 }}");
        registrar.DefineMacro("\\vectorarrow", "{\\vec{\\boldsymbol{ #1 }}}");
        registrar.DefineMacro("\\va", "{\\vec{\\boldsymbol{ #1 }}}");
        registrar.DefineMacro("\\vectorunit", "{{\\boldsymbol{\\hat{ #1 }}}}");
        registrar.DefineMacro("\\vu", "{{\\boldsymbol{\\hat{ #1 }}}}");
        registrar.DefineMacro("\\dotproduct", "\\mathbin{\\boldsymbol\\cdot}");
        registrar.DefineMacro("\\vdot", "{\\boldsymbol\\cdot}");
        registrar.DefineMacro("\\crossproduct", "\\mathbin{\\boldsymbol\\times}");
        registrar.DefineMacro("\\cross", "\\mathbin{\\boldsymbol\\times}");
        registrar.DefineMacro("\\cp", "\\mathbin{\\boldsymbol\\times}");
        registrar.DefineMacro("\\gradient", "{\\boldsymbol\\nabla}");
        registrar.DefineMacro("\\grad", "{\\boldsymbol\\nabla}");
        registrar.DefineMacro("\\divergence", "{\\grad\\vdot}");
        //temml.__defineMacro("\\div", "{\\grad\\vdot}"); Not included in Temml. Conflicts w/LaTeX \div
        registrar.DefineMacro("\\curl", "{\\grad\\cross}");
        registrar.DefineMacro("\\laplacian", "\\nabla^2");
        registrar.DefineMacro("\\tr", "{\\operatorname{tr}}");
        registrar.DefineMacro("\\Tr", "{\\operatorname{Tr}}");
        registrar.DefineMacro("\\rank", "{\\operatorname{rank}}");
        registrar.DefineMacro("\\erf", "{\\operatorname{erf}}");
        registrar.DefineMacro("\\Res", "{\\operatorname{Res}}");
        registrar.DefineMacro("\\principalvalue", "{\\mathcal{P}}");
        registrar.DefineMacro("\\pv", "{\\mathcal{P}}");
        registrar.DefineMacro("\\PV", "{\\operatorname{P.V.}}");
        // Temml does not use the next two lines. They conflict with LaTeX letters.
        //temml.__defineMacro("\\Re", "{\\operatorname{Re} \\left\\{ #1 \\right\\}}");
        //temml.__defineMacro("\\Im", "{\\operatorname{Im} \\left\\{ #1 \\right\\}}");
        registrar.DefineMacro("\\qqtext", "{\\quad\\text{ #1 }\\quad}");
        registrar.DefineMacro("\\qq", "{\\quad\\text{ #1 }\\quad}");
        registrar.DefineMacro("\\qcomma", "{\\text{,}\\quad}");
        registrar.DefineMacro("\\qc", "{\\text{,}\\quad}");
        registrar.DefineMacro("\\qcc", "{\\quad\\text{c.c.}\\quad}");
        registrar.DefineMacro("\\qif", "{\\quad\\text{if}\\quad}");
        registrar.DefineMacro("\\qthen", "{\\quad\\text{then}\\quad}");
        registrar.DefineMacro("\\qelse", "{\\quad\\text{else}\\quad}");
        registrar.DefineMacro("\\qotherwise", "{\\quad\\text{otherwise}\\quad}");
        registrar.DefineMacro("\\qunless", "{\\quad\\text{unless}\\quad}");
        registrar.DefineMacro("\\qgiven", "{\\quad\\text{given}\\quad}");
        registrar.DefineMacro("\\qusing", "{\\quad\\text{using}\\quad}");
        registrar.DefineMacro("\\qassume", "{\\quad\\text{assume}\\quad}");
        registrar.DefineMacro("\\qsince", "{\\quad\\text{since}\\quad}");
        registrar.DefineMacro("\\qlet", "{\\quad\\text{let}\\quad}");
        registrar.DefineMacro("\\qfor", "{\\quad\\text{for}\\quad}");
        registrar.DefineMacro("\\qall", "{\\quad\\text{all}\\quad}");
        registrar.DefineMacro("\\qeven", "{\\quad\\text{even}\\quad}");
        registrar.DefineMacro("\\qodd", "{\\quad\\text{odd}\\quad}");
        registrar.DefineMacro("\\qinteger", "{\\quad\\text{integer}\\quad}");
        registrar.DefineMacro("\\qand", "{\\quad\\text{and}\\quad}");
        registrar.DefineMacro("\\qor", "{\\quad\\text{or}\\quad}");
        registrar.DefineMacro("\\qas", "{\\quad\\text{as}\\quad}");
        registrar.DefineMacro("\\qin", "{\\quad\\text{in}\\quad}");
        registrar.DefineMacro("\\differential", "{\\text{d}}");
        registrar.DefineMacro("\\dd", "{\\text{d}}");
        registrar.DefineMacro("\\derivative", "{\\frac{\\text{d}{ #1 }}{\\text{d}{ #2 }}}");
        registrar.DefineMacro("\\dv", "{\\frac{\\text{d}{ #1 }}{\\text{d}{ #2 }}}");
        registrar.DefineMacro("\\partialderivative", "{\\frac{\\partial{ #1 }}{\\partial{ #2 }}}");
        registrar.DefineMacro("\\variation", "{\\delta}");
        registrar.DefineMacro("\\var", "{\\delta}");
        registrar.DefineMacro("\\functionalderivative", "{\\frac{\\delta{ #1 }}{\\delta{ #2 }}}");
        registrar.DefineMacro("\\fdv", "{\\frac{\\delta{ #1 }}{\\delta{ #2 }}}");
        registrar.DefineMacro(
            "\\innerproduct",
            "{\\left\\langle {#1} \\mid { #2} \\right\\rangle}"
        );
        registrar.DefineMacro(
            "\\outerproduct",
            "{\\left\\vert { #1 } \\right\\rangle\\left\\langle { #2} \\right\\vert}"
        );
        registrar.DefineMacro(
            "\\dyad",
            "{\\left\\vert { #1 } \\right\\rangle\\left\\langle { #2} \\right\\vert}"
        );
        registrar.DefineMacro(
            "\\ketbra",
            "{\\left\\vert { #1 } \\right\\rangle\\left\\langle { #2} \\right\\vert}"
        );
        registrar.DefineMacro(
            "\\op",
            "{\\left\\vert { #1 } \\right\\rangle\\left\\langle { #2} \\right\\vert}"
        );
        registrar.DefineMacro("\\expectationvalue", "{\\left\\langle {#1 } \\right\\rangle}");
        registrar.DefineMacro("\\expval", "{\\left\\langle {#1 } \\right\\rangle}");
        registrar.DefineMacro("\\ev", "{\\left\\langle {#1 } \\right\\rangle}");
        registrar.DefineMacro(
            "\\matrixelement",
            "{\\left\\langle{ #1 }\\right\\vert{ #2 }\\left\\vert{#3}\\right\\rangle}"
        );
        registrar.DefineMacro(
            "\\matrixel",
            "{\\left\\langle{ #1 }\\right\\vert{ #2 }\\left\\vert{#3}\\right\\rangle}"
        );
        registrar.DefineMacro(
            "\\mel",
            "{\\left\\langle{ #1 }\\right\\vert{ #2 }\\left\\vert{#3}\\right\\rangle}"
        );
    }
}
