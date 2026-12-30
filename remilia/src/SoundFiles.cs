// SoundFiles.cs (Remilia): Reads sound files from disk.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace RemiliaScarlet;

[Extra("sounds as OGG or MP3")]
internal static class SoundFiles
{
	public static IEnumerator Read(string file, Action<AudioClip> done)
	{
		AudioType audioType;
		if (file.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
		{
			audioType = AudioType.OGGVORBIS;
		}
		else
		{
			audioType = (file.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ? AudioType.MPEG : AudioType.WAV);
		}
		using UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(file).AbsoluteUri, audioType);
		yield return request.SendWebRequest();
		if (request.result != UnityWebRequest.Result.Success)
		{
			ModBehaviour.Log("sounds: " + request.error);
			yield break;
		}
		try
		{
			AudioClip content = DownloadHandlerAudioClip.GetContent(request);
			if ((bool)content && content.length > 0f)
			{
				done(content);
			}
		}
		catch (Exception e)
		{
			ModBehaviour.LogOnce("sound " + file, e);
		}
	}
}
