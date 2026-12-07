namespace AdventOfCode.Y2021Tests;

public class Day12Tests
{
	private const string Input1 = @"start-A
start-b
A-c
A-b
b-d
A-end
b-end";

	private const string Input2 = @"dc-end
HN-start
start-kj
dc-start
dc-HN
LN-dc
HN-end
kj-sa
kj-HN
kj-dc";

	private const string Input3 = @"fs-end
he-DX
fs-he
start-DX
pj-DX
end-zg
zg-sl
zg-pj
pj-he
RW-he
fs-DX
pj-RW
zg-RW
start-pj
he-WI
zg-he
pj-fs
start-RW";

	[Theory]
	[InlineData(Input1, "10")]
	[InlineData(Input2, "19")]
	[InlineData(Input3, "226")]
	public void Part1SouldMatchExampleCount(string input, string expected)
	{
		var day = new Day12(input);

		var answer = day.Part1();

		Assert.Equal(expected, answer);
	}

	[Theory]
	[InlineData(Input1, "36")]
	[InlineData(Input2, "103")]
	[InlineData(Input3, "3509")]
	public void Part2SouldMatchExampleCount(string input, string expected)
	{
		var day = new Day12(input);

		var answer = day.Part2();

		Assert.Equal(expected, answer);
	}
}
