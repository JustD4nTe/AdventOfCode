using AoC.Shared;

namespace AoC2026.Day04;

public class PartTwo(string input) : Solution(input)
{
    public override long Solve()
    {
        var barcode = string.Join("", File.ReadAllLines(Input));

    loop_i: for (var i = 2; i <= barcode.Length; i++)
        {
            var barcodeSections = new List<string>();

            for (var j = 0; j <= barcode.Length; j += i)
            {
                var end = barcode.Length > j + i ? j + i : barcode.Length;
                barcodeSections.Add(barcode[j..end]);
            }

            if (barcodeSections[^1].Length < i)
            {
                barcodeSections[^1] = barcodeSections[^1].PadRight(i, '?');
            }

            for (var j = 0; j < i; j++)
            {
                var colors = barcodeSections.Select(x => x[j])
                                            .Distinct()
                                            .ToArray();

                if (colors.Length != 1 && !(colors.Length == 2 && colors.Contains('?')))
                {
                    continue loop_i;
                }
            }

            return i;
        }

        return -1;
    }
}