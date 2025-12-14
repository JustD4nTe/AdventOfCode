using AoC2024.Day07;
using Xunit;

namespace AoC2024.Tests.Day07;

public class Day07Tests
{
    [Theory]
    [InlineData("Day07/TestInput_a.txt",3749)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day07/TestInput_a.txt",11387)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}