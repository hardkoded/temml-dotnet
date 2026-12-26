// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "In a macro expander, \def defines macros".
/// </summary>
public sealed class MacroDefinitionsTests
{
    // In a macro expander, \def defines macros
    [Fact]
    public void InAMacroExpanderDefDefinesMacros()
    {
        Expect.ToParseLike(@"\def\foo{x^2}\foo+\foo", "x^2+x^2");
        Expect.ToParseLike(@"\def\foo{hi}\foo+\text\foo", @"hi+\text{hi}");
        Expect.ToParseLike(
            @"\def\foo#1{hi #1}\text{\foo{Alice}, \foo{Bob}}",
            @"\text{hi Alice, hi Bob}"
        );
        Expect.ToParseLike(@"\def\foo#1#2{(#1,#2)}\foo 1 2+\foo 3 4", "(1, 2)+(3, 4)");
        Expect.ToNotParse(@"\def\foo#a{}");
        Expect.ToParse(@"\def\foo#1#2#3#4#5#6#7#8#9{}");
        Expect.ToNotParse(@"\def\foo#2{}");
        Expect.ToNotParse(@"\def\foo#1#2#3#4#5#6#7#8#9#10{}");
        Expect.ToNotParse(@"\def\foo1");
        Expect.ToNotParse(@"\def{\foo}{}");
        Expect.ToNotParse(@"\def\foo\bar");
        Expect.ToNotParse(@"\def{\foo\bar}{}");
        Expect.ToNotParse(@"\def{}{}");
    }

    // In a macro expander, \gdef defines macros
    [Fact]
    public void InAMacroExpanderGdefDefinesMacros()
    {
        Expect.ToParseLike(@"\gdef\foo{x^2}\foo+\foo", "x^2+x^2");
        Expect.ToParseLike(@"\gdef\foo{hi}\foo+\text\foo", @"hi+\text{hi}");
        Expect.ToParseLike(
            @"\gdef\foo#1{hi #1}\text{\foo{Alice}, \foo{Bob}}",
            @"\text{hi Alice, hi Bob}"
        );
        Expect.ToParseLike(@"\gdef\foo#1#2{(#1,#2)}\foo 1 2+\foo 3 4", "(1, 2)+(3, 4)");
        Expect.ToNotParse(@"\gdef\foo#a{}");
        Expect.ToParse(@"\gdef\foo#1#2#3#4#5#6#7#8#9{}");
        Expect.ToNotParse(@"\gdef\foo#2{}");
        Expect.ToNotParse(@"\gdef\foo#1#2#3#4#5#6#7#8#9#10{}");
        Expect.ToNotParse(@"\gdef\foo1");
        Expect.ToNotParse(@"\gdef{\foo}{}");
        Expect.ToNotParse(@"\gdef\foo\bar");
        Expect.ToNotParse(@"\gdef{\foo\bar}{}");
        Expect.ToNotParse(@"\gdef{}{}");
    }

    // In a macro expander, \def defines macros with delimited parameter
    [Fact]
    public void InAMacroExpanderDefDefinesMacrosWithDelimitedParameter()
    {
        Expect.ToParseLike(@"\def\foo|#1||{#1}\text{\foo| x y ||}", @"\text{ x y }");
        Expect.ToParseLike(@"\def\foo#1|#2{#1+#2}\foo a 2 |34", "a2+34");
        Expect.ToParseLike(@"\def\foo#1#{#1}\foo1^{23}", "1^{23}");
        Expect.ToNotParse(@"\def\foo|{}\foo");
        Expect.ToNotParse(@"\def\foo#1|{#1}\foo1");
        Expect.ToNotParse(@"\def\foo#1|{#1}\foo1}|");
    }

    // In a macro expander, \gdef defines macros with delimited parameter
    [Fact]
    public void InAMacroExpanderGdefDefinesMacrosWithDelimitedParameter()
    {
        Expect.ToParseLike(@"\gdef\foo|#1||{#1}\text{\foo| x y ||}", @"\text{ x y }");
        Expect.ToParseLike(@"\gdef\foo#1|#2{#1+#2}\foo a 2 |34", "a2+34");
        Expect.ToParseLike(@"\gdef\foo#1#{#1}\foo1^{23}", "1^{23}");
        Expect.ToNotParse(@"\gdef\foo|{}\foo");
        Expect.ToNotParse(@"\gdef\foo#1|{#1}\foo1");
        Expect.ToNotParse(@"\gdef\foo#1|{#1}\foo1}|");
        Expect.ToParseLike(@"\gdef\foo#1.{[#1]}\foo{a}.", "[a]");
        Expect.ToParseLike(@"\gdef\foo#1.{[#1]}\foo{a}{b}.", "[{a}{b}]");
        Expect.ToParseLike(@"\gdef\foo#1.{[#1]}\foo{a}^{b}.", "[{a}^{b}]");
    }

    // In a macro expander, \edef should expand definition
    [Fact]
    public void InAMacroExpanderEdefShouldExpandDefinition()
    {
        Expect.ToParseLike(@"\def\foo{a}\edef\bar{\foo}\def\foo{}\bar", "a");
        // \def\noexpand\foo{} expands into \def\foo{}
        Expect.ToParseLike(@"\def\foo{a}\edef\bar{\def\noexpand\foo{}}\foo\bar\foo", "a");
        // \foo\noexpand\foo expands into a\foo
        Expect.ToParseLike(@"\def\foo{a}\edef\bar{\foo\noexpand\foo}\def\foo{b}\bar", "ab");
        // \foo is not defined
        Expect.ToNotParse(@"\edef\bar{\foo}", StrictSettings());
    }

    // \def should be handled in Parser
    [Fact]
    public void DefShouldBeHandledInParser()
    {
        Expect.ToParse(@"\gdef\foo{1}", new TemmlOptions { Wrap = TemmlWrap.Tex, MaxExpand = 0 });
        Expect.ToNotParse(@"2^\def\foo{1}2");
    }

    // \def works locally
    [Fact]
    public void DefWorksLocally()
    {
        Expect.ToParseLike(@"\def\x{1}\x{\def\x{2}\x{\def\x{3}\x}\x}\x", "1{2{3}2}1");
    }

    // \newcommand and \renewcommand work locally
    [Fact]
    public void NewcommandAndRenewcommandWorkLocally()
    {
        Expect.ToParseLike(
            @"\newcommand\x{1}\x{\renewcommand\x{2}\x{\renewcommand\x{3}\x}\x}\x",
            "1{2{3}2}1"
        );
    }

    // \gdef overrides at all levels
    [Fact]
    public void GdefOverridesAtAllLevels()
    {
        Expect.ToParseLike(@"\def\x{1}\x{\def\x{2}\x{\gdef\x{3}\x}\x}\x", "1{2{3}3}3");
        Expect.ToParseLike(@"\def\x{1}\x{\def\x{2}\x{\global\def\x{3}\x}\x}\x", "1{2{3}3}3");
    }

    // \global needs to followed by macro prefixes, \def or \edef
    [Fact]
    public void GlobalNeedsToFollowedByMacroPrefixesDefOrEdef()
    {
        Expect.ToParseLike(@"\global\def\foo{}\foo", "");
        Expect.ToParseLike(@"\global\edef\foo{}\foo", "");
        Expect.ToParseLike(@"\def\DEF{\def}\global\DEF\foo{}\foo", "");
        Expect.ToParseLike(@"\global\global\def\foo{}\foo", "");
        Expect.ToParseLike(@"\global\long\def\foo{}\foo", "");
        Expect.ToNotParse(@"\global\foo");
        Expect.ToNotParse(@"\global\bar x");
    }

    // \gdef changes settings.macros
    [Fact]
    public void GdefChangesSettingsMacros()
    {
        var macros = new TemmlMacroDictionary();
        Expect.ToParse(@"\gdef\foo{1}", new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros });
        Assert.True(macros.ContainsKey(@"\foo"));
    }

    // \def doesn't change settings.macros
    [Fact]
    public void DefDoesntChangeSettingsMacros()
    {
        var macros = new TemmlMacroDictionary();
        Expect.ToParse(@"\def\foo{1}", new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros });
        Assert.False(macros.ContainsKey(@"\foo"));
    }

    // \newcommand doesn't change settings.macros
    [Fact]
    public void NewcommandDoesntChangeSettingsMacros()
    {
        var macros = new TemmlMacroDictionary();
        Expect.ToParse(
            @"\newcommand\foo{1}",
            new TemmlOptions { Wrap = TemmlWrap.Tex, Macros = macros }
        );
        Assert.False(macros.ContainsKey(@"\foo"));
    }

    // In a macro expander, \long needs to be followed by macro prefixes, \def or \edef
    [Fact]
    public void InAMacroExpanderLongNeedsToBeFollowedByMacroPrefixesDefOrEdef()
    {
        Expect.ToParseLike(@"\long\def\foo{}\foo", "");
        Expect.ToParseLike(@"\long\edef\foo{}\foo", "");
        Expect.ToNotParse(@"\long\foo");
    }

    // In a macro expander, \let copies the definition
    [Fact]
    public void InAMacroExpanderLetCopiesTheDefinition()
    {
        Expect.ToParseLike(@"\let\foo=\frac\def\frac{}\foo1a", @"\frac1a");
        Expect.ToParseLike(@"\def\foo{1}\let\bar\foo\def\foo{2}\bar", "1");
        Expect.ToParseLike(@"\let\foo=\kern\edef\bar{\foo1em}\let\kern=\relax\bar", @"\kern1em");
        // \foo = { (left brace)
        Expect.ToParseLike(@"\let\foo{\sqrt\foo1}", @"\sqrt{1}");
        // \equals = = (equal sign)
        Expect.ToParseLike(@"\let\equals==a\equals b", "a=b");
        // \foo should not be expandable and not affected by \noexpand or \edef
        Expect.ToParseLike(@"\let\foo=x\noexpand\foo", "x");
        Expect.ToParseLike(@"\let\foo=x\edef\bar{\foo}\def\foo{y}\bar", "y");
    }

    // In a macro expander, \let should consume one optional space after equals sign
    [Fact]
    public void InAMacroExpanderLetShouldConsumeOneOptionalSpaceAfterEqualsSign()
    {
        // https://tex.stackexchange.com/questions/141166/let-foo-bar-vs-let-foo-bar-let-with-equals-sign
        Expect.ToParseLike(@"\def\:{\let\space= }\: \text{\space}", @"\text{ }");
    }

    // In a macro expander, \futurelet should parse correctly
    [Fact]
    public void InAMacroExpanderFutureletShouldParseCorrectly()
    {
        Expect.ToParseLike(@"\futurelet\foo\frac1{2+\foo}", @"\frac1{2+1}");
    }

    // In a macro expander, \newcommand defines new macros
    [Fact]
    public void InAMacroExpanderNewcommandDefinesNewMacros()
    {
        Expect.ToParseLike(@"\newcommand\foo{x^2}\foo+\foo", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(@"\newcommand{\foo}{x^2}\foo+\foo", "x^2+x^2", StrictSettings());
        // Function detection
        Expect.ToNotParse(@"\newcommand\bar{x^2}\bar+\bar");
        Expect.ToNotParse(@"\newcommand{\bar}{x^2}\bar+\bar");
        // Symbol detection
        Expect.ToNotParse(@"\newcommand\lambda{x^2}\lambda");
        Expect.ToNotParse(@"\newcommand\textdollar{x^2}\textdollar");
        // Macro detection
        Expect.ToNotParse(@"\newcommand{\foo}{1}\foo\newcommand{\foo}{2}\foo");
        // Implicit detection
        Expect.ToNotParse(@"\newcommand\limits{}");
    }

    // In a macro expander, \renewcommand redefines macro
    [Fact]
    public void InAMacroExpanderRenewcommandRedefinesMacro()
    {
        Expect.ToNotParse(@"\renewcommand\foo{x^2}\foo+\foo", StrictSettings());
        Expect.ToNotParse(@"\renewcommand{\foo}{x^2}\foo+\foo", StrictSettings());
        Expect.ToParseLike(@"\renewcommand\bar{x^2}\bar+\bar", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(@"\renewcommand{\bar}{x^2}\bar+\bar", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(
            @"\newcommand{\foo}{1}\foo\renewcommand{\foo}{a}\foo",
            "1a",
            StrictSettings()
        );
    }

    // In a macro expander, \providecommand defines macros but does not redefine them
    [Fact]
    public void InAMacroExpanderProvidecommandDefinesMacrosButDoesNotRedefineThem()
    {
        Expect.ToParseLike(@"\providecommand\foo{x^2}\foo+\foo", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(@"\providecommand{\foo}{x^2}\foo+\foo", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(@"\providecommand\bar{x^2}\bar+\bar", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(@"\providecommand{\bar}{x^2}\bar+\bar", "x^2+x^2", StrictSettings());
        Expect.ToParseLike(
            @"\newcommand{\foo}{1}\foo\providecommand{\foo}{b}\foo",
            "11",
            StrictSettings()
        );
        Expect.ToParseLike(
            @"\providecommand{\foo}{1}\foo\renewcommand{\foo}{b}\foo",
            "1b",
            StrictSettings()
        );
        Expect.ToParseLike(
            @"\providecommand{\foo}{1}\foo\providecommand{\foo}{b}\foo",
            "11",
            StrictSettings()
        );
    }

    // In a macro expander, \newcommand accepts number of arguments
    [Fact]
    public void InAMacroExpanderNewcommandAcceptsNumberOfArguments()
    {
        Expect.ToParseLike(@"\newcommand\foo[1]{#1^2}\foo x+\foo{y}", "x^2+y^2", StrictSettings());
        Expect.ToParseLike(@"\newcommand\foo[9]{#1^2}\foo abcdefghi", "a^2", StrictSettings());
        Expect.ToNotParse(@"\newcommand\foo[x]{}", StrictSettings());
        Expect.ToNotParse(@"\newcommand\foo[1.5]{}", StrictSettings());
    }

    // A macro expander should treat \hspace, \hskip like \kern
    [Fact]
    public void AMacroExpanderShouldTreatHspaceHskipLikeKern()
    {
        Expect.ToParseLike(@"\hspace{1em}", @"\kern1em");
        Expect.ToParseLike(@"\hskip{1em}", @"\kern1em");
    }

    // A macro expander should expand \limsup and \liminf as expected
    [Fact]
    public void AMacroExpanderShouldExpandLimsupAndLiminfAsExpected()
    {
        Expect.ToParseLike(@"\limsup", @"\operatorname*{lim\,sup}");
        Expect.ToParseLike(@"\liminf", @"\operatorname*{lim\,inf}");
    }

    // A macro expander should expand AMS log-like symbols as expected
    [Fact]
    public void AMacroExpanderShouldExpandAMSLogLikeSymbolsAsExpected()
    {
        Expect.ToParseLike(@"\injlim", @"\operatorname*{inj\,lim}");
        Expect.ToParseLike(@"\projlim", @"\operatorname*{proj\,lim}");
        Expect.ToParseLike(@"\varlimsup", @"\operatorname*{\overline{\text{lim}}}");
        Expect.ToParseLike(@"\varliminf", @"\operatorname*{\underline{\text{lim}}}");
        Expect.ToParseLike(@"\varinjlim", @"\operatorname*{\underrightarrow{\text{lim}}}");
        Expect.ToParseLike(@"\varinjlim", @"\operatorname*{\underrightarrow{\text{lim}}}");
        Expect.ToParseLike(@"\varprojlim", @"\operatorname*{\underleftarrow{\text{lim}}}");
    }

    // A macro expander should expand \plim and \argmin and \argmax as expected
    [Fact]
    public void AMacroExpanderShouldExpandPlimAndArgminAndArgmaxAsExpected()
    {
        Expect.ToParseLike(@"\plim", @"\operatorname*{plim}");
        Expect.ToParseLike(@"\argmin", @"\operatorname*{arg\,min}");
        Expect.ToParseLike(@"\argmax", @"\operatorname*{arg\,max}");
    }

    // A macro expander should expand \bra and ket as expected
    [Fact]
    public void AMacroExpanderShouldExpandBraAndKetAsExpected()
    {
        Expect.ToParse(@"\Braket{ ϕ | \frac{∂^2}{∂ t^2} | ψ }");
        Expect.ToParseLike(@"\bra{\phi}", @"\mathinner{\langle{\phi}|}");
        Expect.ToParseLike(@"\ket{\psi}", @"\mathinner{|{\psi}\rangle}");
        Expect.ToParseLike(@"\braket{\phi|\psi}", @"\mathinner{\langle{\phi|\psi}\rangle}");
        Expect.ToParseLike(@"\Bra{\phi}", @"\left\langle\phi\right|");
        Expect.ToParseLike(@"\Ket{\psi}", @"\left|\psi\right\rangle");
        Assert.Contains(
            "<mo stretchy=\"true\" form=\"infix\" lspace=\"0.05em\" rspace=\"0.05em\">|</mo>",
            TemmlRenderer.RenderToString(@"\Braket{ ϕ | \frac{∂^2}{∂ t^2} | ψ }"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mn style=\"color:#ff0000;\">222</mn></mrow><mspace width=\"0.1667em\"></mspace><mo stretchy=\"true\" form=\"infix\" lspace=\"0.05em\" rspace=\"0.05em\">|</mo>",
            TemmlRenderer.RenderToString(@"\Set{\color{red}222|11111}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mfrac><mi>a</mi><mi>b</mi></mfrac>",
            TemmlRenderer.RenderToString(@"\Set{a\over b}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mfrac><mi>a</mi><mi>b</mi></mfrac>",
            TemmlRenderer.RenderToString(@"\Set{a\over b | c}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "‖",
            TemmlRenderer.RenderToString(@"\Set{a\over b || c}"),
            StringComparison.Ordinal
        );
    }

    // \set, \Set, and \Braket should accept an empty argument
    [Fact]
    public void SetAndSetAndBraketShouldAcceptAnEmptyArgument()
    {
        Expect.ToParseLike(@"\set{}", @"\{{}\}");
        Expect.ToParseLike(@"\Set{}", @"\left\{\:{}\:\right\}");
        Expect.ToParseLike(@"\Braket{}", @"\left\langle{}\right\rangle");
        Expect.ToBuild(@"\def\foo#1{\Set{#1}}\foo{}");
    }
}
