using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AOC2026;

public class Day06
{
    public static long Part1()
    {
        var lights = GetInput();
        var grid = BuildGrid(lights);

        return grid[grid.Count / 2][grid.First().Count / 2].Id;
    }

    public static string Part2()
    {
        var lights = GetInput();
        var grid = BuildGrid(lights);

        grid.ForEach(row => row.Reverse());

        var xOffset = 0;
        var yOffset = 0;

        while (true)
        {
            grid = RotateGrid(grid);
            (var xCoord1, var yCoord1) = GetCoordinates(grid, 1);
            xOffset = 47 - xCoord1;
            yOffset = 30 - yCoord1;
            try
            {
                if (grid[59 - yOffset][29 - xOffset].Id == 2)
                {
                    break;
                }
            }
            catch { }
        }

        (var xCoord2026, var yCoord2026) = GetCoordinates(grid, 2026);

        return $"{xCoord2026 + xOffset},{yCoord2026 + yOffset}";
    }

    private static (int xCoord1, int yCoord1) GetCoordinates(List<List<Light>> grid, int id)
    {
        var row1 = grid.Single(row => row.Any(light => light.Id == id));
        var xCoord1 = row1.IndexOf(row1.Single(light => light.Id == id));
        var yCoord1 = grid.IndexOf(row1);

        return (xCoord1, yCoord1);
    }

    private static List<List<Light>> RotateGrid(List<List<Light>> grid)
    {
        List<List<Light>> oldGrid = [.. grid.Select(row => new List<Light>(row))];
        List<List<Light>> newGrid = [];

        for (int j = 0; j < oldGrid.First().Count; j++)
        {
            newGrid.Add([]);
            for (int i = 0; i < oldGrid.Count; i++)
            {
                newGrid.Last().Add(oldGrid[^(i + 1)][j]);
            }
        }

        return newGrid;
    }

    private static List<List<Light>> BuildGrid(HashSet<Light> lights)
    {
        var cornerLights = lights.Where(light => light.AdjacentLights.Count == 2);
        List<List<Light>> grid = [[cornerLights.First()]];

        do
        {
            var row = grid.First();
            foreach (var adjacentLight in row.Last().AdjacentLights)
            {
                if (row.Contains(adjacentLight)) continue;

                if (adjacentLight.AdjacentLights.Count < 4)
                {
                    row.Add(adjacentLight);
                    break;
                }
            }
        } while (grid.First().Last().AdjacentLights.Count > 2);

        do
        {
            var lastRow = grid.Last();
            grid.Add([]);

            foreach (var light in lastRow)
            {
                foreach (var adjacentLight in light.AdjacentLights)
                {
                    if (!grid.Any(row => row.Contains(adjacentLight)))
                    {
                        grid.Last().Add(adjacentLight);
                        break;
                    }
                }
            }
        } while (grid.Last().First().AdjacentLights.Count != 2);
        return grid;
    }

    private static HashSet<Light> GetInput()
    {
        var input = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day06/input")
            .Select(line => line.Split("-"));

        HashSet<Light> lights = [];

        foreach (var item in input)
        {
            var newLight = GetLight(lights, item[0]);

            foreach (var id in item[1].Split(","))
            {
                Light light = GetLight(lights, id);
                light.AdjacentLights.Add(newLight);
                newLight.AdjacentLights.Add(light);
            }
        }

        return lights;

        static Light GetLight(HashSet<Light> lights, string id)
        {
            Light light = lights.SingleOrDefault(light => light.Id.ToString() == id) ?? new Light(id);
            lights.Add(light);
            return light;
        }
    }

    [DebuggerDisplay("Id = {Id}")]
    public class Light(string id)
    {
        public int Id = int.Parse(id);
        public HashSet<Light> AdjacentLights = [];
    }
}
