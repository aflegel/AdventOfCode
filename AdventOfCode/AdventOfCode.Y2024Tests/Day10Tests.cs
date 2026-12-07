namespace AdventOfCode.Y2024Tests;

public class Day10Tests
{
	private readonly string input = @"89010123
78121874
87430965
96549874
45678903
32019012
01329801
10456732";

	[Fact]
	public void Part1()
	{
		var day = new Day10(input);

		var answer = day.Part1();

		Assert.Equal("36", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day10(input);

		var answer = day.Part2();

		Assert.Equal("81", answer);
	}
}
