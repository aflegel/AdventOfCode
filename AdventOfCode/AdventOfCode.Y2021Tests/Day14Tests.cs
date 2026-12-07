namespace AdventOfCode.Y2021Tests;

public class Day14Tests
{
	private readonly string input = @"NNCB

CH -> B
HH -> N
CB -> H
NH -> C
HB -> C
HC -> B
HN -> C
NN -> C
BH -> H
NC -> B
NB -> B
BN -> B
BB -> N
BC -> B
CC -> N
CN -> C";

	[Fact]
	public void Part1SouldMatchExampleCount()
	{
		var day = new Day14(input);

		var answer = day.Part1();

		Assert.Equal("1588", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCount()
	{
		var day = new Day14(input);

		var answer = day.Part2();

		Assert.Equal("2188189693529", answer);
	}
}
