namespace AdventOfCode.Y2022Tests;

public class Day03Tests
{
	private readonly string input = @"vJrwpWtwJgWrhcsFMMfFFhFp
jqHRNqRjqzjGDLGLrsFMfFZSrLrFZsSL
PmmdzqPrVvPwwTWBwg
wMqvLMZHhHMvwLHjbvcjnnSBnvTQFn
ttgJtRGJQctTZtZT
CrZsJsPPZsGzwwsLwLmpwMDw";

	[Fact]
	public void Part1()
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal("157", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day03(input);

		var answer = day.Part2();

		Assert.Equal("70", answer);
	}
}
