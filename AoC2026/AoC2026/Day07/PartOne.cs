using AoC.Shared;
using AoC.Shared.ValueObjects;
using System.Data;

namespace AoC2026.Day07;

public class PartOne(string input) : Solution(input)
{
    private static readonly Dictionary<string, Instruction> _instructions = [];
    private static readonly Dictionary<string, Position2D> _knownLocations = [];

    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);

        foreach (var line in rawInput)
        {
            var buff = line.Split(' ', ',');

            _instructions[buff[0]] = buff switch
            {
                [_, "is", "at", var x1, var y1] 
                    => new InstructionLocation(new Position2D(int.Parse(x1), int.Parse(y1))),

                [_, "is", "between", var locationA, "and", var locationB] 
                    => new InstructionBetween(locationA, locationB),

                [_, "is", var x2, var y2, "from", var locationC] 
                    => new InstructionAdjustLocation(new Vector(int.Parse(x2), int.Parse(y2)), locationC),

                _ => throw new NotImplementedException()
            };
        }

        var temp = _instructions["SHOVEL"].GetLocation();
        Console.WriteLine(temp);

        return temp.X + temp.Y;
    }


    private abstract class Instruction()
    {
        public abstract Position2D GetLocation();

        protected static Position2D TryGetLocation(string location)
        {
            if (!_knownLocations.TryGetValue(location, out var locationValue))
            {
                locationValue = _instructions[location].GetLocation();
                _knownLocations[location] = locationValue;
            }

            return locationValue;
        }
    }

    private class InstructionLocation(Position2D Position) : Instruction
    {
        public override Position2D GetLocation()
        {
            return Position;
        }
    };

    private class InstructionBetween(string LocationA, string LocationB) : Instruction
    {
        public override Position2D GetLocation()
        {
            var locationValueA = TryGetLocation(LocationA);
            var locationValueB = TryGetLocation(LocationB);

            return new((locationValueA.X + locationValueB.X) / 2, (locationValueA.Y + locationValueB.Y) / 2);
        }
    };

    private class InstructionAdjustLocation(Vector Vector, string BaseLocation) : Instruction
    {
        public override Position2D GetLocation()
        {
            var locationValue = TryGetLocation(BaseLocation);
            return Vector.CalculatePosition(locationValue);
        }
    };
}