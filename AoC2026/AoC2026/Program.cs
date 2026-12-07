using AoC.Shared;
using System.Diagnostics;

Solution[] solutions =
[
    //new AoC2026.Day01.PartOne("Day01/input.txt"),
    //new AoC2026.Day01.PartTwo("Day01/input.txt"),
    //new AoC2026.Day02.PartOne("Day02/input.txt"),
    //new AoC2026.Day02.PartTwo("Day02/input.txt"),
    //new AoC2026.Day03.PartOne("Day03/input.txt"),
    //new AoC2026.Day03.PartTwo("Day03/input.txt"),
    //new AoC2026.Day04.PartOne("Day04/input.txt"),
    //new AoC2026.Day04.PartTwo("Day04/input.txt"),
    //new AoC2026.Day05.PartOne("Day05/input.txt"),
    //new AoC2026.Day05.PartTwo("Day05/input.txt", 12),
    //new AoC2026.Day06.PartOne("Day06/input.txt"),
    //new AoC2026.Day06.PartTwo("Day06/input.txt", [new(47, 30), new(29, 59), new(56, 35)], 2026),
    new AoC2026.Day07.PartOne("Day07/input.txt"),
    //new AoC2026.Day07.PartTwo("Day07/input.txt"),
    //new AoC2026.Day08.PartOne("Day08/input.txt"),
    //new AoC2026.Day08.PartTwo("Day08/input.txt"),
    //new AoC2026.Day09.PartOne("Day09/input.txt"),
    //new AoC2026.Day09.PartTwo("Day09/input.txt"),
    //new AoC2026.Day10.PartOne("Day10/input.txt"),
    //new AoC2026.Day10.PartTwo("Day10/input.txt"),
    //new AoC2026.Day11.PartOne("Day11/input.txt"),
    //new AoC2026.Day11.PartTwo("Day11/input.txt"),
    //new AoC2026.Day12.PartOne("Day12/input.txt")
];

var sw = new Stopwatch();
sw.Start();
foreach (var solution in solutions)
{
    SolutionManager.BenchmarkSolution(solution);
}

sw.Stop();
Console.WriteLine(sw.Elapsed);