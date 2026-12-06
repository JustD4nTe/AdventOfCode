using AoC2026.Day05;

namespace AoC2026.Tests.Day05;

public class Day05Tests
{
    [Theory]
    [InlineData("Day05/TestInput_a.txt", 4268)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    [InlineData("Day05/TestInput_a.txt", 35_332_647)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input, 15).Solve());
    }
}