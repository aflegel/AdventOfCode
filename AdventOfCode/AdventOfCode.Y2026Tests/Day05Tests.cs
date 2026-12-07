namespace AdventOfCode.Y2026Tests;

public class Day05Tests
{
	private readonly string input = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

	[Fact]
	public void Part1()
	{
		var day = new Day05(input);

		var answer = day.Part1();

		Assert.Equal("4268", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day05(input);

		var answer = day.Part2();

		Assert.Equal("35332647", answer);
	}
}
