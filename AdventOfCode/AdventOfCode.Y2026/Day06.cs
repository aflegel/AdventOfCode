using AdventOfCode.Map;

namespace AdventOfCode.Y2026;

public class Day06(string input) : IAdventDay
{
	private record Input(int Id, List<int> Connections);
	private List<Input> InputInstructions { get; } = [.. input.Split('\n').Select(s =>
	{
		var split = s.Split("-");
		return new Input(int.Parse( split[0]),[..split[1].Split(",").Select(s => int.Parse(s))]);
	})];
	private record Light(int Id, HashSet<Light> Lights);

	private Dictionary<int, HashSet<int>> BuildDictionary()
	{
		var dict = new Dictionary<int, HashSet<int>>();
		foreach (var instruction in InputInstructions)
		{
			if (dict.TryGetValue(instruction.Id, out var value))
			{
				foreach (var i in instruction.Connections)
				{
					value.Add(i);
					if (dict.TryGetValue(i, out var ival))
						ival.Add(instruction.Id);
					else
						dict.Add(i, [instruction.Id]);

				}
			}
			else
			{
				dict.Add(instruction.Id, [.. instruction.Connections]);
				foreach (var i in instruction.Connections)
				{
					if (dict.TryGetValue(i, out var ival))
						ival.Add(instruction.Id);
					else
						dict.Add(i, [instruction.Id]);

				}
			}
		}

		return dict;
	}

	private List<Light> BuildConnections(Dictionary<int, HashSet<int>> dict)
	{
		var lights = dict.Select(s => new Light(s.Key, [])).ToList();
		foreach (var item in dict)
		{
			var light = lights.Single(s => s.Id == item.Key);

			var connections = lights.Where(w => item.Value.Contains(w.Id));
			foreach (var connection in connections)
			{
				light.Lights.Add(connection);
				connection.Lights.Add(light);
			}
		}
		return lights;
	}

	public string Part1()
	{
		var dict = BuildDictionary();
		var middle = (int)(Math.Sqrt(dict.Count) / 2d);

		var current = dict.First(f => f.Value.Count == 2);
		var connections = dict.Where(w => current.Value.Contains(w.Key)).ToList();//.Select(s => s.Value);

		for (var i = 0; i < middle; i++)
		{
			var key = connections.Select(s => s.Value)
				.Aggregate((prev, next) => [.. prev.Intersect(next)])
				.Single(w => w != current.Key);

			var next = dict.First(f => f.Key == key);

			var nextConnections = dict.Where(w => next.Value.Contains(w.Key)
				&& !connections.Select(s => s.Key).Contains(w.Key)).ToList();

			current = next;
			connections = nextConnections;
		}

		return current.Key.ToString();
	}
	public string Part2()
	{
		var dict = BuildConnections(BuildDictionary());
		var width = (int)Math.Sqrt(dict.Count);
		var map = new Map2D<int>(width, width, -1);

		var done = new HashSet<int>();

		map[new(0, 0)] = dict.First(f => f.Lights.Count == 2).Id;

		foreach (var (index, value) in map)
		{
			if (value != -1)
			{
				done.Add(value);
				continue;
			}
			var neighours = map.GetOrthogonal(index);
			var positive = neighours.Where(w => map[w] != -1).ToList();

			if (positive.Count == 2)
			{
				//calculate the shared id
				var ids = positive.Select(s => map[s]).ToList();
				var lights = dict.Where(s => ids.Contains(s.Id)).ToList();
				var next = lights.Select(s => s.Lights)
						.Aggregate((prev, next) => [.. prev.Intersect(next)])
						.Single(w => !done.Contains(w.Id));
				map[index] = next.Id;
				done.Add(next.Id);
				continue;
			}
			if (positive.Count == 1)
			{
				//get lowest
				var next = dict.Single(s => s.Id == map[positive[0]])
					.Lights.Where(w => !done.Contains(w.Id)).OrderBy(o => o.Lights.Count).First();
				map[index] = next.Id;
				done.Add(next.Id);
				continue;
			}

			//else continue
		}

		return CalculateRotation(map).ToString();
	}

	private static Position2D CalculateRotation(Map2D<int> map)
	{
		for (var i = 0; i < 4; i++)
		{
			if (GetDiff(map, out var solution))
				return solution;

			map = map.Rotate();
		}

		map = map.FlipHorizontal();
		for (var i = 0; i < 4; i++)
		{
			if (GetDiff(map, out var solution))
				return solution;

			map = map.Rotate();
		}

		map = map.FlipVertical();
		for (var i = 0; i < 4; i++)
		{
			if (GetDiff(map, out var solution))
				return solution;

			map = map.Rotate();
		}

		map = map.FlipHorizontal();
		for (var i = 0; i < 4; i++)
		{
			if (GetDiff(map, out var solution))
				return solution;

			map = map.Rotate();
		}

		throw new InvalidProgramException("No solution found");
	}

	private static bool GetDiff(Map2D<int> map, out Position2D position)
	{
		var d12 = new Position2D(47, 30) - new Position2D(29, 59);
		var d13 = new Position2D(47, 30) - new Position2D(56, 35);
		var pos1 = map.Single(s => s.value == 1).index;
		var pos2 = map.Single(s => s.value == 2).index;
		var pos3 = map.Single(s => s.value == 3).index;

		if (d12 == pos1 - pos2 && d13 == pos1 - pos3)
		{
			var pos2026 = map.Single(s => s.value == 2026).index;
			position = pos2026 + new Position2D(47, 30) - pos1;
			return true;
		}
		position = new(-1, -1);
		return false;
	}
}
