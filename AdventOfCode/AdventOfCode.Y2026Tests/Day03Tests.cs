using FluentAssertions;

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
	public void Part1ShouldMatchExampleCount(string input, string expected)
	{
		var day = new Day03(input);

		var answer = day.Part1();

		answer.Should().Be(expected);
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
	public void Part2ShouldMatchExampleCount(string input, string expected)
	{
		var day = new Day03(input);

		var answer = day.Part2();

		answer.Should().Be(expected);
	}
}
