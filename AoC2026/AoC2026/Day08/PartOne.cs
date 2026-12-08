using AoC.Shared;
using System.Text;

namespace AoC2026.Day08;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input)
                           .Select(x => x.Split(": ")[1])
                           .ToArray();

        var seed = rawInput[0];
        var passwordStart = int.Parse(rawInput[1]);
        var passwordLength = int.Parse(rawInput[2]);

        var passwordBuilder = new List<char>();

        passwordBuilder.AddRange(seed);

        var i = 1;
        do
        {
            var nextSection = passwordBuilder[0..i];
            nextSection.Reverse();
            passwordBuilder.AddRange(nextSection);

            passwordBuilder.RemoveRange(0, 1);

            i++;
        } while (passwordBuilder.Count < (passwordLength + passwordStart));

        var result = string.Join("", passwordBuilder[passwordStart .. (passwordStart + passwordLength)]);
        Console.WriteLine(result);

        return -1;
    }
}