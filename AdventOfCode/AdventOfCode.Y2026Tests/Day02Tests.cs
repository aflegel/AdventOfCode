namespace AdventOfCode.Y2026Tests;

public class Day02Tests
{
	[Theory]
	[InlineData("obbvb", "16")]
	[InlineData("roygbv", "11")]
	[InlineData("vbgyor", "30")]
	[InlineData("vvvvvv", "35")]
	public void Part1(string input, string expected)
	{
		var day = new Day02(input);

		var answer = day.Part1();

		Assert.Equal(expected, answer);
	}

	[Theory]
	[InlineData("rybryb", "32")]
	[InlineData("vrvbvg", "33")]
	[InlineData("groovyyoyo", "55")]
	[InlineData("roygbvroygbvroygbv", "103")]
	public void Part2(string input, string expected)
	{
		var day = new Day02(input);

		var answer = day.Part2();

		Assert.Equal(expected, answer);
	}
}
