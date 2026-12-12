namespace Day06;

internal static class Program
{
    internal static void Main(string[] args)
    {
        Part1();
        Part2();
    }

    private static void Part1()
    {
        var connections = ParseConnections(File.ReadAllLines("input.txt"));
        var numLights = connections.Keys.Count;
        var side = (int) Math.Sqrt(numLights);
        var grid = new int[side, side];
        FillGrid(grid, connections);
        // ShowGrid(grid);
        var middle = grid[side / 2, side / 2];
        Console.WriteLine($"Part 1: {middle}");
    }

    private static void Part2()
    {
        var connections = ParseConnections(File.ReadAllLines("input.txt"));
        var numLights = connections.Keys.Count;
        var side = (int) Math.Sqrt(numLights);
        var grid = new int[side, side];
        FillGrid(grid, connections);

        for (int i = 0; !RelativeCoordsMatchBetween1_2_3(grid) && i < 3; i++)
            grid = RotateGrid(grid);
        if (!RelativeCoordsMatchBetween1_2_3(grid))
            grid = FlipGrid(grid);
        for (int i = 0; !RelativeCoordsMatchBetween1_2_3(grid) && i < 3; i++)
            grid = RotateGrid(grid);

        if (!RelativeCoordsMatchBetween1_2_3(grid))
            throw new Exception("Failed to find correct orientation for light grid");

        // The light with ID 1 goes at coordinates 47,30.
        var coords1 = GetCoordinates(grid, 1);
        var coords1Offset = (Y: coords1.Y - 47, X: coords1.X - 30);

        var coords2026 = GetCoordinates(grid, 2026);
        var coords2026WithOffset = (Y: coords2026.Y - coords1Offset.Y, X: coords2026.X - coords1Offset.X);
        Console.WriteLine($"Part 2: {coords2026WithOffset.Y},{coords2026WithOffset.X}");
    }

    private static int[,] RotateGrid(int[,] grid)
    {
        var side = grid.GetLength(0);
        var rotated = new int[side, side];
        for (var y = 0; y < side; y++)
            for (var x = 0; x < side; x++)
                rotated[y, x] = grid[side - x - 1, y];

        return rotated;
    }

    private static int[,] FlipGrid(int[,] grid)
    {
        var side = grid.GetLength(0);
        var flipped = new int[side, side];
        for (var y = 0; y < side; y++)
            for (var x = 0; x < side; x++)
                flipped[y, x] = grid[side - y - 1, x];

        return flipped;
    }

    private static bool RelativeCoordsMatchBetween1_2_3(int[,] grid)
    {
        // The light with ID 1 goes at coordinates 47,30.
        // The light with ID 2 goes at coordinates 29,59.
        // The light with ID 3 goes at coordinates 56,35.
        var coords1 = GetCoordinates(grid, 1);
        var coords2 = GetCoordinates(grid, 2);
        var coords3 = GetCoordinates(grid, 3);

        return coords1.Y - coords2.Y == 18 &&
               coords1.X - coords2.X == -29 &&
               coords1.Y - coords3.Y == -9 &&
               coords1.X - coords3.X == -5 &&
               coords2.Y - coords3.Y == -27 &&
               coords2.X - coords3.X == 24;
    }

    private static (int Y, int X) GetCoordinates(int[,] grid, int n)
    {
        var side = grid.GetLength(0);
        return Enumerable.Range(0, side)
            .SelectMany(y => Enumerable.Range(0, side).Select(x => (Y: y, X: x)))
            .First(c => grid[c.Y, c.X] == n);
    }

    private static void FillGrid(int[,] grid, Dictionary<int, List<int>> connections)
    {
        var side = grid.GetLength(0);
        for (var y = 0; y < side; y++)
            FillRow(grid, connections, y);
    }

    private static void FillRow(int[,] grid, Dictionary<int, List<int>> connections, int y)
    {
        var side = grid.GetLength(0);
        if (y == 0)
        {
            var next = connections.First(kvp => kvp.Value.Count == 2).Key;
            grid[y, 0] = next;

            for (var x = 1; x < side; x++)
            {
                next = connections[next].First(n => connections[n].Count is 2 or 3 && (x == 1 || n != grid[y, x - 2]));
                grid[y, x] = next;
            }
        }
        else
        {
            var next = connections[grid[y - 1, 0]].First(n => n != grid[y - 1, 1] && (y == 1 || n != grid[y - 2, 0]));
            grid[y, 0] = next;

            for (var x = 1; x < side; x++)
            {
                next = connections[next].First(n => n != grid[y - 1, x - 1] && connections[n].Contains(grid[y - 1, x]));
                grid[y, x] = next;
            }
        }
    }

    private static void ShowGrid(int[,] grid)
    {
        var side = grid.GetLength(0);
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                Console.Write(grid[y, x]);
            }
            Console.WriteLine();
        }
    }

    private static Dictionary<int, List<int>> ParseConnections(string[] lines)
    {
        var connections = new Dictionary<int, List<int>>();
        foreach (var line in lines)
        {
            var parts = line.Split('-', ',');
            var from = int.Parse(parts[0]);
            var to = parts[1..].Select(int.Parse).ToList();

            if (!connections.ContainsKey(from))
                connections[from] = new List<int>();

            foreach (var n in to)
            {
                if (!connections.ContainsKey(n))
                    connections[n] = new List<int>();

                if (!connections[from].Contains(n))
                {
                    connections[from].Add(n);
                    connections[n].Add(from);
                }
            }
        }

        return connections;
    }
}
