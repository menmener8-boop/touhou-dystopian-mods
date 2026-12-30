// BossTheme.cs (Sakuya): Plays her theme in a boss's second phase.
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace SakuyaIzayoi;

[Extra("boss theme")]
internal class BossTheme
{
	private const float LookEvery = 0.5f;

	private static readonly FieldInfo suwakoTrial = typeof(SuwakoMech).GetField("isInDpsMech", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly SakuyaCharacter sakuya;

	private float nextLook;

	private static readonly Func<bool, bool> hasSong = HasSong;

	public BossTheme(SakuyaCharacter sakuya)
	{
		this.sakuya = sakuya;
	}

	public void Update()
	{
		if (sakuya.IsPlayed && !(Time.unscaledTime < nextLook))
		{
			nextLook = Time.unscaledTime + 0.5f;
			UnityEvent<string, Transform> unityEvent = ((GlobalVar.globalEvent != null) ? GlobalVar.globalEvent.playBossMech : null);
			if (unityEvent != null)
			{
				unityEvent.RemoveListener(OnBossMechanic);
				unityEvent.AddListener(OnBossMechanic);
			}
		}
	}

	private void OnBossMechanic(string what, Transform sender)
	{
		if (sakuya.IsPlayed)
		{
			ModBehaviour.Log("boss: " + what);
			switch (what)
			{
			case "RemiliaMech2":
				sakuya.StartCoroutine(Play(1.5f, suwako: false));
				break;
			case "YuyukoMech2":
				sakuya.StartCoroutine(Play(1.3f, suwako: false));
				break;
			case "SuwakoDPSCheck":
				sakuya.StartCoroutine(Play(0.1f, suwako: true));
				break;
			}
		}
	}

	private IEnumerator Play(float wait, bool suwako)
	{
		yield return new WaitForSeconds(wait);
		if (sakuya.IsPlayed && !sakuya.Input.cc.isDead && (bool)GlobalVar.musicMgr && (!suwako || IsSuwakoTrialOn()))
		{
			MusicMgr musicMgr = GlobalVar.musicMgr;
			string text = Theme();
			if (!string.IsNullOrEmpty(text) && (!(musicMgr.curMusicTitle == text) || !musicMgr.IsPlaying()))
			{
				ModBehaviour.Log("second phase: " + text);
				sakuya.Say("BossSecondPhase");
				musicMgr.Play(text, MusicSourceType.Environment, 1f, 0f, loop: true);
			}
		}
	}

	private static string Theme()
	{
		if (Guard.Ask("her own song", hasSong, about: true, otherwise: false))
		{
			return "SakuyaFloweringNight";
		}
		return "LunaDial";
	}

	[Extra("her own song")]
	private static bool HasSong(bool _)
	{
		return HerSong.IsReady;
	}

	private static bool IsSuwakoTrialOn()
	{
		SuwakoMech suwakoMech = UnityEngine.Object.FindObjectOfType<SuwakoMech>();
		if ((bool)suwakoMech)
		{
			if (!(suwakoTrial == null))
			{
				return (bool)suwakoTrial.GetValue(suwakoMech);
			}
			return true;
		}
		return false;
	}
}
