namespace AdventOfCode.Y2023Tests;

public class Day10Tests
{
	private const string Input1 = @"7-F7-
.FJ|7
SJLL7
|F--J
LJ.LJ";

	[Theory]
	[InlineData(Input1, "8")]
	public void Part1(string input, string expected)
	{
		var day = new Day10(input);

		var answer = day.Part1();

		Assert.Equal(expected, answer);
	}

	private const string Input2a = @"..........
.S------7.
.|F----7|.
.||OOOO||.
.||OOOO||.
.|L-7F-J|.
.|II||II|.
.L--JL--J.
..........";

	private const string Input2b = @".F----7F7F7F7F-7....
.|F--7||||||||FJ....
.||.FJ||||||||L7....
FJL7L7LJLJ||LJ.L-7..
L--J.L7...LJS7F-7L7.
....F-J..F7FJ|L7L7L7
....L7.F7||L7|.L7L7|
.....|FJLJ|FJ|F7|.LJ
....FJL-7.||.||||...
....L---J.LJ.LJLJ...";

	private const string Input2c = @"FF7FSF7F7F7F7F7F---7
L|LJ||||||||||||F--J
FL-7LJLJ||||||LJL-77
F--JF--7||LJLJIF7FJ-
L---JF-JLJIIIIFJLJJ7
|F|F-JF---7IIIL7L|7|
|FFJF7L7F-JF7IIL---7
7-L-JL7||F7|L7F-7F7|
L.L7LFJ|||||FJL7||LJ
L7JLJL-JLJLJL--JLJ.L";

	[Theory]
	[InlineData(Input2a, "4")]
	[InlineData(Input2b, "8")]
	[InlineData(Input2c, "10")]
	public void Part2(string input, string expected)
	{
		var day = new Day10(input);

		var answer = day.Part2();

		Assert.Equal(expected, answer);
	}
}
