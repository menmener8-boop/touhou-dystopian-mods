// Audio.cs (Remilia): Loads and plays her sound effects, including replacement files.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

namespace RemiliaScarlet;

public class Audio
{
	public class Slot
	{
		public float volume = 1f;

		public float pitch = 1f;

		public float gap = 0.03f;

		public readonly List<string> files = new List<string>();

		public bool original;

		internal readonly List<AudioClip> takes = new List<AudioClip>();

		internal int last = -1;

		internal float at = -9f;

		public bool MayBegin(float since)
		{
			return since >= gap;
		}
	}

	private class StandIn
	{
		public string[] tags;

		public float volume;

		public float beneath;

		public float gap;

		public float at = -9f;
	}

	public const string SettingsFile = "sounds.ini";

	public const string OriginalFolder = "original";

	private static readonly string[] Kinds = new string[3] { ".wav", ".ogg", ".mp3" };

	private readonly MonoBehaviour host;

	private readonly AudioSource[] sources = new AudioSource[28];

	private readonly Dictionary<string, StandIn> standIns = new Dictionary<string, StandIn>();

	private Dictionary<string, Slot> slots = new Dictionary<string, Slot>();

	private string readFrom;

	private Coroutine loading;

	private int next;

	public int Count { get; private set; }

	public Audio(MonoBehaviour owner, Transform parent)
	{
		host = owner;
		for (int i = 0; i < sources.Length; i++)
		{
			GameObject gameObject = new GameObject("remilia sound");
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			AudioSource audioSource = (sources[i] = gameObject.AddComponent<AudioSource>());
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = 0.25f;
			audioSource.minDistance = 8f;
			audioSource.maxDistance = 70f;
			audioSource.dopplerLevel = 0f;
			audioSource.priority = 64;
		}
	}

	public void Route(AudioMixerGroup g)
	{
		AudioSource[] array = sources;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].outputAudioMixerGroup = g;
		}
	}

	public void Load(IEnumerable<string> folders)
	{
		string[] array = folders.Where(Directory.Exists).ToArray();
		string text = string.Join("|", array.SelectMany(Listing).ToArray());
		if (text == readFrom)
		{
			return;
		}
		readFrom = text;
		if (loading != null)
		{
			host.StopCoroutine(loading);
			loading = null;
		}
		AudioSource[] array2 = sources;
		foreach (AudioSource obj in array2)
		{
			obj.Stop();
			obj.clip = null;
		}
		foreach (AudioClip item in slots.Values.SelectMany((Slot s) => s.takes))
		{
			if ((bool)item)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		Count = 0;
		slots = Find(array, ModBehaviour.Log);
		if (slots.Values.Any((Slot s) => s.files.Count > 0))
		{
			loading = host.StartCoroutine(Open(slots));
		}
		else
		{
			ModBehaviour.Log("sounds: " + slots.Count + " moments, no recordings");
		}
	}

	private static IEnumerable<string> Listing(string folder)
	{
		return from f in Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
			orderby f
			select f + new FileInfo(f).Length + "/" + File.GetLastWriteTimeUtc(f).Ticks;
	}

	public static Dictionary<string, Slot> Find(IEnumerable<string> folders, Action<string> tell)
	{
		Dictionary<string, Slot> slots = new Dictionary<string, Slot>();
		foreach (string folder in folders)
		{
			string path = Path.Combine(folder, "sounds.ini");
			if (File.Exists(path))
			{
				ReadSettings(File.ReadAllLines(path), slots);
			}
			string originals = Path.Combine(folder, "original") + Path.DirectorySeparatorChar;
			string[] source = (from f in Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
				where Kinds.Contains(Path.GetExtension(f).ToLowerInvariant())
				select f).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase).ToArray();
			Take(source.Where((string f) => f.StartsWith(originals, StringComparison.OrdinalIgnoreCase)), original: true);
			Take(source.Where((string f) => !f.StartsWith(originals, StringComparison.OrdinalIgnoreCase)), original: false);
		}
		return slots;
		void Take(IEnumerable<string> files, bool original)
		{
			HashSet<Slot> hashSet = new HashSet<Slot>();
			foreach (string file in files)
			{
				string text = SlotOf(Path.GetFileNameWithoutExtension(file), slots.Keys);
				if (text == null)
				{
					tell("sounds: " + Path.GetFileName(file) + " is not called like any moment, so it is never heard. The names are in sounds.ini");
				}
				else
				{
					Slot slot = slots[text];
					if (hashSet.Add(slot))
					{
						slot.files.Clear();
						slot.original = original;
					}
					slot.files.Add(file);
				}
			}
		}
	}

	public static string SlotOf(string file, ICollection<string> slots)
	{
		string text = file.Trim().ToLowerInvariant().Replace(' ', '_')
			.Replace('-', '_')
			.Replace("(", "_")
			.Replace(")", "");
		while (text.Contains("__"))
		{
			text = text.Replace("__", "_");
		}
		text = text.Trim('_');
		if (slots.Contains(text))
		{
			return text;
		}
		int num = text.LastIndexOf('_');
		if (num <= 0 || !text.Substring(num + 1).All(char.IsDigit))
		{
			return null;
		}
		text = text.Substring(0, num);
		if (!slots.Contains(text))
		{
			return null;
		}
		return text;
	}

	public static void ReadSettings(IEnumerable<string> lines, Dictionary<string, Slot> slots)
	{
		Slot value = null;
		foreach (string line in lines)
		{
			string text = line.Trim();
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[' && text[text.Length - 1] == ']')
			{
				string key = text.Substring(1, text.Length - 2).Trim().ToLowerInvariant();
				if (!slots.TryGetValue(key, out value))
				{
					value = (slots[key] = new Slot());
				}
				continue;
			}
			int num = text.IndexOf('=');
			if (num >= 0 && value != null && float.TryParse(text.Substring(num + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				switch (text.Substring(0, num).Trim().ToLowerInvariant())
				{
				case "volume":
					value.volume = Mathf.Clamp(result, 0f, 2f);
					break;
				case "pitch":
					value.pitch = Mathf.Clamp(result, 0.1f, 3f);
					break;
				case "gap":
					value.gap = Mathf.Clamp(result, 0f, 10f);
					break;
				}
			}
		}
	}

	private IEnumerator Open(Dictionary<string, Slot> all)
	{
		KeyValuePair<string, Slot>[] array = all.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, Slot> kv = array[i];
			foreach (string file in kv.Value.files)
			{
				AudioClip clip = null;
				if (file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						clip = FromWav(kv.Key, File.ReadAllBytes(file));
					}
					catch (Exception e)
					{
						ModBehaviour.LogOnce("sound " + file, e);
					}
				}
				if (!clip)
				{
					IEnumerator reads = null;
					Guard.Run("sounds as OGG or MP3", () =>
					{
						reads = SoundFiles.Read(file, (AudioClip c) =>
						{
							clip = c;
						});
					});
					if (reads != null)
					{
						yield return host.StartCoroutine(reads);
					}
				}
				if ((bool)clip)
				{
					kv.Value.takes.Add(clip);
					Count++;
				}
				else
				{
					ModBehaviour.Log("sounds: cannot read " + file + " (WAV, OGG or MP3 is needed)");
				}
				yield return null;
			}
		}
		loading = null;
		ModBehaviour.Log("sounds: " + all.Count + " moments, " + Enumerable.Count(all.Values, (Slot s) => s.takes.Count > 0) + " of them with a recording, " + Count + " recordings in all");
	}

	public void LetTheGameStandIn(string name, IEnumerable<string> tags, float volume, float gap, float beneath = 0f)
	{
		string[] array = tags.Where((string t) => !string.IsNullOrEmpty(t)).Distinct().ToArray();
		if (array.Length != 0)
		{
			standIns[name] = new StandIn
			{
				tags = array,
				volume = volume,
				gap = gap,
				beneath = beneath
			};
		}
	}

	public void Play(string name, Vector3 at, float volume, float pitch)
	{
		float unscaledTime = Time.unscaledTime;
		if (!slots.TryGetValue(name, out var value) || value.takes.Count == 0)
		{
			if (standIns.TryGetValue(name, out var value2))
			{
				PlayTheGames(value2, at, value2.volume * volume);
			}
			return;
		}
		if (value.original && standIns.TryGetValue(name, out var value3) && value3.beneath > 0f)
		{
			PlayTheGames(value3, at, value3.beneath * volume);
		}
		if (!value.MayBegin(unscaledTime - value.at))
		{
			return;
		}
		value.at = unscaledTime;
		int num = UnityEngine.Random.Range(0, value.takes.Count);
		if (num == value.last)
		{
			num = (num + 1) % value.takes.Count;
		}
		value.last = num;
		AudioSource audioSource = null;
		for (int i = 0; i < sources.Length; i++)
		{
			if (!(audioSource == null))
			{
				break;
			}
			AudioSource audioSource2 = sources[(next + i) % sources.Length];
			if (!audioSource2.isPlaying)
			{
				audioSource = audioSource2;
				next = (next + i + 1) % sources.Length;
			}
		}
		if (audioSource == null)
		{
			audioSource = sources[next];
			next = (next + 1) % sources.Length;
		}
		audioSource.transform.position = at;
		audioSource.clip = value.takes[num];
		audioSource.volume = Mathf.Clamp01(volume * value.volume);
		audioSource.pitch = pitch * value.pitch;
		audioSource.Play();
	}

	private static void PlayTheGames(StandIn theirs, Vector3 at, float volume)
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime - theirs.at >= theirs.gap)
		{
			theirs.at = unscaledTime;
			string tag = theirs.tags[UnityEngine.Random.Range(0, theirs.tags.Length)];
			Guard.Run("sounds of the game", () =>
			{
				PlayTheirs(tag, at, volume);
			});
		}
	}

	[Extra("sounds of the game")]
	private static void PlayTheirs(string tag, Vector3 at, float volume)
	{
		myUtils.instance.PlaySound(tag, at, volume);
	}

	public static AudioClip FromWav(string name, byte[] b)
	{
		if (b.Length < 44)
		{
			return null;
		}
		int num = BitConverter.ToInt16(b, 22);
		int num2 = BitConverter.ToInt32(b, 24);
		int bits = BitConverter.ToInt16(b, 34);
		int i;
		int num3;
		for (i = 12; i + 8 <= b.Length && (b[i] != 100 || b[i + 1] != 97 || b[i + 2] != 116 || b[i + 3] != 97); i += ((num3 < 0) ? b.Length : (8 + num3 + (num3 & 1))))
		{
			num3 = BitConverter.ToInt32(b, i + 4);
		}
		if (i + 8 > b.Length || i < 0 || num < 1 || num > 8 || num2 < 4000)
		{
			return null;
		}
		float[] array = Samples(b, i + 8, Math.Min(BitConverter.ToInt32(b, i + 4), b.Length - i - 8), bits, BitConverter.ToInt16(b, 20));
		if (array == null || array.Length < num)
		{
			return null;
		}
		int num4 = array.Length;
		AudioClip audioClip = AudioClip.Create("remilia " + name, num4 / num, num, num2, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	public static float[] Samples(byte[] b, int at, int bytes, int bits, int format)
	{
		int num = bits / 8;
		if (num < 2 || num > 4 || bytes < num)
		{
			return null;
		}
		if (format == -2)
		{
			format = BitConverter.ToInt16(b, 44);
		}
		if (format != 1 && format != 3)
		{
			return null;
		}
		float[] array = new float[bytes / num];
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = at + i * num;
			array[i] = num switch
			{
				3 => (float)(((b[num2] << 8) | (b[num2 + 1] << 16) | (b[num2 + 2] << 24)) >> 8) / 8388608f, 
				2 => (float)BitConverter.ToInt16(b, num2) / 32768f, 
				_ => (format == 3) ? BitConverter.ToSingle(b, num2) : ((float)BitConverter.ToInt32(b, num2) / 2.1474836E+09f), 
			};
		}
		return array;
	}
}
