using AoC.Shared;

namespace AoC2026.Day06;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);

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

        // removee corners and sides of graph until only one left => graph's center
        while (graph.Count > 1)
        {
            // only interior of graph have 4 connections
            var candidates = graph.Where(x => x.Value.Count < 4).ToDictionary();
            foreach (var candidate in candidates)
            {
                graph.Remove(candidate.Key);

                foreach (var connected in candidate.Value)
                {
                    if (graph.TryGetValue(connected, out var subconnected))
                    {
                        subconnected.Remove(candidate.Key);
                    }
                }
            }
        }

        return graph.First().Key;
    }
}