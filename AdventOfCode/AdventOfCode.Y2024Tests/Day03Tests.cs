namespace AdventOfCode.Y2024Tests;

public class Day03Tests
{
	private readonly string input = @"xmul(2,4)%&mul[3,7]!@^do_not_mul(5,5)+mul(32,64]then(mul(11,8)mul(8,5))";
	private readonly string input2 = @"xmul(2,4)&mul[3,7]!^don't()_mul(5,5)+mul(32,64](mul(11,8)undo()?mul(8,5))";

	[Fact]
	public void Part1()
	{
		var day = new Day03(input);

		var answer = day.Part1();

		Assert.Equal("161", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day03(input2);

		var answer = day.Part2();

		Assert.Equal("48", answer);
	}
}
