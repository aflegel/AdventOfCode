namespace AdventOfCode.Y2024Tests;

public class Day19Tests
{
	private readonly string input = @"r, wr, b, g, bwu, rb, gb, br

brwrr
bggr
gbbr
rrbgbr
ubwu
bwurrg
brgr
bbrgwb";

	[Fact]
	public void Part1()
	{
		var day = new Day19(input);

		var answer = day.Part1();

		Assert.Equal("6", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day19(input);

		var answer = day.Part2();

		Assert.Equal("16", answer);
	}
}
