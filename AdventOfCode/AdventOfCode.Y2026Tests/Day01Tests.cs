using AdventOfCode.Y2026;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2026Tests;

public class Day01Tests
{
	private readonly string input = @"";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day01(input);

		var answer = day.Part1();

		answer.Should().Be("");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day01(input);

		var answer = day.Part2();

		answer.Should().Be("");
	}
}
