using System.Text;

namespace AdventOfCode.Y2026;

public class Day08 : IAdventDay
{
	public Day08(string input)
	{
		var split = input.Split('\n');
		PasswordSeed = split[0][(split[0].LastIndexOf(' ') + 1)..];
		PasswordStart = int.Parse(split[1][split[1].LastIndexOf(' ')..]);
		PasswordLength = int.Parse(split[2][split[2].LastIndexOf(' ')..]);
	}
	private string PasswordSeed { get; }
	private int PasswordStart { get; }
	private int PasswordLength { get; }

	public string Part1() => BuildPassword(PasswordStart);
	public string Part2() => BuildPassword(PasswordStart + 100000000000000);

	private string BuildPassword(long start)
	{
		var sb = new StringBuilder();
		for (var i = start - 1; i < start - 1 + PasswordLength; i++)
		{
			sb.Append(AntiCryptography(i));
		}
		return sb.ToString();
	}

	private char AntiCryptography(long target)
	{
		if (target < PasswordSeed.Length)
			return PasswordSeed.ElementAt((int)target);

		var step = Math.Ceiling((-1 + Math.Sqrt(1 + 8 * (target - PasswordSeed.Length) + 1)) / 2d);
		var offset = target - (PasswordSeed.Length + step * (step - 1) / 2);

		return AntiCryptography((long)Math.Ceiling(2 * (double)(step - 1) - offset - 1));
	}
}
