using AoC2026.Day01;

namespace AoC2026.Tests.Day01;

public class Day01Tests
{
    [Theory]
    [InlineData("Day01/TestInput_a.txt", 186276)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    [InlineData("Day01/TestInput_a.txt", 193050)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}