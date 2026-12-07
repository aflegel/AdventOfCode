namespace AdventOfCode.Y2026Tests;

public class Day03Tests
{
	[Theory]
	[InlineData(@"#.###
.##.#
##.##
.#.#.
.##.#", "1")]
	[InlineData(@".##..
.##.#
.....
#.##.
..##.", "2")]
	[InlineData(@"#.#.#
.....
#.#.#
.....
#.#.#", "5")]
	public void Part1(string input, string expected)
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal(expected, answer);
	}

	[Theory]
	[InlineData(@"....#..
.......
#......
.......
......#
.......
..#....", "1")]
	[InlineData(@"#.###
.##.#
##.##
.#.#.
.##.#", "5")]
	[InlineData(@"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#", "6")]
	[InlineData(@"#######
#######
#######
#######
#######
#######
#######", "196")]
	public void Part2(string input, string expected)
	{
		var day = new Day03(input);

		var answer = day.Part2();

		Assert.Equal(expected, answer);
	}
}
