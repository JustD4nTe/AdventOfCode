using AoC2024.Day02;
using Xunit;

namespace AoC2024.Tests.Day02;

public class Day02Tests
{
    [Theory]
    [InlineData("Day02/TestInput_a.txt",2)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day02/TestInput_a.txt",4)]
    [InlineData("Day02/TestInput_b.txt",16)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}