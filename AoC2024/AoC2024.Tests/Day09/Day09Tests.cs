using AoC2024.Day09;
using Xunit;

namespace AoC2024.Tests.Day09;

public class Day09Tests
{
    [Theory]
    [InlineData("Day09/TestInput_a.txt",1928)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day09/TestInput_a.txt",2858)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}