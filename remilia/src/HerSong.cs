// HerSong.cs (Remilia): Loads her music and adds it to the music player.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using MelenitasDev.SoundsGood;
using MelenitasDev.SoundsGood.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace RemiliaScarlet;

[Extra("her own song")]
internal static class HerSong
{
	public const string Title = "RemiliaSeptette";

	public const string FileName = "septette.ogg";

	private const string Name = "Septette for a Dead Princess ［GaMetal Remix］";

	private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	private static AudioClip clip;

	public static bool IsReady { get; private set; }

	public static IEnumerator Load(string assets)
	{
		string text = Path.Combine(assets, "music", "septette.ogg");
		if (IsReady || !File.Exists(text))
		{
			yield break;
		}
		using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(text).AbsoluteUri, AudioType.OGGVORBIS))
		{
			((DownloadHandlerAudioClip)request.downloadHandler).compressed = true;
			yield return request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				ModBehaviour.Log("song: " + request.error);
				yield break;
			}
			clip = DownloadHandlerAudioClip.GetContent(request);
		}
		while ((bool)clip && (!GlobalVar.musicPlayerMgr || !GlobalVar.tp || !GlobalVar.tp.isInit))
		{
			yield return new WaitForSecondsRealtime(0.5f);
		}
		if ((bool)clip)
		{
			Guard.Run("her own song", Install);
		}
	}

	private static void Install()
	{
		clip.name = "RemiliaSeptette";
		clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
		AddToLibrary();
		IsReady = true;
		AddToMusicPlayer();
		ModBehaviour.Log("song: ready, " + Mathf.RoundToInt(clip.length) + " s");
	}

	private static void AddToLibrary()
	{
		MusicDataCollection musicDataCollection = ((AudioToolsLibrary)Field(typeof(AudioManager), "audioToolsLibrary").GetValue(null)).MusicDataCollection;
		((Dictionary<string, SoundData>)Field(typeof(MusicDataCollection), "musicTracksDictionary").GetValue(musicDataCollection))["RemiliaSeptette"] = new SoundData("RemiliaSeptette", new AudioClip[1] { clip }, CompressionPreset.AmbientMusic, forceToMono: false);
	}

	private static FieldInfo Field(Type type, string name)
	{
		return type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? throw new MissingFieldException(type.Name, name);
	}

	private static void AddToMusicPlayer()
	{
		MusicPlayerMgr musicPlayerMgr = GlobalVar.musicPlayerMgr;
		CharacterData.AddText("MusicRemiliaSeptette", InLettersOf(musicPlayerMgr.buttonPrefab.GetComponentInChildren<TMP_Text>(includeInactive: true)));
		MusicPlayer musicPlayer = CharacterData.Create<MusicPlayer>("RemiliaSeptette");
		musicPlayer.icon = Picture();
		CharacterData.Add(musicPlayer);
		typeof(MusicPlayerMgr).GetMethod("InitBtns", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.Invoke(musicPlayerMgr, null);
	}

	private static Sprite Picture()
	{
		MyCompanionUnit herself = myConfigMgr.instance.GetCompanionUnit("Remilia");
		if (!herself)
		{
			return CharacterData.Icon;
		}
		MusicPlayer musicPlayer = CharacterData.AllOf<MusicPlayer>().FirstOrDefault((MusicPlayer m) => m.title == herself.musicTitle);
		if (!musicPlayer || !musicPlayer.icon)
		{
			if (!herself.icon)
			{
				return CharacterData.Icon;
			}
			return herself.icon;
		}
		return musicPlayer.icon;
	}

	private static string InLettersOf(TMP_Text label)
	{
		TMP_FontAsset tMP_FontAsset = (label ? label.font : null);
		if (!tMP_FontAsset)
		{
			return "Septette for a Dead Princess ［GaMetal Remix］";
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = "Septette for a Dead Princess ［GaMetal Remix］";
		foreach (char c in text)
		{
			if (tMP_FontAsset.HasCharacter(c, searchFallbacks: true, tryAddCharacter: true))
			{
				stringBuilder.Append(c);
				continue;
			}
			switch (c)
			{
			case '［':
			case '］':
				stringBuilder.Append((c == '［') ? '(' : ')');
				break;
			default:
				stringBuilder.Append(' ');
				break;
			case '♦':
				break;
			}
		}
		return stringBuilder.ToString().Trim();
	}
}
