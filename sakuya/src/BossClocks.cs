// BossClocks.cs (Sakuya): Holds back boss scenes and countdowns while time is stopped.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DG.Tweening;
using UnityEngine;

namespace SakuyaIzayoi;

[Extra("boss countdowns in stopped time")]
internal class BossClocks
{
	private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly FieldInfo[] countdowns = (from name in new string[2] { "dpsKillCubeAnimSeq", "dpsLoopSeq" }
		select typeof(SuwakoMech).GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) into field
		where field != null
		select field).ToArray();

	private readonly List<Tween> paused = new List<Tween>();

	private SuwakoMech suwako;

	public void Begin()
	{
		suwako = (((bool)GlobalVar.curBossUnit && GlobalVar.isInBattle) ? Object.FindObjectOfType<SuwakoMech>() : null);
		PauseNew();
	}

	public void PauseNew()
	{
		if (!suwako)
		{
			return;
		}
		FieldInfo[] array = countdowns;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetValue(suwako) is Tween { active: not false } tween && tween.IsPlaying())
			{
				tween.Pause();
				paused.Add(tween);
			}
		}
	}

	public void Release()
	{
		foreach (Tween item in paused)
		{
			if (item != null && item.active)
			{
				item.Play();
			}
		}
		paused.Clear();
		suwako = null;
	}
}
