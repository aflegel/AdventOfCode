namespace AdventOfCode.Y2023Tests;

public class Day15Tests
{
	private readonly string input = @"rn=1,cm-,qp=3,cm=2,qp-,pc=4,ot=9,ab=5,pc-,pc=6,ot=7";

	[Fact]
	public void Part1()
	{
		var day = new Day15(input);

		var answer = day.Part1();

		Assert.Equal("1320", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day15(input);

		var answer = day.Part2();

		Assert.Equal("145", answer);
	}
}
