namespace AOC2026;

public class Day01
{
    public static long Part1()
    {
        var ids = GetInput();
        var countDict = new Dictionary<int, int>();

        foreach (var id in ids)
        {
            if (countDict.ContainsKey(id))
            {
                countDict[id] += 1;
            }
            else
            {
                countDict[id] = 0;
            }
        }

        var ordered = countDict.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).ToList();

        return ordered[0] * ordered[1] * ordered[2];
    }

    public static long Part2()
    {
        var ids = GetInput();
        var countDict = new Dictionary<int, int>();

        foreach (var id in ids)
        {
            if (countDict.ContainsKey(id))
            {
                countDict[id] += 1;
            }
            else
            {
                countDict[id] = 0;
            }
        }

        var ordered = countDict.OrderBy(kv => kv.Value).Select(kv => kv.Key).ToList();

        return ordered[0] * ordered[1] * ordered[2];
    }

    private static List<int> GetInput()
    {
        var directions = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day01/input")
            .Select(l => int.Parse(l))
            .ToList();

        return directions;
    }
}
