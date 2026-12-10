using AdventOfCode.Map;
using System.Linq;

namespace AdventOfCode.MapTests;

public class Position2DTests
{
	[Fact]
	public void FromStringShouldWork()
	{
		var position = Position2D.FromString("123,456");
		Assert.Equal(new Position2D(123, 456), position);

		position = Position2D.FromString("123,-456");
		Assert.Equal(new Position2D(123, -456), position);

		position = Position2D.FromString("-123,+456");
		Assert.Equal(new Position2D(-123, 456), position);
	}

	[Fact]
	public void Math()
	{
		var pos1 = new Position2D(123, 456);
		var pos2 = new Position2D(30, 50);

		Assert.Equal(new Position2D(153, 506), pos1 + pos2);
		Assert.Equal(new Position2D(93, 406), pos1 - pos2);
		Assert.Equal(new Position2D(15, 25), pos2 / 2);
	}
}
