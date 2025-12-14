using AoC2024.Day08;
using Xunit;

namespace AoC2024.Tests.Day08;

public class Day08Tests
{
    [Theory]
    [InlineData("Day08/TestInput_a.txt",14)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day08/TestInput_a.txt",34)]
    [InlineData("Day08/TestInput_b.txt",9)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}