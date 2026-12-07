namespace AdventOfCode.Y2023Tests;

public class Day13Tests
{
	private readonly string input = @"#.##..##.
..#.##.#.
##......#
##......#
..#.##.#.
..##..##.
#.#.##.#.

#...##..#
#....#..#
..##..###
#####.##.
#####.##.
..##..###
#....#..#";

	[Fact]
	public void Part1()
	{
		var day = new Day13(input);

		var answer = day.Part1();

		Assert.Equal("405", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day13(input);

		var answer = day.Part2();

		Assert.Equal("400", answer);
	}
}
