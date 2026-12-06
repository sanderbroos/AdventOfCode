namespace AOC2026;

public class Day04
{
    public static long Part1()
    {
        var barcodes = GetInput();
        return GetInstructionCount(barcodes);
    }

    public static long Part2()
    {
        var barcode = string.Join("", GetInput());
        return GetInstructionCount([barcode]);
    }

    private static string[] GetInput()
    {
        var input = File.ReadAllLines("/Users/sanderbroos/Documents/Source/AdventOfCode/2026/Day04/input");

        return input;
    }

    private static long GetInstructionCount(string[] barcodes)
    {
        var instructionCount = 0;

        foreach (var barcode in barcodes)
        {
            for (var i = 1; i <= barcode.Length; i++)
            {
                var barcodeSegment = barcode[..i].ToArray();
                var success = true;

                for (var segmentCheckCount = 0; segmentCheckCount < barcode.Length / i + 1; segmentCheckCount++)
                {
                    var startIndex = segmentCheckCount * i;
                    var segmentLength = Math.Min(barcode.Length - startIndex, i);
                    var checkSegment = barcode[startIndex..(startIndex + segmentLength)];


                    for (var segmentCheckIndex = 0; segmentCheckIndex < segmentLength; segmentCheckIndex++)
                    {
                        if (checkSegment[segmentCheckIndex] == '?') continue;

                        if (barcodeSegment[segmentCheckIndex] == '?')
                        {
                            barcodeSegment[segmentCheckIndex] = checkSegment[segmentCheckIndex];
                        }
                        else if (barcodeSegment[segmentCheckIndex] != checkSegment[segmentCheckIndex])
                        {
                            success = false;
                            break;
                        }
                    }
                }

                if (success)
                {
                    instructionCount += i;
                    break;
                }
            }
        }

        return instructionCount;
    }
}
