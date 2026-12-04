// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A \color parser should interact properly with a \right delimiter".
/// </summary>
public sealed class ColorAndSpacingTests
{
    // A \color parser should interact properly with a \right delimiter
    [Fact]
    public void AColorParserShouldInteractProperlyWithARightDelimiter()
    {
        Expect.ToParse(@"\left(\color{red}1\right)");
        // A \right delimiter gets the color.
        Assert.Contains(
            "mathcolor=\"#ff0000\">)</mo>",
            TemmlRenderer.RenderToString(@"\left(\color{red}1\right)"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            "mathcolor=\"#ff0000\">)</mo>",
            TemmlRenderer.RenderToString(@"\left(\textcolor{red}1\right)"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            "mathcolor=\"#ff0000\">)</mo>",
            TemmlRenderer.RenderToString(
                @"\left(\color{red}1\right)",
                new TemmlOptions { ColorIsTextColor = true }
            ),
            StringComparison.Ordinal
        );
        Expect.ToParse(@"\left(\color{red}\right)");
        Assert.Contains(
            "mathcolor=\"#ff0000\">)</mo>",
            TemmlRenderer.RenderToString(@"\left(\color{red}\right)"),
            StringComparison.Ordinal
        );
        Expect.ToNotParse(@"\left(\textcolor{red}\right)");
        Expect.ToNotParse(
            @"\left(\color{red}\right)",
            new TemmlOptions { Wrap = TemmlWrap.Tex, ColorIsTextColor = true }
        );
    }

    // A \color parser should not fail, given an empty fragment.
    [Fact]
    public void AColorParserShouldNotFailGivenAnEmptyFragment()
    {
        Expect.ToParse(@"101\cdot \color{cc0000}30 \color{000000}");
        Expect.ToBuild(@"101\cdot \color{cc0000}30 \color{000000}");
    }

    // A semi-simple group builder should not affect spacing of operators
    [Fact]
    public void ASemiSimpleGroupBuilderShouldNotAffectSpacingOfOperators()
    {
        var markup = TemmlRenderer.RenderToString(@"1\begingroup + 2 *\endgroup 3");
        Assert.DoesNotContain("lspace", markup, StringComparison.Ordinal);
        Assert.DoesNotContain("rspace", markup, StringComparison.Ordinal);
    }

    // A braced group builder should change spacing of operators at ends of group
    [Fact]
    public void ABracedGroupBuilderShouldChangeSpacingOfOperatorsAtEndsOfGroup()
    {
        var markup = TemmlRenderer.RenderToString("1{+ 2 *}3");
        Assert.Contains("lspace", markup, StringComparison.Ordinal);
        Assert.Contains("rspace", markup, StringComparison.Ordinal);
    }

    // A <mo> between two <mtext>s should get operator spacing
    [Fact]
    public void AMoBetweenTwoMtextSShouldGetOperatorSpacing()
    {
        var markup = TemmlRenderer.RenderToString(@"\text{abc} = \text{def}");
        Assert.Contains(
            "<mspace width=\"0.2778em\"></mspace><mo>=</mo><mspace width=\"0.2778em\">",
            markup,
            StringComparison.Ordinal
        );
    }

    // A space should be placed between certain atom types and a math operator
    [Fact]
    public void ASpaceShouldBePlacedBetweenCertainAtomTypesAndAMathOperator()
    {
        Assert.Contains(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"d\sin"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"\text{d}\sin"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"(d+1)\sin"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"{d+1}\sin"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"\mathrm{d}\sin"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            "<mspace width=\"0.1667em\">",
            TemmlRenderer.RenderToString(@"\mathrm{d}\left(\sin \right)"),
            StringComparison.Ordinal
        );
    }
}
