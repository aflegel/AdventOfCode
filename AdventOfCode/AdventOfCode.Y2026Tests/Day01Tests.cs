namespace AdventOfCode.Y2026Tests;

public class Day01Tests
{
	private readonly string input = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";

	[Fact]
	public void Part1()
	{
		var day = new Day01(input);

		var answer = day.Part1();

		Assert.Equal("186276", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day01(input);

		var answer = day.Part2();

		Assert.Equal("193050", answer);
	}
}
