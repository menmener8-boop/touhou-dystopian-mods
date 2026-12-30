// ChargedBarrage.cs (Remilia): The charged barrage, set up as a servant of the game.
using System;
using System.Collections.Generic;
using System.Reflection;
using Databrain.Blackboard;
using Invector;
using UnityEngine;
using UnityEngine.Events;

namespace RemiliaScarlet;

[Extra("barrage")]
internal static class ChargedBarrage
{
	public const string Title = "RemiliaBarrage";

	public const string First = "RemiliaBarrageShot1";

	public const string Second = "RemiliaBarrageShot2";

	public static myServant GiveTo(myCharacter character, Transform vault)
	{
		myServant servant = myConfigMgr.instance.GetServant("Flan");
		myServant myServant2 = (servant ? UnityEngine.Object.Instantiate(servant) : CharacterData.Create<myServant>("RemiliaBarrage"));
		CharacterData.Stamp(myServant2, "RemiliaBarrage");
		myServant2.modelPrefab = null;
		myServant2.scale = 1f;
		myServant2.spwanPrefabs = new List<SpwanPrefab>
		{
			MakeShot("RemiliaBarrageShot1", vault),
			MakeShot("RemiliaBarrageShot2", vault)
		};
		myServant2.scatterOffset = 0f;
		myServant2.isHolding = true;
		myServant2.isBeam = false;
		myServant2.maxHoldingLevel = 1;
		myServant2.spwanPosOffset = Vector3.zero;
		myServant2.damage = (servant ? new vDamage(servant.damage) : new vDamage(10));
		myServant2.damage.damageType = "None";
		CharacterData.Add(myServant2);
		character.servant = myServant2;
		return myServant2;
	}

	private static SpwanPrefab MakeShot(string title, Transform vault)
	{
		GameObject gameObject = new GameObject(title);
		gameObject.transform.SetParent(vault, worldPositionStays: false);
		SpawnObjMgr spawnObjMgr = gameObject.AddComponent<SpawnObjMgr>();
		spawnObjMgr.usePool = true;
		spawnObjMgr.lifeTime = 0.1f;
		spawnObjMgr.shakeInfos = new List<SpawnObjMgr.shakeInfo>();
		spawnObjMgr.postEffectInfos = new List<SpawnObjMgr.postEffectInfo>();
		spawnObjMgr.onDisable = spawnObjMgr.onDisable ?? new UnityEvent();
		spawnObjMgr.onInterrupt = spawnObjMgr.onInterrupt ?? new UnityEvent();
		SpwanPrefab spwanPrefab = CharacterData.Create<SpwanPrefab>(title);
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
