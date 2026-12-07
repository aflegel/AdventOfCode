namespace AdventOfCode.Y2024Tests;

public class Day25Tests
{
	private readonly string input = @"#####
.####
.####
.####
.#.#.
.#...
.....

#####
##.##
.#.##
...##
...#.
...#.
.....

.....
#....
#....
#...#
#.#.#
#.###
#####

.....
.....
#.#..
###..
###.#
###.#
#####

.....
.....
.....
#....
#.#..
#.#.#
#####";

	[Fact]
	public void Part1()
	{
		var day = new Day25(input);

		var answer = day.Part1();

		Assert.Equal("3", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day25(input);

		var answer = day.Part2();

		Assert.Equal("", answer);//no part 2
	}
}
