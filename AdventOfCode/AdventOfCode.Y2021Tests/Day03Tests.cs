namespace AdventOfCode.Y2021Tests;

public class Day03Tests
{
	private readonly string input = @"00100
11110
10110
10111
10101
01111
00111
11100
10000
11001
00010
01010";

	[Fact]
	public void Part1SouldMatchExampleCount()
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal("198", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCount()
	{
		var day = new Day03(input);

		var answer = day.Part2();

		Assert.Equal("230", answer);
	}
}
