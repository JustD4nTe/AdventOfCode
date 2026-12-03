using AoC.Shared;
using AoC.Shared.Types;
using AoC.Shared.ValueObjects;

namespace AoC2026.Day03;

public class PartTwo(string input) : Solution(input)
{
    public override long Solve()
    {
        var map = new Grid2D<char>([.. File.ReadAllLines(Input).Select(x => x.ToCharArray())]);

        var squareCounter = 0;

        var trees = GetAllTrees(map);

        foreach (var p in trees)
        {
            var shorterLength = map.Length > map.Height ? map.Height - p.Y : map.Length - p.X;

            for (var i = 1; i < shorterLength; i++)
            {
                var p1 = p with { X = p.X + i };
                var p2 = p with { X = p.X + i, Y = p.Y + i };
                var p3 = p with { Y = p.Y + i };

                if (CheckIfSquareExists(map, p1, p2, p3))
                    squareCounter++;
            }

            // get all trees in right bottom corner from current tree
            var candidates = trees.Where(x => x.X > p.X && x.Y >= p.Y);

            foreach (var candidate in candidates)
            {
                var v1 = new Vector(candidate.X - p.X, candidate.Y - p.Y);

                // get vector for left point, based on up and right point
                var v2 = new Vector(-v1.Y, v1.X);

                var leftP = v2.CalculatePosition(p);

                if (!map.IsValid(leftP) || map[leftP] != '#')
                    continue;

                var bottomP = v1.CalculatePosition(leftP);

                if (map.IsValid(bottomP) && map[bottomP] == '#')
                    squareCounter++;
            }
        }

        return squareCounter;
    }

    private static bool CheckIfSquareExists(Grid2D<char> map, Position2D p1, Position2D p2, Position2D p3)
        => map.IsValid(p1) && map[p1] == '#'
            && map.IsValid(p2) && map[p2] == '#'
            && map.IsValid(p3) && map[p3] == '#';

    private static IEnumerable<Position2D> GetAllTrees(Grid2D<char> map)
    {
        var trees = new List<Position2D>();

        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Length; x++)
            {
                if (map[y, x] == '#')
                {
                    trees.Add(new(x, y));
                }
            }
        }

        return trees.AsEnumerable();
    }
}