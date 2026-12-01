using AdventOfCode.Core;

namespace AdventOfCode.Y2026;

public class Day01(string input) : IAdventDay
{
	private int[] InputInstructions { get; } = [.. input.Split('\n').Select(s => int.Parse(s))];

	public string Part1()
	{
		var map = new Dictionary<int, long>();
		foreach (var instruction in InputInstructions)
		{
			if (!map.ContainsKey(instruction))
				map.Add(instruction, 0);
			map[instruction]++;
		}

		var product = map.OrderByDescending(kv => kv.Value).Take(3).Select(s => s.Key).Aggregate(1, (acc, val) => acc * val);

		return product.ToString();
	}
	public string Part2()
	{
		var map = new Dictionary<int, long>();
		foreach (var instruction in InputInstructions)
		{
			if (!map.ContainsKey(instruction))
				map.Add(instruction, 0);
			map[instruction]++;
		}

		var product = map.OrderBy(kv => kv.Value).Take(3).Select(s => s.Key).Aggregate(1, (acc, val) => acc * val);

		return product.ToString();
	}
}
