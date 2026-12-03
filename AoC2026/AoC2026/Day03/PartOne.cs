using AoC.Shared;
using AoC.Shared.Types;
using AoC.Shared.ValueObjects;

namespace AoC2026.Day03;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var map = new Grid2D<char>([.. File.ReadAllLines(Input).Select(x => x.ToCharArray())]);

        var squareCounter = 0;

        foreach (var p in map.GoThroughGrid())
        {
            if (map[p] != '#')
                continue;

            var shorterLength = map.Length > map.Height ? map.Height - p.Y : map.Length - p.X;

            for (var i = 1; i < shorterLength; i++)
            {
                var p1 = new Position2D(p.X + i, p.Y);
                var p2 = new Position2D(p.X + i, p.Y + i);
                var p3 = new Position2D(p.X, p.Y + i);

                if (CheckIfSquareExists(map, p1, p2, p3))
                    squareCounter++;
            }
        }

        return squareCounter;
    }

    private static bool CheckIfSquareExists(Grid2D<char> map, Position2D p1, Position2D p2, Position2D p3) 
        => map.IsValid(p1) && map[p1] == '#'
            && map.IsValid(p2) && map[p2] == '#'
            && map.IsValid(p3) && map[p3] == '#';
}