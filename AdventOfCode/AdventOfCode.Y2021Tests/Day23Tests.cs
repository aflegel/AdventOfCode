namespace AdventOfCode.Y2021Tests;

public class Day23Tests
{
	private readonly string input = @"#############
#...........#
###B#C#B#D###
  #A#D#C#A#
  #########";

	[Fact]
	public void Part1SouldMatchExampleCount()
	{
		var day = new Day23(input);

		var answer = day.Part1();

		Assert.Equal("12521", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCount()
	{
		var day = new Day23(input);

		var answer = day.Part2();

		Assert.Equal("44169", answer);
	}
}
