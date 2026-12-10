namespace AdventOfCode.Y2026Tests;

public class Day07Tests
{
	private readonly string input = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

	[Fact]
	public void Part1()
	{
		var day = new Day07(input);

		var answer = day.Part1();

		Assert.Equal("10185,13797", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day07(input);

		var answer = day.Part2();

		Assert.Equal("35332647", answer);
	}
}
