namespace AdventOfCode.Y2021Tests;

public class Day10Tests
{
	private readonly string input = @"[({(<(())[]>[[{[]{<()<>>
[(()[<>])]({[<{<<[]>>(
{([(<{}[<>[]}>{[]{[(<()>
(((({<>}<{<{<>}{[]{[]{}
[[<[([]))<([[{}[[()]]]
[{[{({}]{}}([{[{{{}}([]
{<[[]]>}<{[{[{[]{()[[[]
[<(<(<(<{}))><([]([]()
<{([([[(<>()){}]>(<<{{
<{([{{}}[<[[[<>{}]]]>[]]";

	[Fact]
	public void Part1SouldMatchExampleCount()
	{
		var day = new Day10(input);

		var answer = day.Part1();

		Assert.Equal("26397", answer);
	}

	[Fact]
	public void Part2SouldMatchExampleCount()
	{
		var day = new Day10(input);

		var answer = day.Part2();

		Assert.Equal("288957", answer);
	}
}
