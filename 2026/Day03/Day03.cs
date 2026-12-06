namespace AOC2026;

public class Day03
{
    public static long Part1()
    {
        var map = GetInput();
        var squareCount = 0;

        for (var i = 0; i < map.Length; i++)
        {
            for (var j = 0; j < map[0].Length; j++)
            {
                for (var squareSize = 1; squareSize < Math.Min(map.Length - i, map[0].Length - j); squareSize++)
                {
                    var isSquare = true;
                    foreach (var offsets in new (int, int)[] {
                        (0,0),
                        (0, squareSize),
                        (squareSize, 0),
                        (squareSize, squareSize) })
                    {
                        if (map[i + offsets.Item1][j + offsets.Item2] != '#')
                        {
                            isSquare = false;
                            break;
                        }
                    }
                    squareCount += isSquare ? 1 : 0;
                }
            }
        }

        return squareCount;
    }

    public static long Part2()
    {
        var map = GetInput();
        var squareCount = 0;

        for (var i = 0; i < map.Length; i++)
        {
            for (var j = 0; j < map[0].Length; j++)
            {
                for (var squareSize = 1; squareSize < Math.Min(map.Length - i, map[0].Length - j); squareSize++)
                {
                    for (var rotationOffset = 0; rotationOffset < squareSize; rotationOffset++)
                    {
                        var isSquare = true;
                        foreach (var offsets in new (int, int)[] {
                                (0,0 + rotationOffset),
                                (0 + rotationOffset, squareSize),
                                (squareSize - rotationOffset, 0),
                                (squareSize, squareSize - rotationOffset) })
                        {
                            if (map[i + offsets.Item1][j + offsets.Item2] != '#')
                            {
                                isSquare = false;
                                break;
                            }
                        }
                        squareCount += isSquare ? 1 : 0;
                    }
                }
            }
        }

        return squareCount;
    }

    private static string[] GetInput()
    {
        var input = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day03/input");

        return input;
    }
}
