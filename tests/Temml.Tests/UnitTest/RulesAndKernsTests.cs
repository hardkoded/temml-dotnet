// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A rule parser should work".
/// </summary>
public sealed class RulesAndKernsTests
{
    // A rule parser should work
    [Fact]
    public void ARuleParserShouldWork()
    {
        var emRule = @"\rule{1em}{2em}";
        var exRule = @"\rule{1ex}{2em}";
        var badUnitRule = @"\rule{1au}{2em}";
        var noNumberRule = @"\rule{1em}{em}";
        var incompleteRule = @"\rule{1em}";
        var hardNumberRule = @"\rule{   01.24ex}{2.450   em   }";
        Expect.ToParse(emRule);
        Expect.ToParse(exRule);
        Expect.ToNotParse(badUnitRule);
        Expect.ToNotParse(noNumberRule);
        Expect.ToNotParse(incompleteRule);
        var node = Parse(emRule)[0];
        Assert.Equal("rule", node["type"].Text);
        var emParse = Parse(emRule)[0];
        var exParse = Parse(exRule)[0];
        Assert.Equal("em", emParse["width"]["unit"].Text);
        Assert.Equal("em", emParse["height"]["unit"].Text);
        Assert.Equal("ex", exParse["width"]["unit"].Text);
        Assert.Equal("em", exParse["height"]["unit"].Text);
        var hardNumberParse = Parse(hardNumberRule)[0];
        Expect.ToBeCloseTo(1.24, hardNumberParse["width"]["number"].Number);
        Expect.ToBeCloseTo(2.45, hardNumberParse["height"]["number"].Number);
        node = Parse(@"\rule{-1em}{- 0.2em}")[0];
        Expect.ToBeCloseTo(-1, node["width"]["number"].Number);
        Expect.ToBeCloseTo(-0.2, node["height"]["number"].Number);
        Expect.ToParse(@"\text{a\rule{1em}{2em}b}");
    }

    // A kern parser should work
    [Fact]
    public void AKernParserShouldWork()
    {
        var emKern = @"\kern{1em}";
        var exKern = @"\kern{1ex}";
        var muKern = @"\mkern{1mu}";
        var abKern = @"a\kern{1em}b";
        var badUnitRule = @"\kern{1au}";
        var noNumberRule = @"\kern{em}";
        var emParse = Parse(emKern)[0];
        var exParse = Parse(exKern)[0];
        var muParse = Parse(muKern)[0];
        var abParse = Parse(abKern)[1];
        Assert.Equal("em", emParse["dimension"]["unit"].Text);
        Assert.Equal("ex", exParse["dimension"]["unit"].Text);
        Assert.Equal("mu", muParse["dimension"]["unit"].Text);
        Assert.Equal("em", abParse["dimension"]["unit"].Text);
        Expect.ToNotParse(badUnitRule);
        Expect.ToNotParse(noNumberRule);
        var node = Parse(@"\kern{-1em}")[0];
        Expect.ToBeCloseTo(-1, node["dimension"]["number"].Number);
        node = Parse(@"\kern{+1em}")[0];
        Expect.ToBeCloseTo(1, node["dimension"]["number"].Number);
    }

    // A non-braced kern parser should work
    [Fact]
    public void ANonBracedKernParserShouldWork()
    {
        var emKern = @"\kern1em";
        var exKern = @"\kern 1 ex";
        var muKern = @"\mkern 1mu";
        var abKern1 = @"a\mkern1mub";
        var abKern2 = @"a\mkern-1mub";
        var abKern3 = @"a\mkern-1mu b";
        var badUnitRule = @"\kern1au";
        var noNumberRule = @"\kern em";
        var emParse = Parse(emKern)[0];
        var exParse = Parse(exKern)[0];
        var muParse = Parse(muKern)[0];
        var abParse1 = Parse(abKern1)[1];
        var abParse2 = Parse(abKern2)[1];
        var abParse3 = Parse(abKern3)[1];
        Assert.Equal("em", emParse["dimension"]["unit"].Text);
        Assert.Equal("ex", exParse["dimension"]["unit"].Text);
        Assert.Equal("mu", muParse["dimension"]["unit"].Text);
        Assert.Equal("mu", abParse1["dimension"]["unit"].Text);
        Assert.Equal("mu", abParse2["dimension"]["unit"].Text);
        Assert.Equal("mu", abParse3["dimension"]["unit"].Text);
        abParse1 = Parse(abKern1);
        abParse2 = Parse(abKern2);
        abParse3 = Parse(abKern3);
        Assert.Equal(3, abParse1.Length);
        Assert.Equal("a", abParse1[0]["text"].Text);
        Assert.Equal("b", abParse1[2]["text"].Text);
        Assert.Equal(3, abParse2.Length);
        Assert.Equal("a", abParse2[0]["text"].Text);
        Assert.Equal("b", abParse2[2]["text"].Text);
        Assert.Equal(3, abParse3.Length);
        Assert.Equal("a", abParse3[0]["text"].Text);
        Assert.Equal("b", abParse3[2]["text"].Text);
        Expect.ToNotParse(badUnitRule);
        Expect.ToNotParse(noNumberRule);
        var node = Parse(@"\kern-1em")[0];
        Expect.ToBeCloseTo(-1, node["dimension"]["number"].Number);
        node = Parse(@"\kern+1em")[0];
        Expect.ToBeCloseTo(1, node["dimension"]["number"].Number);
        var abKern = "a\\mkern\t-\r1  \n mu\nb";
        var abParse = Parse(abKern);
        Assert.Equal(3, abParse.Length);
        Assert.Equal("a", abParse[0]["text"].Text);
        Assert.Equal("mu", abParse[1]["dimension"]["unit"].Text);
        Assert.Equal("b", abParse[2]["text"].Text);
    }
}
