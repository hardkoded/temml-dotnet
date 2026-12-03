// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using static Temml.Tests.UnitTest.UnitTestHelpers;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Maps to <c>test/unit-test.cjs</c>, from "A parser error should report the position of an error".
/// </summary>
public sealed class EnvironmentsTests
{
    // A parser error should report the position of an error
    [Fact]
    public void AParserErrorShouldReportThePositionOfAnError()
    {
        Assert.Contains("end", TemmlRenderer.RenderToString(@"\sqrt"), StringComparison.Ordinal);
    }

    // An optional argument parser should not fail
    [Fact]
    public void AnOptionalArgumentParserShouldNotFail()
    {
        Expect.ToParse(@"\frac[1]{2}{3}");
        Expect.ToParse(@"\rule[0.2em]{1em}{1em}");
        Expect.ToParse(@"\sqrt[3]{2}");
    }

    // An optional argument parser should work when the optional argument is missing
    [Fact]
    public void AnOptionalArgumentParserShouldWorkWhenTheOptionalArgumentIsMissing()
    {
        Expect.ToParse(@"\sqrt{2}");
        Expect.ToParse(@"\rule{1em}{2em}");
    }

    // An optional argument parser should fail when the optional argument is mal-formed
    [Fact]
    public void AnOptionalArgumentParserShouldFailWhenTheOptionalArgumentIsMalFormed()
    {
        Expect.ToNotParse(@"\rule[1]{2em}{3em}");
        Expect.ToNotParse(@"\sqrt[");
    }

    // An array environment should accept a single alignment character
    [Fact]
    public void AnArrayEnvironmentShouldAcceptASingleAlignmentCharacter()
    {
        var node = Parse(@"\begin{array}r1\\20\end{array}")[0];
        Assert.Equal("array", node["type"].Text);
        Assert.Equal("r", node["cols"][0]["align"].Text);
    }

    // An array environment should accept vertical separators
    [Fact]
    public void AnArrayEnvironmentShouldAcceptVerticalSeparators()
    {
        var node = Parse(@"\begin{array}{|l||c:r::}\end{array}")[0];
        Assert.Equal("array", node["type"].Text);
        Assert.Equal("|", node["cols"][0]["separator"].Text);
        Assert.Equal("l", node["cols"][1]["align"].Text);
        Assert.Equal(":", node["cols"][5]["separator"].Text);
    }

    // An sub-array environment should accept only a single alignment character
    [Fact]
    public void AnSubArrayEnvironmentShouldAcceptOnlyASingleAlignmentCharacter()
    {
        var node = Parse(@"\begin{subarray}{c}a \\ b\end{subarray}")[0];
        Assert.Equal("array", node["type"].Text);
        Assert.Equal("c", node["cols"][0]["align"].Text);
        Expect.ToNotParse(@"\begin{subarray}{cc}a \\ b\end{subarray}");
    }

    // A substack function should build
    [Fact]
    public void ASubstackFunctionShouldBuild()
    {
        Expect.ToParse(@"\sum_{\substack{ 0<i<m \\ 0<j<n }}  P(i,j)");
        Expect.ToBuild(@"\sum_{\substack{ 0<i<m \\ 0<j<n }}  P(i,j)");
    }

    // A substack function should accept spaces in the argument
    [Fact]
    public void ASubstackFunctionShouldAcceptSpacesInTheArgument()
    {
        Expect.ToParse(@"\sum_{\substack{ 0<i<m \\ 0<j<n }}  P(i,j)");
        Expect.ToBuild(@"\sum_{\substack{ 0<i<m \\ 0<j<n }}  P(i,j)");
    }

    // A substack function should accept an empty argument
    [Fact]
    public void ASubstackFunctionShouldAcceptAnEmptyArgument()
    {
        Expect.ToParse(@"\sum_{\substack{}}  P(i,j)");
        Expect.ToBuild(@"\sum_{\substack{}}  P(i,j)");
    }

    // A smallmatrix environment should build
    [Fact]
    public void ASmallmatrixEnvironmentShouldBuild()
    {
        Expect.ToParse(@"\begin{smallmatrix} a & b \\ c & d \end{smallmatrix}");
        Expect.ToBuild(@"\begin{smallmatrix} a & b \\ c & d \end{smallmatrix}");
    }

    // A cases environment should build
    [Fact]
    public void ACasesEnvironmentShouldBuild()
    {
        Expect.ToParse(
            @"f(a,b)=\begin{cases}a+1&\text{if }b\text{ is odd}\\a&\text{if }b=0\\a-1&\text{otherwise}\end{cases}"
        );
        Expect.ToBuild(
            @"f(a,b)=\begin{cases}a+1&\text{if }b\text{ is odd}\\a&\text{if }b=0\\a-1&\text{otherwise}\end{cases}"
        );
    }

    // An empty matrix environment should build
    [Fact]
    public void AnEmptyMatrixEnvironmentShouldBuild()
    {
        Expect.ToParse(@"\begin{pmatrix}\end{pmatrix}");
        Expect.ToBuild(@"\begin{pmatrix}\end{pmatrix}");
    }

    // An environment should fill out a short row with empty cells, with correct CSS classes.
    [Fact]
    public void AnEnvironmentShouldFillOutAShortRowWithEmptyCellsWithCorrectCSSClasses()
    {
        Expect.ToParse(
            @"\begin{cases}0{,}8-0{,}32x & \text{ für } & 0\leq x\leq2{,}5\\0 & \text { sonst} \end{cases}"
        );
        Expect.ToBuild(
            @"\begin{cases}0{,}8-0{,}32x & \text{ für } & 0\leq x\leq2{,}5\\0 & \text { sonst} \end{cases}"
        );
    }

    // An rcases environment should build
    [Fact]
    public void AnRcasesEnvironmentShouldBuild()
    {
        Expect.ToParse(@"\begin{rcases} a &\text{if } b \\ c &\text{if } d \end{rcases}⇒…");
        Expect.ToBuild(@"\begin{rcases} a &\text{if } b \\ c &\text{if } d \end{rcases}⇒…");
    }

    // An aligned environment should build
    [Fact]
    public void AnAlignedEnvironmentShouldBuild()
    {
        Expect.ToParse(@"\begin{aligned}a&=b&c&=d\\e&=f\end{aligned}");
        Expect.ToBuild(@"\begin{aligned}a&=b&c&=d\\e&=f\end{aligned}");
    }

    // An aligned environment should allow cells in brackets
    [Fact]
    public void AnAlignedEnvironmentShouldAllowCellsInBrackets()
    {
        Expect.ToParse(@"\begin{aligned}[a]&[b]\\ [c]&[d]\end{aligned}");
        Expect.ToBuild(@"\begin{aligned}[a]&[b]\\ [c]&[d]\end{aligned}");
    }

    // An aligned environment should forbid cells in brackets without space
    [Fact]
    public void AnAlignedEnvironmentShouldForbidCellsInBracketsWithoutSpace()
    {
        Expect.ToNotParse(@"\begin{aligned}[a]&[b]\\[c]&[d]\end{aligned}");
    }

    // An aligned environment should not eat the last row when its first cell is empty
    [Fact]
    public void AnAlignedEnvironmentShouldNotEatTheLastRowWhenItsFirstCellIsEmpty()
    {
        Assert.Equal(
            3,
            Parse(@"\begin{aligned}&E_1 & (1)\\&E_2 & (2)\\&E_3 & (3)\end{aligned}")[0]
                ["body"]
                .Length
        );
    }

    // AMS environments should fail outside of display mode
    [Fact]
    public void AMSEnvironmentsShouldFailOutsideOfDisplayMode()
    {
        Expect.ToNotParse(@"\begin{gather}a+b\\c+d\end{gather}");
        Expect.ToNotParse(@"\begin{gather*}a+b\\c+d\end{gather*}");
        Expect.ToNotParse(@"\begin{align}a&=b+c\\d+e&=f\end{align}");
        Expect.ToNotParse(@"\begin{align*}a&=b+c\\d+e&=f\end{align*}");
        Expect.ToNotParse(@"\begin{alignat}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat}");
        Expect.ToNotParse(@"\begin{alignat*}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat*}");
        Expect.ToNotParse(@"\begin{equation}a=b+c\end{equation}");
        Expect.ToNotParse(@"\begin{split}a &=b+c\\&=e+f\end{split}");
    }

    // AMS environments should work in display mode
    [Fact]
    public void AMSEnvironmentsShouldWorkInDisplayMode()
    {
        Expect.ToParse(@"\begin{gather}a+b\\c+d\end{gather}", DisplayModeSettings());
        Expect.ToParse(@"\begin{gather*}a+b\\c+d\end{gather*}", DisplayModeSettings());
        Expect.ToParse(@"\begin{align}a&=b+c\\d+e&=f\end{align}", DisplayModeSettings());
        Expect.ToParse(@"\begin{align*}a&=b+c\\d+e&=f\end{align*}", DisplayModeSettings());
        Expect.ToParse(
            @"\begin{alignat}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat}",
            DisplayModeSettings()
        );
        Expect.ToParse(
            @"\begin{alignat*}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat*}",
            DisplayModeSettings()
        );
        Expect.ToParse(@"\begin{equation}a=b+c\end{equation}", DisplayModeSettings());
        Expect.ToParse(@"\begin{split}a &=b+c\\&=e+f\end{split}", DisplayModeSettings());
        Expect.ToBuild(@"\begin{gather}a+b\\c+d\end{gather}", DisplayModeSettings());
        Expect.ToBuild(@"\begin{gather*}a+b\\c+d\end{gather*}", DisplayModeSettings());
        Expect.ToBuild(@"\begin{align}a&=b+c\\d+e&=f\end{align}", DisplayModeSettings());
        Expect.ToBuild(@"\begin{align*}a&=b+c\\d+e&=f\end{align*}", DisplayModeSettings());
        Expect.ToBuild(
            @"\begin{alignat}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat}",
            DisplayModeSettings()
        );
        Expect.ToBuild(
            @"\begin{alignat*}{2}10&x+ &3&y = 2\\3&x+&13&y = 4\end{alignat*}",
            DisplayModeSettings()
        );
        Expect.ToBuild(@"\begin{equation}a=b+c\end{equation}", DisplayModeSettings());
        Expect.ToBuild(@"\begin{split}a &=b+c\\&=e+f\end{split}", DisplayModeSettings());
    }

    // AMS environment should fail if there are two tags in one row
    [Fact]
    public void AMSEnvironmentShouldFailIfThereAreTwoTagsInOneRow()
    {
        Expect.ToNotParse(@"\begin{align}\tag{1}x+y\tag{2}\end{align}", DisplayModeSettings());
    }

    // {equation} should fail if argument contains two columns.
    [Fact]
    public void EquationShouldFailIfArgumentContainsTwoColumns()
    {
        Expect.ToNotParse(@"\\begin{equation}a &=b+c\end{equation}", DisplayModeSettings());
    }

    // {split} should fail if argument contains three columns.
    [Fact]
    public void SplitShouldFailIfArgumentContainsThreeColumns()
    {
        Expect.ToNotParse(
            @"\begin{equation}\begin{split}a &=b &+c\\&=e &+f\end{split}\end{equation}",
            DisplayModeSettings()
        );
    }

    // {array} should fail if body contains more columns than specification.
    [Fact]
    public void ArrayShouldFailIfBodyContainsMoreColumnsThanSpecification()
    {
        Expect.ToNotParse(@"\begin{array}{2}a & b & c\\d & e  f\end{array}", DisplayModeSettings());
    }
}
