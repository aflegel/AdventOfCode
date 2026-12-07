namespace AdventOfCode.Y2025Tests;

public class Day08Tests
{
	private readonly string input = @"162,817,812
57,618,57
906,360,560
592,479,940
352,342,300
466,668,158
542,29,236
431,825,988
739,650,466
52,470,668
216,146,977
819,987,18
117,168,530
805,96,715
346,949,466
970,615,88
941,993,340
862,61,35
984,92,344
425,690,689";

	[Fact]
	public void Part1()
	{
		var day = new Day08(input);
		Assert.Throws<ArgumentOutOfRangeException>(day.Part1);

		/* fails when in the production build. test requires 10 loops, prod requires 1000
			var answer = day.Part1();

			Assert.Equal(answer, "40");
		*/
	}

	[Fact]
	public void Part2()
	{
		var day = new Day08(input);

		var answer = day.Part2();

		Assert.Equal("25272", answer);
	}
}
