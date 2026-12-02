using AdventOfCode.Y2026;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Y2026Tests;

public class Day02Tests
{
	private readonly string input = @"obbvb";

	[Theory]
	[InlineData("obbvb","16")]
	[InlineData("roygbv","11")]
	[InlineData("vbgyor","30")]
	[InlineData("vvvvvv","35")]
	public void Part1ShouldMatchExampleCount(string input, string expected)
	{
		var day = new Day02(input);

		var answer = day.Part1();

		answer.Should().Be(expected);
	}

	[Theory]
	[InlineData("rybryb","32")]
	[InlineData("vrvbvg","33")]
	[InlineData("groovyyoyo","55")]
	[InlineData("roygbvroygbvroygbv","103")]
	public void Part2ShouldMatchExampleCount(string input, string expected)
	{
		var day = new Day02(input);

		var answer = day.Part2();

		answer.Should().Be(expected);
	}
}
