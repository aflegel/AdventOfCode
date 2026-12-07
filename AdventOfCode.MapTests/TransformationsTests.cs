using AdventOfCode.Map;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.MapTests;

public class TransformationsTests
{
	[Fact]
	public void RotateShouldReturnMapRotatedClockwise()
	{
		var map = Map2D<char>.FromString("abc\ndef");

		var rotated = map.Rotate();

		rotated.Width.Should().Be(2);
		rotated.Height.Should().Be(3);
		rotated.ToString().Should().Be("da\neb\nfc");
	}

	[Fact]
	public void FlipShouldReturnMapReflectedAcrossXAxis()
	{
		var map = Map2D<char>.FromString("abc\ndef");

		var flipped = map.FlipHorizontal();

		flipped.Width.Should().Be(3);
		flipped.Height.Should().Be(2);
		flipped.ToString().Should().Be("def\nabc");
	}

		[Fact]
	public void FlipShouldReturnMapReflectedAcrossYAxis()
	{
		var map = Map2D<char>.FromString("abc\ndef");

		var flipped = map.FlipVertical();

		flipped.Width.Should().Be(3);
		flipped.Height.Should().Be(2);
		flipped.ToString().Should().Be("cba\nfed");
	}
}
