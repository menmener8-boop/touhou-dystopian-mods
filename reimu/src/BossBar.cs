// BossBar.cs (Reimu): Seal stacks shown on the boss status bar.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ReimuHakurei;

[Extra("seals on the boss bar")]
internal class BossBar
{
	private class Sign
	{
		public readonly BuffStatus status;

		private AIUnitMgr on;

		private int shown;

		private float refreshed;

		public Sign(string title, Sprite icon)
		{
			status = new BuffStatus
			{
				buffCfg = Make(title, icon)
			};
		}

		public void Show(AIUnitMgr boss, int count, float left)
		{
			if (shown > 0 && (count == 0 || boss != on))
			{
				shown = 0;
				GlobalVar.globalEvent.onBossRemoveBuff.Invoke(status);
			}
			on = boss;
			float num = Time.time + left;
			if (count != 0 && (count != shown || (!(Mathf.Abs(num - status.endTime) < 0.25f) && !(Time.time - refreshed < 0.3f))))
			{
				shown = count;
				refreshed = Time.time;
				status.multiply = count;
				status.startTime = Time.time;
				status.endTime = num;
				status.sender = (GlobalVar.player ? GlobalVar.player.transform : null);
				GlobalVar.globalEvent.onBossAddBuff.Invoke(status);
			}
		}

		private static myBuff Make(string title, Sprite icon)
		{
			myBuff myBuff2 = CharacterData.CopyOfAny<myBuff>(title);
			myBuff2.icon = icon;
			myBuff2.showInBar = true;
			myBuff2.hide = false;
			myBuff2.effects = new List<EffectCell>();
			myBuff2.duration = -1f;
			myBuff2.gainParticle = null;
			return myBuff2;
		}
	}

	private readonly Sign seals;

	private readonly Sign mark;

	public BossBar(string assets)
	{
		seals = new Sign("ReimuSealsOnBoss", Picture(assets, "status_seals"));
		mark = new Sign("ReimuMarkOnBoss", Picture(assets, "status_mark"));
	}

	public void Update(Seals hers)
	{
		if ((bool)GlobalVar.globalEvent)
		{
			AIUnitMgr curBossUnit = GlobalVar.curBossUnit;
			float left = 0f;
			float vulnerable = 0f;
			int count = ((hers != null && (bool)curBossUnit) ? hers.On(curBossUnit.transform, out left, out vulnerable) : 0);
			seals.Show(curBossUnit, count, left);
			mark.Show(curBossUnit, (vulnerable > 0f) ? 1 : 0, vulnerable);
		}
	}

	private static Sprite Picture(string assets, string name)
	{
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true)
		{
			hideFlags = HideFlags.DontUnloadUnusedAsset
		};
		texture2D.LoadImage(File.ReadAllBytes(Path.Combine(assets, "textures", name + ".png")));
		Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f);
		sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
		return sprite;
	}
}
