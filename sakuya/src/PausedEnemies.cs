// PausedEnemies.cs (Sakuya): Stops single enemies after a parry.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SakuyaIzayoi;

[Extra("pausing a parried enemy")]
internal class PausedEnemies
{
	private class Paused
	{
		public Transform transform;

		public HeldEnemy enemy;

		public float left;

		public Action over;
	}

	private const float ShareForBosses = 0.5f;

	private readonly List<Paused> paused = new List<Paused>();

	public float Pause(Transform who, float seconds, Action over)
	{
		AIUnitMgr unit = who.GetComponentInParent<AIUnitMgr>();
		if (!GameWorld.IsAlive(unit))
		{
			return 0f;
		}
		if (unit == GlobalVar.curBossUnit)
		{
			seconds *= 0.5f;
		}
		Paused paused = this.paused.Find((Paused p) => p.transform == unit.transform);
		if (paused != null)
		{
			paused.left = Mathf.Max(paused.left, seconds);
			paused.over = over;
			return paused.left;
		}
		Paused paused2 = new Paused
		{
			transform = unit.transform,
			enemy = HeldEnemy.Prepare(unit),
			left = seconds,
			over = over
		};
		this.paused.Add(paused2);
		paused2.enemy.Hold();
		return seconds;
	}

	public void Update(bool everythingIsStill)
	{
		for (int num = this.paused.Count - 1; num >= 0; num--)
		{
			Paused paused = this.paused[num];
			if (!everythingIsStill)
			{
				paused.left -= Time.deltaTime;
			}
			if (paused.left <= 0f || !paused.enemy.IsAlive)
			{
				LetGo(num);
			}
		}
	}

	private void LetGo(int i)
	{
		Paused paused = this.paused[i];
		this.paused.RemoveAt(i);
		Guard.Undo("pausing a parried enemy", paused.enemy.Release);
		paused.over?.Invoke();
	}

	public void KeepInPlace()
	{
		foreach (Paused item in paused)
		{
			item.enemy.PauseTweens();
			item.enemy.KeepInPlace();
		}
	}

	public void ReleaseAll()
	{
		for (int num = paused.Count - 1; num >= 0; num--)
		{
			LetGo(num);
		}
	}
}
