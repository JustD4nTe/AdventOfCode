using AoC.Shared;

namespace AoC2026.Day08;

public class PartTwo(string input) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input)
                           .Select(x => x.Split(": ")[1])
                           .ToArray();

        var newStart = 100_000_000_000_000;

        var seed = rawInput[0];
        var passwordStart = long.Parse(rawInput[1]) + newStart;
        var passwordLength = long.Parse(rawInput[2]);

        var lookup = GenerateLookup(seed, passwordStart, passwordLength);

        var result = new List<char>();

        for (var k = 0; k < passwordLength; k++)
        {
            long step, localDistance, prevLocalDistance;
            long p = passwordStart + k;
            long pPrim = seed.Length + 1;

            while ((int)pPrim - 1 >= seed.Length)
            {
                step = lookup.Where(x => x.Value >= p).Min(x => x.Key);

                // calculate local distance in current step for currenct character
                //               |  v |  == 3
                //abcdeacbedccaedebcae
                localDistance = p - seed.Length - ((step * (step - 1)) / 2);

                // every insert in reverted, so previous character will be on other side
                // bcae (3) => eacb (2)
                prevLocalDistance = step - localDistance;

                // step is pointing to begining of new insert, so adding locations point to 'original' character
                pPrim = step + prevLocalDistance;

                // if character is not found in original seed 
                // try again with new position/pointer
                p = pPrim;
            }

            result.Add(seed[(int)pPrim - 1]);
        }

        Console.WriteLine(string.Join("", result));

        return -1;
    }

    // lookup table for steps and password length
    // TODO: Optimize ;)
    private static Dictionary<long, long> GenerateLookup(string seed, long passwordStart, long passwordLength)
    {
        var lookup = new Dictionary<long, long>();

        long tmp_i = 0;
        long length = seed.Length;

        do
        {
            length += tmp_i;
            tmp_i++;

            lookup[tmp_i - 1] = length;

        } while (length < passwordStart + passwordLength);

        return lookup;
    }
}