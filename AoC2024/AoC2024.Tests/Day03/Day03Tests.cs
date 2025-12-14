using AoC2024.Day03;
using Xunit;

namespace AoC2024.Tests.Day03;

public class Day03Tests
{
    [Theory]
    [InlineData("Day03/TestInput_a.txt",161)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day03/TestInput_b.txt",48)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}