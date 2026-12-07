using System.Collections;
using System.Text;

namespace AdventOfCode.Map;

public class Map2D<T> : IEnumerable<(Position2D index, T value)>, IEnumerable
{
	private readonly T[,] _map;

	public T this[Position2D index]
	{
		get => _map[index.Y, index.X];
		set => _map[index.Y, index.X] = value;
	}

	public int Width => _map.GetLength(1);
	public int Height => _map.GetLength(0);

	public bool OutOfBounds(Position2D position) => position.X < 0 || position.Y < 0 || position.X >= Width || position.Y >= Height;
	public bool OutOfBounds(IEnumerable<Position2D> positions) => positions.Any(OutOfBounds);

	public static Map2D<char> FromString(string input)
	{
		var map = input.Split("\n").To2DArray();
		return new Map2D<char>(map);
	}

	public Map2D(T[,] map) => _map = map;

	public Map2D(int width, int height) => _map = new T[height, width];

	public Map2D(int width, int height, T defaultValue)
	{
		_map = new T[height, width];
		Fill(defaultValue);
	}

	public Map2D(IEnumerable<IEnumerable<T>> map) => _map = map.To2DArray();

	public void Fill(T value)
	{
		for (var y = 0; y < Height; y++)
		{
			for (var x = 0; x < Width; x++)
			{
				_map[y, x] = value;
			}
		}
	}

	public IEnumerable<Position2D> Positions()
	{
		for (var x = 0; x < Width; x++)
		{
			for (var y = 0; y < Height; y++)
			{
				yield return new(x, y);
			}
		}
	}

	/// <summary>
	/// Returns all in bounds neighbour positions
	/// </summary>
	/// <param name="position"></param>
	/// <returns></returns>
	public IEnumerable<Position2D> GetAdjacent(Position2D position)
		=> GetNeighbours(position, Enum.GetValues<Direction>());

	/// <summary>

	/// Returns all in bounds diagonal neighbour positions
	/// </summary>
	/// <param name="position"></param>
	/// <returns></returns>
	public IEnumerable<Position2D> GetDiagonal(Position2D position)
		=> GetNeighbours(position, [Direction.UpRight, Direction.UpLeft, Direction.DownLeft, Direction.DownRight]);

	/// <summary>
	/// Returns all in bounds orthogonal neighbour positions
	/// </summary>
	/// <param name="position"></param>
	/// <returns></returns>
	public IEnumerable<Position2D> GetOrthogonal(Position2D position)
		=> GetNeighbours(position, [Direction.Right, Direction.Up, Direction.Left, Direction.Down]);

	/// <summary>
	/// Returns all in bounds neighbour positions for directions
	/// </summary>
	/// <param name="position"></param>
	/// <param name="directions">directions for select neighbour positions</param>
	/// <returns></returns>
	public IEnumerable<Position2D> GetNeighbours(Position2D position, Direction[] directions)
		=> directions.Select(s => position.Move(s)).Where(next => !OutOfBounds(next));

	public IEnumerable<(Position2D index, T value)> Row(int y)
	{
		for (var x = 0; x < Width; ++x)
			yield return (new(x, y), _map[y, x]);
	}
	public IEnumerable<IEnumerable<(Position2D index, T value)>> Rows()
	{
		for (var j = 0; j < Height; j++)
			yield return Row(j);
	}

	public IEnumerable<(Position2D index, T value)> Column(int x)
	{
		for (var y = 0; y < Height; ++y)
			yield return (new(x, y), _map[y, x]);
	}
	public IEnumerable<IEnumerable<(Position2D index, T value)>> Columns()
	{
		for (var x = 0; x < Width; x++)
			yield return Column(x);
	}

	public IEnumerable<Position2D> SearchAll(T target)
		=> Positions()
			.Where(w => _map[w.Y, w.X]?.Equals(target) ?? false);

	public void PrintToConsole()
	{
		for (var y = 0; y < Height; y++)
		{
			for (var x = 0; x < Width; x++)
			{
				Console.Write(_map[y, x]);
			}
			Console.WriteLine();
		}
	}

	public override string ToString()
	{
		var result = new StringBuilder();
		for (var i = 0; i < Height; i++)
		{
			for (var j = 0; j < Width; j++)
			{
				result.Append(_map[i, j]);
			}
			if (i < Height - 1)
				result.Append('\n');
		}

		return result.ToString();
	}

	public Map2D<T> Clone() => new(_map.Clone() as T[,]);
	public IEnumerator<(Position2D index, T value)> GetEnumerator() => Positions().Select(s => (s, _map[s.Y, s.X])).GetEnumerator();
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	public Map2D<T> Rotate()
	{
		var newMap = new Map2D<T>(Height, Width);
		for (var y = 0; y < Height; y++)
		{
			for (var x = 0; x < Width; x++)
			{
				newMap[new(Height - 1 - y, x)] = this[new(x, y)];
			}
		}

		return newMap;
	}

	public Map2D<T> FlipHorizontal()
	{
		var newMap = new Map2D<T>(Width, Height);
		for (var y = 0; y < Height; y++)
		{
			for (var x = 0; x < Width; x++)
			{
				newMap[new(x, Height - 1 - y)] = this[new(x, y)];
			}
		}

		return newMap;
	}

	public Map2D<T> FlipVertical()
	{
		var newMap = new Map2D<T>(Width, Height);
		for (var x = 0; x < Width; x++)
		{
			for (var y = 0; y < Height; y++)
			{

				newMap[new(Width - 1 - x, y)] = this[new(x, y)];
			}
		}

		return newMap;
	}
}

internal static class EnumerableExtensions
{
	/**
	Source https://gist.github.com/kekyo/2e0c456f506ec31431f33741608d5230
	*/
	public static T[,] To2DArray<T>(this IEnumerable<IEnumerable<T>> source)
	{
		var data = source
			.Select(x => x.ToArray())
			.ToArray();

		var res = new T[data.Length, data.Max(x => x.Length)];
		for (var i = 0; i < data.Length; ++i)
		{
			for (var j = 0; j < data[i].Length; ++j)
			{
				res[i, j] = data[i][j];
			}
		}

		return res;
	}
}
