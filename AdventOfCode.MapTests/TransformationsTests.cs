using AdventOfCode.Map;

namespace AdventOfCode.MapTests;

public class TransformationsTests
{
	[Fact]
	public void RotateShouldReturnMapRotatedClockwise()
	{
		var map = Map2D<char>.FromString("abc\ndef");
		var rotated = map.Rotate();

		Assert.Equal(2, rotated.Width);
		Assert.Equal(3, rotated.Height);
		Assert.Equal("da\neb\nfc", rotated.ToString());
	}

	[Fact]
	public void FlipShouldReturnMapReflectedAcrossXAxis()
	{
		var map = Map2D<char>.FromString("abc\ndef");
		var flipped = map.FlipHorizontal();

		Assert.Equal(3, flipped.Width);
		Assert.Equal(2, flipped.Height);
		Assert.Equal("def\nabc", flipped.ToString());
	}

	[Fact]
	public void FlipShouldReturnMapReflectedAcrossYAxis()
	{
		var map = Map2D<char>.FromString("abc\ndef");
		var flipped = map.FlipVertical();

		Assert.Equal(3, flipped.Width);
		Assert.Equal(2, flipped.Height);
		Assert.Equal("cba\nfed", flipped.ToString());
	}
}
