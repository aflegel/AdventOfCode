namespace AdventOfCode.Y2024Tests;

public class Day17Tests
{
	private readonly string input = @"Register A: 729
Register B: 0
Register C: 0

Program: 0,1,5,4,3,0";

	[Fact]
	public void Part1()
	{
		var day = new Day17(input);

		var answer = day.Part1();

		Assert.Equal("4,6,3,5,6,3,5,2,1,0", answer);
	}

	private readonly string input2 = @"Register A: 2024
Register B: 0
Register C: 0

Program: 0,3,5,4,3,0";

	[Fact]
	public void Part2()
	{
		var day = new Day17(input2);

		var answer = day.Part2();

		Assert.Equal("117440", answer);
	}
}
