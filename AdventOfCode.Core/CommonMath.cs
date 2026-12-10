
namespace AdventOfCode.Core;

public static class CommonMath
{
	public enum Polarity { Positive, Negative }
	/// <summary>
	/// \frac{-b \pm \sqrt{b^2 - 4ac}}{2a}
	/// </summary>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <param name="c"></param>
	/// <param name="polarity"></param>
	/// <returns></returns>
	public static double QuadraticFormula(double a, double b, double c, Polarity polarity = Polarity.Positive) => polarity switch
	{
		Polarity.Positive => (-b + Math.Sqrt(Math.Pow(b, 2) - 4d * a * c)) / (2d * a),
		Polarity.Negative => (-b - Math.Sqrt(Math.Pow(b, 2) - 4d * a * c)) / (2d * a),
		_ => throw new InvalidOperationException("Polarity must be set")
	};

	public static long TriangleNumber(long n) => n * (n + 1) / 2;
}
