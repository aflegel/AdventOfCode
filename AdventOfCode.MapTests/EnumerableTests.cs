using AdventOfCode.Map;
using System.Linq;

namespace AdventOfCode.MapTests;

public class EnumerableTests
{
	private readonly string input = @"MMMSXXMASM
MSAMXMSMSA
AMXSXMAAMM
MSAMASMSMX
XMASAMXAMM
XXAMMXXAMA
SMSMSASXSS
SAXAMASAAA
MAMMMXMMMM
MXMXAXMASX";

	[Fact]
	public void RowShouldReturnRow()
	{
		var map = Map2D<char>.FromString(input);

		var r0 = string.Join("", map.Row(0).Select(s => s.value));
		Assert.Equal("MMMSXXMASM", r0);

		var r5 = string.Join("", map.Row(5).Select(s => s.value));
		Assert.Equal("XXAMMXXAMA", r5);
	}

	[Fact]
	public void ColumnShouldReturnRow()
	{
		var map = Map2D<char>.FromString(input);

		var r0 = string.Join("", map.Column(0).Select(s => s.value));
		Assert.Equal("MMAMXXSSMM", r0);

		var r5 = string.Join("", map.Column(5).Select(s => s.value));
		Assert.Equal("XMMSMXAAXX", r5);
	}
}
