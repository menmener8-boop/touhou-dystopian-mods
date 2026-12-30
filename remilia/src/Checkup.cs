// Checkup.cs (Remilia): Checks after a game update what she can still do.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace RemiliaScarlet;

public class Checkup
{
	public const string TestedGame = "7b6d16e4-94b2-4843-b5af-07f503f0f0cb";

	private const string Remembered = "RemiliaScarlet.Checkup";

	private const string ReportFile = "checkup.txt";

	private const string OverrideFile = "try-anyway.txt";

	private readonly List<string> brokenCore = new List<string>();

	private readonly SortedDictionary<string, List<string>> brokenExtras = new SortedDictionary<string, List<string>>();

	public static string GameBuild { get; private set; } = "7b6d16e4-94b2-4843-b5af-07f503f0f0cb";

	public static bool IsNewGame => GameBuild != "7b6d16e4-94b2-4843-b5af-07f503f0f0cb";

	public bool CanPlay => brokenCore.Count == 0;

	public IEnumerable<string> RestingExtras => brokenExtras.Keys;

	public IEnumerable<string> BrokenCore => brokenCore;

	public static Checkup Run(string modFolder)
	{
		Checkup checkup = new Checkup();
		GameBuild = IdOf("Assembly-CSharp");
		string text = GameBuild + "/" + typeof(Checkup).Module.ModuleVersionId.ToString();
		if (PlayerPrefs.GetString("RemiliaScarlet.Checkup", "") == text)
		{
			return checkup;
		}
		try
		{
			checkup.Examine(typeof(Checkup).Assembly);
		}
		catch (Exception e)
		{
			ModBehaviour.LogOnce("check-up", e);
			return new Checkup();
		}
		checkup.Announce(modFolder);
		if (!IsNewGame || File.Exists(Path.Combine(modFolder, "try-anyway.txt")))
		{
			checkup.brokenCore.Clear();
			checkup.brokenExtras.Clear();
		}
		foreach (string restingExtra in checkup.RestingExtras)
		{
			Guard.Rest(restingExtra, "this game version no longer has what it needs");
		}
		if (checkup.CanPlay && checkup.brokenExtras.Count == 0)
		{
			PlayerPrefs.SetString("RemiliaScarlet.Checkup", text);
			PlayerPrefs.Save();
		}
		return checkup;
	}

	public void Examine(Assembly mod)
	{
		foreach (ReferenceReader.Missing item in ReferenceReader.FindMissing(mod))
		{
			string text = ExtraThatOwns(item.InType, item.InMethod);
			if (text == null)
			{
				brokenCore.Add(item.ToString());
				continue;
			}
			if (!brokenExtras.TryGetValue(text, out var value))
			{
				value = (brokenExtras[text] = new List<string>());
			}
			value.Add(item.ToString());
		}
	}

	private void Announce(string modFolder)
	{
		string text = Describe();
		ModBehaviour.Log(text.Replace("\r", ""));
		try
		{
			string path = Path.Combine(modFolder, "checkup.txt");
			if (IsNewGame || brokenCore.Count > 0 || brokenExtras.Count > 0)
			{
				File.WriteAllText(path, text);
			}
			else if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception e)
		{
			ModBehaviour.LogOnce("checkup report", e);
		}
	}

	public string Describe()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Remilia Scarlet, check-up after a change of version");
		stringBuilder.AppendLine("game build   " + GameBuild + (IsNewGame ? "  (newer than the tested one)" : "  (the tested one)"));
		stringBuilder.AppendLine("tested with  7b6d16e4-94b2-4843-b5af-07f503f0f0cb");
		stringBuilder.AppendLine();
		if (brokenCore.Count == 0 && brokenExtras.Count == 0)
		{
			stringBuilder.AppendLine("Everything she needs is still there.");
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine((brokenCore.Count == 0) ? ("She can be played. Resting until the mod is updated: " + string.Join(", ", brokenExtras.Keys)) : "She cannot be played on this version until the mod is updated.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("For whoever repairs it, what is gone and where it was used (see docs/AFTER_A_GAME_UPDATE.md):");
		foreach (string item in brokenCore.Distinct())
		{
			stringBuilder.AppendLine("  core: " + item);
		}
		foreach (KeyValuePair<string, List<string>> brokenExtra in brokenExtras)
		{
			foreach (string item2 in brokenExtra.Value.Distinct())
			{
				stringBuilder.AppendLine("  " + brokenExtra.Key + ": " + item2);
			}
		}
		return stringBuilder.ToString();
	}

	private static string ExtraThatOwns(Type type, MethodBase method)
	{
		string text = ((method != null) ? NameOn(method) : null);
		if (text != null)
		{
			return text;
		}
		string text2 = ((method != null) ? WrittenIn(method.Name) : null);
		while (type != null)
		{
			text = NameOn(type) ?? NameOnMethod(type, text2);
			if (text != null)
			{
				return text;
			}
			text2 = WrittenIn(type.Name) ?? text2;
			type = type.DeclaringType;
		}
		return null;
	}

	private static string WrittenIn(string helper)
	{
		int num = helper.IndexOf('>');
		if (helper.Length <= 0 || helper[0] != '<' || num <= 1)
		{
			return null;
		}
		return helper.Substring(1, num - 1);
	}

	private static string NameOnMethod(Type type, string method)
	{
		if (method == null)
		{
			return null;
		}
		try
		{
			MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				string text = ((methodInfo.Name == method) ? NameOn(methodInfo) : null);
				if (text != null)
				{
					return text;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static string NameOn(MemberInfo member)
	{
		try
		{
			return (Attribute.GetCustomAttribute(member, typeof(ExtraAttribute), inherit: false) as ExtraAttribute)?.Name;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string IdOf(string assembly)
	{
		Assembly assembly2 = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == assembly);
		if (!(assembly2 == null))
		{
			return assembly2.ManifestModule.ModuleVersionId.ToString();
		}
		return "unknown";
	}
}
