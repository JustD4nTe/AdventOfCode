using AoC2026.Day03;

namespace AoC2026.Tests.Day03;

public class Day03Tests
{
    [Theory]
    [InlineData("Day03/TestInput_a.txt", 1)]
    [InlineData("Day03/TestInput_b.txt", 1)]
    [InlineData("Day03/TestInput_c.txt", 1)]
    [InlineData("Day03/TestInput_d.txt", 1)]
    [InlineData("Day03/TestInput_e.txt", 2)]
    [InlineData("Day03/TestInput_f.txt", 2)]
    [InlineData("Day03/TestInput_g.txt", 2)]
    [InlineData("Day03/TestInput_h.txt", 2)]
    [InlineData("Day03/TestInput_i.txt", 5)]
    [InlineData("Day03/TestInput_j.txt", 30)]
    public void PartOneTest(string input,long expectedResult)
    {
        Assert.Equal(expectedResult, new PartOne(input).Solve());
    }

    [Theory]
    
    [InlineData("Day03/TestInput_a.txt", 1)]
    [InlineData("Day03/TestInput_k.txt", 1)]
    [InlineData("Day03/TestInput_l.txt", 1)]
    [InlineData("Day03/TestInput_m.txt", 1)]
    [InlineData("Day03/TestInput_n.txt", 6)]
    [InlineData("Day03/TestInput_o.txt", 6)]
    [InlineData("Day03/TestInput_d.txt", 5)]
    [InlineData("Day03/TestInput_p.txt", 196)]
    public void PartTwoTest(string input, long expectedResult)
    {
        Assert.Equal(expectedResult, new PartTwo(input).Solve());
    }
}