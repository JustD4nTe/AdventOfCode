using AoC.Shared.ValueObjects;
using AoC2026.Day06;

namespace AoC2026.Tests.Day06;

public class Day06Tests
{
    [Theory]
    [InlineData("Day06/TestInput_a.txt", 6)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    [InlineData("Day06/TestInput_a.txt", 34)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input, [new(11, 20), new(10, 22), new(12, 20)], 7).Solve());
    }
}