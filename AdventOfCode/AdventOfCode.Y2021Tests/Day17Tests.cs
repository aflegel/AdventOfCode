namespace AdventOfCode.Y2021Tests;

public class Day17Tests
{
	private readonly string input = @"target area: x=20..30, y=-10..-5";

	[Fact]
	public void Part1SouldMatchExampleCountA()
	{
		var day = new Day17(input);

		var answer = day.Part1();

		Assert.Equal("45", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCountH()
	{
		var day = new Day17(input);

		var answer = day.Part2();

		Assert.Equal("112", answer);
	}
}
