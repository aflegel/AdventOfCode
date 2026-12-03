using AdventOfCode.Map;

namespace AdventOfCode.Y2026;

public class Day03(string input) : IAdventDay
{
	private Map2D<char> InputMap { get; } = Map2D<char>.FromString(input);
	private record Square
	{
		public Square(Position2D a, int square)
		{
			A = a;
			B = new(a.X + square, a.Y);
			C = new(a.X + square, a.Y + square);
			D = new(a.X, a.Y + square);
		}
		private Square(Square square, Position2D skew)
		{
			A = square.A;
			B = A + skew;
			C = B + new Position2D(-skew.Y, skew.X);
			D = C + new Position2D(-skew.X, -skew.Y);
		}
		public Position2D A { get; }
		public Position2D B { get; }
		public Position2D C { get; }
		public Position2D D { get; }

		public Square Skew(Position2D amount) => new(this, amount);
	}

	public string Part1()
	{
		var squareCount = 0;
		var mapMin = Math.Min(InputMap.Height, InputMap.Width);
		foreach (var tree in InputMap.SearchAll('#'))
		{
			for (var i = tree.X + 1; i < mapMin; i++)
			{
				if (CheckSquare(new Square(tree, i - tree.X)))
					squareCount++;
			}
		}

		return squareCount.ToString();
	}

	private bool CheckSquare(Square square)
	{
		if (InputMap.OutOfBounds([square.B, square.C, square.D]))
			return false;
		if (InputMap[square.A] != '#')
			return false;
		if (InputMap[square.B] != '#')
			return false;
		if (InputMap[square.C] != '#')
			return false;
		if (InputMap[square.D] != '#')
			return false;

		return true;
	}

	public string Part2()
	{
		var squareCount = 0;
		foreach (var tree in InputMap.SearchAll('#'))
		{
			for (var i = tree.X + 1; i < InputMap.Height; i++)
			{
				var square = new Square(tree, i - tree.X);
				if (CheckSquare(square))
					squareCount++;

				for (var j = 1; j < InputMap.Height; j++)
				{
					var skewed = square.Skew(new(i - tree.X, j));
					if (CheckSquare(skewed))
						squareCount++;
				}
			}
		}

		return squareCount.ToString();
	}
}
