// Pack.cs (Remilia): Reads the .anim files, including your replacements.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RemiliaScarlet;

public class Pack
{
	public const string OriginalFolder = "original";

	private const string Kind = ".anim";

	public string[] bones;

	public int[] parentOf;

	public Vector3[] restPositions;

	public byte[] movingBones;

	public byte[] stillBones;

	public int[] slotOf;

	public Dictionary<string, Clip> clips = new Dictionary<string, Clip>();

	public int replaced;

	public Clip this[string k] => clips[k];

	private float HipsAtRest => restPositions[Math.Max(0, IndexOf("hips"))].y;

	public int IndexOf(string b)
	{
		return Array.IndexOf(bones, b);
	}

	public static string StateOf(string folder)
	{
		return string.Join("|", (from f in FilesIn(folder)
			select f + new FileInfo(f).Length + "/" + File.GetLastWriteTimeUtc(f).Ticks).ToArray());
	}

	private static IEnumerable<string> FilesIn(string folder)
	{
		if (!Directory.Exists(folder))
		{
			return Enumerable.Empty<string>();
		}
		return Directory.GetFiles(folder, "*.anim", SearchOption.AllDirectories).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase);
	}

	public static Pack LoadFolder(string folder, Action<string> tell)
	{
		string originals = Path.Combine(folder, "original") + Path.DirectorySeparatorChar;
		string[] source = FilesIn(folder).ToArray();
		Pack[] array = source.Where((string f) => f.StartsWith(originals, StringComparison.OrdinalIgnoreCase)).Select(Load).ToArray();
		if (array.Length == 0)
		{
			throw new Exception("no animations in " + originals);
		}
		Pack pack = array.OrderByDescending((Pack p) => p.movingBones.Length).First();
		Pack[] array2 = array;
		foreach (Pack pack2 in array2)
		{
			Clip[] array3 = pack2.clips.Values.ToArray();
			foreach (Clip clip in array3)
			{
				pack.clips[clip.name] = pack.Fit(pack2, clip, null);
			}
		}
		foreach (string item in source.Where((string f) => !f.StartsWith(originals, StringComparison.OrdinalIgnoreCase)))
		{
			try
			{
				pack.Replace(Load(item), Path.GetFileNameWithoutExtension(item), tell);
			}
			catch (Exception ex)
			{
				tell("animations: cannot read " + Path.GetFileName(item) + ": " + ex.Message);
			}
		}
		return pack;
	}

	private void Replace(Pack one, string file, Action<string> tell)
	{
		foreach (Clip c in one.clips.Values)
		{
			string text = clips.Keys.FirstOrDefault((string k) => string.Equals(k, c.name, StringComparison.OrdinalIgnoreCase)) ?? ((one.clips.Count == 1) ? clips.Keys.FirstOrDefault((string k) => string.Equals(k, file, StringComparison.OrdinalIgnoreCase)) : null);
			if (text == null)
			{
				tell("animations: " + file + ".anim has a move called " + c.name + ", and there is none of that name to replace");
				continue;
			}
			Clip clip = clips[text];
			if (c.frameCount < 2)
			{
				tell("animations: " + c.name + " in " + file + ".anim is empty");
				continue;
			}
			if (Mathf.Abs(c.Length - clip.Length) > 0.02f)
			{
				tell("animations: " + text + " in " + file + ".anim is " + c.Length.ToString("0.00") + " s long, the original " + clip.Length.ToString("0.00") + " s. Its blows still land at the old moments");
			}
			Clip clip2 = Fit(one, c, clip);
			clip2.name = text;
			clip2.loop = clip.loop;
			clips[text] = clip2;
			replaced++;
			tell("animations: " + text + " comes from " + file + ".anim");
		}
	}

	private Clip Fit(Pack from, Clip c, Clip was)
	{
		if (Enumerable.SequenceEqual(from.bones, bones) && Enumerable.SequenceEqual(from.movingBones, movingBones) && Enumerable.SequenceEqual(from.stillBones, stillBones) && from.HipsAtRest == HipsAtRest)
		{
			return c;
		}
		float size = HipsAtRest / Mathf.Max(0.01f, from.HipsAtRest);
		Clip clip = new Clip
		{
			name = c.name,
			loop = c.loop,
			frameCount = c.frameCount
		};
		clip.travel = c.travel.Select((Vector2 v) => new Vector2(v.x * size, v.y * size)).ToArray();
		clip.hips = c.hips.Select((Vector3 v) => new Vector3(v.x * size, v.y * size, v.z * size)).ToArray();
		int num = movingBones.Length;
		clip.rotations = new Quaternion[clip.frameCount * num];
		clip.stillRotations = new Quaternion[stillBones.Length];
		for (int num2 = 0; num2 < bones.Length; num2++)
		{
			int num3 = ((num2 < num) ? movingBones[num2] : stillBones[num2 - num]);
			int num4 = from.IndexOf(bones[num3]);
			if (num2 >= num)
			{
				ref Quaternion reference = ref clip.stillRotations[num2 - num];
				Quaternion quaternion;
				if (num4 >= 0)
				{
					quaternion = from.RotationIn(c, 0, num4);
				}
				else
				{
					quaternion = ((was != null) ? RotationIn(was, 0, num3) : Quaternion.identity);
				}
				reference = quaternion;
				continue;
			}
			for (int num5 = 0; num5 < clip.frameCount; num5++)
			{
				ref Quaternion reference2 = ref clip.rotations[num5 * num + num2];
				Quaternion quaternion2;
				if (num4 >= 0)
				{
					quaternion2 = from.RotationIn(c, num5, num4);
				}
				else
				{
					quaternion2 = ((was != null) ? RotationIn(was, Mathf.Min(num5, was.frameCount - 1), num3) : Quaternion.identity);
				}
				reference2 = quaternion2;
			}
		}
		return clip;
	}

	public static Pack Load(string path)
	{
		using BinaryReader binaryReader = new BinaryReader(File.OpenRead(path));
		if (new string(binaryReader.ReadChars(4)) != "SKY1")
		{
			throw new Exception("bad animation file " + path);
		}
		Pack pack = new Pack();
		int num = binaryReader.ReadInt32();
		int num2 = binaryReader.ReadInt32();
		int num3 = binaryReader.ReadInt32();
		pack.bones = new string[num];
		pack.parentOf = new int[num];
		pack.restPositions = new Vector3[num];
		pack.slotOf = new int[num];
		for (int i = 0; i < num; i++)
		{
			pack.bones[i] = binaryReader.ReadString();
			pack.parentOf[i] = binaryReader.ReadSByte();
			pack.restPositions[i] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
		}
		pack.movingBones = binaryReader.ReadBytes(num2);
		pack.stillBones = binaryReader.ReadBytes(num - num2);
		for (int j = 0; j < num2; j++)
		{
			pack.slotOf[pack.movingBones[j]] = j;
		}
		for (int k = 0; k < num - num2; k++)
		{
			pack.slotOf[pack.stillBones[k]] = -1 - k;
		}
		for (int l = 0; l < num3; l++)
		{
			Clip clip = new Clip
			{
				name = binaryReader.ReadString(),
				loop = (binaryReader.ReadInt32() != 0),
				frameCount = binaryReader.ReadInt32()
			};
			clip.travel = new Vector2[clip.frameCount];
			clip.hips = new Vector3[clip.frameCount];
			for (int m = 0; m < clip.frameCount; m++)
			{
				clip.travel[m] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
			}
			for (int n = 0; n < clip.frameCount; n++)
			{
				clip.hips[n] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			}
			clip.rotations = Quats(binaryReader, clip.frameCount * num2);
			clip.stillRotations = Quats(binaryReader, num - num2);
			pack.clips[clip.name] = clip;
		}
		return pack;
	}

	private static Quaternion[] Quats(BinaryReader r, int n)
	{
		Quaternion[] array = new Quaternion[n];
		for (int i = 0; i < n; i++)
		{
			array[i] = new Quaternion((float)r.ReadInt16() * (1f / 32767f), (float)r.ReadInt16() * (1f / 32767f), (float)r.ReadInt16() * (1f / 32767f), (float)r.ReadInt16() * (1f / 32767f));
		}
		return array;
	}

	public Quaternion RotationIn(Clip c, int frame, int b)
	{
		if (slotOf[b] >= 0)
		{
			return c.rotations[frame * movingBones.Length + slotOf[b]];
		}
		return c.stillRotations[-1 - slotOf[b]];
	}

	public Quaternion LocalRotation(Clip c, float t, int b)
	{
		int num = slotOf[b];
		if (num < 0)
		{
			return c.stillRotations[-1 - num];
		}
		c.FramesAt(t, out var i, out var j, out var u);
		int num2 = movingBones.Length;
		return Quaternion.Slerp(c.rotations[i * num2 + num], c.rotations[j * num2 + num], u);
	}
}
