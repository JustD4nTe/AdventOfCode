using AoC2026.Day02;

namespace AoC2026.Tests.Day02;

public class Day02Tests
{
    [Theory]
    [InlineData("Day02/TestInput_a.txt", 16)]
    [InlineData("Day02/TestInput_b.txt", 11)]
    [InlineData("Day02/TestInput_c.txt", 30)]
    [InlineData("Day02/TestInput_d.txt", 35)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    [InlineData("Day02/TestInput_e.txt", 32)]
    [InlineData("Day02/TestInput_f.txt", 33)]
    [InlineData("Day02/TestInput_g.txt", 55)]
    [InlineData("Day02/TestInput_h.txt", 103)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}