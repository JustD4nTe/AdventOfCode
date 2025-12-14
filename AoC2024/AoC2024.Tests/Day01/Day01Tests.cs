using AoC2024.Day01;
using Xunit;

namespace AoC2024.Tests.Day01;

public class Day01Tests
{
    [Theory]
    [InlineData("Day01/TestInput_a.txt",11)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }
    
    [Theory]
    [InlineData("Day01/TestInput_a.txt",31)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}