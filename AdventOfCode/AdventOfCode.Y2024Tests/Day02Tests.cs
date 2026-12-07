namespace AdventOfCode.Y2024Tests;

public class Day02Tests
{
	private readonly string input = @"7 6 4 2 1
1 2 7 8 9
9 7 6 2 1
1 3 2 4 5
8 6 4 4 1
1 3 6 7 9";

	[Fact]
	public void Part1()
	{
		var day = new Day02(input);

		var answer = day.Part1();

		Assert.Equal("2", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day02(input);

		var answer = day.Part2();

		Assert.Equal("4", answer);
	}
}
