namespace AOC2026;

public class Day02
{
    public static long Part1()
    {
        var program = GetInput();
        var pattern = "roygbv";

        var lastWaypointIndex = 0;
        var totalDistance = 0;

        foreach (var nextColor in program)
        {
            var waypointIndex = pattern.IndexOf(nextColor);
            int waypointDistance = GetWaypointDistance(pattern, lastWaypointIndex, waypointIndex);
            totalDistance += waypointDistance;

            lastWaypointIndex = waypointIndex;
        }

        return totalDistance;
    }

    public static long Part2()
    {
        var program = GetInput();
        var pattern = "roygbv";
        var totalDistance = 0;
        var lastColor = 'r';
        var steps = program.Count;

        for (var step = 0; step < steps; step++)
        {
            for (var colorStep = 0; colorStep < pattern.Length; colorStep++)
            {
                var color = pattern[Modulo(pattern.IndexOf(lastColor) - colorStep, pattern.Length)];
                if (program.Remove(color))
                {
                    totalDistance += GetWaypointDistance(pattern, pattern.IndexOf(lastColor), pattern.IndexOf(color));
                    lastColor = color;
                    break;
                }
            }
        }

        return totalDistance;
    }

    private static List<char> GetInput()
    {
        var directions = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day02/input")[0].ToList();

        return directions;
    }

    private static int GetWaypointDistance(string pattern, int lastWaypointIndex, int waypointIndex)
    {
        var waypointDiff = waypointIndex - lastWaypointIndex;
        var waypointDistance = Modulo(waypointDiff - 1, pattern.Length) + 1;
        return waypointDistance;
    }

    private static int Modulo(int a, int b)
    {
        return (a % b + b) % b;
    }
}
