using System.Data;

namespace AOC2026;

public class Day05
{
    public static long Part1()
    {
        return GetUniqueNumbers([0], GetInput(), 3).Sum();
    }

    public static long Part2()
    {
        return GetUniqueNumbers([0], GetInput(), skipDuplicates: true).Sum();
    }

    private static HashSet<long> GetUniqueNumbers(HashSet<long> uniqueNumbers, string[] buttons, int? presses = null, long input = 0, bool skipDuplicates = false)
    {
        if (presses <= 0) return uniqueNumbers;

        foreach (var button in buttons)
        {
            var newNumber = GetResult(input, button);
            if (newNumber > 9999 || (skipDuplicates && uniqueNumbers.Contains(newNumber))) continue;
            uniqueNumbers.Add(newNumber);
            uniqueNumbers = GetUniqueNumbers(uniqueNumbers, buttons, presses - 1, newNumber, skipDuplicates);
        }

        return uniqueNumbers;
    }

    private static long GetResult(long value, string operation)
    {
        if (operation.StartsWith('*'))
        {
            return value * long.Parse(operation[1..]);
        }
        else if (operation.StartsWith('/'))
        {
            return value / long.Parse(operation[1..]);
        }
        else if (operation.Contains("->"))
        {
            var numbers = operation.Split("->");
            return long.Parse(value.ToString().Replace(numbers[0], numbers[1]));
        }
        else if (operation == "oct")
        {
            return ToOctal(value); ;
        }
        else if (operation == "bksp")
        {
            var newValue = value.ToString()[..^1];
            return newValue == "" ? 0 : long.Parse(newValue);
        }
        else
        {
            return long.Parse(value.ToString() + operation);
        }
    }

    private static long ToOctal(long value)
    {
        var exponent = 1;
        while (value >= Math.Pow(8, exponent + 1)) exponent++;

        long result = 0;

        var remainingValue = value;

        while (true)
        {
            var eights = remainingValue / (long)Math.Pow(8, exponent);
            result += eights * (long)Math.Pow(10, exponent);
            remainingValue %= (long)Math.Pow(8, exponent);
            if (remainingValue == 0) break;
            exponent--;
        }

        return result;
    }

    private static string[] GetInput()
    {
        var input = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day05/input")[0]
            .Split(' ')
            .Select(s => s.Replace("[", ""))
            .Select(s => s.Replace("]", "")).ToArray();

        return input;
    }
}
