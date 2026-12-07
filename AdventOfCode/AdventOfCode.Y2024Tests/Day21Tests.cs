namespace AdventOfCode.Y2024Tests;

public class Day21Tests
{
	private readonly string input = @"029A
980A
179A
456A
379A";

	[Fact]
	public void Part1()
	{
		var day = new Day21(input);

		var answer = day.Part1();

		Assert.Equal("126384", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day21(input);

		var answer = day.Part2();

		Assert.Equal("154115708116294", answer);
	}
}
