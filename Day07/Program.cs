namespace Day07;

internal static class Program
{
    internal static void Main(string[] args)
    {
        // A is at 10606,13707
        // B is +17,-161 from A
        // C is -91,+60 from D
        // E is at 10379,13888
        // G is +0,-0 from H
        // SHOVEL is between F and C
        // F is at 9960,13817
        // D is between E and B
        Part1();
        Part2();
    }

    private static void Part1()
    {
        var instructions = File.ReadAllLines("input.txt").Select(Instruction.Parse).ToList();
        var relevantLocations = FindRelevantLocations(instructions, "SHOVEL");
        var relevantInstructions = relevantLocations.ToDictionary(n => n, n => instructions.First(i => i.Name == n));
        var shovelPos = FindPosition("SHOVEL", relevantInstructions);
        Console.WriteLine($"Part 1: {shovelPos.Y},{shovelPos.X}");
    }

    private static void Part2()
    {
        var instructions = File.ReadAllLines("input.txt").Select(Instruction.Parse).ToList();

        var inverseRelative = instructions.OfType<RelativePosition>()
            .Select(i => new RelativePosition(i.Reference, i.Name, new Pos2D(-i.RelativePos.Y, -i.RelativePos.X))).ToList();
        instructions.AddRange(inverseRelative);

        var inverseBetween = instructions.OfType<BetweenPosition>()
            .SelectMany(i => new[]
            {
                new InverseBetweenPosition(i.Reference1, i.Name, i.Reference2),
                new InverseBetweenPosition(i.Reference2, i.Name, i.Reference1)
            }).ToList();
        instructions.AddRange(inverseBetween);

        var locations = CalculateLocations(instructions);

        var perPosition = locations.GroupBy(kvp => kvp.Value);
        foreach (var s in perPosition.Where(g => g.Count() > 1))
        {
            Console.WriteLine($"Duplicates at {s.Key}:, {string.Join(", ", s.Select(kvp => kvp.Key))}");
        }
        // DisplayMap(locations);
        // WriteMapToFile(locations);
        var barrel = FindTheBigX(locations);
        // var barrel = locations["X"];
        Console.WriteLine($"Part 2: {barrel.Y},{barrel.X}");
    }

    private static Pos2D FindTheBigX(Dictionary<string, Pos2D> locations)
    {
        var allPositions = locations.Values.Distinct().ToHashSet();
        var minY = allPositions.Min(p => p.Y);
        var maxY = allPositions.Max(p => p.Y);
        var minX = allPositions.Min(p => p.X);
        var maxX = allPositions.Max(p => p.X);

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x < maxX; x++)
            {
                var p = new Pos2D(y, x);
                var ul = p.Move(-1, -1);
                var u = p.Move(-1, 0);
                var ur = p.Move(-1, 1);
                var l = p.Move(0, -1);
                var r = p.Move(0, 1);
                var dl = p.Move(1, -1);
                var d = p.Move(1, 0);
                var dr = p.Move(1, 1);
                if (allPositions.Contains(ul) && !allPositions.Contains(u) && allPositions.Contains(ur) &&
                    !allPositions.Contains(l) && allPositions.Contains(p) && !allPositions.Contains(r) &&
                    allPositions.Contains(dl) && !allPositions.Contains(d) && allPositions.Contains(dr))
                {
                    Console.WriteLine($"X found at {y},{x}");
                }
            }
        }

        return new Pos2D(0, 0);
    }

    private static void WriteMapToFile(Dictionary<string, Pos2D> locations)
    {
        using var sw = new StreamWriter("map.txt");
        var minY = locations.Values.Min(p => p.Y);
        var maxY = locations.Values.Max(p => p.Y);
        var dy = maxY - minY;
        var minX = locations.Values.Min(p => p.X);
        var maxX = locations.Values.Max(p => p.X);
        var dx = maxX - minX;
        var allPositions = locations.Values.Distinct().ToHashSet();

        for (int y = 0; y < dy; y++)
        {
            for (int x = 0; x < dx; x++)
            {
                sw.Write(allPositions.Contains(new Pos2D(y + minY, x + minX)) ? "X" : " ");
            }
            sw.WriteLine();
        }
    }

    private static void DisplayMap(Dictionary<string, Pos2D> locations)
    {
        var minY = locations.Values.Min(p => p.Y);
        var maxY = locations.Values.Max(p => p.Y);
        var dy = maxY - minY;
        var minX = locations.Values.Min(p => p.X);
        var maxX = locations.Values.Max(p => p.X);
        var dx = maxX - minX;
        var allPositions = locations.Values.Distinct().ToHashSet();

        for (int y = 0; y < dy; y++)
        {
            for (int x = 0; x < dx; x++)
            {
                Console.Write(allPositions.Contains(new Pos2D(y + minY, x + minX)) ? "X" : " ");
            }
            Console.WriteLine();
        }
    }

    private static Dictionary<string, Pos2D> CalculateLocations(List<Instruction> instructions)
    {
        var remainingInstructions = instructions.ToList();
        var locations = new Dictionary<string, Pos2D>();

        foreach (var instr in remainingInstructions.OfType<AbsolutePosition>())
            locations[instr.Name] = instr.Pos;

        while (remainingInstructions.RemoveAll(i => locations.ContainsKey(i.Name)) > 0)
        {
            foreach (var instr in remainingInstructions)
            {
                switch (instr)
                {
                    case RelativePosition relativePosition:
                    {
                        if (locations.TryGetValue(relativePosition.Reference, out var p))
                        {
                            if (locations.TryGetValue(instr.Name, out var old) && old != p.Move(relativePosition.RelativePos))
                                throw new Exception($"Changing location for {instr.Name}");
                            locations[instr.Name] = p.Move(relativePosition.RelativePos);
                        }
                        break;
                    }

                    case BetweenPosition betweenPosition:
                    {
                        if (locations.TryGetValue(betweenPosition.Reference1, out var p1) &&
                            locations.TryGetValue(betweenPosition.Reference2, out var p2))
                        {
                            var maxY = Math.Max(p1.Y, p2.Y);
                            var minY = Math.Min(p1.Y, p2.Y);
                            var y = maxY - (maxY - minY) / 2;
                            var maxX = Math.Max(p1.X, p2.X);
                            var minX = Math.Min(p1.X, p2.X);
                            var x = maxX - (maxX - minX) / 2;
                            if (locations.TryGetValue(instr.Name, out var old) && old != new Pos2D(y, x))
                                throw new Exception($"Changing location for {instr.Name}");
                            locations[instr.Name] = new Pos2D(y, x);
                        }
                        break;
                    }

                    case InverseBetweenPosition inverseBetweenPosition:
                    {
                        if (locations.TryGetValue(inverseBetweenPosition.MidReference, out var mp) &&
                            locations.TryGetValue(inverseBetweenPosition.FurtherReference, out var fp))
                        {
                            var y = mp.Y - (fp.Y - mp.Y);
                            var x = mp.X - (fp.X - mp.X);
                            if (locations.TryGetValue(instr.Name, out var old) && old != new Pos2D(y, x))
                                throw new Exception($"Changing location for {instr.Name}");
                            locations[instr.Name] = new Pos2D(y, x);
                        }
                        break;
                    }
                }
            }
        }

        return locations;
    }

    private static List<string> FindRelevantLocations(List<Instruction> instructions, string target)
    {
        var relevantLocations = new List<string>() { target };
        var search = new List<string> { target };
        while (search.Any())
        {
            var name = search.Last();
            search.RemoveAt(search.Count - 1);

            foreach (var instr in instructions.Where(i => i.Name == name))
            {
                switch (instr)
                {
                    case AbsolutePosition:
                        break;

                    case RelativePosition relativePosition:
                    {
                        if (!relevantLocations.Contains(relativePosition.Reference))
                        {
                            relevantLocations.Add(relativePosition.Reference);
                            search.Add(relativePosition.Reference);
                        }

                        break;
                    }

                    case BetweenPosition betweenPosition:
                    {
                        if (!relevantLocations.Contains(betweenPosition.Reference1))
                        {
                            relevantLocations.Add(betweenPosition.Reference1);
                            search.Add(betweenPosition.Reference1);
                        }

                        if (!relevantLocations.Contains(betweenPosition.Reference2))
                        {
                            relevantLocations.Add(betweenPosition.Reference2);
                            search.Add(betweenPosition.Reference2);
                        }

                        break;
                    }
                }
            }
        }

        return relevantLocations;
    }

    private static (int Y, int X) FindPosition(string name, Dictionary<string, Instruction> instructions)
    {
        var instr = instructions[name];
        switch (instr)
        {
            case AbsolutePosition absolutePosition:
                return (absolutePosition.Pos.Y, absolutePosition.Pos.X);

            case RelativePosition relativePosition:
                var relativeTo = FindPosition(relativePosition.Reference, instructions);
                return (relativeTo.Y + relativePosition.RelativePos.Y, relativeTo.X + relativePosition.RelativePos.X);

            case BetweenPosition betweenPosition:
                var ref1Coords = FindPosition(betweenPosition.Reference1, instructions);
                var ref2Coords = FindPosition(betweenPosition.Reference2, instructions);
                var maxY = Math.Max(ref1Coords.Y, ref2Coords.Y);
                var minY = Math.Min(ref1Coords.Y, ref2Coords.Y);
                var y = maxY - (maxY - minY) / 2;
                var maxX = Math.Max(ref1Coords.X, ref2Coords.X);
                var minX = Math.Min(ref1Coords.X, ref2Coords.X);
                var x = maxX - (maxX - minX) / 2;
                return (y, x);

            default:
                throw new Exception($"Unhandled instruction type {instr.GetType().Name}");
        }
    }

    private abstract record Instruction
    {
        public abstract string Name { get; init; }

        public static Instruction Parse(string line)
        {
            var sp = line.Split();
            var name = sp[0];
            if (line.Contains(" at "))
            {
                // A is at 10606,13707
                var coords = sp[^1].Split(',').Select(int.Parse).ToList();
                return new AbsolutePosition(name, new Pos2D(coords[0], coords[1]));
            }
            else if (line.Contains(" from "))
            {
                // B is +17,-161 from A
                var reference = sp[^1];
                var coords = sp[2].Split(',').Select(int.Parse).ToList();
                return new RelativePosition(name, reference, new Pos2D(coords[0], coords[1]));
            }
            else if (line.Contains(" between "))
            {
                // D is between E and B
                var reference1 = sp[^3];
                var reference2 = sp[^1];
                return new BetweenPosition(name, reference1, reference2);
            }
            else
            {
                throw new Exception($"Failed to parse {line}");
            }
        }
    }

    private record AbsolutePosition(string Name, Pos2D Pos) : Instruction;
    private record RelativePosition(string Name, string Reference, Pos2D RelativePos) : Instruction;
    private record BetweenPosition(string Name, string Reference1, string Reference2) : Instruction;
    private record InverseBetweenPosition(string Name, string MidReference, string FurtherReference) : Instruction;

    private record Pos2D(int Y, int X)
    {
        public Pos2D Move(int dy, int dx)
        {
            return new Pos2D(Y + dy, X + dx);
        }

        public Pos2D Move(Pos2D d)
        {
            return new Pos2D(Y + d.Y, X + d.X);
        }
    }
}
