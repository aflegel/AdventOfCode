namespace AdventOfCode.Y2022Tests;

public class Day01Tests
{
	private readonly string input = @"1000
2000
3000

4000

5000
6000

7000
8000
9000

10000";

	[Fact]
	public void Part1()
	{
		var day = new Day01(input);

		var answer = day.Part1();

		Assert.Equal("24000", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day01(input);

		var answer = day.Part2();

		Assert.Equal("45000", answer);
	}
}
