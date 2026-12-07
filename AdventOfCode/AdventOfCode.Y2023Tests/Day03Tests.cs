namespace AdventOfCode.Y2023Tests;

public class Day03Tests
{
	private readonly string input = @"467..114..
...*......
..35..633.
......#...
617*......
.....+.58.
..592.....
......755.
...$.*....
.664.598..";

	[Fact]
	public void Part1()
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal("4361", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day03(input);

		var answer = day.Part2();

		Assert.Equal("467835", answer);
	}
}
