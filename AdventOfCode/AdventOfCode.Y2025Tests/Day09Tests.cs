using AdventOfCode.Y2025;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2025Tests;

public class Day09Tests
{
	private readonly string input = @"7,1
11,1
11,7
9,7
9,5
2,5
2,3
7,3";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day09(input);

		var answer = day.Part1();

		answer.Should().Be("50");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day09(input);
		day.Invoking(day => day.Part2()).Should().Throw<NotImplementedException>();

		//		var answer = day.Part2();

		//		answer.Should().Be("24");
	}
}
