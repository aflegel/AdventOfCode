namespace AdventOfCode.Y2023Tests;

public class Day12Tests
{
	private readonly string input = @"???.### 1,1,3
.??..??...?##. 1,1,3
?#?#?#?#?#?#?#? 1,3,1,6
????.#...#... 4,1,1
????.######..#####. 1,6,5
?###???????? 3,2,1";

	[Fact]
	public void Part1()
	{
		var day = new Day12(input);

		var answer = day.Part1();

		Assert.Equal("21", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day12(input);

		var answer = day.Part2();

		Assert.Equal("525152", answer);
	}
}
