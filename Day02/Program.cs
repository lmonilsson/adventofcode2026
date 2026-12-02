using System.Text;

namespace Day02;

static class Program
{
    static void Main(string[] args)
    {
        Part1();
        Part2();
    }

    private static void Part1()
    {
        var program = File.ReadLines("input.txt").First();
        var wp = 'r';
        var steps = 0;
        foreach (var next in program)
        {
            steps += distances[(wp, next)];
            wp = next;
        }
        
        Console.WriteLine($"Part 1: {steps}");
    }

    private static void Part2()
    {
        var program = File.ReadLines("input.txt").First();
        
        var counts = program.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        foreach (var c in waypointSequence)
            counts.TryAdd(c, 0);
        
        var wp = 'r';
        var steps = 0;
        for (int i = 0; i < program.Length; i++)
        {
            var next = waypointSequence.MaxBy(c => counts[c] > 0 ? distances[(wp, c)] : -1);
            steps += distances[(wp, next)];
            counts[next] -= 1;
            wp = next;
        }
        
        Console.WriteLine($"Part 2: {steps}");
    }

    private static string waypointSequence = "roygbv";
    
    private static Dictionary<(char WP1, char WP2), int> distances = new()
    {
        {('r', 'r'), 6},
        {('r', 'o'), 1},
        {('r', 'y'), 2},
        {('r', 'g'), 3},
        {('r', 'b'), 4},
        {('r', 'v'), 5},
        
        {('o', 'r'), 5},
        {('o', 'o'), 6},
        {('o', 'y'), 1},
        {('o', 'g'), 2},
        {('o', 'b'), 3},
        {('o', 'v'), 4},
        
        {('y', 'r'), 4},
        {('y', 'o'), 5},
        {('y', 'y'), 6},
        {('y', 'g'), 1},
        {('y', 'b'), 2},
        {('y', 'v'), 3},
        
        {('g', 'r'), 3},
        {('g', 'o'), 4},
        {('g', 'y'), 5},
        {('g', 'g'), 6},
        {('g', 'b'), 1},
        {('g', 'v'), 2},
        
        {('b', 'r'), 2},
        {('b', 'o'), 3},
        {('b', 'y'), 4},
        {('b', 'g'), 5},
        {('b', 'b'), 6},
        {('b', 'v'), 1},
        
        {('v', 'r'), 1},
        {('v', 'o'), 2},
        {('v', 'y'), 3},
        {('v', 'g'), 4},
        {('v', 'b'), 5},
        {('v', 'v'), 6}
    };
}
