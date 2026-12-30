// RuneCircle.cs (Sakuya): The barrage rune circle, set up as a servant of the game.
using System;
using System.Collections.Generic;
using System.Reflection;
using Databrain.Blackboard;
using Invector;
using UnityEngine;
using UnityEngine.Events;

namespace SakuyaIzayoi;

[Extra("rune circle barrage")]
internal static class RuneCircle
{
	private const float SecondsBetweenShots = 0.2f;

	public static void GiveTo(myCharacter character, Transform vault)
	{
		myServant servant = myConfigMgr.instance.GetServant("Whispa");
		myServant myServant2 = (servant ? UnityEngine.Object.Instantiate(servant) : CharacterData.Create<myServant>("SakuyaCircle"));
		CharacterData.Stamp(myServant2, "SakuyaCircle");
		myServant2.modelPrefab = null;
		myServant2.scale = 1f;
		myServant2.attackInterval = 0.2f;
		myServant2.spwanPrefabs = new List<SpwanPrefab> { MakeShot(vault) };
		myServant2.scatterOffset = 0f;
		myServant2.isHolding = (myServant2.isBeam = false);
		myServant2.spwanPosOffset = Vector3.zero;
		myServant2.damage = (servant ? new vDamage(servant.damage) : new vDamage(10));
		myServant2.damage.damageType = "None";
		CharacterData.Add(myServant2);
		character.servant = myServant2;
	}

	private static SpwanPrefab MakeShot(Transform vault)
	{
		GameObject gameObject = new GameObject("SakuyaCircleShot");
		gameObject.transform.SetParent(vault, worldPositionStays: false);
		SpawnObjMgr spawnObjMgr = gameObject.AddComponent<SpawnObjMgr>();
		spawnObjMgr.usePool = true;
		spawnObjMgr.lifeTime = 0.1f;
		spawnObjMgr.shakeInfos = new List<SpawnObjMgr.shakeInfo>();
		spawnObjMgr.postEffectInfos = new List<SpawnObjMgr.postEffectInfo>();
		spawnObjMgr.onDisable = spawnObjMgr.onDisable ?? new UnityEvent();
		spawnObjMgr.onInterrupt = spawnObjMgr.onInterrupt ?? new UnityEvent();
		SpwanPrefab spwanPrefab = CharacterData.Create<SpwanPrefab>("SakuyaCircleShot");
		spwanPrefab.damageMultiplier = new DamageMultiplier();
		FieldInfo field = typeof(BlackboardGenericVariable<GameObject>).GetField("_value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			throw new MissingFieldException("BlackboardGenericVariable._value");
		}
		field.SetValue(spwanPrefab, gameObject);
		CharacterData.Add(spwanPrefab);
		return spwanPrefab;
	}
}
