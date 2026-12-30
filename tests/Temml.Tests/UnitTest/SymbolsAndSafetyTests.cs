// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "operatorname should work".
/// </summary>
[Collection(SymbolTableSnapshot.Collection)]
public sealed class SymbolsAndSafetyTests
{
    // operatorname should work
    [Fact]
    public void OperatornameShouldWork()
    {
        Expect.ToParse(@"\operatorname{x*Π∑\Pi\sum\frac a b}");
        Expect.ToParse(@"\operatorname*{x*Π∑\Pi\sum\frac a b}");
        Expect.ToParse(@"\operatorname*{x*Π∑\Pi\sum\frac a b}_2");
        Expect.ToParse(@"\operatorname*{x*Π∑\Pi\sum\frac a b}\limits_2");
        Expect.ToBuild(@"\operatorname{x*Π∑\Pi\sum\frac a b}");
        Expect.ToBuild(@"\operatorname*{x*Π∑\Pi\sum\frac a b}");
        Expect.ToBuild(@"\operatorname*{x*Π∑\Pi\sum\frac a b}_2");
        Expect.ToBuild(@"\operatorname*{x*Π∑\Pi\sum\frac a b}\limits_2");
    }

    // operatorname should consolidate contents when possible
    [Fact]
    public void OperatornameShouldConsolidateContentsWhenPossible()
    {
        Assert.Contains(
            "<mi>Max</mi>",
            TemmlRenderer.RenderToString(@"\operatorname{Max}"),
            StringComparison.Ordinal
        );
    }

    // A base or script that builds several nodes should be wrapped in an <mrow>
    [Fact]
    public void ABaseOrScriptThatBuildsSeveralNodesShouldBeWrappedInAnMrow()
    {
        Assert.Contains(
            @"</mi></mrow><mn>2</mn></msup>",
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}^2"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"<msup><mn>2</mn><mrow><mi>ab</mi>",
            TemmlRenderer.RenderToString(@"2^\operatorname{ab}"),
            StringComparison.Ordinal
        );
        Expect.ToBuild(@"2^{2^{2^\operatorname{ab}}}");
        Assert.Contains(
            @"<msub><mi>x</mi><mrow><mi>ab</mi>",
            TemmlRenderer.RenderToString(@"x_\operatorname{ab}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"<munder><mrow><mi>ab</mi>",
            TemmlRenderer.RenderToString(@"\underset{x}{\operatorname{ab}}"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"<mover><mrow><mi>ab</mi>",
            TemmlRenderer.RenderToString(@"\overrightarrow{\operatorname{ab}}"),
            StringComparison.Ordinal
        );
    }

    // Two scripts on a horizontal brace should go below and above it
    [Fact]
    public void TwoScriptsOnAHorizontalBraceShouldGoBelowAndAboveIt()
    {
        Assert.Contains(
            @"<munderover><mover><mi>a</mi><mo stretchy=""true"" style=""math-depth:0;"">⏞</mo></mover><mn>2</mn><mn>3</mn></munderover>",
            TemmlRenderer.RenderToString(@"\overbrace{a}_2^3"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"<munderover><munder><mi>a</mi><mo stretchy=""true"" style=""math-depth:0;"">⏟</mo></munder><mn>2</mn><mn>3</mn></munderover>",
            TemmlRenderer.RenderToString(@"\underbrace{a}_2^3"),
            StringComparison.Ordinal
        );
        // One script on the side of the brace is still its label.
        Assert.Contains(
            @"</mover><mn>3</mn></mover>",
            TemmlRenderer.RenderToString(@"\overbrace{a}^3"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"</munder><mn>2</mn></munder>",
            TemmlRenderer.RenderToString(@"\underbrace{a}_2"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            @"<mn>2</mn></mover>",
            TemmlRenderer.RenderToString(@"\overbrace{a}_2"),
            StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            @"<mn>3</mn></munder>",
            TemmlRenderer.RenderToString(@"\underbrace{a}^3"),
            StringComparison.Ordinal
        );
    }

    // A script on \textcolor should not get the color
    [Fact]
    public void AScriptOnTextcolorShouldNotGetTheColor()
    {
        // \textcolor{red}{ab} is a complete group. The script is outside of it.
        Assert.Equal(
            @"<math><msup><mrow><mi style=""color:#ff0000;"">a</mi><mi style=""color:#ff0000;"">b</mi></mrow><mn>2</mn></msup></math>",
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}^2")
        );
        Assert.Equal(
            @"<math><msub><mrow><mi style=""color:#ff0000;"">a</mi><mi style=""color:#ff0000;"">b</mi></mrow><mn>1</mn></msub></math>",
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}_1")
        );
        Assert.Equal(
            @"<math><msubsup><mrow><mi style=""color:#ff0000;"">a</mi><mi style=""color:#ff0000;"">b</mi></mrow><mn>1</mn><mn>2</mn></msubsup></math>",
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}_1^2")
        );
        Assert.Contains(
            @"<mn>2</mn></msup><mo>+</mo><mi>c</mi>",
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}^2+c"),
            StringComparison.Ordinal
        );
    }

    // A script after \color should get the color
    [Fact]
    public void AScriptAfterColorShouldGetTheColor()
    {
        // \color{red} is a switch. It colors {ab}, the script, and the rest of the group.
        Assert.Equal(
            @"<math><mrow><msup style=""color:#ff0000;""><mrow><mi>a</mi><mi>b</mi></mrow><mn>2</mn></msup></mrow></math>",
            TemmlRenderer.RenderToString(@"\color{red}{ab}^2")
        );
        Assert.Equal(
            @"<math><mrow><msub style=""color:#ff0000;""><mrow><mi>a</mi><mi>b</mi></mrow><mn>1</mn></msub></mrow></math>",
            TemmlRenderer.RenderToString(@"\color{red}{ab}_1")
        );
        Assert.Equal(
            @"<math><mrow><msubsup style=""color:#ff0000;""><mrow><mi>a</mi><mi>b</mi></mrow><mn>1</mn><mn>2</mn></msubsup></mrow></math>",
            TemmlRenderer.RenderToString(@"\color{red}{ab}_1^2")
        );
        Assert.Contains(
            @"<mo style=""color:#ff0000;"">+</mo><mi style=""color:#ff0000;"">c</mi>",
            TemmlRenderer.RenderToString(@"\color{red}{ab}^2+c"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            @"</mrow><mi>c</mi></mrow></math>",
            TemmlRenderer.RenderToString(@"{\color{red}{ab}^2}c"),
            StringComparison.Ordinal
        );
    }

    // \color should act like \textcolor on a script when colorIsTextColor is true
    [Fact]
    public void ColorShouldActLikeTextcolorOnAScriptWhenColorIsTextColorIsTrue()
    {
        Assert.Equal(
            TemmlRenderer.RenderToString(@"\textcolor{red}{ab}^2"),
            TemmlRenderer.RenderToString(
                @"\color{red}{ab}^2",
                new TemmlOptions { ColorIsTextColor = true }
            )
        );
    }

    // The symbol table integrity should treat certain symbols as synonyms
    [Fact]
    public void TheSymbolTableIntegrityShouldTreatCertainSymbolsAsSynonyms()
    {
        Expect.ToBuildLike("<", @"\lt");
        Expect.ToBuildLike(">", @"\gt");
        Expect.ToBuildLike(@"\left<\frac{1}{x}\right>", @"\left\lt\frac{1}{x}\right\gt");
    }

    // Symbols should support AMS symbols in both text and math mode
    [Fact]
    public void SymbolsShouldSupportAMSSymbolsInBothTextAndMathMode()
    {
        Expect.ToBuild(@"\yen\checkmark\circledR\maltese", StrictSettings());
        Expect.ToBuild(@"\text{\yen\checkmark\circledR\maltese}", StrictSettings());
        Expect.ToParse(@"\yen\checkmark\circledR\maltese", StrictSettings());
        Expect.ToParse(@"\text{\yen\checkmark\circledR\maltese}", StrictSettings());
    }

    // Symbol lookup should ignore Object.prototype properties
    [Fact]
    public void SymbolLookupShouldIgnoreObjectPrototypeProperties()
    {
        var pollutedKey = @"\temmlProtoPollutionTest";
        Expect.ToNotParse(pollutedKey);
        // Upstream gets this from the polluted object, through a lookup in its table of functions. Without the
        // pollution, upstream parses an unsupported command inside \text, which only fails with ThrowOnError.
        Expect.ToNotParse(@"\text{\temmlProtoPollutionTest}", ThrowOnErrorSettings());
        Expect.ToParse(@"\alpha");
        Expect.ToParse(@"\text{\yen}");
    }

    // \newcommand/\renewcommand should not mistake a polluted Object.prototype key for an existing symbol
    [Fact]
    public void NewcommandRenewcommandShouldNotMistakeAPollutedObjectPrototypeKeyForAnExistingSymbol()
    {
        Expect.ToParse(@"\newcommand{\temmlProtoPollutionRenew}{x}\temmlProtoPollutionRenew");
        Expect.ToNotParse(@"\renewcommand{\temmlProtoPollutionRenew}{x}");
    }

    // __defineSymbol should accept dangerous-looking keys without polluting Object.prototype
    [Fact]
    public void DefineSymbolShouldAcceptDangerousLookingKeysWithoutPollutingObjectPrototype()
    {
        // symbols.math/symbols.text are created via Object.create(null), so writing
        // an entry under a key like "__proto__" or "constructor" is just an ordinary
        // own property on that lookup table. It cannot reach Object.prototype.
        using var snapshot = new SymbolTableSnapshot();
        TemmlRenderer.DefineSymbol(TemmlMode.Math, "rel", "≡", "__proto__", true);
        TemmlRenderer.DefineSymbol(TemmlMode.Math, "rel", null, "constructor");
        TemmlRenderer.DefineSymbol(TemmlMode.Text, "textord", null, "prototype");
    }

    // Settings should strip prototype-polluting keys from user-supplied macros
    [Fact]
    public void SettingsShouldStripPrototypePollutingKeysFromUserSuppliedMacros()
    {
        var evilMacros = new TemmlMacroDictionary
        {
            ["__proto__"] = "temmlProtoPollutionTest2",
            ["constructor"] = "boo",
            [@"\safe"] = "42",
        };
        Assert.Contains(
            "42",
            TemmlRenderer.RenderToString(@"\safe", new TemmlOptions { Macros = evilMacros }),
            StringComparison.Ordinal
        );
    }

    // Settings should not inherit settings from a polluted Object.prototype
    [Fact]
    public void SettingsShouldNotInheritSettingsFromAPollutedObjectPrototype()
    {
        // Pass a bare {} (not the local test-helper Settings mock) so this exercises
        // Temml's real Settings constructor directly.
        Expect.ToNotParse(@"\class{foo}{x}", new TemmlOptions());
        Expect.ToParse(@"\class{foo}{x}", new TemmlOptions { Trust = true });
        Expect.ToParse(@"\def\foo{bar}\foo\foo\foo", new TemmlOptions());
    }
}
