using AoC2026.Day04;

namespace AoC2026.Tests.Day04;

public class Day04Tests
{
    [Theory]
    [InlineData("Day04/TestInput_a.txt", 22)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    [InlineData("Day04/TestInput_b.txt", 16)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}