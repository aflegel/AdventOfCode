namespace AdventOfCode.Y2023Tests;

public class Day16Tests
{
	private readonly string input = @".|...\....
|.-.\.....
.....|-...
........|.
..........
.........\
..../.\\..
.-.-/..|..
.|....-|.\
..//.|....";

	[Fact]
	public void Part1()
	{
		var day = new Day16(input);

		var answer = day.Part1();

		Assert.Equal("46", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day16(input);

		var answer = day.Part2();

		Assert.Equal("51", answer);
	}
}
