// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A sqrt parser should work".
/// </summary>
public sealed class ArgumentsAndOperatorsTests
{
    // A sqrt parser should work
    [Fact]
    public void ASqrtParserShouldWork()
    {
        var sqrt = @"\sqrt{x}";
        var missingGroup = @"\sqrt";
        Expect.ToParse(sqrt);
        Expect.ToNotParse(missingGroup);
        Assert.Equal("sqrt", Parse(sqrt)[0]["type"].Text);
        Expect.ToParse(@"\Large\sqrt[3]{x}");
        Expect.ToParseLike(
            @"\sqrt\foo",
            @"\sqrt123",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "123" },
            }
        );
        Expect.ToParseLike(
            @"\sqrt[2]\foo",
            @"\sqrt[2]{123}",
            new TemmlOptions
            {
                Wrap = TemmlWrap.Tex,
                Macros = new TemmlMacroDictionary { [@"\foo"] = "123" },
            }
        );
    }

    // Apostrophe runs should use the corresponding prime glyphs
    [Fact]
    public void ApostropheRunsShouldUseTheCorrespondingPrimeGlyphs()
    {
        static void Same(string tex, string expected) =>
            Assert.Equal(TemmlRenderer.RenderToString(expected), TemmlRenderer.RenderToString(tex));

        Same("f'", @"f^{\prime}");
        Same("f''", @"f^{\dprime}");
        Same("f'''", @"f^{\trprime}");
        Same("f''''", @"f^{\qprime}");
        Same("x''_2", @"x^{\dprime}_2");
        Same("x''^2", @"x^{\dprime2}");
        Assert.Equal(5, Expect.CountOf(TemmlRenderer.RenderToString("f'''''"), "′"));
    }

    // A TeX-compliant parser should work
    [Fact]
    public void ATeXCompliantParserShouldWork()
    {
        Expect.ToParse(@"\frac 2 3");
        var missingGroups = new[]
        {
            @"\frac{x}",
            @"\textcolor{#fff}",
            @"\rule{1em}",
            @"\llap",
            @"\bigl",
            @"\text",
        };
        for (var i = 0; i < missingGroups.Length; i++)
        {
            Expect.ToNotParse(missingGroups[i]);
        }
        Expect.ToNotParse("x^");
        Expect.ToNotParse("x_");
        var badArguments = new[]
        {
            @"\frac \frac x y z",
            @"\frac x \frac y z",
            @"\frac \sqrt x y",
            @"\frac x \sqrt y",
            @"\frac \mathllap x y",
            @"\frac x \mathllap y",
            @"\mathllap \mathllap x",
            @"\sqrt \mathllap x",
        };
        for (var i = 0; i < badArguments.Length; i++)
        {
            Expect.ToNotParse(badArguments[i]);
        }
        var goodArguments = new[]
        {
            @"\frac {\frac x y} z",
            @"\frac x {\frac y z}",
            @"\frac {\sqrt x} y",
            @"\frac x {\sqrt y}",
            @"\frac {\mathllap x} y",
            @"\frac x {\mathllap y}",
            @"\mathllap {\frac x y}",
            @"\mathllap {\mathllap x}",
            @"\sqrt {\mathllap x}",
        };
        for (var i = 0; i < goodArguments.Length; i++)
        {
            Expect.ToParse(goodArguments[i]);
        }
        var badSupSubscripts = new[]
        {
            @"x^\sqrt x",
            @"x^\mathllap x",
            @"x_\sqrt x",
            @"x_\mathllap x",
        };
        for (var i = 0; i < badSupSubscripts.Length; i++)
        {
            Expect.ToNotParse(badSupSubscripts[i]);
        }
        var goodSupSubscripts = new[]
        {
            @"x^{\sqrt x}",
            @"x^{\mathllap x}",
            @"x_{\sqrt x}",
            @"x_{\mathllap x}",
        };
        for (var i = 0; i < goodSupSubscripts.Length; i++)
        {
            Expect.ToParse(goodSupSubscripts[i]);
        }
        Expect.ToParse("x''''");
        Expect.ToParse("x_2''");
        Expect.ToParse("x''_2");
        Expect.ToNotParse(@"\sqrt^23");
        Expect.ToNotParse(@"\frac^234");
        Expect.ToNotParse(@"\frac2^34");
        Expect.ToParse(@"\sqrt2^3");
        Expect.ToParse(@"\frac23^4");
        Expect.ToParse(@"\sqrt \frac x y");
        Expect.ToParse(@"\sqrt \text x");
        Expect.ToParse(@"x^\frac x y");
        Expect.ToParse(@"x_\text x");
        var badLeftArguments = new[]
        {
            @"\frac \left( x \right) y",
            @"\frac x \left( y \right)",
            @"\mathllap \left( x \right)",
            @"\sqrt \left( x \right)",
            @"x^\left( x \right)",
        };
        for (var i = 0; i < badLeftArguments.Length; i++)
        {
            Expect.ToNotParse(badLeftArguments[i]);
        }
        var goodLeftArguments = new[]
        {
            @"\frac {\left( x \right)} y",
            @"\frac x {\left( y \right)}",
            @"\mathllap {\left( x \right)}",
            @"\sqrt {\left( x \right)}",
            @"x^{\left( x \right)}",
        };
        for (var i = 0; i < goodLeftArguments.Length; i++)
        {
            Expect.ToParse(goodLeftArguments[i]);
        }
    }

    // An op symbol builder should build
    [Fact]
    public void AnOpSymbolBuilderShouldBuild()
    {
        Expect.ToParse(@"\int_i^n");
        Expect.ToParse(@"\iint_i^n");
        Expect.ToParse(@"\iiint_i^n");
        Expect.ToParse(@"\int\nolimits_i^n");
        Expect.ToParse(@"\iint\nolimits_i^n");
        Expect.ToParse(@"\iiint\nolimits_i^n");
        Expect.ToParse(@"\oint_i^n");
        Expect.ToParse(@"\oiint_i^n");
        Expect.ToParse(@"\oiiint_i^n");
        Expect.ToParse(@"\oint\nolimits_i^n");
        Expect.ToParse(@"\oiint\nolimits_i^n");
        Expect.ToParse(@"\oiiint\nolimits_i^n");
        Expect.ToBuild(@"\int_i^n");
        Expect.ToBuild(@"\iint_i^n");
        Expect.ToBuild(@"\iiint_i^n");
        Expect.ToBuild(@"\int\nolimits_i^n");
        Expect.ToBuild(@"\iint\nolimits_i^n");
        Expect.ToBuild(@"\iiint\nolimits_i^n");
        Expect.ToBuild(@"\oint_i^n");
        Expect.ToBuild(@"\oiint_i^n");
        Expect.ToBuild(@"\oiiint_i^n");
        Expect.ToBuild(@"\oint\nolimits_i^n");
        Expect.ToBuild(@"\oiint\nolimits_i^n");
        Expect.ToBuild(@"\oiiint\nolimits_i^n");
    }

    // A class assignment should build an operator
    [Fact]
    public void AClassAssignmentShouldBuildAnOperator()
    {
        Expect.ToBuild(@"\mathop{\int}");
        Expect.ToBuild(@"\mathop \int");
    }
}
