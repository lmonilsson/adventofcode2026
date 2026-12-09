namespace Day04
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Part1();
			Part2();
		}
		private static void Part1()
		{
			var barcodes = File.ReadAllLines("input.txt");
			var result = barcodes.Select(GetMinimumInstructions).Sum();
			Console.WriteLine($"Part 1: {result}");
		}

		private static void Part2()
		{
			var barcode = string.Join("", File.ReadAllLines("input.txt"));
			var barcodes = new[] { barcode };
			var result = barcodes.Select(GetMinimumInstructions).Sum();
			Console.WriteLine($"Part 2: {result}");
		}

		private static int GetMinimumInstructions(string barcode)
		{
			var colorCounts = barcode.GroupBy(c => c).Select(g => new ColorCount(g.Key, g.Count())).ToList();
			var minInstrsLen = colorCounts.Count(c => c.Color != '?');
			for (int instrsLen = minInstrsLen; instrsLen <= barcode.Length; instrsLen++)
			{
				if (CanBeSolvedWithInstructionLength(barcode, instrsLen, colorCounts))
					return instrsLen;
			}

			throw new Exception($"Failed to solve {barcode}");
		}

		private static bool CanBeSolvedWithInstructionLength(string barcode, int len, List<ColorCount> colorCounts)
		{
			if (barcode.All(c => c == '?'))
				return len > 0;

			var instrs = new char[len];
			return BruteforceInstructions(barcode, instrs, colorCounts, 0);
		}

		private static bool BruteforceInstructions(string barcode, char[] instrs, List<ColorCount> colorCounts, int nextInstr)
		{
			for (int i = 0; i < colorCounts.Count; i++)
			{
				if (colorCounts[i].Count > 0)
				{
					var col = colorCounts[i].Color;
					instrs[nextInstr] = col;
					colorCounts[i].Count -= 1;

					if (TestInstructions(barcode, instrs, nextInstr + 1))
					{
						if (nextInstr < instrs.Length - 1)
						{
							if (BruteforceInstructions(barcode, instrs, colorCounts, nextInstr + 1))
								return true;
						}
						else
						{
							if (TestInstructions(barcode, instrs, instrs.Length))
								return true;
						}
					}

					colorCounts[i].Count += 1;

				}
			}

			return false;
		}

		private static bool TestInstructions(string barcode, char[] instrs, int filled)
		{
			for (var i = 0; i < barcode.Length; i++)
			{
				if (i % instrs.Length < filled &&
					barcode[i] != '?' &&
					barcode[i] != instrs[i % instrs.Length])
				{
					return false;
				}
			}

			return true;
		}

		private class ColorCount
		{
			public ColorCount(char color, int count)
			{
				Color = color;
				Count = count;
			}

			public char Color { get; set; }
			public int Count { get; set; }
		}
	}
}
