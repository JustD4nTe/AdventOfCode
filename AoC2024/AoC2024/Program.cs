using System.Diagnostics;
using AoC.Shared;

Solution[] solutions =
[
    new AoC2024.Day01.PartOne("Day01/input.txt"),
    new AoC2024.Day01.PartTwo("Day01/input.txt"),
    new AoC2024.Day02.PartOne("Day02/input.txt"),
    new AoC2024.Day02.PartTwo("Day02/input.txt"),
    new AoC2024.Day03.PartOne("Day03/input.txt"),
    new AoC2024.Day03.PartTwo("Day03/input.txt"),
    new AoC2024.Day04.PartOne("Day04/input.txt"),
    new AoC2024.Day04.PartTwo("Day04/input.txt"),
    new AoC2024.Day05.PartOne("Day05/input.txt"),
    new AoC2024.Day05.PartTwo("Day05/input.txt"),
    new AoC2024.Day06.PartOne("Day06/input.txt"),
    new AoC2024.Day06.PartTwo("Day06/input.txt"),
    new AoC2024.Day07.PartOne("Day07/input.txt"),
    // new AoC2024.Day07.PartTwo("Day07/input.txt"), // To be optimized ~7s
    new AoC2024.Day08.PartOne("Day08/input.txt"),
    new AoC2024.Day08.PartTwo("Day08/input.txt"),
    new AoC2024.Day09.PartOne("Day09/input.txt"),
    new AoC2024.Day09.PartTwo("Day09/input.txt"),
    new AoC2024.Day10.PartOne("Day10/input.txt"),
    new AoC2024.Day10.PartTwo("Day10/input.txt"),
    new AoC2024.Day11.PartOne("Day11/input.txt"),
    new AoC2024.Day11.PartTwo("Day11/input.txt"),
    new AoC2024.Day12.PartOne("Day12/input.txt"),
    new AoC2024.Day12.PartTwo("Day12/input.txt"),
    new AoC2024.Day13.PartOne("Day13/input.txt"),
    new AoC2024.Day13.PartTwo("Day13/input.txt"),
    new AoC2024.Day14.PartOne("Day14/input.txt", 101, 103),
    // new AoC2024.Day14.PartTwo("Day14/input.txt", 101, 103), // Draw 100k images
    new AoC2024.Day15.PartOne("Day15/input.txt"),
    new AoC2024.Day15.PartTwo("Day15/input.txt"),
    new AoC2024.Day16.PartOne("Day16/input.txt"),
    new AoC2024.Day16.PartTwo("Day16/input.txt"),
    new AoC2024.Day17.PartOne("Day17/input.txt"),
    // new AoC2024.Day17.PartTwo("Day17/input.txt"), // not solved :c
    new AoC2024.Day18.PartOne("Day18/input.txt", 70, 1024),
    new AoC2024.Day18.PartTwo("Day18/input.txt", 70),
    new AoC2024.Day19.PartOne("Day19/input.txt"),
    new AoC2024.Day19.PartTwo("Day19/input.txt"),
    new AoC2024.Day20.PartOne("Day20/input.txt", 100), 
    new AoC2024.Day20.PartTwo("Day20/input.txt", 100),
    // new AoC2024.Day21.PartOne("Day21/input.txt"), // not solved :c
    // new AoC2024.Day21.PartTwo("Day21/input.txt"), // not solved :c
    new AoC2024.Day22.PartOne("Day22/input.txt"),
    new AoC2024.Day22.PartTwo("Day22/input.txt"),
    new AoC2024.Day23.PartOne("Day23/input.txt"),
    new AoC2024.Day23.PartTwo("Day23/input.txt"),
    new AoC2024.Day24.PartOne("Day24/input.txt"),
    // new AoC2024.Day24.PartTwo("Day24/input.txt"), // generate mermaid diagram
    new AoC2024.Day25.PartOne("Day25/input.txt"),
];

var sw = new Stopwatch();
sw.Start();
foreach (var solution in solutions)
{
    SolutionManager.BenchmarkSolution(solution);
}

sw.Stop();
Console.WriteLine(sw.Elapsed);