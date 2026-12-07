namespace AdventOfCode.Y2023Tests;

public class Day09Tests
{
	private readonly string input = @"0 3 6 9 12 15
1 3 6 10 15 21
10 13 16 21 30 45";

	[Fact]
	public void Part1()
	{
		var day = new Day09(input);

		var answer = day.Part1();

		Assert.Equal("114", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day09(input);

		var answer = day.Part2();

		Assert.Equal("2", answer);
	}
}
