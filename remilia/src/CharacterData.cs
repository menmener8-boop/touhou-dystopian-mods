// CharacterData.cs (Remilia): Adds her character, weapon and moves to the game's database.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Databrain;
using I2.Loc;
using Invector;
using Invector.vMelee;
using UnityEngine;

namespace RemiliaScarlet;

public static class CharacterData
{
	public const string ModelName = "RemiliaScarletModel";

	public const string Weapon = "RemiliaClaws";

	public const string Moon = "RemiliaUltimate";

	public const string Piercing = "RemiliaUltimatePiercing";

	public const string Skyfall = "RemiliaUltimateSkyfall";

	private const string Special = "RemiliaSpecial";

	private const string Demon = "RemiliaRampage";

	public const float UltimateCost = 100f;

	private const string PreferredName = "RemiliaScarlet";

	private const string SecondName = "RemiliaScarletMod";

	private const int Charges = 3;

	private const int TriesBeforeFallback = 20;

	private static readonly Dictionary<string, myTrick> tricks = new Dictionary<string, myTrick>();

	private static readonly Dictionary<string, float> carrierLengths = new Dictionary<string, float>();

	private static DataLibrary database;

	private static MeleeWeapon weapon;

	private static myCharacter character;

	private static int tries;

	private static object servant;

	private static int barrageLevels;

	public static float SecondsPerStep { get; private set; } = 1f;

	public static string Name { get; private set; } = "RemiliaScarlet";

	public static HumanModel Model { get; private set; }

	public static Sprite Icon { get; set; }

	public static bool Ready
	{
		get
		{
			if ((bool)weapon)
			{
				return character;
			}
			return false;
		}
	}

	// ---- Entry point: adds everything to the database ----
	public static bool Install(IEnumerable<Move> moves, Transform vault, string assets)
	{
		if (Ready)
		{
			return true;
		}
		database = ((myConfigMgr.instance != null) ? myConfigMgr.instance.gameConfig : null);
		if (!database || !database.IsInitialized)
		{
			return false;
		}
		MeleeWeapon meleeWeapon = FindBaseWeapon();
		if (!meleeWeapon || !meleeWeapon.prefab)
		{
			return false;
		}
		if ((bool)myConfigMgr.instance.GetCharacter("RemiliaScarlet"))
		{
			Name = "RemiliaScarletMod";
			ModBehaviour.Log("the game has a RemiliaScarlet of its own now, so this one goes by " + Name);
		}
		foreach (Move move in moves)
		{
			if (move.gameAnimation != null)
			{
				AddTrick(move);
			}
		}
		MeleeWeapon claws = MakeWeapon(meleeWeapon, vault);
		Model = Create<HumanModel>("RemiliaScarletModel");
		Guard.Run("weapon details", SetDetails, Model);
		myCharacter made = Create<myCharacter>(Name);
		made.model = Model;
		made.melee = claws;
		Guard.Run("barrage", () =>
		{
			servant = ChargedBarrage.GiveTo(made, vault);
		});
		Add(made);
		Guard.Run("talents", () =>
		{
			TalentList.AddFor(claws, assets);
		});
		AddText(Name, "Remilia Scarlet");
		AddText("RemiliaClaws", "Claws of the Scarlet Devil");
		AddText("RemiliaBarrage", "Scarlet Barrage");
		weapon = claws;
		character = made;
		return true;
	}

	[Extra("weapon details")]
	private static void SetDetails(HumanModel model)
	{
		model.moveStyleId = MoveStyleId.skirtFemale;
		model.characterType = CharacterType.None;
		model.sprintBoneParamList = new List<SpringBoneParam>
		{
			new SpringBoneParam
			{
				keyWord = "_Bust",
				m_stiffnessForce = 2.5f,
				m_dragForce = 0.4f
			}
		};
	}

	private static MeleeWeapon FindBaseWeapon()
	{
		MeleeWeapon meleeWeapon = myConfigMgr.instance.GetMeleeWeapon("GreatSword");
		if ((bool)meleeWeapon || ++tries < 20)
		{
			return meleeWeapon;
		}
		myCharacter myCharacter2 = myConfigMgr.instance.GetCharacter("Youmu");
		ModBehaviour.Log("no weapon called GreatSword, taking that of Youmu");
		if (!myCharacter2)
		{
			return null;
		}
		return myCharacter2.melee;
	}

	private static void AddTrick(Move move)
	{
		myTrick myTrick2 = Create<myTrick>(move.title);
		myTrick2.animLayer = TrickAnimLayer.FullBody;
		Guard.Run("weapon details", SetDetails, myTrick2);
		SetCarrier(myTrick2, move, move.gameAnimation, move.gameAnimationLength);
		tricks[move.title] = myTrick2;
		Add(myTrick2);
	}

	[Extra("weapon details")]
	private static void SetDetails(myTrick trick)
	{
		trick.preSwing = 0f;
		trick.fadeIn = 0.04f;
		trick.meleeWeaponIKType = MeleeWeaponIKType.None;
		trick.spwanTasks = new List<SpwanTaskBase>();
	}

	public static void UseCarrier(Move move, Move other)
	{
		SetCarrier(TrickNamed(move.title), move, other.gameAnimation, other.gameAnimationLength);
	}

	private static void SetCarrier(myTrick trick, Move move, string animation, float length)
	{
		trick.animName = animation;
		carrierLengths[move.title] = length;
		SetTimes(trick, move.activeUntil, move.cancelFrom);
	}

	public static void SetTimes(myTrick trick, float activeUntil, float cancelFrom)
	{
		float num = carrierLengths[trick.title];
		trick.act = Mathf.Clamp(activeUntil / num, 0.06f, 0.95f);
		trick.fadeOut = Mathf.Clamp(cancelFrom / num, trick.act + 0.02f, 0.98f);
	}

	private static myTrick TrickNamed(string title)
	{
		return tricks[title];
	}

	private static List<myTrick> TricksNamed(string title, int count)
	{
		List<myTrick> list = new List<myTrick>();
		for (int i = 1; i <= count; i++)
		{
			list.Add(TrickNamed(title + i));
		}
		return list;
	}

	[Extra("weapon details")]
	private static void SetPowerRetreat(MeleeWeapon made)
	{
		made.obBackTrick = TrickNamed("RemiliaRetreat");
	}

	// ---- The weapon and which move goes to which button ----
	private static MeleeWeapon MakeWeapon(MeleeWeapon from, Transform vault)
	{
		MeleeWeapon meleeWeapon = UnityEngine.Object.Instantiate(from);
		Stamp(meleeWeapon, "RemiliaClaws");
		meleeWeapon.prefab = MakeInvisible(from.prefab, vault);
		meleeWeapon.damage = new vDamage(from.damage)
		{
			damageType = "None"
		};
		meleeWeapon.comboTricks = TricksNamed("RemiliaCombo", 5);
		meleeWeapon.backTrick = TrickNamed("RemiliaRetreatShot");
		Guard.Run("weapon details", SetPowerRetreat, meleeWeapon);
		meleeWeapon.dashTrick = TrickNamed("RemiliaDash");
		meleeWeapon.airTrick = TrickNamed("RemiliaJump");
		meleeWeapon.strongTrick = TrickNamed("RemiliaSpecial");
		meleeWeapon.grapTrick = TrickNamed("RemiliaGrap");
		meleeWeapon.customTricks = new List<CustomTrick>
		{
			new CustomTrick
			{
				trick = TrickNamed("RemiliaUltimate"),
				energyCost = 100f
			}
		};
		meleeWeapon.holdingTricks = TricksNamed("RemiliaCharge", 3);
		meleeWeapon.defaultMaxHoldingLevel = 2;
		SecondsPerStep = meleeWeapon.holdingTime;
		meleeWeapon.holdingAnimClip = "UnarmedHolding";
		Guard.Run("weapon details", SetDetails, meleeWeapon);
		Add(meleeWeapon);
		return meleeWeapon;
	}

	[Extra("weapon details")]
	private static void SetDetails(MeleeWeapon made)
	{
		made.leftPrefab = null;
		made.defaultMaxComboLevel = 0;
		made.customTricks[0].spell = "";
		made.holdingMoveType = MoveType.None;
		made.moveSetID = MoveSetId.Normal;
		made.upperBodyId = UpperBodyId.None;
		made.rightArmId = RightArmId.None;
		made.meleeWeaponIKType = MeleeWeaponIKType.None;
		vMeleeWeapon component = made.prefab.GetComponent<vMeleeWeapon>();
		if ((bool)component)
		{
			component.LeftHandTarget = null;
		}
	}

	private static GameObject MakeInvisible(GameObject prefab, Transform vault)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, vault);
		gameObject.name = "RemiliaClaws";
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		Collider[] componentsInChildren2 = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
		ParticleSystem[] componentsInChildren3 = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].gameObject.SetActive(value: false);
		}
		return gameObject;
	}

	[Extra("barrage")]
	private static void FitTheBarrage()
	{
		if (servant is myServant myServant2 && (bool)myServant2)
		{
			myServant2.maxHoldingLevel = barrageLevels;
		}
	}

	public static void Fit(bool slam, bool castle, string ultimate, bool demon)
	{
		int num = (slam ? 3 : 2);
		if (weapon.defaultMaxHoldingLevel != num)
		{
			weapon.defaultMaxHoldingLevel = num;
		}
		if (weapon.customTricks[0].trick.title != ultimate)
		{
			weapon.customTricks[0].trick = TrickNamed(ultimate);
		}
		string text = (demon ? "RemiliaRampage" : "RemiliaSpecial");
		if (weapon.strongTrick.title != text)
		{
			weapon.strongTrick = TrickNamed(text);
		}
		if (barrageLevels != ((!castle) ? 1 : 2))
		{
			barrageLevels = ((!castle) ? 1 : 2);
			Guard.Run("barrage", FitTheBarrage);
		}
	}

	public static T Create<T>(string title) where T : DataObject
	{
		T val = ScriptableObject.CreateInstance<T>();
		Stamp(val, title);
		if (Checkup.IsNewGame)
		{
			FillEmptyLists(val);
		}
		return val;
	}

	private static void FillEmptyLists(DataObject made)
	{
		FieldInfo[] fields = made.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.GetValue(made) == null && !fieldInfo.IsInitOnly)
			{
				Type fieldType = fieldInfo.FieldType;
				if (fieldType.IsArray)
				{
					fieldInfo.SetValue(made, Array.CreateInstance(fieldType.GetElementType(), new int[fieldType.GetArrayRank()]));
				}
				else if (typeof(IList).IsAssignableFrom(fieldType) && fieldType.GetConstructor(Type.EmptyTypes) != null)
				{
					fieldInfo.SetValue(made, Activator.CreateInstance(fieldType));
				}
			}
		}
	}

	public static void Stamp(DataObject made, string title)
	{
		made.title = title;
		made.name = title;
		made.guid = "remilia-scarlet-Data-" + title;
		made.initialGuid = made.guid;
		made.isRuntimeInstance = false;
		made.hideFlags = HideFlags.DontUnloadUnusedAsset;
	}

	public static void Add(DataObject made)
	{
		Dictionary<Type, Dictionary<string, DataObject>> runtimeDictionary = database.data.runtimeDictionary;
		if (!runtimeDictionary.TryGetValue(made.GetType(), out var value))
		{
			value = (runtimeDictionary[made.GetType()] = new Dictionary<string, DataObject>());
		}
		value[made.guid] = made;
	}

	public static IEnumerable<T> AllOf<T>() where T : DataObject
	{
		foreach (DataObject item in database.GetAllInitialDataObjectsByType(typeof(T)))
		{
			if (item is T val && (bool)val)
			{
				yield return val;
			}
		}
	}

	public static T CopyOfAny<T>(string title) where T : DataObject
	{
		using (IEnumerator<T> enumerator = AllOf<T>().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				T val = UnityEngine.Object.Instantiate(enumerator.Current);
				Stamp(val, title);
				return val;
			}
		}
		return Create<T>(title);
	}

	public static EffectType FindEffect(string title)
	{
		foreach (DataObject item in database.GetAllInitialDataObjectsByType(typeof(EffectType)))
		{
			if (item.title == title)
			{
				return item as EffectType;
			}
		}
		return null;
	}

	public static void AddText(string key, string text)
	{
		Guard.Run("names and descriptions", AddTerm, new KeyValuePair<string, string>(key, text));
	}

	[Extra("names and descriptions")]
	private static void AddTerm(KeyValuePair<string, string> text)
	{
		List<LanguageSourceData> sources = LocalizationManager.Sources;
		if (sources.Count != 0)
		{
			TermData termData = sources[0].AddTerm(text.Key);
			for (int i = 0; i < termData.Languages.Length; i++)
			{
				termData.SetTranslation(i, text.Value);
			}
		}
	}
}
