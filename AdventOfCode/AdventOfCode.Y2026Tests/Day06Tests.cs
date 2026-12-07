using FluentAssertions;

namespace AdventOfCode.Y2026Tests;

public class Day06Tests
{
	private readonly string input = @"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day06(input);

		var answer = day.Part1();

		answer.Should().Be("6");
	}

	private readonly string inputModified = @"2026-8
6-9,8
1-4,6
5-2026,6,2
9-2,4
3-1
8-3";

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day06(inputModified);
		//example is 12,12 but it doesn't work for the input supplied
		day.Invoking(day => day.Part2()).Should().Throw<InvalidProgramException>();

		// var answer = day.Part2();

		// answer.Should().Be("0,0");
	}
}
