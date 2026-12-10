using AdventOfCode.Map;

namespace AdventOfCode.Y2026;

public class Day07(string input) : IAdventDay
{
	private record Equation(string Id, string? From = null, string? To = null, Position2D? Diff = null)
	{
		public Position2D? Position { get; set; } = null;
	}

	private List<Equation> Equations { get; } = [.. input.Split("\n").Select(s =>
	{
		var id = s[..s.IndexOf(' ')].Trim();
		if(s.Contains("at"))
			return new Equation(id){ Position = Position2D.FromString(s[s.LastIndexOf(' ')..])};
		if(s.Contains("from"))
			return new Equation(id, Diff: Position2D.FromString(s[(s.IndexOf("is")+2)..s.IndexOf("from")]), From: s[s.LastIndexOf(' ')..].Trim());

		//between
		return new Equation(id, From: s[(s.IndexOf("between")+7)..s.IndexOf("and")].Trim(), To: s[(s.IndexOf("and")+3)..].Trim());
	})];

	public string Part1()
	{
		var shovel = Equations.Single(s => s.Id == "SHOVEL");

		return TryResolve(shovel, "SHOVEL", [shovel]).ToString();
	}

	public string Part2()
	{
		var x = Equations.Single(w => w.To == "X" || w.From == "X");

		return TryResolve(x, "X", [x]).ToString();
	}

	private List<Equation> FindMatches(string id, HashSet<Equation> inProgress) => [.. Equations.Except(inProgress ?? []).Where(f => f.Id == id || f.From == id || f.To == id)];
	private Position2D? TryResolve(Equation equation, string id, HashSet<Equation> inProgress)
	{
		//normal equation
		if (equation.Id == id)
		{
			if (equation.Position is not null)
				return equation.Position;

			inProgress.Add(equation);

			if (equation.To is not null)
			{
				var b = FindMatches(equation.From, inProgress).Select(s => TryResolve(s, equation.From, inProgress)).FirstOrDefault(f => f is not null);
				var c = FindMatches(equation.To, inProgress).Select(s => TryResolve(s, equation.To, inProgress)).FirstOrDefault(f => f is not null);

				// Console.WriteLine($"{equation.Id}=({equation.From}+{equation.To})/2");
				if (b is null || c is null)
					return null;

				var result = (b + c) / 2;
				inProgress.RemoveWhere(e => e.Id == id);
				equation.Position = result;
				return result;
			}
			else
			{
				var b = FindMatches(equation.From, inProgress).Select(s => TryResolve(s, equation.From, inProgress)).FirstOrDefault(f => f is not null);
				// Console.WriteLine($"{equation.Id}={equation.From}+{equation.Diff}");
				if (b is null)
					return null;
				var result = b + equation.Diff;
				inProgress.RemoveWhere(e => e.Id == id);
				equation.Position = result;
				return result;
			}
		}

		//a = {position}
		if (equation.From is null)
		{
			// I don't think this case is possible
			return equation.Position;
		}
		// a = b + {diff} -> b = a - {diff}
		if (equation.From is not null && equation.To is null)
		{
			inProgress.Add(equation);

			// Console.WriteLine($"{equation.Id}={equation.From}+{equation.Diff} -> {equation.From}={equation.Id}-{equation.Diff}");

			var a = FindMatches(equation.Id, inProgress).Select(w => TryResolve(w, equation.Id, inProgress)).FirstOrDefault(f => f is not null);

			if (a is null)
				return null;

			var result = a - equation.Diff;
				inProgress.RemoveWhere(e => e.Id == id);
			var existing = Equations.FirstOrDefault(f => f.Id == id);
			if (existing is null)
				Equations.Add(new Equation(id) { Position = result });
			else
				existing.Position = result;

			Console.WriteLine($"{equation.Id} resolved");
			return result;
		}
		// a = (b + c) / 2 -> b = 2a - c -> c = 2a - b
		if (equation.From is not null && equation.To is not null)
		{
			inProgress.Add(equation);

			var ax = FindMatches(equation.Id, inProgress).ToList();
			var a = ax.Select(s => TryResolve(s, equation.Id, inProgress)).FirstOrDefault(f => f is not null);
			if (a is null)
				return null;

			var bx = FindMatches(equation.From, inProgress).ToList();
			var b = bx.Select(s => TryResolve(s, equation.From, inProgress)).FirstOrDefault(f => f is not null);
			var cx = FindMatches(equation.To, inProgress).ToList();
			var c = cx.Select(s => TryResolve(s, equation.To, inProgress)).FirstOrDefault(f => f is not null);

			if (equation.From == id) //b = 2a - c
			{
				// Console.WriteLine($"{equation.Id}=({equation.From}+{equation.To})/2 -> {equation.From}=2{equation.Id}-{equation.To}");
				if (c is null)
					return null;
				var result = (a * 2) - c;
				inProgress.RemoveWhere(e => e.Id == id);

				var existing = Equations.FirstOrDefault(f => f.Id == id);
				if (existing is null)
					Equations.Add(new Equation(id) { Position = result });
				else
					existing.Position = result;

				Console.WriteLine($"{equation.Id} resolved");
				return result;
			}
			else
			{
				// Console.WriteLine($"{equation.Id}=({equation.From}+{equation.To})/2 -> {equation.To}=2{equation.Id}-{equation.From}");
				if (b is null)
					return null;
				var result = (a * 2) - b;
				inProgress.RemoveWhere(e => e.Id == id);

				var existing = Equations.FirstOrDefault(f => f.Id == id);
				if (existing is null)
					Equations.Add(new Equation(id) { Position = result });
				else
					existing.Position = result;
				Console.WriteLine($"{equation.Id} resolved");
				return result;
			}
		}

		throw new InvalidProgramException($"No matching case: {id}");
	}
}
