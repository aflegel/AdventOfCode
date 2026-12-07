namespace AdventOfCode.Y2024Tests;

public class Day11Tests
{
	private readonly string input = @"125 17";

	[Fact]
	public void Part1()
	{
		var day = new Day11(input);

		var answer = day.Part1();

		Assert.Equal("55312", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day11(input);

		var answer = day.Part2();

		Assert.Equal("65601038650482", answer);
	}
}
