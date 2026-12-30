// TalentNames.cs (Remilia): Remembers which talent names are hers.
using System.Collections.Generic;

namespace RemiliaScarlet;

internal static class TalentNames
{
	private static readonly HashSet<string> titles = new HashSet<string>();

	public static void Remember(string title)
	{
		titles.Add(title);
	}

	public static bool Include(string title)
	{
		return titles.Contains(title);
	}
}
