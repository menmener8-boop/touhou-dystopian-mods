// BossTheme.cs (Remilia): Plays her theme in a boss's second phase.
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace RemiliaScarlet;

[Extra("boss theme")]
internal class BossTheme
{
	private const float LookEvery = 0.5f;

	private static readonly FieldInfo suwakoTrial = typeof(SuwakoMech).GetField("isInDpsMech", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly RemiliaCharacter remilia;

	private float nextLook;

	private static readonly Func<bool, bool> hasSong = HasSong;

	public BossTheme(RemiliaCharacter remilia)
	{
		this.remilia = remilia;
	}

	public void Update()
	{
		if (remilia.IsPlayed && !(Time.unscaledTime < nextLook))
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
		if (remilia.IsPlayed)
		{
			ModBehaviour.Log("boss: " + what);
			switch (what)
			{
			case "RemiliaMech2":
				remilia.StartCoroutine(Play(1.5f, suwako: false));
				break;
			case "YuyukoMech2":
				remilia.StartCoroutine(Play(1.3f, suwako: false));
				break;
			case "SuwakoDPSCheck":
				remilia.StartCoroutine(Play(0.1f, suwako: true));
				break;
			}
		}
	}

	private IEnumerator Play(float wait, bool suwako)
	{
		yield return new WaitForSeconds(wait);
		if (remilia.IsPlayed && !remilia.Input.cc.isDead && (bool)GlobalVar.musicMgr && (!suwako || IsSuwakoTrialOn()))
		{
			MusicMgr musicMgr = GlobalVar.musicMgr;
			string text = Theme();
			if (!string.IsNullOrEmpty(text) && (!(musicMgr.curMusicTitle == text) || !musicMgr.IsPlaying()))
			{
				ModBehaviour.Log("second phase: " + text);
				remilia.Say("BossSecondPhase");
				musicMgr.Play(text, MusicSourceType.Environment, 1f, 0f, loop: true);
			}
		}
	}

	private static string Theme()
	{
		if (Guard.Ask("her own song", hasSong, about: true, otherwise: false))
		{
			return "RemiliaSeptette";
		}
		MyCompanionUnit companionUnit = myConfigMgr.instance.GetCompanionUnit("Remilia");
		if (!companionUnit)
		{
			return null;
		}
		return companionUnit.musicTitle;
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
