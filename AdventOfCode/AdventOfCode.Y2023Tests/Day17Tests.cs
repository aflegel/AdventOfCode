using System;
namespace AdventOfCode.Y2023Tests;

public class Day17Tests
{
	private readonly string input = @"2413432311323
3215453535623
3255245654254
3446585845452
4546657867536
1438598798454
4457876987766
3637877979653
4654967986887
4564679986453
1224686865563
2546548887735
4322674655533";

	[Fact]
	public void Part1()
	{
		var day = new Day17(input);

		var answer = day.Part1();

		Assert.Equal("102", answer);
	}

	[Fact]
	public void Part2()
	{
		var day = new Day17(input);
		Assert.Throws<NotImplementedException>(day.Part2);
		/*
		var answer = day.Part2();

		Assert.Equal(answer, "51");
		*/
	}
}
