namespace AdventOfCode.Y2023Tests;

public class Day11Tests
{
	private readonly string input = @"...#......
.......#..
#.........
..........
......#...
.#........
.........#
..........
.......#..
#...#.....";

	[Fact]
	public void Part1()
	{
		var day = new Day11(input);

		var answer = day.Part1();

		Assert.Equal("374", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day11(input);

		var answer = day.Part2();

		//factor 2= 374
		//factor 10 = 1030
		//factor  100 = 8410
		Assert.Equal("8410", answer);
	}
}
