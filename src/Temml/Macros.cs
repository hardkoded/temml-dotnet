// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;
using System.Text.RegularExpressions;

namespace Temml;

/// <summary>
/// Predefined macros for Temml, which define some commands in terms of others. Maps to src/macros.js.
/// </summary>
internal static class MacroDefinitions
{
    // AMSMath's automatic \dots, based on \mdots@@ macro.
    private static readonly Dictionary<string, string> DotsByToken = new(StringComparer.Ordinal)
    {
        [","] = "\\dotsc",
        ["\\not"] = "\\dotsb",
        // \keybin@ checks for the following:
        ["+"] = "\\dotsb",
        ["="] = "\\dotsb",
        ["<"] = "\\dotsb",
        [">"] = "\\dotsb",
        ["-"] = "\\dotsb",
        ["*"] = "\\dotsb",
        [":"] = "\\dotsb",
        // Symbols whose definition starts with \DOTSB:
        ["\\DOTSB"] = "\\dotsb",
        ["\\coprod"] = "\\dotsb",
        ["\\bigvee"] = "\\dotsb",
        ["\\bigwedge"] = "\\dotsb",
        ["\\biguplus"] = "\\dotsb",
        ["\\bigcap"] = "\\dotsb",
        ["\\bigcup"] = "\\dotsb",
        ["\\prod"] = "\\dotsb",
        ["\\sum"] = "\\dotsb",
        ["\\bigotimes"] = "\\dotsb",
        ["\\bigoplus"] = "\\dotsb",
        ["\\bigodot"] = "\\dotsb",
        ["\\bigsqcap"] = "\\dotsb",
        ["\\bigsqcup"] = "\\dotsb",
        ["\\bigtimes"] = "\\dotsb",
        ["\\And"] = "\\dotsb",
        ["\\longrightarrow"] = "\\dotsb",
        ["\\Longrightarrow"] = "\\dotsb",
        ["\\longleftarrow"] = "\\dotsb",
        ["\\Longleftarrow"] = "\\dotsb",
        ["\\longleftrightarrow"] = "\\dotsb",
        ["\\Longleftrightarrow"] = "\\dotsb",
        ["\\mapsto"] = "\\dotsb",
        ["\\longmapsto"] = "\\dotsb",
        ["\\hookrightarrow"] = "\\dotsb",
        ["\\doteq"] = "\\dotsb",
        // Symbols whose definition starts with \mathbin:
        ["\\mathbin"] = "\\dotsb",
        // Symbols whose definition starts with \mathrel:
        ["\\mathrel"] = "\\dotsb",
        ["\\relbar"] = "\\dotsb",
        ["\\Relbar"] = "\\dotsb",
        ["\\xrightarrow"] = "\\dotsb",
        ["\\xleftarrow"] = "\\dotsb",
        // Symbols whose definition starts with \DOTSI:
        ["\\DOTSI"] = "\\dotsi",
        ["\\int"] = "\\dotsi",
        ["\\oint"] = "\\dotsi",
        ["\\iint"] = "\\dotsi",
        ["\\iiint"] = "\\dotsi",
        ["\\iiiint"] = "\\dotsi",
        // Symbols whose definition starts with \DOTSX:
        ["\\DOTSX"] = "\\dotsx",
    };

    private static readonly Regex VertRegEx = JsRegex.Create(@"\|\||\||\\\|");

    private static readonly Regex SingleVertRegEx = JsRegex.Create(@"\|");

    /// <summary>Joins the texts of an argument, whose tokens are in reverse order. Maps to stringFromArg.</summary>
    internal static string StringFromArg(IReadOnlyList<TemmlToken> arg)
    {
        var str = new StringBuilder();
        for (var i = arg.Count - 1; i > -1; i--)
        {
            str.Append(arg[i].Text);
        }

        return str.ToString();
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        //////////////////////////////////////////////////////////////////////
        // macro tools

        registrar.DefineMacro("\\noexpand", context =>
        {
            // The expansion is the token itself; but that token is interpreted
            // as if its meaning were ‘\relax’ if it is a control sequence that
            // would ordinarily be expanded by TeX’s expansion rules.
            var t = context.PopToken();
            if (context.IsExpandable(t.Text))
            {
                t.NoExpand = true;
                t.TreatAsRelax = true;
            }

            return Tokens([t]);
        });

        registrar.DefineMacro("\\expandafter", context =>
        {
            // TeX first reads the token that comes immediately after \expandafter,
            // without expanding it; let’s call this token t. Then TeX reads the
            // token that comes after t (and possibly more tokens, if that token
            // has an argument), replacing it by its expansion. Finally TeX puts
            // t back in front of that expansion.
            var t = context.PopToken();
            context.ExpandOnce(true); // expand only an expandable token
            return Tokens([t]);
        });

        // LaTeX's \@firstoftwo{#1}{#2} expands to #1, skipping #2
        // TeX source: \long\def\@firstoftwo#1#2{#1}
        registrar.DefineMacro("\\@firstoftwo", context => Tokens(context.ConsumeArgs(2)[0]));

        // LaTeX's \@secondoftwo{#1}{#2} expands to #2, skipping #1
        // TeX source: \long\def\@secondoftwo#1#2{#2}
        registrar.DefineMacro("\\@secondoftwo", context => Tokens(context.ConsumeArgs(2)[1]));

        // LaTeX's \@ifnextchar{#1}{#2}{#3} looks ahead to the next (unexpanded)
        // symbol that isn't a space, consuming any spaces but not consuming the
        // first nonspace character.  If that nonspace character matches #1, then
        // the macro expands to #2; otherwise, it expands to #3.
        registrar.DefineMacro("\\@ifnextchar", context =>
        {
            var args = context.ConsumeArgs(3); // symbol, if, else
            context.ConsumeSpaces();
            var nextToken = context.Future();
            return Tokens(
                args[0].Count == 1 && args[0][0].Text == nextToken.Text ? args[1] : args[2]
            );
        });

        // LaTeX's \@ifstar{#1}{#2} looks ahead to the next (unexpanded) symbol.
        // If it is `*`, then it consumes the symbol, and the macro expands to #1;
        // otherwise, the macro expands to #2 (without consuming the symbol).
        // TeX source: \def\@ifstar#1{\@ifnextchar *{\@firstoftwo{#1}}}
        registrar.DefineMacro("\\@ifstar", "\\@ifnextchar *{\\@firstoftwo{#1}}");

        // LaTeX's \TextOrMath{#1}{#2} expands to #1 in text mode, #2 in math mode
        registrar.DefineMacro("\\TextOrMath", context =>
        {
            var args = context.ConsumeArgs(2);
            return Tokens(context.Mode == TemmlMode.Text ? args[0] : args[1]);
        });

        // TeX \char makes a literal character (catcode 12) using the following forms:
        // (see The TeXBook, p. 43)
        //   \char123  -- decimal
        //   \char'123 -- octal
        //   \char"123 -- hex
        //   \char`x   -- character that can be written (i.e. isn't active)
        //   \char`\x  -- character that cannot be written (e.g. %)
        // These all refer to characters from the font, so we turn them into special
        // calls to a function \@char dealt with in the Parser.
        registrar.DefineMacro("\\char", Char);

        // The Latin Modern font renders <mi>√</mi> at the wrong vertical alignment.
        // This macro provides a better rendering.
        registrar.DefineMacro("\\surd", "\\sqrt{\\vphantom{|}}");

        // See comment for \oplus in symbols.js.
        registrar.DefineMacro("\u2295", "\\oplus");

        // Since Temml has no \par, ignore \long.
        registrar.DefineMacro("\\long", "");

        //////////////////////////////////////////////////////////////////////
        // Grouping
        // \let\bgroup={ \let\egroup=}
        registrar.DefineMacro("\\bgroup", "{");
        registrar.DefineMacro("\\egroup", "}");

        // Symbols from latex.ltx:
        // \def~{\nobreakspace{}}
        // \def\lq{`}
        // \def\rq{'}
        // \def \aa {\r a}
        registrar.DefineMacro("~", "\\nobreakspace");
        registrar.DefineMacro("\\lq", "`");
        registrar.DefineMacro("\\rq", "'");
        registrar.DefineMacro("\\aa", "\\r a");

        registrar.DefineMacro("\\Bbbk", "\\Bbb{k}");

        // \mathstrut from the TeXbook, p 360
        registrar.DefineMacro("\\mathstrut", "\\vphantom{(}");

        // \underbar from TeXbook p 353
        registrar.DefineMacro("\\underbar", "\\underline{\\text{#1}}");

        //////////////////////////////////////////////////////////////////////
        // LaTeX_2ε

        // \vdots{\vbox{\baselineskip4\p@  \lineskiplimit\z@
        // \kern6\p@\hbox{.}\hbox{.}\hbox{.}}}
        // We'll call \varvdots, which gets a glyph from symbols.js.
        // The zero-width rule gets us an equivalent to the vertical 6pt kern.
        registrar.DefineMacro("\\vdots", "{\\varvdots\\rule{0pt}{15pt}}");
        registrar.DefineMacro("\u22ee", "\\vdots");

        // {array} environment gaps
        registrar.DefineMacro("\\arraystretch", "1"); // line spacing factor times 12pt
        registrar.DefineMacro("\\arraycolsep", "6pt"); // half the width separating columns

        //////////////////////////////////////////////////////////////////////
        // amsmath.sty
        // http://mirrors.concertpass.com/tex-archive/macros/latex/required/amsmath/amsmath.pdf

        //\newcommand{\substack}[1]{\subarray{c}#1\endsubarray}
        registrar.DefineMacro("\\substack", "\\begin{subarray}{c}#1\\end{subarray}");

        // \def\iff{\DOTSB\;\Longleftrightarrow\;}
        // \def\implies{\DOTSB\;\Longrightarrow\;}
        // \def\impliedby{\DOTSB\;\Longleftarrow\;}
        registrar.DefineMacro("\\iff", "\\DOTSB\\;\\Longleftrightarrow\\;");
        registrar.DefineMacro("\\implies", "\\DOTSB\\;\\Longrightarrow\\;");
        registrar.DefineMacro("\\impliedby", "\\DOTSB\\;\\Longleftarrow\\;");

        // AMSMath's automatic \dots, based on \mdots@@ macro.
        registrar.DefineMacro("\\dots", Dots);

        registrar.DefineMacro("\\dotsb", "\\cdots");
        registrar.DefineMacro("\\dotsm", "\\cdots");
        registrar.DefineMacro("\\dotsi", "\\!\\cdots");
        registrar.DefineMacro("\\idotsint", "\\int\\!\\cdots\\!\\int");
        // amsmath doesn't actually define \dotsx, but \dots followed by a macro
        // starting with \DOTSX implies \dotso, and then \extra@ detects this case
        // and forces the added `\,`.
        registrar.DefineMacro("\\dotsx", "\\ldots\\,");

        // \let\DOTSI\relax
        // \let\DOTSB\relax
        // \let\DOTSX\relax
        registrar.DefineMacro("\\DOTSI", "\\relax");
        registrar.DefineMacro("\\DOTSB", "\\relax");
        registrar.DefineMacro("\\DOTSX", "\\relax");

        // Spacing, based on amsmath.sty's override of LaTeX defaults
        // \DeclareRobustCommand{\tmspace}[3]{%
        //   \ifmmode\mskip#1#2\else\kern#1#3\fi\relax}
        registrar.DefineMacro("\\tmspace", "\\TextOrMath{\\kern#1#3}{\\mskip#1#2}\\relax");
        // \renewcommand{\,}{\tmspace+\thinmuskip{.1667em}}
        // TODO: math mode should use \thinmuskip
        registrar.DefineMacro("\\,", "{\\tmspace+{3mu}{.1667em}}");
        // \let\thinspace\,
        registrar.DefineMacro("\\thinspace", "\\,");
        // \def\>{\mskip\medmuskip}
        // \renewcommand{\:}{\tmspace+\medmuskip{.2222em}}
        // TODO: \> and math mode of \: should use \medmuskip = 4mu plus 2mu minus 4mu
        registrar.DefineMacro("\\>", "\\mskip{4mu}");
        registrar.DefineMacro("\\:", "{\\tmspace+{4mu}{.2222em}}");
        // \let\medspace\:
        registrar.DefineMacro("\\medspace", "\\:");
        // \renewcommand{\;}{\tmspace+\thickmuskip{.2777em}}
        // TODO: math mode should use \thickmuskip = 5mu plus 5mu
        registrar.DefineMacro("\\;", "{\\tmspace+{5mu}{.2777em}}");
        // \let\thickspace\;
        registrar.DefineMacro("\\thickspace", "\\;");
        // \renewcommand{\!}{\tmspace-\thinmuskip{.1667em}}
        // TODO: math mode should use \thinmuskip
        registrar.DefineMacro("\\!", "{\\tmspace-{3mu}{.1667em}}");
        // \let\negthinspace\!
        registrar.DefineMacro("\\negthinspace", "\\!");
        // \newcommand{\negmedspace}{\tmspace-\medmuskip{.2222em}}
        // TODO: math mode should use \medmuskip
        registrar.DefineMacro("\\negmedspace", "{\\tmspace-{4mu}{.2222em}}");
        // \newcommand{\negthickspace}{\tmspace-\thickmuskip{.2777em}}
        // TODO: math mode should use \thickmuskip
        registrar.DefineMacro("\\negthickspace", "{\\tmspace-{5mu}{.277em}}");
        // \def\enspace{\kern.5em }
        registrar.DefineMacro("\\enspace", "\\kern.5em ");
        // \def\enskip{\hskip.5em\relax}
        registrar.DefineMacro("\\enskip", "\\hskip.5em\\relax");
        // \def\quad{\hskip1em\relax}
        registrar.DefineMacro("\\quad", "\\hskip1em\\relax");
        // \def\qquad{\hskip2em\relax}
        registrar.DefineMacro("\\qquad", "\\hskip2em\\relax");

        registrar.DefineMacro("\\AA", "\\TextOrMath{\\Angstrom}{\\mathring{A}}\\relax");

        // \tag@in@display form of \tag
        registrar.DefineMacro("\\tag", "\\@ifstar\\tag@literal\\tag@paren");
        registrar.DefineMacro("\\tag@paren", "\\tag@literal{({#1})}");
        registrar.DefineMacro("\\tag@literal", context =>
        {
            if (context.Macros.Get("\\df@tag") is { IsTruthy: true })
            {
                throw new ParseError("Multiple \\tag");
            }

            return "\\gdef\\df@tag{\\text{#1}}";
        });
        registrar.DefineMacro("\\notag", "\\nonumber");
        registrar.DefineMacro("\\nonumber", "\\gdef\\@eqnsw{0}");

        // \renewcommand{\bmod}{\nonscript\mskip-\medmuskip\mkern5mu\mathbin
        //   {\operator@font mod}\penalty900
        //   \mkern5mu\nonscript\mskip-\medmuskip}
        // \newcommand{\pod}[1]{\allowbreak
        //   \if@display\mkern18mu\else\mkern8mu\fi(#1)}
        // \renewcommand{\pmod}[1]{\pod{{\operator@font mod}\mkern6mu#1}}
        // \newcommand{\mod}[1]{\allowbreak\if@display\mkern18mu
        //   \else\mkern12mu\fi{\operator@font mod}\,\,#1}
        // TODO: math mode should use \medmuskip = 4mu plus 2mu minus 4mu
        registrar.DefineMacro("\\bmod", "\\mathbin{\\text{mod}}");
        registrar.DefineMacro(
            "\\pod",
            "\\allowbreak\\mathchoice{\\mkern18mu}{\\mkern8mu}{\\mkern8mu}{\\mkern8mu}(#1)"
        );
        registrar.DefineMacro("\\pmod", "\\pod{{\\rm mod}\\mkern6mu#1}");
        registrar.DefineMacro(
            "\\mod",
            "\\allowbreak\\mathchoice{\\mkern18mu}{\\mkern12mu}{\\mkern12mu}{\\mkern12mu}{\\rm mod}\\,\\,#1"
        );

        //////////////////////////////////////////////////////////////////////
        // LaTeX source2e

        // \expandafter\let\expandafter\@normalcr
        //     \csname\expandafter\@gobble\string\\ \endcsname
        // \DeclareRobustCommand\newline{\@normalcr\relax}
        registrar.DefineMacro("\\newline", "\\\\\\relax");

        // \def\TeX{T\kern-.1667em\lower.5ex\hbox{E}\kern-.125emX\@}
        // TODO: Doesn't normally work in math mode because \@ fails.
        registrar.DefineMacro(
            "\\TeX",
            "\\textrm{T}\\kern-.1667em\\raisebox{-.5ex}{E}\\kern-.125em\\textrm{X}"
        );

        registrar.DefineMacro(
            "\\LaTeX",
            "\\textrm{L}\\kern-.35em\\raisebox{0.2em}{\\scriptstyle A}\\kern-.15em\\TeX"
        );

        registrar.DefineMacro(
            "\\Temml",
            "\\textrm{T}\\kern-0.2em\\lower{0.2em}{\\textrm{E}}\\kern-0.08em{\\textrm{M}\\kern-0.08em\\raise{0.2em}\\textrm{M}\\kern-0.08em\\textrm{L}}"
        );

        // \DeclareRobustCommand\hspace{\@ifstar\@hspacer\@hspace}
        // \def\@hspace#1{\hskip  #1\relax}
        // \def\@hspacer#1{\vrule \@width\z@\nobreak
        //                 \hskip #1\hskip \z@skip}
        registrar.DefineMacro("\\hspace", "\\@ifstar\\@hspacer\\@hspace");
        registrar.DefineMacro("\\@hspace", "\\hskip #1\\relax");
        registrar.DefineMacro("\\@hspacer", "\\rule{0pt}{0pt}\\hskip #1\\relax");

        registrar.DefineMacro("\\colon", "\\mathpunct{\\char\"3a}");

        //////////////////////////////////////////////////////////////////////
        // mathtools.sty

        registrar.DefineMacro("\\prescript", "\\pres@cript{^{#1}_{#2}}{}{#3}");

        //\providecommand\ordinarycolon{:}
        registrar.DefineMacro("\\ordinarycolon", "\\char\"3a");
        // Raise to center on the math axis, as closely as possible.
        registrar.DefineMacro("\\vcentcolon", "\\mathrel{\\raisebox{0.035em}{\\ordinarycolon}}");
        // \providecommand*\coloneq{\vcentcolon\mathrel{\mkern-1.2mu}\mathrel{-}}
        registrar.DefineMacro(
            "\\coloneq",
            "\\mathrel{\\raisebox{0.035em}{\\ordinarycolon}\\char\"2212}"
        );
        // \providecommand*\Coloneq{\dblcolon\mathrel{\mkern-1.2mu}\mathrel{-}}
        registrar.DefineMacro("\\Coloneq", "\\mathrel{\\char\"2237\\char\"2212}");
        // \providecommand*\Eqqcolon{=\mathrel{\mkern-1.2mu}\dblcolon}
        registrar.DefineMacro("\\Eqqcolon", "\\mathrel{\\char\"3d\\char\"2237}");
        // \providecommand*\Eqcolon{\mathrel{-}\mathrel{\mkern-1.2mu}\dblcolon}
        registrar.DefineMacro("\\Eqcolon", "\\mathrel{\\char\"2212\\char\"2237}");
        // \providecommand*\colonapprox{\vcentcolon\mathrel{\mkern-1.2mu}\approx}
        registrar.DefineMacro(
            "\\colonapprox",
            "\\mathrel{\\raisebox{0.035em}{\\ordinarycolon}\\char\"2248}"
        );
        // \providecommand*\Colonapprox{\dblcolon\mathrel{\mkern-1.2mu}\approx}
        registrar.DefineMacro("\\Colonapprox", "\\mathrel{\\char\"2237\\char\"2248}");
        // \providecommand*\colonsim{\vcentcolon\mathrel{\mkern-1.2mu}\sim}
        registrar.DefineMacro(
            "\\colonsim",
            "\\mathrel{\\raisebox{0.035em}{\\ordinarycolon}\\char\"223c}"
        );
        // \providecommand*\Colonsim{\dblcolon\mathrel{\mkern-1.2mu}\sim}
        registrar.DefineMacro(
            "\\Colonsim",
            "\\mathrel{\\raisebox{0.035em}{\\ordinarycolon}\\char\"223c}"
        );

        //////////////////////////////////////////////////////////////////////
        // colonequals.sty

        // Alternate names for mathtools's macros:
        registrar.DefineMacro("\\ratio", "\\vcentcolon");
        registrar.DefineMacro("\\coloncolon", "\\dblcolon");
        registrar.DefineMacro("\\colonequals", "\\coloneqq");
        registrar.DefineMacro("\\coloncolonequals", "\\Coloneqq");
        registrar.DefineMacro("\\equalscolon", "\\eqqcolon");
        registrar.DefineMacro("\\equalscoloncolon", "\\Eqqcolon");
        registrar.DefineMacro("\\colonminus", "\\coloneq");
        registrar.DefineMacro("\\coloncolonminus", "\\Coloneq");
        registrar.DefineMacro("\\minuscolon", "\\eqcolon");
        registrar.DefineMacro("\\minuscoloncolon", "\\Eqcolon");
        // \colonapprox name is same in mathtools and colonequals.
        registrar.DefineMacro("\\coloncolonapprox", "\\Colonapprox");
        // \colonsim name is same in mathtools and colonequals.
        registrar.DefineMacro("\\coloncolonsim", "\\Colonsim");

        // Present in newtxmath, pxfonts and txfonts
        registrar.DefineMacro("\\notni", "\\mathrel{\\char`\u220c}");
        registrar.DefineMacro("\\limsup", "\\DOTSB\\operatorname*{lim\\,sup}");
        registrar.DefineMacro("\\liminf", "\\DOTSB\\operatorname*{lim\\,inf}");

        //////////////////////////////////////////////////////////////////////
        // From amsopn.sty
        registrar.DefineMacro("\\injlim", "\\DOTSB\\operatorname*{inj\\,lim}");
        registrar.DefineMacro("\\projlim", "\\DOTSB\\operatorname*{proj\\,lim}");
        registrar.DefineMacro("\\varlimsup", "\\DOTSB\\operatorname*{\\overline{\\text{lim}}}");
        registrar.DefineMacro("\\varliminf", "\\DOTSB\\operatorname*{\\underline{\\text{lim}}}");
        registrar.DefineMacro(
            "\\varinjlim",
            "\\DOTSB\\operatorname*{\\underrightarrow{\\text{lim}}}"
        );
        registrar.DefineMacro(
            "\\varprojlim",
            "\\DOTSB\\operatorname*{\\underleftarrow{\\text{lim}}}"
        );

        registrar.DefineMacro("\\centerdot", "{\\medspace\\rule{0.167em}{0.189em}\\medspace}");

        //////////////////////////////////////////////////////////////////////
        // statmath.sty
        // https://ctan.math.illinois.edu/macros/latex/contrib/statmath/statmath.pdf

        registrar.DefineMacro("\\argmin", "\\DOTSB\\operatorname*{arg\\,min}");
        registrar.DefineMacro("\\argmax", "\\DOTSB\\operatorname*{arg\\,max}");
        registrar.DefineMacro("\\plim", "\\DOTSB\\operatorname*{plim}");

        //////////////////////////////////////////////////////////////////////
        // MnSymbol.sty

        registrar.DefineMacro("\\leftmodels", "\\mathop{\\reflectbox{$\\models$}}");

        //////////////////////////////////////////////////////////////////////
        // braket.sty
        // http://ctan.math.washington.edu/tex-archive/macros/latex/contrib/braket/braket.pdf

        registrar.DefineMacro("\\bra", "\\mathinner{\\langle{#1}|}");
        registrar.DefineMacro("\\ket", "\\mathinner{|{#1}\\rangle}");
        registrar.DefineMacro("\\braket", "\\mathinner{\\langle{#1}\\rangle}");
        registrar.DefineMacro("\\Bra", "\\left\\langle#1\\right|");
        registrar.DefineMacro("\\Ket", "\\left|#1\\right\\rangle");
        registrar.DefineMacro("\\Braket", context =>
        {
            var argStr = VertRegEx.Replace(RecreateArgStr(context), ReplaceVert);
            return "\\left\\langle{" + argStr + "}\\right\\rangle";
        });
        registrar.DefineMacro("\\Set", context =>
        {
            var argStr = VertRegEx.Replace(RecreateArgStr(context), ReplaceVert, 1);
            return "\\left\\{\\:{" + argStr + "}\\:\\right\\}";
        });
        registrar.DefineMacro("\\set", context =>
        {
            var argStr = SingleVertRegEx.Replace(RecreateArgStr(context), "}\\mid{", 1);
            return "\\{{" + argStr + "}\\}";
        });

        //////////////////////////////////////////////////////////////////////
        // actuarialangle.dtx
        registrar.DefineMacro("\\angln", "{\\angl n}");

        //////////////////////////////////////////////////////////////////////
        // derivative.sty
        registrar.DefineMacro("\\odv", "\\@ifstar\\odv@next\\odv@numerator");
        registrar.DefineMacro("\\odv@numerator", "\\frac{\\mathrm{d}#1}{\\mathrm{d}#2}");
        registrar.DefineMacro("\\odv@next", "\\frac{\\mathrm{d}}{\\mathrm{d}#2}#1");
        registrar.DefineMacro("\\pdv", "\\@ifstar\\pdv@next\\pdv@numerator");

        registrar.DefineMacro("\\pdv@numerator", context =>
        {
            var (numerator, numOp, denominator) = PdvHelper(context.ConsumeArgs(2));
            return "\\frac{" + numOp + " " + numerator + "}{" + denominator + "}";
        });
        registrar.DefineMacro("\\pdv@next", context =>
        {
            var (numerator, numOp, denominator) = PdvHelper(context.ConsumeArgs(2));
            return "\\frac{" + numOp + "}{" + denominator + "} " + numerator;
        });

        //////////////////////////////////////////////////////////////////////
        // upgreek.dtx
        registrar.DefineMacro("\\upalpha", "\\up@greek{\\alpha}");
        registrar.DefineMacro("\\upbeta", "\\up@greek{\\beta}");
        registrar.DefineMacro("\\upgamma", "\\up@greek{\\gamma}");
        registrar.DefineMacro("\\updelta", "\\up@greek{\\delta}");
        registrar.DefineMacro("\\upepsilon", "\\up@greek{\\epsilon}");
        registrar.DefineMacro("\\upzeta", "\\up@greek{\\zeta}");
        registrar.DefineMacro("\\upeta", "\\up@greek{\\eta}");
        registrar.DefineMacro("\\uptheta", "\\up@greek{\\theta}");
        registrar.DefineMacro("\\upiota", "\\up@greek{\\iota}");
        registrar.DefineMacro("\\upkappa", "\\up@greek{\\kappa}");
        registrar.DefineMacro("\\uplambda", "\\up@greek{\\lambda}");
        registrar.DefineMacro("\\upmu", "\\up@greek{\\mu}");
        registrar.DefineMacro("\\upnu", "\\up@greek{\\nu}");
        registrar.DefineMacro("\\upxi", "\\up@greek{\\xi}");
        registrar.DefineMacro("\\upomicron", "\\up@greek{\\omicron}");
        registrar.DefineMacro("\\uppi", "\\up@greek{\\pi}");
        registrar.DefineMacro("\\upalpha", "\\up@greek{\\alpha}");
        registrar.DefineMacro("\\uprho", "\\up@greek{\\rho}");
        registrar.DefineMacro("\\upsigma", "\\up@greek{\\sigma}");
        registrar.DefineMacro("\\uptau", "\\up@greek{\\tau}");
        registrar.DefineMacro("\\upupsilon", "\\up@greek{\\upsilon}");
        registrar.DefineMacro("\\upphi", "\\up@greek{\\phi}");
        registrar.DefineMacro("\\upchi", "\\up@greek{\\chi}");
        registrar.DefineMacro("\\uppsi", "\\up@greek{\\psi}");
        registrar.DefineMacro("\\upomega", "\\up@greek{\\omega}");

        //////////////////////////////////////////////////////////////////////
        // cmll package
        registrar.DefineMacro("\\invamp", "\\mathbin{\\char\"214b}");
        registrar.DefineMacro("\\parr", "\\mathbin{\\char\"214b}");
        registrar.DefineMacro("\\upand", "\\mathbin{\\char\"214b}"); // STIX package
        registrar.DefineMacro("\\with", "\\mathbin{\\char\"26}");
        registrar.DefineMacro("\\multimapinv", "\\mathrel{\\char\"27dc}");
        registrar.DefineMacro("\\multimapboth", "\\mathrel{\\char\"29df}");
        registrar.DefineMacro("\\scoh", "{\\mkern5mu\\char\"2322\\mkern5mu}");
        registrar.DefineMacro("\\sincoh", "{\\mkern5mu\\char\"2323\\mkern5mu}");
        registrar.DefineMacro(
            "\\coh",
            "{\\mkern5mu\\rule{}{0.7em}\\mathrlap{\\smash{\\raise2mu{\\char\"2322}}}\n{\\smash{\\lower4mu{\\char\"2323}}}\\mkern5mu}"
        );
        registrar.DefineMacro(
            "\\incoh",
            "{\\mkern5mu\\rule{}{0.7em}\\mathrlap{\\smash{\\raise2mu{\\char\"2323}}}\n{\\smash{\\lower4mu{\\char\"2322}}}\\mkern5mu}"
        );

        //////////////////////////////////////////////////////////////////////
        // chemstyle package
        registrar.DefineMacro("\\standardstate", "\\text{\\tiny\\char`\u29b5}");
    }

    private static TemmlMacroExpansion Tokens(List<TemmlToken> tokens) => new(tokens, 0);

    // The value of a digit in base 8 through 16, or null. Maps to the digitToNumber table.
    private static int? DigitToNumber(string str, int index)
    {
        var c = index < str.Length ? str[index] : '\0';
        return c switch
        {
            >= '0' and <= '9' => c - '0',
            >= 'a' and <= 'f' => c - 'a' + 10,
            >= 'A' and <= 'F' => c - 'A' + 10,
            _ => null,
        };
    }

    private static (int? Digit, string NumStr) NextCharNumber(MacroExpander context)
    {
        var numStr = context.Future().Text;
        return numStr == "EOF" ? (null, string.Empty) : (DigitToNumber(numStr, 0), numStr);
    }

    private static double AppendCharNumbers(double number, string numStr, int radix)
    {
        for (var i = 1; i < numStr.Length; i++)
        {
            number *= radix;
            number += DigitToNumber(numStr, i) ?? double.NaN;
        }

        return number;
    }

    // TeX \char makes a literal character (catcode 12). The Parser deals with the \@char it expands to.
    private static TemmlMacro Char(MacroExpander context)
    {
        var token = context.PopToken();
        var radix = 0;
        double number = 0;
        if (token.Text == "'")
        {
            radix = 8;
            token = context.PopToken();
        }
        else if (token.Text == "\"")
        {
            radix = 16;
            token = context.PopToken();
        }
        else if (token.Text == "`")
        {
            token = context.PopToken();
            var isControlSequence = JsString.CharAt(token.Text, 0) == "\\";
            if (!isControlSequence && token.Text == "EOF")
            {
                throw new ParseError("\\char` missing argument");
            }

            var code = JsString.CharCodeAt(token.Text, isControlSequence ? 1 : 0);
            number = code < 0 ? double.NaN : code;
        }
        else
        {
            radix = 10;
        }

        if (radix != 0)
        {
            // Parse a number in the given base, starting with first `token`.
            var numStr = token.Text;
            var first = DigitToNumber(numStr, 0);
            if (first is null || first >= radix)
            {
                throw new ParseError(
                    "Invalid base-" + JsNumber.ToString(radix) + " digit " + token.Text
                );
            }

            number = AppendCharNumbers(first.Value, numStr, radix);
            var (digit, nextStr) = NextCharNumber(context);
            while (digit is { } value && value < radix)
            {
                number *= radix;
                number += value;
                number = AppendCharNumbers(number, nextStr, radix);
                context.PopToken();
                (digit, nextStr) = NextCharNumber(context);
            }
        }

        return "\\@char{" + JsNumber.ToString(number) + "}";
    }

    private static TemmlMacro Dots(MacroExpander context)
    {
        // TODO: If used in text mode, should expand to \textellipsis.
        // However, in Temml, \textellipsis and \ldots behave the same
        // (in text mode), and it's unlikely we'd see any of the math commands
        // that affect the behavior of \dots when in text mode.  So fine for now
        // (until we support \ifmmode ... \else ... \fi).
        var next = context.ExpandAfterFuture().Text;
        if (DotsByToken.TryGetValue(next, out var dots))
        {
            return dots;
        }

        if (next.StartsWith("\\not", StringComparison.Ordinal))
        {
            return "\\dotsb";
        }

        return Symbols.Get(TemmlMode.Math, next)?.Group is "bin" or "rel" ? "\\dotsb" : "\\dotso";
    }

    // Recreates the macro's original argument string from the array of parse tokens.
    private static string RecreateArgStr(MacroExpander context)
    {
        var tokens = context.ConsumeArgs(1)[0];
        var str = new StringBuilder();
        var expectedLoc = Start(tokens, tokens.Count - 1);
        for (var i = tokens.Count - 1; i >= 0; i--)
        {
            var actualLoc = Start(tokens, i);
            if (actualLoc > expectedLoc)
            {
                // context.consumeArgs has eaten a space.
                str.Append(' ');
                expectedLoc = actualLoc;
            }

            str.Append(tokens[i].Text);
            expectedLoc += tokens[i].Text.Length;
        }

        return str.ToString();
    }

    // Upstream throws a TypeError for an empty argument, or for a token that has no location.
    private static int Start(List<TemmlToken> tokens, int index) =>
        (index >= 0 ? tokens[index].Loc?.Start : null)
        ?? throw new InvalidOperationException(
            "Cannot read properties of undefined (reading 'loc')"
        );

    // A helper for \Braket and \Set
    private static string ReplaceVert(Match match) =>
        "}\\,\\middle" + (match.Value == "|" ? "\\vert" : "\\Vert") + "\\,{";

    private static (string Numerator, string NumOp, string Denominator) PdvHelper(
        List<List<TemmlToken>> args
    )
    {
        var numerator =
            args[0].Count > 0
                ? args[0][0].Text
                : throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading 'text')"
                );
        var denoms = StringFromArg(args[1]).Split(',');
        var power = JsNumber.ToString(denoms.Length);
        var numOp = power == "1" ? "\\partial" : "\\partial^" + power;
        var denominator = new StringBuilder();
        foreach (var e in denoms)
        {
            denominator.Append("\\partial ").Append(JsString.Trim(e)).Append("\\,");
        }

        denominator.Length -= 2; // Upstream removes the last "\,".
        return (numerator, numOp, denominator.ToString());
    }
}
