// TalentList.cs (Sakuya): HER TALENTS: names, descriptions, rarity and values.
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine;

namespace SakuyaIzayoi;

[Extra("talents")]
internal static class TalentList
{
	private static MeleeWeapon weapon;

	private static string iconFolder;

	public static bool HasChargeTalents { get; private set; }

	// ---- ADD OR EDIT TALENTS HERE ----
	public static void AddFor(MeleeWeapon knives, string assets)
	{
		weapon = knives;
		iconFolder = Path.Combine(assets, "icons");
		AddChargeTalents();
		Make("SakuyaRedSoul", ItemGear.White, 5, 0.08f, 0.04f, "Scar Sign \"Deeper Wrench\"", "Daggers left in an enemy by Wrenching Stab ([Dash Attack]) or a [Charge Attack] wrench three times, each time dealing [n]% more damage than the last.");
		Make("SakuyaLudoBile", ItemGear.Blue, 3, 0.1f, 0.05f, "\"Bleeding Slices\"", "The cuts of Seven Slices ([Grab Skill]) cause bleeding: [n]% weapon damage, 8 times over 4 seconds.");
		Make("SakuyaCheckMaid", ItemGear.Gold, 1, 0.75f, 0f, "Scar Sign \"Golden Second Cut\"", "Every melee hit is followed by a golden second cut for [n]% of its damage. Thrown knives and daggers left in an enemy do not count.");
		Talent item = Make("SakuyaDancingStar", ItemGear.Pink, 1, 0.6f, 0f, "Silver Sign \"Dancing Star Cross\"", "Unlocks the 6th string of Silver Waltz ([Basic Attack]): Dancing Star Cross, a heavy cross with 6 knives that fly in after it for [n]% damage each.");
		Make("SakuyaIndiscriminate", ItemGear.Blue, 5, 0.05f, 0f, "Illusion Sign \"Stray Star Knives\"", "Each [Basic Attack] or [Dash Attack] hit has a [n]% chance to throw the 6 knives of Dancing Star Cross.").conditions.Add(item);
		Make("SakuyaMisdirection", ItemGear.White, 5, 0.03f, 0.05f, "\"Mounting Barrage\"", "Every hit from a new rune circle raises [Barrage Attack] damage by [n]%, up to 5 stacks. Fades when the barrage stops.");
		Make("SakuyaRetrievable", ItemGear.Blue, 3, 0.5f, 0f, "\"Energizing Barrage\"", "[Barrage Attack] hits restore [n] [Energy]. Knives thrown in stopped time do not.");
		Make("SakuyaRicochet", ItemGear.Gold, 1, 1f, 0f, "Strange Art \"Bouncing Barrage\"", "[Barrage Attack] daggers bounce to one more enemy for 60% damage.");
		Make("SakuyaKillingDoll", ItemGear.Pink, 1, 1f, 0f, "Maid Secret Skill \"Second Rune Circle\"", "A second rune circle opens on her other side and fires with the first at 55% damage.");
		Talent item2 = Make("SakuyaVanishingEverything", ItemGear.Pink, 1, 1f, 0f, "Maid Secret Skill \"Parrying Maid\"", "After a [Retreat Shot] Sakuya holds her ground and parries for 1.1 seconds. Stopping an attack this way releases her [Special Attack] for free.");
		Talent talent = Make("SakuyaPerfectMaid", ItemGear.White, 3, 0.1f, 0f, "\"Lasting Parry\"", "Parrying Maid stays open [n] second(s) longer.");
		Talent talent2 = Make("SakuyaPrivateSquare", ItemGear.Blue, 3, 1.5f, -0.5f, "Time Sign \"Frozen Attacker\"", "A successful parry stops time for the attacker alone for [n] second(s). Bosses are held half as long.");
		talent.conditions.Add(item2);
		talent2.conditions.Add(item2);
		CharacterData.Icon = talent.icon;
		Talent one = Make("SakuyaLunaClockV2", ItemGear.Pink, 1, 1f, 0f, "Time Sign \"Luna Clock V2\"", "The [Special Attack] stops the enemy, takes Sakuya behind their back and closes 25 knives on them instead of 15. Locks away \"Lightspeed Ricochet\".");
		Talent talent3 = Make("SakuyaLightspeed", ItemGear.Pink, 1, 1f, 0f, "Strange Art \"Lightspeed Ricochet\"", "The [Special Attack] is one knife that bounces between all enemies for 4 seconds, then deals the sum of its damage to the healthiest one. Locks away \"Luna Clock V2\".");
		Exclude(one, talent3);
		Make("SakuyaLoneRicochet", ItemGear.Blue, 1, 1f, 0f, "\"Lone Target Ricochet\"", "Against a single enemy, Lightspeed Ricochet bounces off thin air at full speed for 3 seconds instead of coming back twice a second.").conditions.Add(talent3);
		Exclude(Make("SakuyaLunaClockPlus", ItemGear.Gold, 1, 1f, 0f, "Time Sign \"Twelve More Knives\"", "Luna Clock and Luna Clock V2 surround the enemy with 12 more knives. Locks away \"Lightspeed Ricochet\"."), talent3);
		Talent one2 = Make("SakuyaTrueStop", ItemGear.Pink, 1, 1f, 0f, "Sakuya's World \"True Time Stop\"", "The [Ultimate] stops time for 6 seconds, blows keep all their damage, and every attack can be used in the middle of any other. Locks away the other two.");
		Talent talent4 = Make("SakuyaSlowWorld", ItemGear.Pink, 1, 1f, 0f, "Sakuya's World \"Slowed World\"", "The [Ultimate] slows everything else by 60% for 6 seconds. Sakuya moves, attacks, charges and shoots faster, but can be hurt. Locks away the other two.");
		Talent other = Make("SakuyaHalfTime", ItemGear.Pink, 1, 1f, 0f, "Sakuya's World \"Stop or Slow\"", "The [Ultimate] costs 50 [Energy] and lasts 3 seconds. Key 1 chooses: stop time, blows keep 50% damage, or slow it by 35%. Locks away the other two.");
		Exclude(one2, talent4);
		Exclude(one2, other);
		Exclude(talent4, other);
		Make("SakuyaStopwatch", ItemGear.Blue, 3, 0.5f, 0f, "\"Lasting World\"", "The [Ultimate] stops or slows time for [n] more second(s).");
		Make("SakuyaDeflation", ItemGear.Gold, 1, 0.3f, 0f, "\"Sharper in Her World\"", "Everything Sakuya does in stopped or slowed time deals [n]% more damage.");
		Make("SakuyaWorldCharge", ItemGear.Gold, 1, 1f, 0f, "Sakuya's World \"Instant Charge\"", "While time is stopped, the first two levels of the [Charge Attack] are ready at once, and the third after half a second.");
		Make("SakuyaPerfectSquare", ItemGear.Blue, 3, 0.15f, 0.4f, "\"Deeper Rewind\"", "Rewind: for 5 seconds after being hurt, melee hits win back up to [n]% of the lost health instead of 40%.");
		Make("SakuyaUnwoundHour", ItemGear.Blue, 3, 0.05f, 0f, "Time Sign \"Healing Hour\"", "When stopped or slowed time goes on again, Sakuya recovers [n]% of her max health.");
	}

	private static void Exclude(Talent one, Talent other)
	{
		one.exclusions.Add(other);
		other.exclusions.Add(one);
	}

	private static void AddChargeTalents()
	{
		EffectType effectType = CharacterData.FindEffect("MaxHoldingLevelPlus");
		if (!effectType)
		{
			ModBehaviour.Log("no effect called MaxHoldingLevelPlus, all three charges are hers from the start");
			return;
		}
		Talent talent = Make("SakuyaSoulSculpture", ItemGear.Pink, 1, 1f, 0f, "Scar Sign \"Lunging Cleave\"", "Max [Charge] level +1. Unlocks Lunging Cleave, the second [Charge Attack]: a long lunge that leaves 3 wrenching daggers behind.");
		talent.buffs.Add(RaiseChargeLevel("SakuyaChargePlus", effectType, 1f));
		Talent talent2 = Make("SakuyaPhantomKiller", ItemGear.Gold, 1, 1f, 0f, "Illusion Sign \"Night Mist Rush\"", "Max [Charge] level +1. Unlocks Night Mist Rush, the third [Charge Attack]: straight through, leaving 5 wrenching daggers, and 15 knives fly after it.");
		talent2.conditions.Add(talent);
		talent2.buffs.Add(RaiseChargeLevel("SakuyaChargePlus2", effectType, effectType.canFloatValueMultiply ? 1f : 2f));
		HasChargeTalents = true;
	}

	private static myBuff RaiseChargeLevel(string title, EffectType effect, float by)
	{
		EffectCell effectCell = (EffectCell)FormatterServices.GetUninitializedObject(typeof(EffectCell));
		effectCell.effectType = effect;
		effectCell.floatValue = by;
		effectCell.stringValue = "";
		effectCell.effectCount = 0;
		myBuff myBuff2 = CharacterData.Create<myBuff>(title);
		myBuff2.hide = true;
		myBuff2.overlayType = BuffOverlayType.None;
		myBuff2.duration = -1f;
		myBuff2.maxMultiply = 1;
		myBuff2.effects = new List<EffectCell> { effectCell };
		CharacterData.Add(myBuff2);
		return myBuff2;
	}

	// ---- Builds one talent ----
	private static Talent Make(string title, ItemGear rarity, int levels, float perLevel, float basis, string name, string text)
	{
		TalentNames.Remember(title);
		Talent talent = CharacterData.Create<Talent>(title);
		talent.talentGear = rarity;
		talent.maxMultiply = levels;
		talent.talentValue = perLevel;
		talent.extraValue = basis;
		talent.descReplaceValue = "";
		talent.buffs = new List<myBuff>();
		talent.conditions = new List<Talent>();
		talent.exclusions = new List<Talent>();
		talent.includeMelees = new List<MeleeWeapon> { weapon };
		talent.includeRanges = new List<RangeWeapon>();
		talent.includeServants = new List<myServant>();
		talent.excludeMelees = new List<MeleeWeapon>();
		talent.excludeRanges = new List<RangeWeapon>();
		talent.excludeServants = new List<myServant>();
		talent.color = Color.white;
		talent.icon = LoadIcon(title);
		CharacterData.Add(talent);
		CharacterData.AddText(title, name);
		CharacterData.AddText(title + "Desc", text);
		return talent;
	}

	private static Sprite LoadIcon(string title)
	{
		string path = Path.Combine(iconFolder, title + ".png");
		if (!File.Exists(path))
		{
			return null;
		}
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true);
		texture2D.LoadImage(File.ReadAllBytes(path));
		texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
		Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f);
		sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
		return sprite;
	}
}
