namespace AdventOfCode.Y2024Tests;

public class Day04Tests
{
	private readonly string input = @"MMMSXXMASM
MSAMXMSMSA
AMXSXMAAMM
MSAMASMSMX
XMASAMXAMM
XXAMMXXAMA
SMSMSASXSS
SAXAMASAAA
MAMMMXMMMM
MXMXAXMASX";

	[Fact]
	public void Part1()
	{
		var day = new Day04(input);

		var answer = day.Part1();

		Assert.Equal("18", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day04(input);

		var answer = day.Part2();

		Assert.Equal("9", answer);
	}
}
