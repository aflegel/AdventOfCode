using FluentAssertions;

namespace AdventOfCode.Y2026Tests;

public class Day05Tests
{
	private readonly string input = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day05(input);

		var answer = day.Part1();

		answer.Should().Be("4268");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day05(input);

		var answer = day.Part2();

		answer.Should().Be("35332647");
	}
}
