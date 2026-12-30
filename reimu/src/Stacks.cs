// Stacks.cs (Reimu): Base class for timed stacking buffs.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ReimuHakurei;

[Extra("critical rate from close combat")]
public class Stacks
{
	private readonly string title;

	private readonly string effect;

	private readonly int most;

	private readonly myBuff buff;

	protected Stacks(string title, string effect, float seconds, int most)
	{
		this.title = title;
		this.effect = effect;
		this.most = most;
		myBuff myBuff2 = CharacterData.AllOf<myBuff>().First((myBuff b) => b.effects != null && b.effects.Any(Raises));
		buff = Object.Instantiate(myBuff2);
		CharacterData.Stamp(buff, title);
		buff.effects = new List<EffectCell>
		{
			new EffectCell(myBuff2.effects.First(Raises))
			{
				effectCount = -1
			}
		};
		buff.overlayType = BuffOverlayType.Multiply;
		buff.duration = seconds;
		buff.maxMultiply = most;
		buff.gainParticle = null;
		buff.showInBar = true;
		buff.hide = false;
		buff.icon = TalentList.LoadIcon(title);
		CharacterData.Add(buff);
	}

	private bool Raises(EffectCell cell)
	{
		if (cell != null && (bool)cell.effectType)
		{
			return cell.effectType.title == effect;
		}
		return false;
	}

	public bool Add(EffectMgr hers, float worth)
	{
		int num = hers.GetBuffMultiply(title);
		if (buff.effects[0].floatValue != worth)
		{
			hers.RemoveBuff(title);
			num = 0;
			buff.effects[0].floatValue = worth;
		}
		hers.AddBuff(title, null, buff.duration);
		if (num == most - 1)
		{
			return hers.GetBuffMultiply(title) == most;
		}
		return false;
	}

	public void Clear(EffectMgr hers)
	{
		hers.RemoveBuff(title);
	}
}
