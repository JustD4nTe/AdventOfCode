using AoC.Shared;

namespace AoC2026.Day01;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);

        var counter = new Dictionary<string, int>();

        foreach (var number in rawInput)
        {
            if (counter.TryGetValue(number, out int value1))
            {
                counter[number] = value1 + 1;
            }
            else
            {
                counter[number] = 1;
            }
        }

        var finalCounter = counter.OrderByDescending(x => x.Value).Take(3).Select(x => int.Parse(x.Key));

        return finalCounter.Aggregate((x, i) => x * i);
    }
}