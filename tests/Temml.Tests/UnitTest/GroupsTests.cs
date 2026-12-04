// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A group parser should work".
/// </summary>
public sealed class GroupsTests
{
    // A group parser should work
    [Fact]
    public void AGroupParserShouldWork()
    {
        Expect.ToParse("{xy}");
        var nodes = Parse("{xy}");
        Assert.Equal(1, nodes.Length);
        Assert.Equal("ordgroup", nodes[0]["type"].Text);
        Assert.True(nodes[0]["body"].IsTruthy);
        Assert.False(nodes[0]["semisimple"].IsTruthy);
        Expect.ToParse(@"\begingroup xy \endgroup");
        Expect.ToNotParse(@"\begingroup xy");
        Expect.ToNotParse(@"\begingroup xy }");
        nodes = Parse(@"\begingroup xy \endgroup");
        Assert.Equal(1, nodes.Length);
        Assert.Equal("ordgroup", nodes[0]["type"].Text);
        Assert.True(nodes[0]["body"].IsTruthy);
        Assert.True(nodes[0]["semisimple"].Bool);
    }

    // An implicit group parser should work
    [Fact]
    public void AnImplicitGroupParserShouldWork()
    {
        Expect.ToParse(@"\Large x");
        Expect.ToParse(@"abc {abc \Large xyz} abc");
        var nodes = Parse(@"\Large abc");
        Assert.Equal(1, nodes.Length);
        Assert.Equal("sizing", nodes[0]["type"].Text);
        Assert.True(nodes[0]["body"].IsTruthy);
        nodes = Parse(@"a \Large abc");
        Assert.Equal(2, nodes.Length);
        Assert.Equal("sizing", nodes[1]["type"].Text);
        Assert.Equal(3, nodes[1]["body"].Length);
        nodes = Parse(@"a { b \Large c } d");
        Assert.Equal("sizing", nodes[1]["body"][1]["type"].Text);
        Assert.Equal(1, nodes[1]["body"][1]["body"].Length);
    }

    // An implicit group parser should work within optional groups
    [Fact]
    public void AnImplicitGroupParserShouldWorkWithinOptionalGroups()
    {
        Expect.ToParse(@"\sqrt[\small 3]{x}");
        Expect.ToParse(@"\sqrt[\color{red} 3]{x}");
        Expect.ToParse(@"\sqrt[\textstyle 3]{x}");
        Expect.ToParse(@"\sqrt[\tt 3]{x}");
    }

    // An implicit group parser should work within environment arrays
    [Fact]
    public void AnImplicitGroupParserShouldWorkWithinEnvironmentArrays()
    {
        var node = Parse(@"\begin{array}{l}\color{red}a\\ b \\ c \end{array}")[0];
        Assert.Equal("array", node["type"].Text);
        Assert.Equal(3, node["body"].Length);
    }
}
