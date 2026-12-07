using AoC2026.Day07;

namespace AoC2026.Tests.Day07;

public class Day07Tests
{
    [Theory]
    [InlineData("Day07/TestInput_a.txt", 23982)]
    public void PartOneTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    //[Theory]
    //[InlineData("Day07/TestInput_a.txt", 34)]
    //public void PartTwoTest(string input, long expectedResult)
    //{
    //    Assert.Equal(expectedResult, new PartTwo(input).Solve());
    //}
}