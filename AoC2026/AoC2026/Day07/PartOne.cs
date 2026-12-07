using AoC.Shared;
using AoC.Shared.ValueObjects;

namespace AoC2026.Day07;

public class PartOne(string input) : Solution(input)
{
    private static Dictionary<string, Instruction> _instructions = [];
    private static Dictionary<string, Position2D> _knownLocations = [];

    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);

        foreach (var line in rawInput)
        {
            var buff = line.Split(' ');

            if (buff[2] == "at")
            {
                _instructions[buff[0]] = new InstructionLocation(buff[^1]);
            }
            else if (buff[2] == "between")
            {
                _instructions[buff[0]] = new InstructionBetween(buff[3], buff[5]);
            }
            else
            {
                _instructions[buff[0]] = new InstructionAdjustLocation(buff[2], buff[^1]);
            }
        }

        var temp = _instructions["SHOVEL"].GetLocation();
        Console.WriteLine(temp);

        return temp.X + temp.Y;
    }


    private abstract class Instruction()
    {
        public abstract Position2D GetLocation();
    }

    private class InstructionLocation : Instruction
    {
        public readonly Position2D Position;

        public InstructionLocation(string p)
        {
            var buff = p.Split(",");
            Position = new(int.Parse(buff[0]), int.Parse(buff[1]));
        }

        public override Position2D GetLocation()
        {
            return Position;
        }
    };

    private class InstructionAdjustLocation : Instruction
    {
        public readonly Vector Vector;
        public readonly string BaseLocation;

        public InstructionAdjustLocation(string v, string baseLocation)
        {
            var buff = v.Split(",");
            Vector = new(int.Parse(buff[0]), int.Parse(buff[1]));
            BaseLocation = baseLocation;
        }

        public override Position2D GetLocation()
        {
            if (!_knownLocations.TryGetValue(BaseLocation, out var p))
            {
                p = _instructions[BaseLocation].GetLocation();
                _knownLocations[BaseLocation] = p;
            }

            return Vector.CalculatePosition(p);
        }
    };

    private class InstructionBetween(string LocationA, string LocationB) : Instruction
    {
        public readonly string LocationA = LocationA;
        public readonly string LocationB = LocationB;

        public override Position2D GetLocation()
        {
            if (!_knownLocations.TryGetValue(LocationA, out var locationA))
            {
                locationA = _instructions[LocationA].GetLocation();
                _knownLocations[LocationA] = locationA;
            }

            if (!_knownLocations.TryGetValue(LocationB, out var locationB))
            {
                locationB = _instructions[LocationB].GetLocation();
                _knownLocations[LocationB] = locationB;
            }

            return new((locationA.X + locationB.X) / 2, (locationA.Y + locationB.Y) / 2);
        }
    };
}