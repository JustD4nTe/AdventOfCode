using AoC2024.Day06;
using Xunit;

namespace AoC2024.Tests.Day06;

public class Day06Tests
{
    [Theory]
    [InlineData("Day06/TestInput_a.txt",41)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day06/TestInput_a.txt",6)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}