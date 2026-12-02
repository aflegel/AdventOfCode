using AdventOfCode.Y2022;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2022Tests;

public class Day05Tests
{
	private readonly string input = "    [D]    \n[N] [C]    \n[Z] [M] [P]\n 1   2   3\n\nmove 1 from 2 to 1\nmove 3 from 1 to 3\nmove 2 from 2 to 1\nmove 1 from 1 to 2";

	[Fact]
	public void Part1ShouldMatchExampleCount()
	{
		var day = new Day05(input);

		var answer = day.Part1();

		answer.Should().Be("CMZ");
	}

	[Fact]
	public void Part2ShouldMatchExampleCount()
	{
		var day = new Day05(input);

		var answer = day.Part2();

		answer.Should().Be("MCD");
	}
}
