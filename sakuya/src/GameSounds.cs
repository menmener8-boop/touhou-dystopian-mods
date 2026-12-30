// GameSounds.cs (Sakuya): Borrows sounds from the game.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SakuyaIzayoi;

[Extra("sounds of the game")]
internal static class GameSounds
{
	public static void Borrow(Audio sounds)
	{
		MeleeWeapon meleeWeapon = myConfigMgr.instance.GetMeleeWeapon("GhostKatana");
		if ((bool)meleeWeapon)
		{
			List<AudioPlayer> players = PlayersIn(SpawnedBy(meleeWeapon.comboTricks.Take(2), "Slash"));
			List<AudioPlayer> players2 = PlayersIn(SpawnedBy(meleeWeapon.holdingTricks.Concat(new myTrick[1] { meleeWeapon.comboTricks.Last() }), "Slash Long"));
			HitPrefab hitPrefab = ((meleeWeapon.damage != null) ? myConfigMgr.instance.GetHitPrefab(meleeWeapon.damage.damageType) : null);
			List<AudioPlayer> list = PlayersIn(new GameObject[1] { hitPrefab ? hitPrefab.Value : null });
			string[] array = new string[3] { "swish1", "swish2", "swish3" };
			foreach (string name in array)
			{
				LetStandIn(sounds, name, players, 0.07f, 0.45f);
			}
			LetStandIn(sounds, "cleave", players2, 0.07f, 0.5f);
			if (list.Count > 0)
			{
				LetStandIn(sounds, "hit", list, 0.035f, 0f);
			}
			else
			{
				sounds.LetTheGameStandIn("hit", new string[1] { "SowrdHit" }, 1f, 0.035f);
			}
			ModBehaviour.Log("sounds of the game: light " + string.Join("/", Tags(players)) + ", heavy " + string.Join("/", Tags(players2)) + ", hit " + string.Join("/", Tags(list)));
		}
	}

	private static void LetStandIn(Audio sounds, string name, List<AudioPlayer> players, float gap, float beneath)
	{
		if (players.Count > 0)
		{
			sounds.LetTheGameStandIn(name, Tags(players), players.Last().vol, gap, beneath);
		}
	}

	private static string[] Tags(IEnumerable<AudioPlayer> players)
	{
		return players.Select((AudioPlayer p) => p.soundTag).Distinct().ToArray();
	}

	private static List<AudioPlayer> PlayersIn(IEnumerable<GameObject> prefabs)
	{
		return (from p in prefabs.Where((GameObject g) => g).SelectMany((GameObject g) => g.GetComponentsInChildren<AudioPlayer>(includeInactive: true))
			where !string.IsNullOrEmpty(p.soundTag)
			select p).ToList();
	}

	private static IEnumerable<GameObject> SpawnedBy(IEnumerable<myTrick> tricks, string nameStart)
	{
		return from task in tricks.Where((myTrick t) => (bool)t && t.spwanTasks != null).SelectMany((myTrick t) => t.spwanTasks)
			where (bool)task.spwanPrefab && task.spwanPrefab.title.StartsWith(nameStart, StringComparison.Ordinal)
			select task.spwanPrefab.Value;
	}
}
