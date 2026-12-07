namespace AdventOfCode.Y2025Tests;

public class Day09Tests
{
	private readonly string input = @"7,1
11,1
11,7
9,7
9,5
2,5
2,3
7,3";

	[Fact]
	public void Part1()
	{
		var day = new Day09(input);

		var answer = day.Part1();

		Assert.Equal("50", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day09(input);
		Assert.Throws<NotImplementedException>(day.Part2);
		//		var answer = day.Part2();

		//		Assert.Equal(answer, "24");
	}
}
