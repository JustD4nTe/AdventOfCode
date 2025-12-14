using AoC2024.Day05;
using Xunit;

namespace AoC2024.Tests.Day05;

public class Day05Tests
{
    [Theory]
    [InlineData("Day05/TestInput_a.txt",143)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day05/TestInput_a.txt",123)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}