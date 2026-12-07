namespace AdventOfCode.Y2024Tests;

public class Day20Tests
{
	private readonly string input = @"###############
#...#...#.....#
#.#.#.#.#.###.#
#S#...#.#.#...#
#######.#.#.###
#######.#.#...#
#######.#.###.#
###..E#...#...#
###.#######.###
#...###...#...#
#.#####.#.###.#
#.#...#.#.#...#
#.#.#.#.#.#.###
#...#...#...###
###############";

	[Fact]
	public void Part1()
	{
		var day = new Day20(input);

		var answer = day.Part1();

		Assert.Equal("0", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day20(input);

		var answer = day.Part2();

		Assert.Equal("0", answer);
	}
}
