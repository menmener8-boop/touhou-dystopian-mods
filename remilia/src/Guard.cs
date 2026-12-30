// Guard.cs (Remilia): Runs the optional parts and rests any that keep failing.
using System;
using System.Collections.Generic;

namespace RemiliaScarlet;

public static class Guard
{
	private const int Patience = 100;

	private static readonly Dictionary<string, int> failures = new Dictionary<string, int>();

	private static readonly Dictionary<string, string> resting = new Dictionary<string, string>();

	public static bool IsResting(string extra)
	{
		if (resting.Count > 0)
		{
			return resting.ContainsKey(extra);
		}
		return false;
	}

	public static void Rest(string extra, string why)
	{
		if (!resting.ContainsKey(extra))
		{
			resting[extra] = why;
			ModBehaviour.Log("resting: " + extra + " (" + why + ")");
		}
	}

	public static bool Run(string extra, Action action)
	{
		if (IsResting(extra))
		{
			return false;
		}
		try
		{
			action();
			Succeeded(extra);
			return true;
		}
		catch (Exception e)
		{
			Failed(extra, e);
			return false;
		}
	}

	public static bool Run<T>(string extra, Action<T> action, T with)
	{
		if (IsResting(extra))
		{
			return false;
		}
		try
		{
			action(with);
			Succeeded(extra);
			return true;
		}
		catch (Exception e)
		{
			Failed(extra, e);
			return false;
		}
	}

	public static TResult Ask<T, TResult>(string extra, Func<T, TResult> question, T about, TResult otherwise)
	{
		if (IsResting(extra))
		{
			return otherwise;
		}
		try
		{
			TResult result = question(about);
			Succeeded(extra);
			return result;
		}
		catch (Exception e)
		{
			Failed(extra, e);
			return otherwise;
		}
	}

	public static void Undo(string extra, Action action)
	{
		try
		{
			action();
		}
		catch (Exception e)
		{
			ModBehaviour.LogOnce(extra, e);
		}
	}

	private static void Succeeded(string extra)
	{
		if (failures.Count > 0)
		{
			failures.Remove(extra);
		}
	}

	private static void Failed(string extra, Exception e)
	{
		ModBehaviour.LogOnce(extra, e);
		if (e is MissingMemberException || e is TypeLoadException)
		{
			Rest(extra, "the game no longer has something it needs");
			return;
		}
		failures.TryGetValue(extra, out var value);
		value = (failures[extra] = value + 1);
		if (value >= 100)
		{
			Rest(extra, "failed " + value + " times in a row");
		}
	}
}
