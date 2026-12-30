// Achievements.cs (Remilia): Keeps Steam achievements off while Remilia is played, and turns them back on after.
using System;
using System.Linq;
using System.Reflection;

namespace RemiliaScarlet;

[Extra("no Steam achievements while she is played")]
public class Achievements
{
	private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly FieldInfo list = typeof(AchievementMgr).GetField("AchievementDataDic", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? typeof(AchievementMgr).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((FieldInfo f) => f.FieldType.IsGenericType && !f.FieldType.IsValueType && f.FieldType.GetGenericArguments().Any((Type a) => a.Name.Contains("Achievement")));

	private AchievementMgr from;

	private object taken;

	public void Update(bool isPlayed)
	{
		AchievementMgr achievementMgr = GlobalVar.achievementMgr;
		if (!isPlayed)
		{
			GiveBack();
		}
		else
		{
			if (!achievementMgr)
			{
				return;
			}
			if (list == null)
			{
				Guard.Rest("no Steam achievements while she is played", "the game keeps its list of achievements somewhere else now");
				return;
			}
			object value = list.GetValue(achievementMgr);
			if (value != null)
			{
				from = achievementMgr;
				taken = value;
				list.SetValue(achievementMgr, null);
				ModBehaviour.Log("Steam achievements are off while she is played");
			}
		}
	}

	public void GiveBack()
	{
		if (taken != null)
		{
			if ((bool)from && list.GetValue(from) == null)
			{
				list.SetValue(from, taken);
				ModBehaviour.Log("Steam achievements are on again");
			}
			from = null;
			taken = null;
		}
	}
}
