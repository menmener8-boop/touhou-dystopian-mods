// TalentList.cs (Remilia): HER TALENTS: names, descriptions, rarity and values.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace RemiliaScarlet;

[Extra("talents")]
internal static class TalentList
{
	private static MeleeWeapon weapon;

	private static string iconFolder;

	private static readonly string[] ofVampires = new string[5] { "Vampire", "SunCream", "HitDropHPSpot", "HitDropHPSpotRateUp", "FullHealthAddShield" };

	private static readonly List<Talent> shared = new List<Talent>();

	// ---- ADD OR EDIT TALENTS HERE ----
	public static void AddFor(MeleeWeapon claws, string assets)
	{
		weapon = claws;
		iconFolder = Path.Combine(assets, "icons");
		Talent one = Make("RemiliaRacingBlood", ItemGear.Pink, 1, 1f, 0f, "Scarlet Sign \"Racing Blood\"", "The more [Blood], the faster: up to " + Percent(0.3f) + " [Attack Speed] with claws and fists, and " + Percent(0.25f) + " [Movement Speed]. Locks away \"Charging Blood\".");
		Talent other = Make("RemiliaChargingBlood", ItemGear.Pink, 1, 1f, 0f, "Scarlet Sign \"Charging Blood\"", "The more [Blood], the faster she charges: [Charge Attack] and [Barrage Attack] up to " + Percent(0.6f) + " faster. Locks away \"Racing Blood\".");
		Exclude(one, other);
		Make("RemiliaSecondHeartbeat", ItemGear.Gold, 1, 1f, 0f, "\"Second Heartbeat\"", "Every Heartbreak Wave ([Retreat Shot]) is followed by a second one.");
		Make("RemiliaBloodReserve", ItemGear.Blue, 3, 0.15f, 0f, "\"Lasting Blood\"", "Being hit costs her [n]% less [Blood]. Every level also lets it keep " + 1 + " second longer before it drains.");
		Make("RemiliaThirst", ItemGear.White, 5, 0.1f, 0f, "\"Thirst\"", "[Blood] fills [n]% faster.");
		Talent item = Make("RemiliaBloodWheel", ItemGear.Gold, 1, 0.6f, 0f, "\"Blood Wheel\"", "Hold the Blood Wheel key (1, see Settings) and choose how many [Blood] fragments the next attack uses, up to " + 5 + ". Each one adds [n]% damage.");
		Make("RemiliaKillingRend", ItemGear.Blue, 1, 1f, 0f, "Claw Sign \"Blood Rend\"", "Adds a switch to the Blood Wheel: while it is on, Rending Dash ([Dash Attack]) uses [Blood] like her other attacks, and hits as much harder.").conditions.Add(item);
		Talent item2 = Make("RemiliaGungnirSlam", ItemGear.Pink, 1, 1f, 0f, "Divine Spear \"Gungnir Slam\"", "Unlocks the 3rd [Charge Attack]: she leaps into the sky and aims. [Basic Attack] sends her down on the crosshair, spear first.");
		Make("RemiliaImpaleAndSlam", ItemGear.Blue, 3, 0.25f, 0f, "\"Slam the Impaled\"", "Gungnir Slam on an enemy that Gungnir Impale has hit in the last " + 5 + " seconds uses up to " + 2 + " more [Blood] fragments. Each adds [n]% damage to it.").conditions.Add(item2);
		Make("RemiliaCounteringCharisma", ItemGear.Gold, 1, 1f, 0f, "\"Charisma Counter\"", "The first hit that Charisma Guard (power [Retreat Shot]) blocks gives " + 1 + " [Blood] and is answered with a free Heartbreak Wave that stuns for " + 2 + " seconds.");
		Make("RemiliaDeepBite", ItemGear.Blue, 3, 0.2f, 0f, "\"Deep Bite\"", "Vampire's Bite ([Grab Skill]) heals [n]% more. If it bites [Prey], it also fills [n]% of her [Blood].");
		Make("RemiliaBleedingClaws", ItemGear.White, 5, 0.08f, 0f, "\"Bleeding Claws\"", "The 4th string of the [Basic Attack] makes enemies bleed: [n]% weapon damage per second for " + 3 + " seconds.");
		Make("RemiliaWiderSlam", ItemGear.White, 5, 0.08f, 0f, "\"Wider Slam\"", "The blasts of the [Jump Attack] and of Gungnir Slam are [n]% wider.");
		Talent item3 = Make("RemiliaNightlessCastle", ItemGear.Pink, 1, 1f, 0f, "Scarlet Castle \"Nightless Castle\"", "Unlocks the 2nd charged [Barrage Attack]: untouchable, she burns everything in a cross of flame. Damage bonuses of [Barrage Attack], [Charge Attack] and [Ultimate] all count.");
		Make("RemiliaGrandCastle", ItemGear.Gold, 1, 0.5f, 0f, "Scarlet Castle \"Grand Castle\"", "Nightless Castle uses " + 40 + " [Energy], if she has it, to become " + Percent(0.35000002f) + " larger and deal [n]% more damage.").conditions.Add(item3);
		Make("RemiliaArrowStorm", ItemGear.White, 5, 1f, 0f, "\"Arrow Storm\"", "Converging Arrows has one more wave of 6 arrows per level.");
		Talent item4 = Make("RemiliaSpeedingDemon", ItemGear.Gold, 1, 1f, 0f, "Night Sign \"Speeding Demon\"", "With full [Blood], use the [Special Attack] again while there is [Prey]: all [Blood] becomes " + 4 + " seconds of running through everybody, invincible and healing.");
		Make("RemiliaUnendingHunt", ItemGear.Blue, 1, 1f, 0f, "\"Unending Hunt\"", "Every hit of Speeding Demon renews the mark of [Prey]. If [Prey] dies meanwhile, the mark passes to the nearest enemy.").conditions.Add(item4);
		Make("RemiliaLonePrey", ItemGear.Blue, 3, 0.06f, 0f, "\"Lone Prey\"", "While only one enemy is marked as [Prey], it takes [n]% more damage from her and gives twice the [Blood].");
		Talent talent = Make("RemiliaPiercingGungnir", ItemGear.Pink, 1, 1f, 0f, "Divine Spear \"Piercing Gungnir\"", "The [Ultimate] pierces everybody, drags all but the heaviest along and explodes where it stops. At [Prey] it stops, with a larger blast. Locks away \"Skyfall Gungnir\".");
		Talent talent2 = Make("RemiliaSkyfallGungnir", ItemGear.Pink, 1, 1f, 0f, "Divine Spear \"Skyfall Gungnir\"", "The [Ultimate] is aimed from the sky with a crosshair. [Basic Attack] throws it there, with a massive blast. Locks away \"Piercing Gungnir\".");
		Exclude(talent, talent2);
		Make("RemiliaEncoreSlam", ItemGear.Blue, 1, 1f, 0f, "\"Encore Slam\"", "Piercing Gungnir's explosion stuns everybody and drags them to its centre. Then she comes down there with a free Gungnir Slam, even if it is not unlocked.").conditions.Add(talent);
		Make("RemiliaGrowingGungnir", ItemGear.Blue, 3, 0.25f, 0f, "\"Giant Gungnir\"", "The spear of Skyfall Gungnir is gigantic: [n]% more damage, and a wider blast.").conditions.Add(talent2);
		Make("RemiliaUnerringGungnir", ItemGear.Gold, 1, 1f, 0f, "Divine Spear \"Prey-Slaying Gungnir\"", "Every attack with Gungnir always lands a [Critical Hit] on [Prey]: Impale, Slam and every [Ultimate].");
		Make("RemiliaRedMoonsGift", ItemGear.Blue, 3, 0.1f, 0f, "\"Returning Blood\"", "The explosion of her [Ultimate] gives back [n]% of her full [Blood].");
		Guard.Run("talents of vampires", ShareTheirs);
	}

	private static void Exclude(Talent one, Talent other)
	{
		one.exclusions.Add(other);
		other.exclusions.Add(one);
	}

	[Extra("talents of vampires")]
	private static void ShareTheirs()
	{
		foreach (Talent item in CharacterData.AllOf<Talent>())
		{
			if (Array.IndexOf(ofVampires, item.title) >= 0 && item.includeMelees != null && item.includeMelees.Count > 0 && !item.includeMelees.Contains(weapon))
			{
				item.includeMelees.Add(weapon);
				shared.Add(item);
			}
		}
		ModBehaviour.Log("talents of vampires: " + shared.Count + " of " + ofVampires.Length);
	}

	[Extra("talents of vampires")]
	public static void ReturnTheirs()
	{
		foreach (Talent item in shared)
		{
			if ((bool)item)
			{
				item.includeMelees.Remove(weapon);
			}
		}
		shared.Clear();
	}

	private static string Percent(float share)
	{
		return Text(Mathf.Round(100f * share)) + "%";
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
