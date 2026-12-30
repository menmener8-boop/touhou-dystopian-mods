// CountdownBars.cs (Reimu): Bars showing the time left on her Special and Ultimate.
using Invector.vCharacterController;
using Michsky.UI.Beam;

namespace ReimuHakurei;

[Extra("bars as countdowns")]
internal class CountdownBars
{
	private vHUDController counting;

	private bool specialCounts;

	public void Update(Director director)
	{
		ShowUltimate(director?.HeavenLeft ?? (-1f));
		ShowSpecial(director?.FloatLeft ?? (-1f));
	}

	private void ShowUltimate(float left)
	{
		vHUDController playerHUD = GlobalVar.playerHUD;
		bool flag = left >= 0f && (bool)playerHUD;
		if ((bool)counting && (!flag || counting != playerHUD))
		{
			counting.SetSkillStatus(value: false);
			counting = null;
		}
		if (flag)
		{
			if (!counting)
			{
				counting = playerHUD;
				counting.SetSkillStatus(value: true);
			}
			Fill(GlobalVar.mainSceneUICtrl.energyBar, left);
		}
	}

	private void ShowSpecial(float left)
	{
		if (left >= 0f && (bool)GlobalVar.mainSceneUICtrl)
		{
			specialCounts = true;
			ProgressBar spBar = GlobalVar.mainSceneUICtrl.spBar;
			if (!spBar.gameObject.activeSelf)
			{
				spBar.gameObject.SetActive(value: true);
			}
			Fill(spBar, left);
		}
		else if (specialCounts)
		{
			specialCounts = false;
			if ((bool)GlobalVar.tp)
			{
				GlobalVar.tp.cc.playerAttributeMgr.UpdateSp(0f);
			}
		}
	}

	private static void Fill(ProgressBar bar, float share)
	{
		bar.currentValue = share * bar.maxValue;
		bar.UpdateUI();
	}
}
