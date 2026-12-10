using AdventOfCode.Core;

namespace AdventOfCodeTests;

public class CommonMathTests
{
	[Theory]
	[InlineData(1, -5, 6, 3)]
	[InlineData(1, 2, -3, 1)]
	[InlineData(2, -7, 3, 3)]
	[InlineData(1, 2, 1, -1)]
	public void QuadraticFormulaShouldWork(double a, double b, double c, double answer)
		=> Assert.Equal(answer, CommonMath.QuadraticFormula(a, b, c), precision: 5);

	[Theory]
	[InlineData(1, -5, 6, 2)]
	[InlineData(1, 2, -3, -3)]
	[InlineData(2, -7, 3, 0.5)]
	[InlineData(1, 2, 1, -1)]
	public void QuadraticFormulaNegativeShouldWork(double a, double b, double c, double answer)
		=> Assert.Equal(answer, CommonMath.QuadraticFormula(a, b, c, CommonMath.Polarity.Negative), precision: 5);

	[Theory]
	[InlineData(1, 1)]
	[InlineData(6, 21)]
	[InlineData(11, 66)]
	public void TriangleNumberShouldWork(long n, long expected)
		=> Assert.Equal(expected, CommonMath.TriangleNumber(n));
}
