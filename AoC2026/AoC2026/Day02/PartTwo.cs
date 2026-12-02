using AoC.Shared;

namespace AoC2026.Day02;

public class PartTwo(string input) : Solution(input)
{
    private readonly Dictionary<char, int> waypointLocations = new()
    {
        ['r'] = 1,
        ['o'] = 2,
        ['y'] = 3,
        ['g'] = 4,
        ['b'] = 5,
        ['v'] = 6
    };

    private readonly List<char> waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

    private readonly Dictionary<char, Dictionary<char, int>> _cache = [];

    public override long Solve()
    {
        var program = File.ReadAllLines(Input)[0]
                          .ToCharArray()
                          .ToList();
        var programLength = program.Count;


        var totalDistance = 0;
        var currWaypoint = 'r';

        for (var i = 0; i < programLength; i++)
        {
            // check if distance for current waypoint already calculated
            if (!_cache.TryGetValue(currWaypoint, out var waypointSteps))
            {
                _cache[currWaypoint] = waypoints.Select(x => CalculateDistance(currWaypoint, x)).OrderByDescending(x => x.Value).ToDictionary();
                waypointSteps = _cache[currWaypoint];
            }

            foreach (var waypoint in waypointSteps)
            {
                // get most furest waypoint from program
                if (program.Contains(waypoint.Key))
                {
                    totalDistance += waypoint.Value;
                    program.Remove(waypoint.Key);
                    currWaypoint = waypoint.Key;
                    break;
                }
            }
        }

        return totalDistance;
    }

    private KeyValuePair<char, int> CalculateDistance(char currWaypoint, char nextWaypoint)
    {
        if (waypointLocations[nextWaypoint] > waypointLocations[currWaypoint])
        {
            return new(nextWaypoint, waypointLocations[nextWaypoint] - waypointLocations[currWaypoint]);
        }
        else if (waypointLocations[nextWaypoint] < waypointLocations[currWaypoint])
        {
            return new(nextWaypoint, 6 - waypointLocations[currWaypoint] + waypointLocations[nextWaypoint]);
        }

        return new(nextWaypoint, 6);
    }
}