namespace AdventOfCode.Y2021Tests;

public class Day06Tests
{
	private readonly string input = @"3,4,3,1,2";

	[Fact]
	public void Part1SouldMatchExampleCount()
	{
		var day = new Day06(input);

		var answer = day.Part1();

		Assert.Equal("5934", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCount()
	{
		var day = new Day06(input);

		var answer = day.Part2();

		Assert.Equal("26984457539", answer);
	}
}
