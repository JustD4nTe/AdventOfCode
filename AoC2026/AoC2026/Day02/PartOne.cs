using AoC.Shared;

namespace AoC2026.Day02;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input)[0].ToCharArray();

        var waypoints = new Dictionary<char, int>()
        {
            ['r'] = 1,
            ['o'] = 2,
            ['y'] = 3,
            ['g'] = 4,
            ['b'] = 5,
            ['v'] = 6
        };

        var totalDistance = 0;
        var previousLocation = 1;


        foreach (var nextWaypoint in rawInput)
        {
            if (waypoints[nextWaypoint] > previousLocation)
            {
                totalDistance += waypoints[nextWaypoint] - previousLocation;
            }
            else if (waypoints[nextWaypoint] < previousLocation)
            {
                // step over 'edge' 
                totalDistance += 6 - previousLocation + waypoints[nextWaypoint];
            }
            else
            {
                totalDistance += 6;
                continue;
            }

            previousLocation = waypoints[nextWaypoint];
        }


        return totalDistance;
    }
}