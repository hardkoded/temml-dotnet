// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A macro expander should produce individual tokens".
/// </summary>
public sealed class MacroExpanderTests
{
    // A macro expander should produce individual tokens
    [Fact]
    public void AMacroExpanderShouldProduceIndividualTokens()
    {
        Expect.ToParseLike(
            @"e^\foo",
            "e^a 23",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "a23" },
            }
        );
        Expect.ToParseLike(
            @"e^\foo",
            "e^1 23",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Strict = true,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "123" },
            }
        );
    }

    // A macro expander should preserve leading spaces inside macro definition
    [Fact]
    public void AMacroExpanderShouldPreserveLeadingSpacesInsideMacroDefinition()
    {
        Expect.ToParseLike(
            @"\text{\foo}",
            @"\text{ x}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = " x" },
            }
        );
    }

    // A macro expander should preserve leading spaces inside macro argument
    [Fact]
    public void AMacroExpanderShouldPreserveLeadingSpacesInsideMacroArgument()
    {
        Expect.ToParseLike(
            @"\text{\foo{ x}}",
            @"\text{ x}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "#1" },
            }
        );
    }

    // A macro expander should ignore expanded spaces in math mode
    [Fact]
    public void AMacroExpanderShouldIgnoreExpandedSpacesInMathMode()
    {
        Expect.ToParseLike(
            @"\foo",
            "x",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = " x" },
            }
        );
    }

    // A macro expander should consume spaces after control-word macro
    [Fact]
    public void AMacroExpanderShouldConsumeSpacesAfterControlWordMacro()
    {
        Expect.ToParseLike(
            @"\text{\foo }",
            @"\text{x}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "x" },
            }
        );
    }

    // A macro expander should consume spaces after macro with \relax
    [Fact]
    public void AMacroExpanderShouldConsumeSpacesAfterMacroWithRelax()
    {
        Expect.ToParseLike(
            @"\text{\foo }",
            @"\text{}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = @"\relax" },
            }
        );
    }

    // A macro expander not should consume spaces after control-word expansion
    [Fact]
    public void AMacroExpanderNotShouldConsumeSpacesAfterControlWordExpansion()
    {
        Expect.ToParseLike(
            @"\text{\\ }",
            @"\text{ }",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\\"] = @"\relax" },
            }
        );
    }

    // A macro expander should consume spaces after \relax
    [Fact]
    public void AMacroExpanderShouldConsumeSpacesAfterRelax()
    {
        Expect.ToParseLike(@"\text{\relax }", @"\text{}");
    }

    // A macro expander should consume spaces after control-word function
    [Fact]
    public void AMacroExpanderShouldConsumeSpacesAfterControlWordFunction()
    {
        Expect.ToParseLike(@"\text{\yen }", @"\text{\yen}");
    }

    // A macro expander should preserve spaces after control-symbol macro
    [Fact]
    public void AMacroExpanderShouldPreserveSpacesAfterControlSymbolMacro()
    {
        Expect.ToParseLike(
            @"\text{\% y}",
            @"\text{x y}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\%"] = "x" },
            }
        );
    }

    // A macro expander should preserve spaces after control-symbol function
    [Fact]
    public void AMacroExpanderShouldPreserveSpacesAfterControlSymbolFunction()
    {
        Expect.ToParse(@"\text{\' }");
    }

    // A macro expander should consume spaces between arguments
    [Fact]
    public void AMacroExpanderShouldConsumeSpacesBetweenArguments()
    {
        Expect.ToParseLike(
            @"\text{\foo a 2}",
            @"\text{a2end}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "#1#2end" },
            }
        );
        Expect.ToParseLike(
            @"\text{\foo {a} {2}}",
            @"\text{a2end}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "#1#2end" },
            }
        );
    }

    // A macro expander should allow for multiple expansion
    [Fact]
    public void AMacroExpanderShouldAllowForMultipleExpansion()
    {
        Expect.ToParseLike(
            @"1\foo2",
            "1aa2",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = @"\bar\bar", [@"\bar"] = "a" },
            }
        );
    }

    // A macro expander should allow for multiple expansion with argument
    [Fact]
    public void AMacroExpanderShouldAllowForMultipleExpansionWithArgument()
    {
        Expect.ToParseLike(
            @"1\foo2",
            "1 2 2 2 2",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary
                {
                    [@"\foo"] = @"\bar{#1}\bar{#1}",
                    [@"\bar"] = "#1#1",
                },
            }
        );
    }

    // A macro expander should allow for macro argument
    [Fact]
    public void AMacroExpanderShouldAllowForMacroArgument()
    {
        Expect.ToParseLike(
            @"\foo\bar",
            "(xyz)",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1)", [@"\bar"] = "xyz" },
            }
        );
    }

    // A macro expander should allow properly nested group for macro argument
    [Fact]
    public void AMacroExpanderShouldAllowProperlyNestedGroupForMacroArgument()
    {
        Expect.ToParseLike(
            @"\foo{e^{x_{12}+3}}",
            "(e^{x_{12}+3})",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1)" },
            }
        );
    }

    // A macros argument can simulate \def with arguments
    [Fact]
    public void AMacrosArgumentCanSimulateDefWithArguments()
    {
        Expect.ToParseLike(
            @"\t x",
            @"\text{x}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary
                {
                    [@"\t"] = ExpansionMacro(1, "}", "1", "#", "{", @"\text"),
                },
            }
        );
    }

    // A macro expander should delay expansion if preceded by \expandafter
    [Fact]
    public void AMacroExpanderShouldDelayExpansionIfPrecededByExpandafter()
    {
        Expect.ToParseLike(
            @"\expandafter\foo\bar",
            "x+y",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "#1+#2", [@"\bar"] = "xy" },
            }
        );
        // \def is not expandable, i.e., \expandafter doesn't define the macro
        Expect.ToParseLike(@"\def\foo{x}\def\bar{\def\foo{y}}\expandafter\bar\foo", "x");
    }

    // \emph should toggle italics
    [Fact]
    public void EmphShouldToggleItalics()
    {
        Expect.ToBuildLike(@"\emph{foo \emph{bar}}", @"\textit{foo \textup{bar}}");
        Expect.ToBuildLike(@"\text{\emph{foo \emph{bar}}}", @"\text{\textit{foo \textup{bar}}}");
        Expect.ToBuildLike(
            @"\textup{\emph{foo \emph{bar}}}",
            @"\textup{\textit{foo \textup{bar}}}"
        );
        Expect.ToBuildLike(
            @"\textit{\emph{foo \emph{bar}}}",
            @"\textit{\textup{foo \textit{bar}}}"
        );
    }

    // A macro expander should not expand if preceded by \noexpand
    [Fact]
    public void AMacroExpanderShouldNotExpandIfPrecededByNoexpand()
    {
        // \foo is not expanded and interpreted as if its meaning were \relax
        Expect.ToParseLike(
            @"\noexpand\foo y",
            "y",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "x" },
            }
        );
        Expect.ToParseLike(
            @"\expandafter\foo\noexpand\foo",
            "x",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "x" },
            }
        );
        Expect.ToParseLike(@"\noexpand\frac xy", "xy");
        Expect.ToParseLike(@"\noexpand\def\foo{xy}\foo", "xy");
    }

    // A macro expander should allow for space macro argument (text version)
    [Fact]
    public void AMacroExpanderShouldAllowForSpaceMacroArgumentTextVersion()
    {
        Expect.ToParseLike(
            @"\text{\foo\bar}",
            @"\text{( )}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1)", [@"\bar"] = " " },
            }
        );
    }

    // A macro expander should allow for space macro argument (math version)
    [Fact]
    public void AMacroExpanderShouldAllowForSpaceMacroArgumentMathVersion()
    {
        Expect.ToParseLike(
            @"\foo\bar",
            "()",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1)", [@"\bar"] = " " },
            }
        );
    }

    // A macro expander should allow for second argument (text version)
    [Fact]
    public void AMacroExpanderShouldAllowForSecondArgumentTextVersion()
    {
        Expect.ToParseLike(
            @"\text{\foo\bar\bar}",
            @"\text{( , )}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1,#2)", [@"\bar"] = " " },
            }
        );
    }

    // A macro expander should allow for second argument (math version)
    [Fact]
    public void AMacroExpanderShouldAllowForSecondArgumentMathVersion()
    {
        Expect.ToParseLike(
            @"\foo\bar\bar",
            "(,)",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1,#2)", [@"\bar"] = " " },
            }
        );
    }

    // A macro expander should allow for empty macro argument
    [Fact]
    public void AMacroExpanderShouldAllowForEmptyMacroArgument()
    {
        Expect.ToParseLike(
            @"\foo\bar",
            "()",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1)", [@"\bar"] = "" },
            }
        );
    }

    // A Macro expander should treat \relax as empty argument
    [Fact]
    public void AMacroExpanderShouldTreatRelaxAsEmptyArgument()
    {
        Expect.ToParseLike(
            @"\text{\foo\relax x}",
            @"\text{(,x)}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "(#1,#2)" },
            }
        );
    }

    // A macro expander should allow for space function arguments
    [Fact]
    public void AMacroExpanderShouldAllowForSpaceFunctionArguments()
    {
        Expect.ToParseLike(
            @"\frac\bar\bar",
            @"\frac{}{}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\bar"] = " " },
            }
        );
    }

    // A macro expander should allow aliasing characters
    [Fact]
    public void AMacroExpanderShouldAllowAliasingCharacters()
    {
        Expect.ToParseLike(
            "x’=c",
            "x'=c",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { ["’"] = "'" },
            }
        );
    }

    // In a macro expander, \@firstoftwo should consume both, and avoid errors
    [Fact]
    public void InAMacroExpanderFirstoftwoShouldConsumeBothAndAvoidErrors()
    {
        Expect.ToParseLike(@"\@firstoftwo{yes}{no}", "yes");
        Expect.ToParseLike(@"\@firstoftwo{yes}{1'_2^3}", "yes");
    }

    // In a macro expander, \@ifstar should consume star but nothing else
    [Fact]
    public void InAMacroExpanderIfstarShouldConsumeStarButNothingElse()
    {
        Expect.ToParseLike(@"\@ifstar{yes}{no}*!", "yes!");
        Expect.ToParseLike(@"\@ifstar{yes}{no}?!", "no?!");
    }

    // In a macro expander, \@ifnextchar should not consume nonspaces
    [Fact]
    public void InAMacroExpanderIfnextcharShouldNotConsumeNonspaces()
    {
        Expect.ToParseLike(@"\@ifnextchar!{yes}{no}!!", "yes!!");
        Expect.ToParseLike(@"\@ifnextchar!{yes}{no}?!", "no?!");
    }

    // In a macro expander, \@ifnextchar should consume spaces
    [Fact]
    public void InAMacroExpanderIfnextcharShouldConsumeSpaces()
    {
        Expect.ToParseLike(@"\def\x#1{\@ifnextchar x{yes}{no}}\x{}x\x{} x", "yesxyesx");
    }

    // In a macro expander, \@ifstar should consume star but nothing else
    [Fact]
    public void InAMacroExpanderIfstarShouldConsumeStarButNothingElse2()
    {
        Expect.ToParseLike(@"\@ifstar{yes}{no}*!", "yes!");
        Expect.ToParseLike(@"\@ifstar{yes}{no}?!", "no?!");
    }
}
