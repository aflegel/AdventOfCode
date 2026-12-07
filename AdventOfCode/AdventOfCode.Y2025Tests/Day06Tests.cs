namespace AdventOfCode.Y2025Tests;

public class Day06Tests
{
	private readonly string input = @"123 328  51 64
 45 64  387 23
  6 98  215 314
*   +   *   +  ";

	[Fact]
	public void Part1()
	{
		var day = new Day06(input);

		var answer = day.Part1();

		Assert.Equal("4277556", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day06(input);

		var answer = day.Part2();

		Assert.Equal("3263827", answer);
	}
}
