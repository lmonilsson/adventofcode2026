namespace Day03
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var map = File.ReadAllLines("input.txt");
			var mapSize = map.Length; // The map is square

			var trees = new HashSet<(int Y, int X)>();
			for (var y = 0; y < mapSize; y++)
			{
				for (var x = 0; x < mapSize; x++)
				{
					if (map[y][x] == '#')
					{
						trees.Add((y, x));
					}
				}
			}

			Part1(mapSize, trees);
			Part2(mapSize, trees);
		}

		private static void Part1(int mapSize, HashSet<(int Y, int X)> trees)
		{
			var totalSquares = 0L;
			for (var y = 0; y < mapSize; y++)
			{
				for (var x = 0; x < mapSize; x++)
				{
					totalSquares += CountSquaresFrom(mapSize, trees, y, x);
				}
			}

			Console.WriteLine($"Part 1: {totalSquares}");
		}

		private static long CountSquaresFrom(int mapSize, HashSet<(int Y, int X)> trees, int y, int x)
		{
			if (!trees.Contains((y, x)))
			{
				return 0;
			}

			var squares = 0L;
			for (var i = 1; i < mapSize - Math.Max(y, x); i++)
			{
				if (trees.Contains((y, x + i)) &&
					trees.Contains((y + i, x)) &&
					trees.Contains((y + i, x + i)))
				{
					squares++;
				}
			}

			return squares;
		}

		private static void Part2(int mapSize, HashSet<(int Y, int X)> trees)
		{
			var totalSquares = 0L;
			for (var y = 0; y < mapSize; y++)
			{
				for (var x = 0; x < mapSize; x++)
				{
					totalSquares += CountRotatedSquaresFrom(mapSize, trees, y, x);
				}
			}

			Console.WriteLine($"Part 2: {totalSquares}");
		}

		private static long CountRotatedSquaresFrom(int mapSize, HashSet<(int Y, int X)> trees, int y, int x)
		{
			var squares = 0L;
			for (var s = 1; s < mapSize - Math.Max(y, x); s++)
			{
				for (int r = 0; r < s; r++)
				{
					if (trees.Contains((y, x + r)) &&
						trees.Contains((y + r, x + s)) &&
						trees.Contains((y + s, x + s - r)) &&
						trees.Contains((y + s - r, x)))
					{
						squares++;
					}
				}
			}

			return squares;
		}
	}
}
