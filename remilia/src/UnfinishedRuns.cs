// UnfinishedRuns.cs (Remilia): Keeps her talents safe in unfinished runs.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace RemiliaScarlet;

[Extra("unfinished runs")]
public static class UnfinishedRuns
{
	private const string Key = "RemiliaScarlet.Run";

	private static readonly FieldInfo currentSave = typeof(TempSaveMgr).GetField("curTempSaveData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo shallowCopy = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

	private static TempSaveMgr.TempSaveData lastSeen;

	public static void Watch(bool isPlayed)
	{
		TempSaveMgr tempSaveMgr = GlobalVar.tempSaveMgr;
		if (!tempSaveMgr || currentSave == null || !CharacterData.Ready)
		{
			return;
		}
		TempSaveMgr.TempSaveData tempSaveData = (TempSaveMgr.TempSaveData)currentSave.GetValue(tempSaveMgr);
		if (tempSaveData == null || tempSaveData == lastSeen)
		{
			return;
		}
		lastSeen = tempSaveData;
		if (tempSaveData.isValid && tempSaveData.playerTalentDic != null)
		{
			if (!GlobalVar.isInRaid)
			{
				GiveBack(tempSaveData);
			}
			else if (isPlayed)
			{
				SetAside(tempSaveData);
			}
		}
	}

	private static void SetAside(TempSaveMgr.TempSaveData save)
	{
		List<KeyValuePair<string, int>> list = save.playerTalentDic.Where((KeyValuePair<string, int> t) => TalentNames.Include(t.Key)).ToList();
		if (list.Count != 0)
		{
			PlayerPrefs.SetString("RemiliaScarlet.Run", Pack(Fingerprint(save), list));
			PlayerPrefs.Save();
			TempSaveMgr.TempSaveData tempSaveData = (TempSaveMgr.TempSaveData)shallowCopy.Invoke(save, null);
			tempSaveData.playerTalentDic = save.playerTalentDic.Where((KeyValuePair<string, int> t) => !TalentNames.Include(t.Key)).ToDictionary((KeyValuePair<string, int> t) => t.Key, (KeyValuePair<string, int> t) => t.Value);
			GlobalVar.saveMgr.SaveTempSaveData(tempSaveData);
		}
	}

	private static void GiveBack(TempSaveMgr.TempSaveData save)
	{
		if (!Unpack(PlayerPrefs.GetString("RemiliaScarlet.Run", ""), Fingerprint(save), out var talents))
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<string, int> item in talents)
		{
			if (TalentNames.Include(item.Key) && !save.playerTalentDic.ContainsKey(item.Key))
			{
				save.playerTalentDic[item.Key] = item.Value;
				num++;
			}
		}
		if (num > 0)
		{
			ModBehaviour.Log("unfinished run: " + num + " of her talents returned");
		}
	}

	private static string Fingerprint(TempSaveMgr.TempSaveData save)
	{
		return save.mission + "|" + save.level + "|" + save.gold;
	}

	public static string Pack(string fingerprint, IEnumerable<KeyValuePair<string, int>> talents)
	{
		return fingerprint + ";" + string.Join(";", talents.Select((KeyValuePair<string, int> t) => t.Key + "=" + t.Value));
	}

	public static bool Unpack(string text, string fingerprint, out Dictionary<string, int> talents)
	{
		talents = new Dictionary<string, int>();
		string[] array = (text ?? "").Split(';');
		if (array[0] != fingerprint)
		{
			return false;
		}
		foreach (string item in array.Skip(1))
		{
			int num = item.IndexOf('=');
			if (num > 0 && int.TryParse(item.Substring(num + 1), out var result) && result > 0)
			{
				talents[item.Substring(0, num)] = result;
			}
		}
		return true;
	}
}
