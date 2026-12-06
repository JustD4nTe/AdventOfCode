using AoC.Shared;
using AoC.Shared.Types;
using AoC.Shared.ValueObjects;

namespace AoC2026.Day06;

public class PartTwo(string input, Position2D[] knownPositions, int searchLight) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);
        var graph = GetGraphConnections(rawInput);
        var grid = new Grid2D<int>(GetGrid(graph));

        var fp1 = knownPositions[0];
        var fp2 = knownPositions[1];
        var fp3 = knownPositions[2];

        Vector v1, v2, v3;

        var rotateCount = 0;
        do
        {
            if (rotateCount == 4)
            {
                grid = grid.Flip();
                rotateCount = 0;
            }
            else
            {
                grid = grid.Rotate();
                rotateCount++;
            }

            var p1 = grid.IndexOf(1);
            var p2 = grid.IndexOf(2);
            var p3 = grid.IndexOf(3);

            v1 = Position2D.GetVector(p1, fp1);
            v2 = Position2D.GetVector(p2, fp2);
            v3 = Position2D.GetVector(p3, fp3);
        } while (v1 != v2 || v2 != v3);

        var result = v1.CalculatePosition(grid.IndexOf(searchLight)!);
        Console.WriteLine(result);

        return result.X + result.Y;
    }

    private static int[][] GetGrid(Dictionary<int, List<int>> graph)
    {
        var edge = graph.First(x => x.Value.Count == 2);

        int gridSize = ((int)Math.Sqrt(graph.Count));
        var line = new int[gridSize];

        var visited = new List<int>();

        // get first row
        for (var x = 0; x < gridSize; x++)
        {
            line[x] = edge.Key;
            visited.Add(edge.Key);

            var newEdge = edge.Value.First(x => !visited.Contains(x) && graph[x].Count <= 3);

            edge = graph.First(x => x.Key == newEdge);
        }

        var grid = new int[gridSize][];
        grid[0] = line;

        for (var y = 1; y < gridSize; y++)
        {
            line = new int[gridSize];

            for (var x = 0; x < gridSize; x++)
            {
                // based on node above get last not visited node - next node to put on grid
                var nextEdge = graph[grid[y - 1][x]].Single(n => !visited.Contains(n));

                line[x] = nextEdge;
                visited.Add(nextEdge);
            }

            grid[y] = line;
        }

        return grid;
    }

    private static Dictionary<int, List<int>> GetGraphConnections(string[] rawInput)
    {
        var graph = new Dictionary<int, List<int>>();

        foreach (var line in rawInput)
        {
            var buff = line.Split("-");

            var sourceEdge = int.Parse(buff[0]);
            var connectedEdges = buff[1].Split(",").Select(int.Parse).ToList();

            if (graph.TryGetValue(sourceEdge, out var v1))
            {
                v1.AddRange(connectedEdges);
            }
            else
            {
                graph[sourceEdge] = connectedEdges;
            }

            foreach (var edge in connectedEdges)
            {
                if (graph.TryGetValue(edge, out var v2))
                {
                    v2.Add(sourceEdge);
                }
                else
                {
                    graph[edge] = [sourceEdge];
                }
            }
        }

        return graph;
    }
}