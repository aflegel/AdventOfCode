using AdventOfCode.Core;

namespace AdventOfCode.Y2022;

public class Day04(string input) : IAdventDay
{
	private record Range(int Start, int End);

	List<(Range, Range)> Input { get; } = [.. input.Split("\n").Select(line =>
	{
		var lineParts = line.Split(',');
		return (ParseRange(lineParts[0]), ParseRange(lineParts[1]));
	})];

	private static Range ParseRange(string range)
	{
		var parts = range.Split('-');
		return new Range(int.Parse(parts[0]), int.Parse(parts[1]));
	}

	public string Part1() => Input.Count(pairs => (pairs.Item1.Start <= pairs.Item2.Start && pairs.Item1.End >= pairs.Item2.End)
		|| (pairs.Item2.Start <= pairs.Item1.Start && pairs.Item2.End >= pairs.Item1.End)).ToString();

	public string Part2() => Input.Count(pairs =>
		(pairs.Item1.End >= pairs.Item2.Start && pairs.Item1.End <= pairs.Item2.End)
		|| (pairs.Item2.End >= pairs.Item1.Start && pairs.Item2.End <= pairs.Item1.End)
		|| (pairs.Item1.Start <= pairs.Item2.End && pairs.Item1.Start >= pairs.Item2.Start)
		|| (pairs.Item2.Start <= pairs.Item1.End && pairs.Item2.Start >= pairs.Item1.Start)
		).ToString();
}
