using System.Text;

namespace AdventOfCode.Y2026;

public class Day04(string input) : IAdventDay
{
	private List<string> Barcodes { get; } = [.. input.Split("\n")];
	public string Part1() => Barcodes.Sum(ProcessBarcode).ToString();

	private static int ProcessBarcode(string barcode)
	{
		var minLength = barcode.Distinct().Count(w => w != '?');
		if (minLength <= 1)
			return 1;

		for (var i = minLength; i < barcode.Length; i++)
		{
			var section = CheckSections(barcode, i);
			if (section == 0)
				continue;

			return section;
		}

		return barcode.Length;
	}

	private static int CheckSections(string barcode, int length)
	{
		var chunks = barcode.Chunk(length);
		for (var i = 0; i < length; i++)
		{
			var unique = chunks.Where(w => w.Length > i && w[i] != '?')
				.Select(s => s[i]).Distinct().Count();

			//the chunks contain different
			if (unique > 1)
				return 0;
		}

		return length;
	}

	public string Part2() => ProcessBarcode(string.Join("", Barcodes)).ToString();
}
