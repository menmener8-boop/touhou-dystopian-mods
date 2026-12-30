// Voices.cs (Remilia): Voice line slots and playback.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

namespace RemiliaScarlet;

public class Voices
{
	private class Slot
	{
		public float volume = 1f;

		public float chance = 1f;

		public float cooldown = 1f;

		public float delay;

		public bool interrupt;

		public readonly List<string> files = new List<string>();

		public readonly List<AudioClip> takes = new List<AudioClip>();

		public int last = -1;

		public float next;
	}

	private readonly Dictionary<string, Slot> slots = new Dictionary<string, Slot>(StringComparer.OrdinalIgnoreCase);

	private readonly AudioSource source;

	private readonly MonoBehaviour host;

	private Coroutine loading;

	private Coroutine waiting;

	public int Count { get; private set; }

	public int Names => slots.Count;

	public Voices(MonoBehaviour owner, Transform parent)
	{
		host = owner;
		GameObject gameObject = new GameObject("remilia voice");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		source = gameObject.AddComponent<AudioSource>();
		source.playOnAwake = false;
		source.spatialBlend = 0f;
		source.priority = 32;
	}

	public void Route(AudioMixerGroup g)
	{
		source.outputAudioMixerGroup = g;
	}

	public void Load(IEnumerable<string> folders)
	{
		Clear();
		foreach (string folder in folders)
		{
			if (Directory.Exists(folder))
			{
				try
				{
					ReadFolder(folder);
				}
				catch (Exception e)
				{
					ModBehaviour.LogOnce("voices in " + folder, e);
				}
			}
		}
		if (slots.Values.Any((Slot s) => s.files.Count > 0))
		{
			loading = host.StartCoroutine(LoadFiles());
		}
		else
		{
			ModBehaviour.Log("voice lines: " + slots.Count + " slots, no recordings");
		}
	}

	private void Clear()
	{
		if (loading != null)
		{
			host.StopCoroutine(loading);
		}
		loading = null;
		Hush();
		foreach (Slot value in slots.Values)
		{
			foreach (AudioClip take in value.takes)
			{
				if ((bool)take)
				{
					UnityEngine.Object.Destroy(take);
				}
			}
		}
		slots.Clear();
		Count = 0;
	}

	private void ReadFolder(string dir)
	{
		string path = Path.Combine(dir, "voices.ini");
		if (!File.Exists(path))
		{
			return;
		}
		string[] all = Directory.GetFiles(dir, "*.wav", SearchOption.AllDirectories);
		Slot s = null;
		string name = null;
		bool named = false;
		new List<KeyValuePair<string, Slot>>();
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[' && text[text.Length - 1] == ']')
			{
				Close();
				name = text.Substring(1, text.Length - 2).Trim();
				named = false;
				if (!slots.TryGetValue(name, out s))
				{
					slots[name] = (s = new Slot());
				}
				continue;
			}
			int num = text.IndexOf('=');
			if (num < 0 || s == null)
			{
				continue;
			}
			string text2 = text.Substring(0, num).Trim().ToLowerInvariant();
			string text3 = text.Substring(num + 1).Trim();
			switch (text2)
			{
			case "files":
			{
				if (text3.Length == 0)
				{
					break;
				}
				named = true;
				s.files.Clear();
				string[] array2 = text3.Split(',');
				for (int j = 0; j < array2.Length; j++)
				{
					string text4 = array2[j].Trim();
					if (text4.Length != 0)
					{
						text4 = Path.Combine(dir, text4);
						if (File.Exists(text4))
						{
							s.files.Add(text4);
						}
						else
						{
							ModBehaviour.Log("voice line " + name + ": no file " + text4);
						}
					}
				}
				break;
			}
			case "volume":
				s.volume = Mathf.Clamp(Num(text3, s.volume), 0f, 1f);
				break;
			case "chance":
				s.chance = Mathf.Clamp01(Num(text3, s.chance));
				break;
			case "cooldown":
				s.cooldown = Mathf.Max(0f, Num(text3, s.cooldown));
				break;
			case "delay":
				s.delay = Mathf.Max(0f, Num(text3, s.delay));
				break;
			case "interrupt":
				s.interrupt = text3.StartsWith("y", StringComparison.OrdinalIgnoreCase) || text3.StartsWith("t", StringComparison.OrdinalIgnoreCase) || text3 == "1";
				break;
			}
		}
		Close();
		void Close()
		{
			if (!((s == null) | named))
			{
				List<string> list = (from f in all.Where((string f) =>
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(f);
						return fileNameWithoutExtension.Equals(name, StringComparison.OrdinalIgnoreCase) || fileNameWithoutExtension.StartsWith(name + "_", StringComparison.OrdinalIgnoreCase);
					})
					orderby f
					select f).ToList();
				if (list.Count > 0)
				{
					s.files.Clear();
					s.files.AddRange(list);
				}
			}
		}
	}

	private static float Num(string s, float or)
	{
		if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return or;
		}
		return result;
	}

	private IEnumerator LoadFiles()
	{
		KeyValuePair<string, Slot>[] array = slots.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, Slot> kv = array[i];
			foreach (string file in kv.Value.files)
			{
				AudioClip audioClip = null;
				try
				{
					audioClip = Audio.FromWav(Path.GetFileNameWithoutExtension(file), File.ReadAllBytes(file));
				}
				catch (Exception e)
				{
					ModBehaviour.LogOnce("voice file " + file, e);
				}
				if ((bool)audioClip)
				{
					kv.Value.takes.Add(audioClip);
					Count++;
				}
				else
				{
					ModBehaviour.Log("voice line " + kv.Key + ": cannot read " + file + " (needs a WAV, 16, 24 or 32 bit)");
				}
				yield return null;
			}
		}
		loading = null;
		ModBehaviour.Log("voice lines: " + slots.Count + " slots, " + Count + " recordings");
	}

	public void Say(string name)
	{
		if (Count != 0 && slots.TryGetValue(name, out var value) && value.takes.Count != 0 && !(Time.time < value.next) && !(UnityEngine.Random.value > value.chance) && ((!source.isPlaying && waiting == null) || value.interrupt))
		{
			value.next = Time.time + value.cooldown;
			Hush();
			int num = UnityEngine.Random.Range(0, value.takes.Count);
			if (num == value.last)
			{
				num = (num + 1) % value.takes.Count;
			}
			value.last = num;
			if (value.delay > 0f)
			{
				waiting = host.StartCoroutine(Wait(value.delay, value.takes[num], value.volume));
			}
			else
			{
				Speak(value.takes[num], value.volume);
			}
		}
	}

	private IEnumerator Wait(float t, AudioClip c, float v)
	{
		yield return new WaitForSeconds(t);
		waiting = null;
		Speak(c, v);
	}

	private void Speak(AudioClip c, float v)
	{
		source.clip = c;
		source.volume = v;
		source.Play();
	}

	public void Hush()
	{
		if (waiting != null)
		{
			host.StopCoroutine(waiting);
		}
		waiting = null;
		if ((bool)source)
		{
			source.Stop();
		}
	}
}
