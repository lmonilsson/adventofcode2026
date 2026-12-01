var ids = File.ReadAllLines("input.txt").Select(int.Parse).ToList();

var mostCommonIds = ids
    .GroupBy(id => id)
    .Select(g => (Id: g.Key, Count: g.Count()))
    .OrderByDescending(p => p.Count)
    .Select(p => p.Id)
    .Take(3).ToList();

var part1Result = mostCommonIds.Aggregate(1, (id, acc) => id * acc);
Console.WriteLine($"Part 1: {part1Result}");

var leastCommonIds = ids
    .GroupBy(id => id)
    .Select(g => (Id: g.Key, Count: g.Count()))
    .OrderBy(p => p.Count)
    .Select(p => p.Id)
    .Take(3).ToList();

var part2Result = leastCommonIds.Aggregate(1, (id, acc) => id * acc);
Console.WriteLine($"Part 2: {part2Result}");
