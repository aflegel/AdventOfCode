namespace AdventOfCode.Y2022Tests;

public class Day02Tests
{
	private readonly string input = @"A Y
B X
C Z";

	[Fact]
	public void Part1()
	{
		var day = new Day02(input);

		var answer = day.Part1();

		Assert.Equal("15", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day02(input);

		var answer = day.Part2();

		Assert.Equal("12", answer);
	}
}
