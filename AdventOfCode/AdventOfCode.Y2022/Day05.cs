using AdventOfCode.Core;

namespace AdventOfCode.Y2022;

public class Day05 : IAdventDay
{
	public Day05(string input)
	{
		var split = input.Split("\n\n");

		Queues = [];
		var rows = split[0].Split("\n");
		var ids = rows.Last();
		foreach (var col in ids)
		{
			if (col == ' ')
				continue;

			Queues.Add(col.ToInt(), []);
			var colIndex = ids.IndexOf(col);
			for (var i = rows.Length - 2; i >= 0; i--)
			{
				var candidate = rows[i][colIndex];
				if (candidate == ' ')
					continue;
				Queues[col.ToInt()].Push(candidate);
			}
		}

		Instructions = [.. split[1].Split("\n").Select(s =>
		{
			var data = s.Split(" ");
			var inst = new Instruction(int.Parse(data[1]), int.Parse(data[3]), int.Parse(data[5]));
			return inst;
		})];
	}
	private record Instruction(int Quantity, int From, int To);
	private List<Instruction> Instructions { get; }
	private Dictionary<int, Stack<char>> Queues { get; }

	public string Part1()
	{
		foreach (var instruction in Instructions)
		{
			for (var i = 0; i < instruction.Quantity; i++)
			{
				Queues[instruction.To].Push(Queues[instruction.From].Pop());
			}
		}

		return string.Join("", Queues.Select(q => q.Value.Peek()));
	}

	public string Part2()
	{
		foreach (var instruction in Instructions)
		{
			var stack = new Stack<char>();
			for (var i = 0; i < instruction.Quantity; i++)
			{
				stack.Push(Queues[instruction.From].Pop());
			}
			for (var i = 0; i < instruction.Quantity; i++)
			{
				Queues[instruction.To].Push(stack.Pop());
			}
		}
		return string.Join("", Queues.Select(q => q.Value.Peek()));
	}
}
