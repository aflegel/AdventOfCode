using AdventOfCode.Y2022;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2022Tests;

public class Day04Tests
{
	private readonly string input = @"2-4,6-8
2-3,4-5
5-7,7-9
2-8,3-7
6-6,4-6
2-6,4-8";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day04(input);

		var answer = day.Part1();

		answer.Should().Be("2");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day04(input);

		var answer = day.Part2();

		answer.Should().Be("4");
	}
}
