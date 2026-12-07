namespace AdventOfCode.Y2022Tests;

public class Day04Tests
{
	private readonly string input = @"2-4,6-8
2-3,4-5
5-7,7-9
2-8,3-7
6-6,4-6
2-6,4-8";

	[Fact]
	public void Part1()
	{
		var day = new Day04(input);

		var answer = day.Part1();

		Assert.Equal("2", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day04(input);

		var answer = day.Part2();

		Assert.Equal("4", answer);
	}
}
