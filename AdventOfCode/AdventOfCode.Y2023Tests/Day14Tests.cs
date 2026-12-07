namespace AdventOfCode.Y2023Tests;

public class Day14Tests
{
	private readonly string input = @"O....#....
O.OO#....#
.....##...
OO.#O....O
.O.....O#.
O.#..O.#.#
..O..#O..O
.......O..
#....###..
#OO..#....";

	[Fact]
	public void Part1()
	{
		var day = new Day14(input);

		var answer = day.Part1();

		Assert.Equal("136", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day14(input);

		var answer = day.Part2();

		Assert.Equal("64", answer);
	}
}
