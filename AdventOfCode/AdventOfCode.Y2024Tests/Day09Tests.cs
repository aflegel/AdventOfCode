namespace AdventOfCode.Y2024Tests;

public class Day09Tests
{
	private readonly string input = @"2333133121414131402";

	[Fact]
	public void Part1()
	{
		var day = new Day09(input);

		var answer = day.Part1();

		Assert.Equal("1928", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day09(input);

		var answer = day.Part2();

		Assert.Equal("2858", answer);
	}
}
