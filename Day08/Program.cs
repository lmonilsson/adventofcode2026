using System.Text;

namespace Day08;

internal static class Program
{
    internal static void Main(string[] args)
    {
        // Sample
        // var seed = "abcde";
        // var passwordStartIndex = 60 - 1; // -1 to convert position to 0-based index
        // var passwordLength = 8;

        var seed = "jshtfdmc";
        var passwordStartIndex = 1345 - 1; // -1 to convert position to 0-based index
        var passwordLength = 16;

        Part1(seed, passwordStartIndex, passwordLength);
        Part2(seed, passwordStartIndex, passwordLength);
    }

    private static void Part1(string seed, int passwordStartIndex, int passwordLength)
    {
        var extendedSeed = seed.ToList();
        var step = 1;
        while (extendedSeed.Count < passwordStartIndex + passwordLength)
        {
            extendedSeed.AddRange(extendedSeed.Skip(step - 1).Take(step).Reverse());
            step++;
        }

        var password = new string(extendedSeed[passwordStartIndex..(passwordStartIndex + passwordLength)].ToArray());
        Console.WriteLine($"Part 1: {password}");
    }

    private static void Part2(string seed, int passwordStartIndex, int passwordLength)
    {
        var actualStartIndex = passwordStartIndex + 100000000000000L;

        long simulatedLength = seed.Length;
        var stepsRequired = 1;
        while (simulatedLength < actualStartIndex + passwordLength)
        {
            simulatedLength += stepsRequired;
            stepsRequired++;
        }

        // Skip N, take N
        var seedLengthRequired = stepsRequired * 2;

        var extendedSeed = seed.ToList();
        var step = 1;
        while (extendedSeed.Count < seedLengthRequired)
        {
            extendedSeed.AddRange(extendedSeed.Skip(step - 1).Take(step).Reverse());
            step++;
        }

        var lastPart = extendedSeed.Skip(stepsRequired - 1).Take(stepsRequired).Reverse().ToList();
        var overshot = simulatedLength - (actualStartIndex + 1);
        var lastPartStartIndex = (int)(lastPart.Count - overshot);

        var password = new string(lastPart[lastPartStartIndex..(lastPartStartIndex + passwordLength)].ToArray());
        Console.WriteLine($"Part 2: {password}");
    }
}
