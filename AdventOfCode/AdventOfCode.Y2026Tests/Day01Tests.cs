using AdventOfCode.Y2026;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2026Tests;

public class Day01Tests
{
	private readonly string input = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day01(input);

		var answer = day.Part1();

		answer.Should().Be("186276");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day01(input);

		var answer = day.Part2();

		answer.Should().Be("193050");
	}
}
