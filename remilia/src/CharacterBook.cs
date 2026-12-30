// CharacterBook.cs (Remilia): The shared list of added characters, used by the F6 menu.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RemiliaScarlet;

public static class CharacterBook
{
	public class Page
	{
		internal readonly Dictionary<string, object> entries;

		internal int Edition => Get<int>("edition");

		public int Place => Get<int>("place");

		public string Name => Get<string>("name") ?? "?";

		public string Line => Get<string>("line") ?? "";

		public Color Color
		{
			get
			{
				if (!entries.ContainsKey("color"))
				{
					return Color.white;
				}
				return Get<Color>("color");
			}
		}

		public Sprite Icon => Ask<Sprite>("icon");

		public string HomeName => Get<string>("homeName") ?? "the game's own character";

		public Sprite HomeIcon => Ask<Sprite>("homeIcon");

		public bool IsPlayed => Ask<bool>("isPlayed");

		public bool IsBusy => Ask<bool>("isBusy");

		internal Page(Dictionary<string, object> entries)
		{
			this.entries = entries;
		}

		private T Get<T>(string key)
		{
			if (entries.TryGetValue(key, out var value) && value is T)
			{
				return (T)value;
			}
			return default;
		}

		public void Play()
		{
			Get<Action>("play")?.Invoke();
		}

		public void PutAway()
		{
			Get<Action>("putAway")?.Invoke();
		}

		private T Ask<T>(string key)
		{
			try
			{
				Func<T> func = Get<Func<T>>(key);
				return (func != null) ? func() : default(T);
			}
			catch (Exception)
			{
				return default;
			}
		}
	}

	private const string Shelf = "TouhouDystopian.CharacterBook";

	private const int Edition = 1;

	private static List<Dictionary<string, object>> Pages
	{
		get
		{
			List<Dictionary<string, object>> list = AppDomain.CurrentDomain.GetData("TouhouDystopian.CharacterBook") as List<Dictionary<string, object>>;
			if (list == null)
			{
				AppDomain.CurrentDomain.SetData("TouhouDystopian.CharacterBook", list = new List<Dictionary<string, object>>());
			}
			return list;
		}
	}

	public static Page Add(int place, string name, string line, Color color, Func<Sprite> icon, string homeName, Func<Sprite> homeIcon, Func<bool> isPlayed, Func<bool> isBusy, Action play, Action putAway)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "edition", 1 },
			{ "place", place },
			{ "name", name },
			{ "line", line },
			{ "color", color },
			{ "icon", icon },
			{ "homeName", homeName },
			{ "homeIcon", homeIcon },
			{ "isPlayed", isPlayed },
			{ "isBusy", isBusy },
			{ "play", play },
			{ "putAway", putAway }
		};
		Pages.RemoveAll((Dictionary<string, object> p) => (string)p["name"] == name);
		Pages.Add(dictionary);
		return new Page(dictionary);
	}

	public static void Remove(Page page)
	{
		Pages.Remove(page.entries);
	}

	public static List<Page> All()
	{
		return (from p in Pages
			select new Page(p) into p
			orderby p.Place
			select p).ToList();
	}

	public static bool Shows(Page page)
	{
		if (Pages.Contains(page.entries))
		{
			return (from p in All()
				orderby p.Edition descending
				select p).First().entries == page.entries;
		}
		return false;
	}
}
