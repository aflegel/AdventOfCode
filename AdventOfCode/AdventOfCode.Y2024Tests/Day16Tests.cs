namespace AdventOfCode.Y2024Tests;

public class Day16Tests
{
	private const string Input = @"###############
#.......#....E#
#.#.###.#.###.#
#.....#.#...#.#
#.###.#####.#.#
#.#.#.......#.#
#.#.#####.###.#
#...........#.#
###.#.#####.#.#
#...#.....#.#.#
#.#.#.###.#.#.#
#.....#...#.#.#
#.###.#.#.#.#.#
#S..#.....#...#
###############";

	private const string Input2 = @"#################
#...#...#...#..E#
#.#.#.#.#.#.#.#.#
#.#.#.#...#...#.#
#.#.#.#.###.#.#.#
#...#.#.#.....#.#
#.#.#.#.#.#####.#
#.#...#.#.#.....#
#.#.#####.#.###.#
#.#.#.......#...#
#.#.###.#####.###
#.#.#...#.....#.#
#.#.#.#####.###.#
#.#.#.........#.#
#.#.#.#########.#
#S#.............#
#################";

	[Theory]
	[InlineData(Input, "7036")]
	[InlineData(Input2, "11048")]
	public void Part1(string input, string expected)
	{
		var day = new Day16(input);

		var answer = day.Part1();

		Assert.Equal(expected, answer);
	}

	[Theory]
	[InlineData(Input, "45")]
	[InlineData(Input2, "64")]
	public void Part2(string input, string expected)
	{
		var day = new Day16(input);

		var answer = day.Part2();

		Assert.Equal(expected, answer);
	}
}
