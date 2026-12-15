using System.Text;

namespace Day08;

internal static class Program
{
    internal static void Main(string[] args)
    {
        var seed = "jshtfdmc";
        var passwordStartIndex = 1345 - 1; // -1 to convert position to 0-based index
        var passwordLength = 16;

        Part1(seed, passwordStartIndex, passwordLength);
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
}
