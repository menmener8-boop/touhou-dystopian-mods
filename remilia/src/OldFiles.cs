// OldFiles.cs (Remilia): Unpacks bundled assets and sets old files aside.
using System;
using System.IO;
using System.Linq;

namespace RemiliaScarlet;

public static class OldFiles
{
	public const string Aside = "old files - can be deleted";

	public const string Bundle = ".bundle";

	private static readonly string[] Kinds = new string[6] { ".png", ".anim", ".sounds", ".ogg", ".bak", ".bundle" };

	public static void LayOut(string assets, Action<string> tell)
	{
		foreach (string item in Directory.GetFiles(assets, "*.bundle").OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase))
		{
			using BinaryReader binaryReader = new BinaryReader(File.OpenRead(item));
			if (new string(binaryReader.ReadChars(4)) != "SKYB")
			{
				tell("folders: " + Path.GetFileName(item) + " is damaged");
				continue;
			}
			string value = Path.GetFullPath(assets) + Path.DirectorySeparatorChar;
			int num = binaryReader.ReadInt32();
			for (int num2 = 0; num2 < num; num2++)
			{
				string text = binaryReader.ReadString();
				byte[] bytes = binaryReader.ReadBytes(binaryReader.ReadInt32());
				string fullPath = Path.GetFullPath(Path.Combine(assets, text.Replace('/', Path.DirectorySeparatorChar)));
				if (!fullPath.StartsWith(value, StringComparison.Ordinal))
				{
					throw new Exception(text + " does not belong here");
				}
				Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
				File.WriteAllBytes(fullPath, bytes);
			}
			tell("folders: " + num + " files laid out from " + Path.GetFileName(item));
		}
	}

	public static void PutAside(string assets, Action<string> tell)
	{
		string[] array = Directory.GetFiles(assets).Where(IsLeftOver).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		string text = Path.Combine(assets, "old files - can be deleted");
		Directory.CreateDirectory(text);
		int num = 0;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = Path.Combine(text, Path.GetFileName(text2));
			if (File.Exists(text3))
			{
				text3 = Path.Combine(text, Path.GetFileNameWithoutExtension(text2) + " " + File.GetLastWriteTimeUtc(text2).Ticks + Path.GetExtension(text2));
			}
			File.Move(text2, text3);
			num++;
		}
		tell("folders: " + num + " files of an earlier version are now in \"old files - can be deleted\"");
	}

	public static bool IsLeftOver(string file)
	{
		return Kinds.Contains(Path.GetExtension(file).ToLowerInvariant());
	}
}
