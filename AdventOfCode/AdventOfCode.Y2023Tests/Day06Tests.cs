namespace AdventOfCode.Y2023Tests;

public class Day06Tests
{
	private readonly string input = @"Time:      7  15   30
Distance:  9  40  200";

	[Fact]
	public void Part1()
	{
		var day = new Day06(input);

		var answer = day.Part1();

		Assert.Equal("288", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day06(input);

		var answer = day.Part2();

		Assert.Equal("71503", answer);
	}
}
