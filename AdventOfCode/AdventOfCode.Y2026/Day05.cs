namespace AdventOfCode.Y2026;

public class Day05(string input) : IAdventDay
{
	private enum Task { Add, Multiply, Divide, Backspace, Octal, Replace }
	private record Instruction(Task Task, int? Amount = null, int? Replace = null)
	{
		public string Execute(string current)
		{
			var next = current;
			switch (Task)
			{
				case Task.Backspace:
					next = current[..1];
					if (next.Length == 0)
						next = "0";
					break;
				case Task.Add:
					if (next == "0")
						next = Amount.ToString();
					else
						next += Amount.ToString();
					break;
				case Task.Multiply:
					next = (int.Parse(current) * Amount).ToString();
					break;
				case Task.Divide:
					next = (int.Parse(current) / Amount).ToString();
					break;
				case Task.Replace:
					next = current.Replace(Amount.ToString()[0], Replace.ToString()[0]);
					break;
				case Task.Octal:
					next = Convert.ToString(int.Parse(current), 8);
					break;
			}

			return next.Length > 4 ? current : next;
		}
	}
	private List<Instruction> Instructions { get; } = [..
		input.Split(" ").Select(s => s[1..^1]).Select(s => s switch
		{
			"bksp" => new Instruction(Task.Backspace),
			"oct" => new Instruction(Task.Octal),
			_ when s.StartsWith('*') => new Instruction( Task.Multiply, int.Parse(s[1..])),
			_ when s.StartsWith('/') => new Instruction( Task.Divide, int.Parse(s[1..])),
			_ when s.Contains("->") => new Instruction( Task.Replace, int.Parse(s.Split("->")[0]),  int.Parse(s.Split("->")[1])),
			_ => new Instruction(Task.Add, int.Parse(s))
		})];


	public string Part1()
	{
		var hash = new HashSet<int>();
		foreach (var i in Instructions)
		{
			var ival = i.Execute("0");
			hash.Add(int.Parse(ival));
			foreach (var j in Instructions)
			{
				var jval = j.Execute(ival);
				hash.Add(int.Parse(jval));
				foreach (var k in Instructions)
				{
					var kval = k.Execute(jval);
					hash.Add(int.Parse(kval));
				}
			}
		}
		return hash.Sum().ToString();
	}

	public string Part2() => ProcessOptions("0", [0]).Sum().ToString();

	private HashSet<int> ProcessOptions(string current, HashSet<int> results)
	{
		foreach (var i in Instructions)
		{
			var output = i.Execute(current);
			var next = int.Parse(output);
			if (results.Contains(next))
				continue;

			results.Add(next);
			results = ProcessOptions(output, results);
		}

		return results;
	}
}
