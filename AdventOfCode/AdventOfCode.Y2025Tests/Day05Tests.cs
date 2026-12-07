namespace AdventOfCode.Y2025Tests;

public class Day05Tests
{
	private readonly string input = @"3-5
10-14
16-20
12-18

1
5
8
11
17
32";

	[Fact]
	public void Part1()
	{
		var day = new Day05(input);

		var answer = day.Part1();

		Assert.Equal("3", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day05(input);

		var answer = day.Part2();

		Assert.Equal("14", answer);
	}
}
