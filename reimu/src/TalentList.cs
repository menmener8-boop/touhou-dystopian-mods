// TalentList.cs (Reimu): HER TALENTS: names, descriptions, rarity and values.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace ReimuHakurei;

[Extra("talents")]
internal static class TalentList
{
	private const float SharpenedPerLevel = 0.1f;

	private static MeleeWeapon weapon;

	private static string iconFolder;

	// ---- ADD OR EDIT TALENTS HERE ----
	public static void AddFor(MeleeWeapon gohei, string assets)
	{
		weapon = gohei;
		iconFolder = Path.Combine(assets, "icons");
		Talent item = Make("ReimuBurningSeals", ItemGear.Pink, 1, 1f, 0f, "Dream Sign \"Evil-Burning Seals\"", "[Seals] burn: 40% weapon damage per second for each, at full speed against [Shields]. Up to 5 [Seals] on one enemy.");
		Talent talent = Make("ReimuTenfoldSeals", ItemGear.Gold, 1, 1f, 0f, "Divine Arts \"Tenfold Seals\"", "Up to 10 [Seals] on one enemy instead of 5.");
		Talent talent2 = Make("ReimuPurifyingBlaze", ItemGear.Blue, 3, 0.15f, 0f, "\"Fiercer Flames\"", "Burning [Seals] deal [n]% more damage.");
		Talent talent3 = Make("ReimuShieldMelting", ItemGear.Blue, 3, 0.2f, 0f, "\"Shield-Melting Flames\"", "Burning [Seals] wear down [Shields] [n]% faster.");
		talent.conditions.Add(item);
		talent2.conditions.Add(item);
		talent3.conditions.Add(item);
		Make("ReimuLastingSeals", ItemGear.White, 5, 0.5f, 0f, "\"Lasting Seals\"", "[Seals] last [n] second(s) longer.");
		Make("ReimuHoming", ItemGear.Blue, 1, 1f, 0f, "\"Homing Amulets\"", "[Barrage Attack] amulets bend their way towards the enemy.");
		Make("ReimuDoublingBarrier", ItemGear.Gold, 1, 1f, 0f, "Boundary \"Amulet-Doubling Barrier\"", "Every [Barrage Attack] amulet that flies out through Guarding Barrier ([Retreat Shot]) becomes two.");
		Make("ReimuLastingVolley", ItemGear.White, 5, 1f, 0f, "\"Lasting Volley\"", "Row Volley and Fan Volley ([Charge Attack]) last [n] more second(s).");
		Make("ReimuRenewedVolley", ItemGear.Gold, 1, 1f, 0f, "Dream Sign \"Renewed Volley\"", "The [Special Attack] and the [Ultimate] give a running Row Volley or Fan Volley ([Charge Attack]) its full time again. It stands still while she casts the [Ultimate].");
		Make("ReimuSharpenedNeedles", ItemGear.White, 5, 0.1f, 0f, "\"Sharpened Persuasion Needles\"", "Persuasion Needles (hold Jump and attack while floating) deal [n]% more damage, and " + Text(Mathf.Round(4f)) + "% more per level for each [Seal] on the enemy.");
		Talent talent4 = Make("ReimuDanmakuArts", ItemGear.Pink, 1, 1f, 0f, "Dream Sign \"Danmaku Martial Arts\"", "Every string of the [Basic Attack], every [Dash Attack] and every throw of needles also fires " + 3 + " [Barrage Attack] shots, which give half as much [Energy]. Locks away \"Fantasy Nature\".");
		Make("ReimuEchoingAmulets", ItemGear.Gold, 1, 0.6f, 0f, "Dream Sign \"Echoing Amulets\"", "While floating, each shot that \"Danmaku Martial Arts\" fires with a [Basic Attack] or [Dash Attack] is followed by a second one for [n]% of its damage.").conditions.Add(talent4);
		Make("ReimuAnsweringStrikes", ItemGear.Gold, 1, 1f, 0f, "Divine Arts \"Doubled Counterstrikes\"", "After a [Perfect Dodge], her next " + 3 + " strikes with the [Basic Attack] or [Dash Attack] within " + 10 + " seconds fire twice as many \"Danmaku Martial Arts\" shots.").conditions.Add(talent4);
		Make("ReimuNeedleLacedStrikes", ItemGear.Blue, 3, 0.25f, 0f, "\"Needle-Laced Strikes\"", "While floating, every string of the [Basic Attack] and every [Dash Attack] also throws needles for [n]% of their usual damage.").conditions.Add(talent4);
		Make("ReimuCriticalIntuition", ItemGear.Blue, 3, 0.01f, 0f, "\"Critical Intuition\"", "Every hit with fist, foot or gohei raises her Critical Rate by [n]% for " + 10 + " seconds. Stacks up to " + 10 + " times.");
		Make("ReimuDescendingKick", ItemGear.Blue, 3, 1f, 0f, "\"Sealing Kick\"", "Descending Kick ([Jump Attack]) puts [n] [Seal(s)] on everyone around the landing.");
		Make("ReimuSealScatteringOrb", ItemGear.Blue, 3, 1f, 0f, "\"Seal-Scattering Orb\"", "The blast of Yin-Yang Palm ([Dash Attack]) leaves [n] fresh [Seal(s)] on everyone it hits.");
		Make("ReimuExtermination", ItemGear.Blue, 3, 0.05f, 0.15f, "\"Marked for Extermination\"", "Enemies marked by Extermination Tag ([Grab Skill]) take [n]% more damage from everyone, instead of 15%.");
		Make("ReimuWallCrashing", ItemGear.White, 5, 0.5f, 0f, "\"Wall-Crashing Palms\"", "Enemies shoved into a wall or each other by Twin Palms (5th [Basic Attack]) take [n]% weapon damage. Those too heavy to shove take half of it at once.");
		Make("ReimuBouncingOrbs", ItemGear.Gold, 1, 1f, 0f, "Treasure Sign \"Bouncing Yin-Yang Orbs\"", "Twin Yin-Yang Orbs (power [Retreat Shot]) bounce to one more enemy and explode again. With nobody else near, they hit the same one for half the damage.");
		Make("ReimuHealingSeals", ItemGear.Blue, 3, 0.03f, 0f, "\"Healing Seals\"", "Damage she deals to an enemy with [Seals] heals her: [n] % of her max health per [Seal], up to " + 5 + " times a second. Fire and [Barrage Attack] heal half as much.");
		Make("ReimuDimensionalRift", ItemGear.Blue, 1, 1f, 0f, "\"Instant Dimensional Rift\"", "A [Perfect Dodge] takes her behind the attacker for an instant [Dash Attack] that does not use up their [Seals]. Not while floating with \"Fantasy Nature\".");
		Make("ReimuLastingBarrier", ItemGear.White, 5, 0.6f, 0f, "\"Lasting Barrier\"", "Guarding Barrier ([Retreat Shot]) stands [n] second(s) longer.");
		Make("ReimuLastingFlight", ItemGear.White, 5, 1f, 0f, "\"Lasting Flight\"", "Barrier Flight ([Special Attack]) lasts [n] more second(s).");
		Talent talent5 = Make("ReimuFantasyNature", ItemGear.Pink, 1, 1f, 0f, "\"Fantasy Nature\"", "She floats faster, and nothing can touch her there: amulets fire by themselves. Each evasion costs " + 5f + " [Energy], fires 5 more, adds " + Text(Mathf.Round(5f)) + "% speed. Locks away \"Danmaku Martial Arts\".");
		talent5.exclusions.Add(talent4);
		talent4.exclusions.Add(talent5);
		Talent talent6 = Make("ReimuQuickeningEvasion", ItemGear.Gold, 1, 0.05f, 0f, "Spirit Sign \"Quickening Evasion\"", "Each attack she evades with \"Fantasy Nature\" makes all her attacks and her [Barrage Attack] [n]% faster until she lands. Stacks up to " + 10 + " times.");
		Talent talent7 = Make("ReimuEnergizingFlight", ItemGear.Blue, 3, 0.4f, 0f, "\"Energizing Flight\"", "While she floats, any damage she deals restores [n] [Energy], up to " + 5 + " times a second.");
		talent6.conditions.Add(talent5);
		talent7.conditions.Add(talent5);
		Talent talent8 = Make("ReimuFantasyHeaven", ItemGear.Pink, 1, 1f, 0f, "\"Fantasy Heaven\"", "[Ultimate] calls 8 orbs for 4 seconds that halve the damage she takes. Then 2 explosions over half the stage use 4 orbs each: wider for damage taken, stronger for damage dealt.");
		Make("ReimuConcentrate", ItemGear.Gold, 1, 1f, 0f, "Spirit Sign \"Fourfold Heaven\"", "Every explosion of \"Fantasy Heaven\" uses up only 2 orbs instead of 4, so there are 4 explosions instead of 2.").conditions.Add(talent8);
		Talent talent9 = Make("ReimuKishinOrb", ItemGear.Pink, 1, 0.15f, 0f, "Treasure Sign \"Seal-Devouring Orb\"", "The great orb of the [Ultimate] is 50% larger. It uses up the [Seals] of everyone it hits and deals [n]% more damage for each. Locks away \"Fantasy Heaven\".");
		talent9.exclusions.Add(talent8);
		talent8.exclusions.Add(talent9);
		Talent talent10 = Make("ReimuSwellingOrb", ItemGear.Gold, 1, 1f, 0f, "Treasure Sign \"Swelling Orb\"", "Hold the [Ultimate] for up to " + Text(3f) + " seconds: \"Seal-Devouring Orb\" grows and deals up to [n]% more damage. Hits hurt her meanwhile, but she never drops it.");
		talent10.conditions.Add(talent9);
		Make("ReimuOrbBearer", ItemGear.Blue, 1, 1f, 0f, "\"Untouchable Orb-Bearer\"", "Nothing can hurt her while she holds \"Seal-Devouring Orb\", until she throws it.").conditions.Add(talent10);
		Make("ReimuGatheringPower", ItemGear.Blue, 5, 0.03f, 0f, "\"Stronger Orbs\"", "The great orb of the [Ultimate] deals [n]% more damage for each [Seal] on the enemy. With \"Fantasy Heaven\" its 8 orbs circle her for " + Text(0.5f) + " more second(s) per level instead.");
		CharacterData.Icon = talent8.icon;
	}

	private static string Text(float number)
	{
		return number.ToString(CultureInfo.InvariantCulture);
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

	public static Sprite LoadIcon(string title)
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
