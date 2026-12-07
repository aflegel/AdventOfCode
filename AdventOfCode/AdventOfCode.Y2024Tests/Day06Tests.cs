namespace AdventOfCode.Y2024Tests;

public class Day06Tests
{
	private readonly string input = @"....#.....
.........#
..........
..#.......
.......#..
..........
.#..^.....
........#.
#.........
......#...";

	[Fact]
	public void Part1()
	{
		var day = new Day06(input);

		var answer = day.Part1();

		Assert.Equal("41", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day06(input);

		var answer = day.Part2();

		Assert.Equal("6", answer);
	}
}
