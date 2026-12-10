namespace AdventOfCode.Y2026Tests;

public class Day08Tests
{
	private readonly string input = @"Seed: abcde
Password start: 60
Password length: 8";

	[Fact]
	public void Part1()
	{
		var day = new Day08(input);

		var answer = day.Part1();

		Assert.Equal("dceacbed", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day08(input);

		var answer = day.Part2();

		Assert.Equal("edebcaac", answer);
	}
}
