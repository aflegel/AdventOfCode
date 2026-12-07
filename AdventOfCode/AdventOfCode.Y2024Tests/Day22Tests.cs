namespace AdventOfCode.Y2024Tests;

public class Day22Tests
{
	private readonly string input = @"1
10
100
2024";

	private readonly string input2 = @"1
2
3
2024";

	[Fact]
	public void Part1()
	{
		var day = new Day22(input);

		var answer = day.Part1();

		Assert.Equal("37327623", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day22(input2);

		var answer = day.Part2();

		Assert.Equal("23", answer);
	}
}
