namespace AdventOfCode.Y2021Tests;

public class Day21Tests
{
	private readonly string input = @"Player 1 starting position: 4
Player 2 starting position: 8";

	[Fact]
	public void Part1SouldMatchExampleCountB()
	{
		var day = new Day21(input);

		var answer = day.Part1();

		Assert.Equal("739785", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCountH()
	{
		var day = new Day21(input);

		var answer = day.Part2();

		Assert.Equal("444356092776315", answer);
	}
}
