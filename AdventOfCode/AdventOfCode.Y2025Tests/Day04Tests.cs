namespace AdventOfCode.Y2025Tests;

public class Day04Tests
{
	private readonly string input = @"..@@.@@@@.
@@@.@.@.@@
@@@@@.@.@@
@.@@@@..@.
@@.@@@@.@@
.@@@@@@@.@
.@.@.@.@@@
@.@@@.@@@@
.@@@@@@@@.
@.@.@@@.@.";

	[Fact]
	public void Part1()
	{
		var day = new Day04(input);

		var answer = day.Part1();

		Assert.Equal("13", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day04(input);

		var answer = day.Part2();

		Assert.Equal("43", answer);
	}
}
