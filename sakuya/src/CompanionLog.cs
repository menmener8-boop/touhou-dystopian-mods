// CompanionLog.cs (Sakuya): Writes link attack events to the log.
namespace SakuyaIzayoi;

[Extra("companion log")]
internal class CompanionLog
{
	private const int BondNeeded = 5;

	private readonly SakuyaCharacter sakuya;

	private bool fighting;

	public CompanionLog(SakuyaCharacter sakuya)
	{
		this.sakuya = sakuya;
		GlobalVar.globalEvent.onLinkAttack.AddListener(() =>
		{
			if (this.sakuya.IsPlayed)
			{
				ModBehaviour.Log("link attack released");
			}
		});
	}

	public void Update()
	{
		if (GlobalVar.isInBattle == fighting)
		{
			return;
		}
		fighting = GlobalVar.isInBattle;
		CompanionMgr companionMgr = GlobalVar.companionMgr;
		if (fighting && (bool)companionMgr && sakuya.IsPlayed)
		{
			string curCompanionTitle = companionMgr.GetCurCompanionTitle();
			if (string.IsNullOrEmpty(curCompanionTitle))
			{
				ModBehaviour.Log("link attack: no companion was chosen");
				return;
			}
			int favorLevel = companionMgr.GetFavorLevel();
			ModBehaviour.Log("link attack: " + curCompanionTitle + ", bond " + favorLevel + ((favorLevel >= 5) ? ", ready" : (", needs " + 5)) + ", companion present " + (bool)companionMgr.GetCurCompanion());
		}
	}
}
