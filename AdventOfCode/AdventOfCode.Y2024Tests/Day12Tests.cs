namespace AdventOfCode.Y2024Tests;

public class Day12Tests
{
	private readonly string input = @"RRRRIICCFF
RRRRIICCCF
VVRRRCCFFF
VVRCCCJFFF
VVVVCJJCFE
VVIVCCJJEE
VVIIICJJEE
MIIIIIJJEE
MIIISIJEEE
MMMISSJEEE";

	[Fact]
	public void Part1()
	{
		var day = new Day12(input);

		var answer = day.Part1();

		Assert.Equal("1930", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day12(input);

		var answer = day.Part2();

		Assert.Equal("1206", answer);
	}
}
