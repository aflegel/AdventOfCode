namespace AdventOfCode.Y2025Tests;

public class Day03Tests
{
	private readonly string input = @"987654321111111
811111111111119
234234234234278
818181911112111";

	[Fact]
	public void Part1()
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal("357", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day03(input);

		var answer = day.Part2();

		Assert.Equal("3121910778619", answer);
	}
}
