using AdventOfCode.Core;

namespace AdventOfCode.Y2026;

public class Day02(string input) : IAdventDay
{
	private string Roygbv { get; } = "roygbv";
	private string Rvbgyo { get; } = "rvbgyo";

	private int RunProgram(string instructions)
	{
		var distance = 0;
		for (var i = 0; i < instructions.Length; i++)
		{
			var next = Roygbv.IndexOf(instructions[i]);
			var current = distance % 6;
			distance += (next, current) switch
			{
				_ when next > current =>  next - current,
				_ when next == current => 6,
				_ => next - current + 6
			};
		}
		return distance;
	}
	public string Part1() => RunProgram(input).ToString();

	public string Part2()
	{
		var adjusted = string.Join("", input.OrderBy(o => Rvbgyo.IndexOf(o)));
		return RunProgram(adjusted).ToString();
	}
}
