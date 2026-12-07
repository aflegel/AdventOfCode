namespace AdventOfCode.Y2023Tests;

public class Day08Tests
{
	private readonly string input = @"LLR

AAA = (BBB, BBB)
BBB = (AAA, ZZZ)
ZZZ = (ZZZ, ZZZ)";

	[Fact]
	public void Part1()
	{
		var day = new Day08(input);

		var answer = day.Part1();

		Assert.Equal("6", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day08(input);

		var answer = day.Part2();

		Assert.Equal("6", answer);
	}
}
