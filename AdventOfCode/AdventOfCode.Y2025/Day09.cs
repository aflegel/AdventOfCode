using AdventOfCode.Core;
using AdventOfCode.Map;

namespace AdventOfCode.Y2025;

public class Day09(string input) : IAdventDay
{
	private List<Position2D> InputMap { get; } = [.. input.Split("\n").Select(Position2D.FromString)];

	public string Part1()
	{
		var robin = InputMap.SelectMany(s => InputMap, (a, b) => a - b);

		return robin.Max(m => ((long)Math.Abs(m.X) + 1) * (long)(Math.Abs(m.Y) + 1)).ToString();
	}

	public string Part2()
	{
		throw new NotImplementedException();
		return "";
	}
}
