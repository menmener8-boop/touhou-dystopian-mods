// SakuyaCharacter.cs (Sakuya): SAKUYA ON THE PLAYER: model, input, facing and timing.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using com.mobilin.games;
using Invector;
using Invector.vCharacterController;
using MelenitasDev.SoundsGood;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UniVRM10;

namespace SakuyaIzayoi;

public class SakuyaCharacter : MonoBehaviour
{
	[Extra("her speed in slowed time")]
	private static class Barrage
	{
		public static readonly FieldInfo NextShot = typeof(ServantTrickMgr).GetField("defaultAttackCDEndTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct SakuyaPose
	{
	}

	private readonly GameObject[] daggers = new GameObject[2];

	private float heldYaw;

	private float largestPush;

	private bool facingIsOurs;

	private bool holdFacing;

	private Vector3 lastPosition;

	private const int ClicksKept = 2;

	private const float ClickWaits = 1f;

	private const float Apart = 0.07f;

	private const float OnTheBeat = 0.2f;

	private bool flows;

	private bool lockedBefore;

	private int comboStep;

	private float clickedAt = -9f;

	private int clicksLeft;

	private bool holds;

	private float pressedAt = -9f;

	private float beganLast = -9f;

	private readonly List<string> wishes = new List<string>();

	private float chargesAt = 1f;

	private bool stepsFaster;

	private readonly Pace pace = new Pace();

	private float lastGround;

	private int logCount;

	private static readonly HashSet<int> locomotion = new HashSet<int>(GameNames.Locomotion.Select(Animator.StringToHash));

	private static readonly HashSet<int> movementEndings = new HashSet<int>(GameNames.MovementEndings.Select(Animator.StringToHash));

	private int previousBaseState;

	private bool wasRunning;

	private bool wasSettling;

	private Move previousMove;

	private bool landingOpened;

	private string lastMoveTitle = "";

	private const float LandingOpensAt = 0.84f;

	private bool loading;

	private GameObject found;

	private GameObject template;

	private Mesh daggerMesh;

	private Material daggerMat;

	private readonly List<string> tags = new List<string>();

	private float endedAt;

	private static readonly FieldInfo isJumping = typeof(vThirdPersonMotor).GetField("isJumping", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private float counterAt = -1f;

	private float chargedUpAt = -9f;

	private ComboClicks clicks;

	private static readonly Func<SakuyaCharacter, bool> hasNext = HasNext;

	private const float PutAwayAfter = 0.12f;

	private bool charging;

	private bool aiming;

	private Fx.Clock chargeDial;

	private float armedAt = -9f;

	private bool eyesShut;

	private Vrm10Instance vrm;

	private Action enforceFacing;

	private Action<float> updateFacing;

	private Action updateReturnToIdle;

	private Action updateLanding;

	private Action keepClicks;

	private Action forgetClicks;

	private Action stringEnds;

	private Action raiseHitbox;

	private Action chargeAtOnce;

	private Action hideWeapon;

	private Action letTimeGoOn;

	private Action hasten;

	private Action letItFlow;

	private Action<float> closeEyes;

	private Func<bool, string> whyBusy;

	private Func<bool, bool> isCharging;

	private Func<bool, bool> isAiming;

	private const float ThirdChargeTakes = 0.5f;

	private float chargedAt;

	private bool hitboxIsRaised;

	private CharacterBook.Page page;

	private Action closeMenu;

	private static readonly Func<bool, Sprite> askFace = AskFace;

	public const string VoicePackFolder = "sakuya_voices";

	public const string SoundPackFolder = "sakuya_sounds";

	private const int VoiceMixerGroup = 6;

	private float nextIdleLine;

	private bool globalMomentsHooked;

	private const string PlayingFlag = "SakuyaIzayoi.Playing";

	private const string CarriersFlag = "SakuyaIzayoi.Carriers";

	private const int FramesBeforeGivingUp = 120;

	private string modFolder;

	private string assets;

	private Pack pack;

	private Transform vault;

	private Transform stage;

	private Audio sounds;

	private Voices voices;

	private List<Move> moves;

	private Fx fx;

	private GameWorld world;

	private Director director;

	private mvShooterMeleeInput input;

	private bool connected;

	private bool busy;

	private bool dataReady;

	private bool greeted;

	private float nextTry;

	private int failedFrames;

	private Action<bool> watchUnfinishedRuns;

	private readonly List<KeyValuePair<string, Action>> everyFrame = new List<KeyValuePair<string, Action>>();

	private string readAnimations;

	private object switchKey;

	private Action removeSwitchKey;

	private Action removeClockSwitch;

	private Action giveBackAchievements;

	private static SakuyaCharacter self;

	private string Business => Guard.Ask("return to idle", whyBusy, about: true, "unknown");

	private float GroundSpeed => new Vector2(input.cc._rigidbody.velocity.x, input.cc._rigidbody.velocity.z).magnitude;

	private bool IsCharging => Guard.Ask("charge effects", isCharging, about: true, otherwise: false);

	private bool IsAiming => Guard.Ask("rune circle barrage", isAiming, about: true, otherwise: false);

	public bool IsPlayed
	{
		get
		{
			if ((bool)input && (bool)input.cc && (bool)input.cc.playerAttributeMgr)
			{
				return input.cc.playerAttributeMgr.characterName == CharacterData.Name;
			}
			return false;
		}
	}

	public mvShooterMeleeInput Input => input;

	private Transform player => input.transform;

	// ---- Sets her up on the player model ----
	private void PutOn(GameObject prefab)
	{
		TakeOff();
		Animator animator = input.cc.animator;
		bool flag = prefab != template;
		Vrm10Instance vrm10Instance = input.GetComponentsInChildren<Vrm10Instance>().LastOrDefault();
		if (!vrm10Instance)
		{
			throw new Exception("no model on the player");
		}
		Transform root = vrm10Instance.transform;
		Transform rest = prefab.transform;
		if (fx == null)
		{
			fx = new Fx(stage, LoadTex);
		}
		world = new GameWorld(input, sounds)
		{
			fx = fx,
			turned = (Quaternion rotation) =>
			{
				heldYaw = rotation.eulerAngles.y;
			}
		};
		facingIsOurs = (holdFacing = false);
		previousBaseState = 0;
		wasRunning = false;
		world.knives = new Knives(world, stage)
		{
			mesh = (daggerMesh ? daggerMesh : FallbackMesh()),
			material = (daggerMat ? daggerMat : fx.MaterialFor("glow"))
		};
		ReadAnimations();
		Rig rig = Rig.Build(pack, root, rest, (string name) => HumanBone(name, animator), (Transform bone) => RestCounterpart(bone, root, rest));
		world.rig = rig;
		director = new Director(world, pack, rig)
		{
			nextIsComing = NextIsComing,
			onFinished = OnMoveFinished
		};
		world.director = director;
		vrm = vrm10Instance;
		Guard.Run("afterimages", MakeGhosts);
		world.StopScreenWaves();
		if (flag)
		{
			Guard.Run("imported models", SettleImportedModel);
		}
		world.PrepareGreyWorld();
		world.resumed = () =>
		{
			Say("TimeResumes");
		};
		if (sounds != null)
		{
			Guard.Run("sounds of her own", LoadSounds);
		}
		if (voices != null)
		{
			Guard.Run("voice lines", LoadVoices);
		}
		director.onBegin = OnMoveBegan;
		director.standing = IsStandingAtEase;
		MakeDaggers(root);
		Guard.Run("vanishing", RefreshVisibility);
		Log("body " + (flag ? (prefab.name + " (imported)") : "hers") + " ready, scale " + rig.scale.ToString("0.000") + ", bones " + rig.bone.Count((Transform b) => b) + "/" + rig.bone.Length);
	}

	private void MakeDaggers(Transform model)
	{
		SkinnedMeshRenderer componentInChildren = model.GetComponentInChildren<SkinnedMeshRenderer>(includeInactive: true);
		for (int i = 0; i < daggers.Length; i++)
		{
			bool flag = i == 1;
			GameObject gameObject = new GameObject(flag ? "SakuyaDaggerL" : "SakuyaDaggerR");
			Transform transform = gameObject.transform;
			transform.SetParent(input.cc.animator.GetBoneTransform(flag ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand), worldPositionStays: false);
			transform.localPosition = new Vector3(flag ? (-0.058f) : 0.058f, -0.017f, 0f);
			transform.localRotation = Quaternion.LookRotation(Rig.BladeDir(flag), Vector3.up) * world.knives.modelRotation;
			transform.localScale = Vector3.one * world.knives.scale;
			gameObject.layer = (componentInChildren ? componentInChildren.gameObject.layer : input.gameObject.layer);
			gameObject.AddComponent<MeshFilter>().sharedMesh = world.knives.mesh;
			gameObject.AddComponent<MeshRenderer>().sharedMaterial = world.knives.material;
			gameObject.SetActive(value: false);
			daggers[i] = gameObject;
		}
	}

	// ---- Removes her again ----
	private void TakeOff()
	{
		if (world != null)
		{
			world.StopScreenWaves();
			world.Dispose();
			world = null;
		}
		fx?.Clear();
		director?.ClearAll();
		director = null;
		GameObject[] array = daggers;
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		ClearTags();
		Guard.Undo("her speed in slowed time", StopHastening);
		Guard.Undo("every button at once in true stopped time", StopFlowing);
		Guard.Undo("clicks of the basic attack", forgetClicks);
		if (hitboxIsRaised && (bool)input)
		{
			Guard.Undo("raised hitbox", raiseHitbox);
		}
	}

	private Transform HumanBone(string vrm, Animator a)
	{
		string text = char.ToUpper(vrm[0]) + vrm.Substring(1);
		if (text.EndsWith("ThumbMetacarpal"))
		{
			text = text.Replace("Metacarpal", "Proximal");
		}
		else if (text.EndsWith("ThumbProximal"))
		{
			text = text.Replace("Proximal", "Intermediate");
		}
		if (!Enum.TryParse<HumanBodyBones>(text, out var result))
		{
			return null;
		}
		return a.GetBoneTransform(result);
	}

	private static Transform RestCounterpart(Transform t, Transform root, Transform rest)
	{
		if (t == root)
		{
			return rest;
		}
		Transform transform = (t.parent ? RestCounterpart(t.parent, root, rest) : null);
		if (!transform)
		{
			return null;
		}
		Transform transform2 = null;
		int num = 0;
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).name == t.name)
			{
				num++;
				if (!transform2)
				{
					transform2 = transform.GetChild(i);
				}
			}
		}
		if (num == 1)
		{
			return transform2;
		}
		int num2 = 0;
		for (int j = 0; j < t.GetSiblingIndex(); j++)
		{
			if (t.parent.GetChild(j).name == t.name)
			{
				num2++;
			}
		}
		for (int k = 0; k < transform.childCount; k++)
		{
			if (transform.GetChild(k).name == t.name && num2-- == 0)
			{
				return transform.GetChild(k);
			}
		}
		return transform2;
	}

	[Extra("afterimages")]
	private void MakeGhosts()
	{
		List<Material> list = (input.cc.characterTrail ? input.cc.characterTrail.trailMaterials : null);
		world.ghosts = new Ghosts(vrm, (list != null && list.Count > 0) ? list[0] : null, stage, 6);
	}

	[Extra("imported models")]
	private void SettleImportedModel()
	{
		ImportedModel.FixMaterials(vrm.gameObject, input.cc.humanModelMgr.modelName);
		if ((bool)input.cc.highlightEffect)
		{
			input.cc.highlightEffect.Refresh(discardCachedMeshes: true);
		}
		ImportedModel.CalmCloth(vrm);
	}

	[Extra("vanishing")]
	private void RefreshVisibility()
	{
		if ((bool)input.cc.showHideMgr)
		{
			input.cc.showHideMgr.Refresh();
		}
	}

	private static Mesh FallbackMesh()
	{
		Mesh mesh = new Mesh();
		mesh.vertices = new Vector3[4]
		{
			new Vector3(-0.2f, 0f, 0f),
			new Vector3(0.2f, 0f, 0f),
			new Vector3(0f, 3f, 0f),
			new Vector3(0f, 0f, 0.08f)
		};
		mesh.triangles = new int[12]
		{
			0, 2, 1, 0, 3, 2, 3, 1, 2, 0,
			1, 3
		};
		mesh.uv = new Vector2[4];
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private Texture2D LoadTex(string n)
	{
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true);
		string path = Path.Combine(assets, "textures", n + ".png");
		if (File.Exists(path))
		{
			texture2D.LoadImage(File.ReadAllBytes(path));
		}
		else
		{
			Log("missing picture " + n);
		}
		texture2D.wrapMode = TextureWrapMode.Clamp;
		texture2D.anisoLevel = 4;
		texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
		return texture2D;
	}

	private static float Yaw(Vector3 v)
	{
		return Mathf.Atan2(v.x, v.z) * 57.29578f;
	}

	private void ApplyMovement()
	{
		if (director == null || !IsPlayed)
		{
			return;
		}
		try
		{
			Guard.Run("own facing", updateFacing, Time.deltaTime);
			if (director.current == null)
			{
				if (IsCharging && input.cc.isGrounded)
				{
					input.cc.SetVelocity(new Vector3(0f, Mathf.Min(0f, input.cc._rigidbody.velocity.y), 0f));
				}
				return;
			}
			float deltaTime = Time.deltaTime;
			if (!(deltaTime <= 0f))
			{
				mvThirdPersonController cc = input.cc;
				director.grounded = cc.isGrounded && (!director.current.airborne || director.time > 0.3f);
				Vector3 velocity = director.Travel(deltaTime, out var falling);
				if (!falling)
				{
					velocity.y = Mathf.Min(0f, cc._rigidbody.velocity.y);
				}
				cc.SetVelocity(velocity);
			}
		}
		catch (Exception e)
		{
			LogOnce("movement", e);
		}
	}

	// ---- Which way she faces ----
	[Extra("own facing")]
	private void UpdateFacing(float dt)
	{
		bool flag = director.current != null;
		if (flag)
		{
			if (!facingIsOurs)
			{
				heldYaw = player.eulerAngles.y;
				largestPush = 0f;
			}
			facingIsOurs = (holdFacing = true);
			if (director.current.startsInstantly && director.facing.sqrMagnitude > 0.01f)
			{
				heldYaw = Yaw(director.facing);
			}
		}
		else if (holdFacing)
		{
			if (!IsSteering())
			{
				string business = Business;
				if ((business == null || !(business != "in the air")) && !IsAiming && !((player.position - lastPosition).sqrMagnitude > 6f) && (!(Time.time - endedAt > 8f) || input.cc.isStrafing))
				{
					goto IL_0119;
				}
			}
			holdFacing = false;
		}
		goto IL_0119;
		IL_0119:
		lastPosition = player.position;
		if (!flag && !holdFacing)
		{
			facingIsOurs = false;
			return;
		}
		if (!flag && (world.timeStopped || Time.time - endedAt < 4f) && director.target != null && world.CentreOf(director.target, out var centre))
		{
			Vector3 vector = centre - player.position;
			vector.y = 0f;
			float magnitude = vector.magnitude;
			if (magnitude > 0.2f && magnitude < 7f)
			{
				director.facing = (director.backTurned ? (-vector / magnitude) : (vector / magnitude));
			}
		}
		if (director.facing.sqrMagnitude > 0.01f)
		{
			heldYaw = Mathf.LerpAngle(heldYaw, Yaw(director.facing), 1f - Mathf.Exp((0f - (flag ? 28f : 12f)) * dt));
		}
		player.rotation = Quaternion.Euler(0f, heldYaw, 0f);
	}

	[Extra("own facing")]
	private void EnforceFacing()
	{
		if (facingIsOurs)
		{
			float num = Mathf.Abs(Mathf.DeltaAngle(player.eulerAngles.y, heldYaw));
			if (!(num < 0.4f))
			{
				largestPush = Mathf.Max(largestPush, num);
				player.rotation = Quaternion.Euler(0f, heldYaw, 0f);
			}
		}
	}

	[Extra("every button at once in true stopped time")]
	private void LetItFlow()
	{
		if (!world.flowsFreely)
		{
			StopFlowing();
			return;
		}
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if ((bool)myInputMgr && GlobalVar.isInputActive && !input.cc.isDead)
		{
			if (!flows)
			{
				flows = true;
				lockedBefore = input.lockMeleeInput;
				wishes.Clear();
				clicksLeft = 0;
				holds = myInputMgr.attack.IsPressed();
				string text = ((director.current != null) ? director.current.title : "");
				comboStep = (text.StartsWith("SakuyaCombo") ? (text[text.Length - 1] - 48) : 0);
			}
			input.lockMeleeInput = true;
			ListenToAttack();
			if (Pressed(myInputMgr.specialAttack) && !wishes.Contains(CharacterData.Special) && input.cc.playerAttributeMgr.IsSpAttackValid())
			{
				PayForSpecial();
				Wish(CharacterData.Special);
			}
			if (Pressed(myInputMgr.aim) && director.current != null && !IsRetreat(director.current.title))
			{
				input.cc.playerAttributeMgr.UpdateStamina(0f, 0.5f);
				Wish(input.cc.effectMgr.CanObBackTrick() ? "SakuyaVolley" : "SakuyaRetreat");
			}
			if ((director.current != null && !director.current.airborne && Pressed(myInputMgr.jump) && input.cc.isGrounded) || (Pressed(myInputMgr.dash) && director.current != null))
			{
				director.End(0.12f);
				ClearTags();
			}
			if (wishes.Count > 0 && Time.time - beganLast >= 0.07f)
			{
				string title = wishes[0];
				wishes.RemoveAt(0);
				BeginFreely(title);
			}
		}
	}

	private static bool Pressed(InputAction key)
	{
		return key?.WasPressedThisFrame() ?? false;
	}

	private static bool IsRetreat(string title)
	{
		if (!(title == "SakuyaRetreat"))
		{
			return title == "SakuyaVolley";
		}
		return true;
	}

	private void Wish(string title)
	{
		if (!wishes.Contains(title))
		{
			wishes.Add(title);
		}
	}

	[Extra("every button at once in true stopped time")]
	private void ListenToAttack()
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		HoldingMgr holdingMgr = input.holdingMgr;
		if (Pressed(myInputMgr.attack))
		{
			holds = true;
			pressedAt = Time.time;
			holdingMgr.HoldingButtonDown();
		}
		if (holds && Time.time - pressedAt > holdingMgr.startHoldingDelay && myInputMgr.attack.IsPressed() && (bool)input.trickMgr.curTrick && input.trickMgr.curTrick.title == "SakuyaTheWorld")
		{
			input.cc.playerStateMgr.CancelFullBodyAnim();
		}
		if (holds && myInputMgr.attack.IsPressed())
		{
			holdingMgr.Holding();
		}
		else if (holds)
		{
			holds = false;
			int curHoldingLevel = holdingMgr.GetCurHoldingLevel();
			holdingMgr.HoldingEnd(isCancel: true);
			holdingMgr.HoldingButtonUp();
			if (curHoldingLevel > 0)
			{
				if (Time.time - chargedUpAt < 0.2f)
				{
					input.cc.playerEventMgr.onPerfectHolding.Invoke();
				}
				Wish("SakuyaCharge" + Mathf.Min(curHoldingLevel, 3));
			}
			else
			{
				clicksLeft = Mathf.Min(2, clicksLeft + 1);
				clickedAt = Time.time;
			}
		}
		if (Time.time - clickedAt > 1f)
		{
			clicksLeft = 0;
		}
		if (clicksLeft != 0 && !(Time.time - beganLast < 0.07f))
		{
			string text = WhatAClickMeans();
			if (text != null)
			{
				clicksLeft--;
				BeginFreely(text);
			}
		}
	}

	[Extra("every button at once in true stopped time")]
	private string WhatAClickMeans()
	{
		Move current = director.current;
		if (input.cc.misGroundDash.IsOnAction || (current == null && input.cc.isGrounded && input.cc.playerStateMgr.IsInDashSwing()))
		{
			return "SakuyaDash";
		}
		if (!input.cc.isGrounded && player.position.y - world.GroundBelow(player.position + Vector3.up * 0.2f).y >= input.airAttackMinHight)
		{
			if (current == null || !current.airborne || !(director.time < current.Decided))
			{
				return "SakuyaAir";
			}
			return null;
		}
		if (current != null && current.kind == Trick.Combo && current.title.StartsWith("SakuyaCombo") && director.time < current.Decided + 0.02f)
		{
			return null;
		}
		int num = ((world.TalentValue("SakuyaDancingStar") > 0f) ? 6 : 5);
		return "SakuyaCombo" + (comboStep % num + 1);
	}

	[Extra("every button at once in true stopped time")]
	private void BeginFreely(string title)
	{
		if (title.StartsWith("SakuyaCombo"))
		{
			comboStep = title[title.Length - 1] - 48;
		}
		input.cc.misGroundDash.ExitActionState();
		input.cc.misAirDash.ExitActionState();
		if (!(title == "SakuyaAir") && !input.cc.isGrounded)
		{
			director.overlay.ComeDownFrom(Mathf.Clamp(player.position.y - world.GroundBelow(player.position + Vector3.up * 0.2f).y, 0f, 6f));
			input.cc.playerStateMgr.TeleportPlayerToGround();
		}
		if ((bool)input.trickMgr.curTrick)
		{
			input.cc.playerStateMgr.CancelFullBodyAnim();
		}
		beganLast = Time.time;
		BeginMove(title);
		LogLimited("flows into " + title);
	}

	[Extra("every button at once in true stopped time")]
	private void PayForSpecial()
	{
		input.cc.playerAttributeMgr.UpdateSuperArmor(SuperArmorType.Immune, 2.5f, "Special");
		input.cc.playerEventMgr.onSpecialAttackRelease.Invoke();
	}

	[Extra("every button at once in true stopped time")]
	private void StopFlowing()
	{
		if (flows)
		{
			flows = false;
			wishes.Clear();
			if ((bool)input)
			{
				input.lockMeleeInput = lockedBefore;
			}
		}
	}

	private void KeepTime(Animator animator)
	{
		bool flag = director.current != null;
		float speed = animator.speed;
		float num = pace.Next(speed, flag ? world.haste.attacks : 1f, Time.time);
		if (speed != num)
		{
			animator.speed = num;
		}
		director.playbackSpeed = (flag ? Mathf.Clamp(num, 0f, 2f) : 1f);
	}

	[Extra("her speed in slowed time")]
	private void Hasten()
	{
		Haste haste = world.haste;
		if (haste.steps > 1f || stepsFaster)
		{
			stepsFaster = haste.steps > 1f;
			input.cc.playerAttributeMgr.SetMoveSpeedMultiplier(haste.steps);
		}
		SetChargeSpeed(haste.charging);
		if (haste.barrage > 1f && Barrage.NextShot != null && (bool)input.cc.servantTrickMgr)
		{
			ServantTrickMgr servantTrickMgr = input.cc.servantTrickMgr;
			Barrage.NextShot.SetValue(servantTrickMgr, (float)Barrage.NextShot.GetValue(servantTrickMgr) - Time.deltaTime * (haste.barrage - 1f));
		}
		if (world.timeSlowed && (director.current != null || GroundSpeed > 1.5f || !input.cc.isGrounded))
		{
			world.LeaveSilver();
		}
	}

	[Extra("her speed in slowed time")]
	private void SetChargeSpeed(float speed)
	{
		if (!(Mathf.Abs(speed - chargesAt) < 0.01f) && (bool)input.holdingMgr)
		{
			chargesAt = speed;
			List<HoldingMgr.HoldingLevelCfg> holdingLevelList = input.holdingMgr.holdingLevelList;
			for (int i = 0; i < holdingLevelList.Count; i++)
			{
				holdingLevelList[i].time = (float)i * 0.75f / speed;
			}
		}
	}

	[Extra("her speed in slowed time")]
	private void StopHastening()
	{
		if ((bool)input && (bool)input.cc)
		{
			SetChargeSpeed(1f);
			if (stepsFaster)
			{
				stepsFaster = false;
				input.cc.playerAttributeMgr.SetMoveSpeedMultiplier(1f);
			}
			if ((bool)input.cc.animator)
			{
				input.cc.animator.speed = 1f;
			}
		}
	}

	private void FitTheWeapon()
	{
		CharacterData.SetComboLength((world.TalentValue("SakuyaDancingStar") > 0f) ? 6 : 5);
		string special;
		if (world.TalentValue("SakuyaLightspeed") > 0f)
		{
			special = "SakuyaLightspeed";
		}
		else
		{
			special = ((world.TalentValue("SakuyaLunaClockV2") > 0f) ? "SakuyaLunaVanish" : "SakuyaLunaClock");
		}
		CharacterData.SetSpecial(special);
		float ultimateCost;
		if (world.timeStopped || world.timeSlowed)
		{
			ultimateCost = 99999f;
		}
		else
		{
			ultimateCost = (director.HasBothHalves ? 50f : 100f);
		}
		CharacterData.SetUltimateCost(ultimateCost);
	}

	private void LogLimited(string what)
	{
		if (logCount++ < 80)
		{
			Log(what);
		}
	}

	[Extra("return to idle")]
	private bool IsSteering()
	{
		Vector3 vector = input.cc.input;
		if (new Vector2(vector.x, vector.z).magnitude < 0.15f)
		{
			return false;
		}
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (!(myInputMgr == null) && myInputMgr.move != null && !(myInputMgr.move.ReadValue<Vector2>().magnitude > 0.15f) && (myInputMgr.sprint == null || !myInputMgr.sprint.IsPressed()))
		{
			if (myInputMgr.dash != null)
			{
				return myInputMgr.dash.IsPressed();
			}
			return false;
		}
		return true;
	}

	private bool IsAtEase()
	{
		return Business == null;
	}

	private bool IsStandingAtEase()
	{
		string business = Business;
		if (business != null)
		{
			LogLimited("no return to idle: " + business);
		}
		return business == null;
	}

	[Extra("return to idle")]
	private string WhyBusy(bool _)
	{
		mvThirdPersonController cc = input.cc;
		if (cc.isGrounded)
		{
			lastGround = Time.time;
		}
		if (cc.isDead)
		{
			return "dead";
		}
		if (cc.isInReaction)
		{
			return "hit";
		}
		if (IsSteering())
		{
			return "moving";
		}
		if (Time.time - lastGround > 0.15f)
		{
			return "in the air";
		}
		if ((bool)input.holdingMgr && input.holdingMgr.isInHoldingAnim)
		{
			return "charging";
		}
		if (cc.misGroundDash.IsOnAction || cc.misAirDash.IsOnAction || cc.misGrapplingRope.IsOnAction)
		{
			return "dodging";
		}
		if (cc.humanActionMgr.isInRideAction || cc.humanActionMgr.isInSitAction)
		{
			return "seated";
		}
		return null;
	}

	private static bool IsLocomotion(int state)
	{
		return locomotion.Contains(state);
	}

	// ---- Easing back to idle ----
	[Extra("return to idle")]
	private void UpdateReturnToIdle()
	{
		if (previousMove != null && director.current == null)
		{
			LogMoveEnd(previousMove.title);
		}
		previousMove = director.current;
		Overlay overlay = director.overlay;
		Animator animator = input.cc.animator;
		int baseLayer = input.cc.baseLayer;
		int state = (animator.IsInTransition(baseLayer) ? animator.GetNextAnimatorStateInfo(baseLayer).shortNameHash : animator.GetCurrentAnimatorStateInfo(baseLayer).shortNameHash);
		bool flag = IsLocomotion(state) && movementEndings.Contains(previousBaseState);
		previousBaseState = state;
		string business = Business;
		if (business == null && director.current == null && !charging && !overlay.Playing && !overlay.Settling)
		{
			float groundSpeed = GroundSpeed;
			if (flag)
			{
				wasRunning = false;
				overlay.Gather((groundSpeed < 2f) ? 0.72f : 0.5f);
				LogLimited("back to idle after a movement, pace " + groundSpeed.ToString("0.0"));
			}
			else if (wasRunning && IsLocomotion(state) && groundSpeed < 1f)
			{
				wasRunning = false;
				overlay.Gather(0.62f);
			}
		}
		if (director.current != null || !IsLocomotion(state))
		{
			wasRunning = false;
		}
		else if (business == "moving" && GroundSpeed > 1.8f)
		{
			wasRunning = true;
		}
		if (overlay.Settling && business != null)
		{
			LogLimited("return to idle cut at " + overlay.SettleAge.ToString("0.00") + " s: " + business);
			overlay.CutSettleShort(0.2f);
		}
		if (wasSettling && !overlay.Settling && business == null && director.current == null)
		{
			LogLimited("back to idle, complete");
		}
		wasSettling = overlay.Settling;
	}

	[Extra("retreat shot after landing")]
	private void UpdateLanding()
	{
		if (director.current != null)
		{
			lastMoveTitle = director.current.title;
			if (lastMoveTitle != "SakuyaAir")
			{
				landingOpened = false;
			}
			else if (director.time < 0.5f)
			{
				landingOpened = false;
			}
			else if (!landingOpened && director.time >= 0.84f && director.grounded && input.cc.isGrounded)
			{
				landingOpened = true;
				input.trickMgr.ForceFadeOut();
			}
		}
		else
		{
			MyInputMgr myInputMgr = GlobalVar.myInputMgr;
			if (!(lastMoveTitle != "SakuyaAir") && !(Time.time - endedAt > 0.4f) && !(myInputMgr == null) && myInputMgr.aim != null && myInputMgr.aim.WasPressedThisFrame() && input.cc.isGrounded && !input.cc.isInReaction && !input.trickMgr.curTrick && !charging)
			{
				lastMoveTitle = "";
				LogLimited("retreat shot just after the landing");
				input.weaponMgr.ReleaseTrickImmediately(ReleaseTrickType.Combo, -2);
			}
		}
	}

	[Extra("return to idle")]
	private void LogMoveEnd(string title)
	{
		string text = title + " ended";
		if (director.target != null && world.CentreOf(director.target, out var centre))
		{
			Vector3 v = centre - player.position;
			text = text + ", " + Mathf.Abs(Mathf.DeltaAngle(heldYaw, Yaw(v))).ToString("0") + " degrees off the enemy" + (director.backTurned ? " (back turned)" : "") + " at " + new Vector2(v.x, v.z).magnitude.ToString("0.0") + " m";
		}
		if (largestPush > 1f)
		{
			text = text + "; the game had tried to turn her by " + largestPush.ToString("0");
		}
		largestPush = 0f;
		LogLimited(text + "; aim setting " + GlobalVar.autoLockEnemyType + (input.cc.isStrafing ? ", strafing" : "") + (input.cc.IsAnimatorTag("CustomAction") ? ", tagged busy" : ""));
	}

	// ---- Borrows the model from the game ----
	private IEnumerator LoadBossModel()
	{
		if (loading)
		{
			yield break;
		}
		loading = true;
		Scene room = default;
		found = null;
		UnityAction<Scene, LoadSceneMode> look = (Scene scene, LoadSceneMode _) =>
		{
			if (scene.name == "Sakuya_Boss_BF")
			{
				room = scene;
				Guard.Run("her own model", FindModelIn, scene);
				GameObject[] rootGameObjects = scene.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					rootGameObjects[i].SetActive(value: false);
				}
			}
		};
		SceneManager.sceneLoaded += look;
		yield return SceneManager.LoadSceneAsync("Sakuya_Boss_BF", LoadSceneMode.Additive);
		yield return null;
		SceneManager.sceneLoaded -= look;
		if ((bool)found)
		{
			TryPrepare(found);
		}
		else
		{
			Log("no model in the boss room");
		}
		if (room.IsValid() && room.isLoaded)
		{
			yield return SceneManager.UnloadSceneAsync(room);
		}
		loading = false;
	}

	[Extra("her own model")]
	private void FindModelIn(Scene room)
	{
		GameObject[] rootGameObjects = room.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			ChallengePoint[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<ChallengePoint>(includeInactive: true);
			foreach (ChallengePoint challengePoint in componentsInChildren)
			{
				if ((bool)challengePoint.modelPrefab && (!found || (challengePoint.bossTitle ?? "").Contains("Sakuya")))
				{
					found = challengePoint.modelPrefab;
				}
			}
		}
	}

	private void BorrowSafeModel()
	{
		GameObject gameObject = Guard.Ask("the model of the safe character", AskSafeModel, "Youmu", null);
		if (!gameObject)
		{
			Log("neither her own model nor that of Youmu can be found");
			return;
		}
		Log("her own model is out of reach, borrowing that of Youmu");
		TryPrepare(gameObject);
	}

	[Extra("the model of the safe character")]
	private static GameObject AskSafeModel(string who)
	{
		myCharacter character = myConfigMgr.instance.GetCharacter(who);
		if (!character || !character.model)
		{
			return null;
		}
		return myDataMgr.instance.GetHumanModelPrefab(character.model);
	}

	private void TryPrepare(GameObject prefab)
	{
		try
		{
			PrepareModel(prefab);
		}
		catch (Exception e)
		{
			LogOnce("model", e);
			template = null;
		}
	}

	// ---- Gets the model ready ----
	private void PrepareModel(GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, vault);
		gameObject.name = "SakuyaModel";
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		Animator component = gameObject.GetComponent<Animator>();
		if (!component || !component.avatar || !component.avatar.isHuman)
		{
			throw new Exception("model has no humanoid avatar");
		}
		component.runtimeAnimatorController = null;
		component.applyRootMotion = false;
		MonoBehaviour[] componentsInChildren = gameObject.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if ((bool)monoBehaviour && monoBehaviour.GetType().Name == "AIAccessoryMgr")
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
		}
		if (!gameObject.GetComponentInChildren<Vrm10Instance>(includeInactive: true))
		{
			Log("note: the model has no Vrm10Instance");
		}
		Transform[] componentsInChildren2 = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren2)
		{
			if (transform.name.StartsWith("Dagger_") || transform.name.StartsWith("MultiDagger"))
			{
				MeshFilter componentInChildren = transform.GetComponentInChildren<MeshFilter>(includeInactive: true);
				MeshRenderer componentInChildren2 = transform.GetComponentInChildren<MeshRenderer>(includeInactive: true);
				if ((bool)componentInChildren && (bool)componentInChildren2 && (bool)componentInChildren.sharedMesh && !daggerMesh && transform.name.StartsWith("Dagger_"))
				{
					daggerMesh = componentInChildren.sharedMesh;
					daggerMat = componentInChildren2.sharedMaterial;
					Log("dagger mesh " + daggerMesh.name + " bounds " + daggerMesh.bounds.ToString() + " scale " + componentInChildren.transform.lossyScale.ToString() + " rot " + componentInChildren.transform.localEulerAngles.ToString());
				}
				transform.gameObject.SetActive(value: false);
			}
		}
		Guard.Run("calmer cloth", CalmCloth, gameObject);
		CharacterData.Model.modelPrefab = gameObject;
		template = gameObject;
		Log("model " + prefab.name + " ready");
	}

	[Extra("calmer cloth")]
	private static void CalmCloth(GameObject g)
	{
		Vrm10Instance componentInChildren = g.GetComponentInChildren<Vrm10Instance>(includeInactive: true);
		if (!componentInChildren)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (Vrm10InstanceSpringBone.Spring spring in componentInChildren.SpringBone.Springs)
		{
			bool flag = false;
			foreach (VRM10SpringBoneJoint joint in spring.Joints)
			{
				if ((bool)joint)
				{
					string text = joint.name;
					bool flag2 = text.Contains("AdditionalClothing");
					bool flag3 = text.Contains("CustomItem");
					bool flag4 = text.Contains("Hair");
					if (flag2)
					{
						joint.m_stiffnessForce = Mathf.Max(joint.m_stiffnessForce, 2.6f);
						joint.m_dragForce = Mathf.Max(joint.m_dragForce, 0.5f);
						joint.m_gravityPower = Mathf.Max(joint.m_gravityPower, 0.4f);
						joint.m_gravityDir = Vector3.down;
						flag = true;
						num++;
					}
					else if (flag3)
					{
						joint.m_stiffnessForce = Mathf.Max(joint.m_stiffnessForce, 1.6f);
						joint.m_dragForce = Mathf.Max(joint.m_dragForce, 0.5f);
						flag = true;
						num3++;
					}
					else if (flag4)
					{
						joint.m_dragForce = Mathf.Max(joint.m_dragForce, 0.5f);
						num2++;
					}
				}
			}
			if (flag)
			{
				spring.Center = componentInChildren.transform;
			}
		}
		Log("cloth settled: " + num + " skirt, " + num3 + " ribbon and " + num2 + " hair joints");
	}

	[Extra("own facing")]
	private static Vector3 WantedDirection(bool _)
	{
		if (!GlobalVar.myInputMgr || GlobalVar.myInputMgr.move == null || !GlobalVar.mainCamera)
		{
			return Vector3.zero;
		}
		Vector2 vector = GlobalVar.myInputMgr.move.ReadValue<Vector2>();
		if (vector.sqrMagnitude <= 0.1f)
		{
			return Vector3.zero;
		}
		float y = GlobalVar.mainCamera.transform.eulerAngles.y;
		return (Quaternion.Euler(0f, y, 0f) * new Vector3(vector.x, 0f, vector.y)).normalized;
	}

	private void OnTrickStart(myTrick trick)
	{
		if (director == null || !IsPlayed || !trick)
		{
			return;
		}
		try
		{
			if (trick.title == "SakuyaVolley")
			{
				bool canParry = director.CanParry;
				float num = 0.61999995f;
				CharacterData.SetTimes(trick, canParry ? (num + 1.12f) : 1.14f, canParry ? (num + 0.64f + director.ParryWindow + 0.04f) : 1.36f);
			}
			if (trick.title == "SakuyaRetreat")
			{
				bool canParry2 = director.CanParry;
				float num2 = 0.64f + director.ParryWindow;
				CharacterData.SetTimes(trick, canParry2 ? 1.12f : 0.58f, canParry2 ? (num2 + 0.04f) : 0.74f);
			}
			BeginMove(trick.title);
		}
		catch (Exception e)
		{
			LogOnce("trick " + trick.title, e);
		}
	}

	private void BeginMove(string title)
	{
		ClearTags();
		director.heading = Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero);
		if (!director.Begin(title))
		{
			director.End();
			return;
		}
		if (director.current.airborne)
		{
			isJumping?.SetValue(input.cc, false);
			director.grounded = false;
		}
		director.overlay.ArmsDown(0.1f);
		aiming = false;
		charging = false;
		PutOutChargeDial(0.2f);
		Guard.Run("state tags", AddTags);
	}

	private void OnMoveBegan(Move move)
	{
		string text = VoiceLineOf(move.title);
		if (text != null)
		{
			Say(text);
		}
		if (move.kind == Trick.Holding)
		{
			world.Protect(fully: false, move.Length, "SakuyaCharge");
		}
		else if (move.kind == Trick.Grap)
		{
			world.LetGoOfPaused();
			world.Protect(fully: true, 1.9f, "SakuyaGrap");
		}
	}

	private static string VoiceLineOf(string title)
	{
		switch (title)
		{
		case "SakuyaLunaClock2":
		case "SakuyaGuard":
			return null;
		case "SakuyaLunaVanish":
		case "SakuyaLightspeed":
			return "LunaClock";
		case "SakuyaVolley":
			return "Retreat";
		default:
			return title.Substring("Sakuya".Length);
		}
	}

	private void OnTrickEnd(bool moving, myTrick trick)
	{
		if ((director == null || !world.flowsFreely || director.current == null || !trick || !(trick.title != director.current.title)) && !((director == null) | moving))
		{
			endedAt = Time.time;
			ClearTags();
			if (director.current != null)
			{
				director.End();
			}
		}
	}

	private void OnMoveFinished()
	{
		endedAt = Time.time;
		ClearTags();
		Guard.Run("clicks of the basic attack", stringEnds);
		Guard.Run("state tags", EndCarrier);
	}

	[Extra("state tags")]
	private void EndCarrier()
	{
		if ((bool)input.trickMgr.curTrick)
		{
			input.cc.playerStateMgr.CancelFullBodyAnim(0.16f);
		}
	}

	[Extra("state tags")]
	private void AddTags()
	{
		string[] array = director.current.tags;
		foreach (string item in array)
		{
			input.cc.animatorStateInfos.AddStateInfo(item, input.cc.poseLayer);
			tags.Add(item);
		}
	}

	private void ClearTags()
	{
		if (tags.Count > 0)
		{
			Guard.Undo("state tags", RemoveTags);
			tags.Clear();
		}
	}

	[Extra("state tags")]
	private void RemoveTags()
	{
		if (!input)
		{
			return;
		}
		foreach (string tag in tags)
		{
			input.cc.animatorStateInfos.RemoveStateInfo(tag, input.cc.poseLayer);
		}
	}

	[Extra("charge effects")]
	private void ListenForCharges()
	{
		input.cc.playerEventMgr.onHoldingLevelUp.AddListener(OnCharge);
		input.cc.playerEventMgr.onPerfectHolding.AddListener(OnPerfectCharge);
	}

	private void OnPerfectCharge()
	{
		if (director != null)
		{
			world.PlaySound("glint", 0.6f, 1.3f);
		}
	}

	private void OnCharge(int level)
	{
		if (director == null || !IsPlayed)
		{
			return;
		}
		chargedUpAt = Time.time;
		Color color;
		if (level >= 3)
		{
			color = Fx.Red;
		}
		else
		{
			color = ((level == 2) ? Fx.Deep : Fx.Ice);
		}
		world.PlaySound("charge", 0.7f, 0.9f + (float)level * 0.12f);
		Vector3 vector = player.position + Vector3.up * 0.06f;
		fx.Ring(vector, Fx.Floor, 0.3f, 1.6f + 0.4f * (float)level, 0.4f, color, 2.6f);
		fx.Ring(vector + Vector3.up, fx.cameraRotation, 0.2f, 0.9f + 0.2f * (float)level, 0.3f, color, 2.2f);
		GameObject[] array = daggers;
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject)
			{
				fx.Glint(gameObject.transform.position, 0.6f + 0.15f * (float)level, Fx.Silver, 4f, 0.28f);
			}
		}
		if (chargeDial != null)
		{
			chargeDial.color = color;
			chargeDial.radius = 0.95f + 0.22f * (float)level;
			chargeDial.speed = 2.5f + (float)level * 2f;
			chargeDial.strength = 1.2f + (float)level * 0.35f;
		}
	}

	[Extra("clicks of the basic attack")]
	private void ListenForClicks()
	{
		clicks = new ComboClicks(input);
	}

	[Extra("clicks of the basic attack")]
	private void KeepClicks()
	{
		Move current = director.current;
		clicks?.Update(current != null && (current.kind == Trick.Combo || current.kind == Trick.Dash), current == null);
	}

	[Extra("clicks of the basic attack")]
	private void ForgetClicks()
	{
		clicks?.Restore();
	}

	[Extra("clicks of the basic attack")]
	private void StringEnds()
	{
		clicks?.StringEnds();
	}

	private bool NextIsComing()
	{
		return Guard.Ask("clicks of the basic attack", hasNext, this, otherwise: false);
	}

	[Extra("clicks of the basic attack")]
	private static bool HasNext(SakuyaCharacter she)
	{
		if (she.clicks != null)
		{
			return she.clicks.NextIsComing;
		}
		return false;
	}

	[Extra("afterimages")]
	private void ListenForCancels()
	{
		input.cc.playerEventMgr.onTrickCancel.AddListener(() =>
		{
			if (IsPlayed && director != null)
			{
				world.AfterImage(0.12f, 0.05f);
			}
		});
	}

	[Extra("rune circle barrage")]
	private void ListenForBarrage()
	{
		input.cc.playerEventMgr.onSpawn.AddListener(OnSpawn);
	}

	[Extra("rune circle barrage")]
	private void OnSpawn(string title, GameObject shot)
	{
		if (title != "SakuyaCircleShot" || director == null || !IsPlayed || !shot)
		{
			return;
		}
		try
		{
			Vector3 position = shot.transform.position;
			Vector3 forward = shot.transform.forward;
			Vector3 aim = (Physics.Raycast(position + forward * 0.3f, forward, out var hitInfo, 90f, GlobalVar.LaserLayerMask, QueryTriggerInteraction.Ignore) ? hitInfo.point : (position + forward * 45f));
			if (world.FindTarget(out var centre, out var radius, out var _) && Vector3.Cross(forward, centre - position).magnitude < radius + 0.5f && Vector3.Dot(forward, centre - position) > 0f)
			{
				aim = centre;
			}
			director.CircleShot(aim);
		}
		catch (Exception e)
		{
			LogOnce("rune circle", e);
		}
	}

	[Extra("parry")]
	private void ListenForParries()
	{
		input.cc.playerEventMgr.onReceiveAttack.AddListener(OnReceiveAttack);
	}

	// ---- When an enemy attacks her ----
	[Extra("parry")]
	private void OnReceiveAttack(vDamage damage)
	{
		if (director == null || !IsPlayed || damage == null || !director.Parrying)
		{
			return;
		}
		try
		{
			input.cc.effectMgr.OnBlock(damage, isHolding: false);
			damage.isInvalid = true;
			world.Protect(fully: true, 1.1f, "SakuyaParry");
			AIUnitMgr aIUnitMgr = (damage.sender ? damage.sender.GetComponentInParent<AIUnitMgr>() : null);
			if ((bool)aIUnitMgr)
			{
				input.cc.SetAttackTarget(aIUnitMgr.transform);
				Vector3 vector = aIUnitMgr.transform.position - player.position;
				director.heading = Vector3.ProjectOnPlane(vector, Vector3.up).normalized;
			}
			ShowParry();
			float num = world.TalentValue("SakuyaPrivateSquare");
			if (num > 0f && (bool)aIUnitMgr)
			{
				world.PauseOne(aIUnitMgr.transform, num);
			}
			input.weaponMgr.curReleaseTrickType = ReleaseTrickType.Combo;
			input.trickMgr.ReleaseTrick("SakuyaParry", ReleaseTrickType.Combo);
			counterAt = Time.time + 0.5f;
		}
		catch (Exception e)
		{
			LogOnce("parry", e);
		}
	}

	private void ShowParry()
	{
		Vector3 pos = player.position + director.facing * 0.5f + Vector3.up * 1.2f;
		world.PlaySound("parry");
		world.ShakeScreen(1f);
		fx.Cross(pos, Quaternion.LookRotation(director.facing), 0.95f, Fx.Gold, 2);
		fx.Burst(pos, 34, 9f, Fx.Gold, 0.5f);
		fx.Ring(pos, fx.cameraRotation, 0.2f, 2.2f, 0.35f, Fx.Gold, 2.6f);
	}

	[Extra("parry")]
	private void ReleaseFreeSkill()
	{
		if (!input.cc.isDead && !input.cc.isInReaction)
		{
			input.cc.playerStateMgr.TeleportPlayerToGround();
			world.Protect(fully: true, 2.3f, "SakuyaFree");
			director.freeOfCharge = true;
			input.weaponMgr.curReleaseTrickType = ReleaseTrickType.Special;
			input.trickMgr.ReleaseTrick(CharacterData.Special, ReleaseTrickType.Special);
		}
	}

	private void PrepareGuardedSteps()
	{
		enforceFacing = EnforceFacing;
		updateFacing = UpdateFacing;
		updateReturnToIdle = UpdateReturnToIdle;
		updateLanding = UpdateLanding;
		keepClicks = KeepClicks;
		forgetClicks = ForgetClicks;
		stringEnds = StringEnds;
		raiseHitbox = RaiseHitbox;
		chargeAtOnce = ChargeAtOnce;
		hideWeapon = HideWeapon;
		letTimeGoOn = LetTimeGoOn;
		hasten = Hasten;
		letItFlow = LetItFlow;
		closeEyes = CloseEyes;
		whyBusy = WhyBusy;
		isCharging = AskCharging;
		isAiming = AskAiming;
	}

	private void UpdatePlaying(float dt)
	{
		Animator animator = input.cc.animator;
		animator.logWarnings = false;
		KeepTime(animator);
		world.Tick(dt);
		director.RunScheduled();
		director.UpdateAfterHits(dt);
		director.Update(dt);
		director.overlay.armTime += dt;
		world.ghosts?.Update(dt);
		UpdateCharging();
		UpdateAiming();
		UpdateDaggers();
		FitTheWeapon();
		if (!Guard.Run("her speed in slowed time", hasten) && (stepsFaster || chargesAt != 1f))
		{
			Guard.Undo("her speed in slowed time", StopHastening);
		}
		if (!Guard.Run("every button at once in true stopped time", letItFlow) && flows)
		{
			Guard.Undo("every button at once in true stopped time", StopFlowing);
		}
		if (hitboxIsRaised || director.BodyLift > 0f)
		{
			Guard.Run("raised hitbox", raiseHitbox);
		}
		if ((world.timeStopped && world.StopTotal - world.stopLeft > 0.8f) || (world.timeSlowed && world.SlowTotal - world.slowLeft > 0.8f))
		{
			Guard.Run("ending time stop early", letTimeGoOn);
		}
		Guard.Run("clicks of the basic attack", keepClicks);
		Guard.Run("return to idle", updateReturnToIdle);
		Guard.Run("retreat shot after landing", updateLanding);
		UpdateEyes();
		if (counterAt > 0f && Time.time >= counterAt)
		{
			counterAt = -1f;
			Guard.Run("parry", ReleaseFreeSkill);
		}
	}

	[Extra("charge effects")]
	private bool AskCharging(bool _)
	{
		if ((bool)input.holdingMgr)
		{
			return input.holdingMgr.isInHoldingAnim;
		}
		return false;
	}

	private void UpdateCharging()
	{
		bool flag = director.current == null && IsCharging;
		if (flag != charging)
		{
			charging = flag;
			if (flag)
			{
				BeginCharging();
			}
			else
			{
				EndCharging();
			}
		}
		if ((charging || (world.flowsFreely && IsCharging)) && world.timeStopped && world.TalentValue("SakuyaWorldCharge") > 0f)
		{
			Guard.Run("charge effects", chargeAtOnce);
		}
	}

	private void BeginCharging()
	{
		director.overlay.Play(pack["Charge_Hold_Loop"], 0f, 0.2f);
		chargeDial = fx.Dial(player.position, Fx.Floor, 0.95f, 0f, Fx.Ice, full: false);
		chargeDial.follow = player;
		chargeDial.offset = Vector3.up * 0.05f;
		chargeDial.strength = 1.2f;
		chargeDial.speed = 2.5f;
		chargeDial.fadeIn = 0.25f;
	}

	private void EndCharging()
	{
		if (director.current == null)
		{
			director.ReturnToIdle(0.26f);
		}
		if (chargeDial != null)
		{
			chargeDial.fadeOut = 0.25f;
		}
		PutOutChargeDial(0.25f);
	}

	private void PutOutChargeDial(float seconds)
	{
		if (chargeDial != null)
		{
			chargeDial.life = chargeDial.age + seconds;
			chargeDial = null;
		}
	}

	[Extra("charge effects")]
	private void ChargeAtOnce()
	{
		HoldingMgr holdingMgr = input.holdingMgr;
		while (holdingMgr.GetCurHoldingLevel() < Mathf.Min(2, holdingMgr.GetUnlockHoldingLevel()))
		{
			holdingMgr.AddHoldingLevel();
			chargedAt = Time.time;
		}
		if (holdingMgr.GetCurHoldingLevel() == 2 && Time.time - chargedAt >= 0.5f)
		{
			holdingMgr.AddHoldingLevel();
		}
	}

	[Extra("rune circle barrage")]
	private bool AskAiming(bool _)
	{
		if ((bool)input.cc.servantTrickMgr)
		{
			return input.cc.servantTrickMgr.isAiming;
		}
		return false;
	}

	private void UpdateAiming()
	{
		bool flag = director.current == null && !charging && IsAiming;
		if (flag != aiming)
		{
			aiming = flag;
			if (flag)
			{
				director.overlay.Arms(pack["Command_Loop"], 0f, 0.2f);
			}
			else
			{
				director.overlay.ArmsDown(IsAtEase() ? 0.5f : 0.24f);
			}
		}
	}

	private void UpdateDaggers()
	{
		if ((director.current != null && director.Armed) || charging)
		{
			armedAt = Time.time;
		}
		bool flag = Time.time - armedAt < 0.12f && (director.current == null || director.Armed);
		for (int i = 0; i < daggers.Length; i++)
		{
			bool flag2 = flag && (director.Holds & (i + 1)) != 0;
			if ((bool)daggers[i] && daggers[i].activeSelf != flag2)
			{
				ShowDagger(daggers[i], flag2, i == 0);
			}
		}
		if (!flag && director.current == null && Time.time - endedAt > 0.25f)
		{
			Guard.Run("putting the weapon away", hideWeapon);
		}
	}

	private void ShowDagger(GameObject dagger, bool shown, bool heard)
	{
		dagger.SetActive(shown);
		if (!shown)
		{
			fx.Glint(dagger.transform.position, 0.22f, Fx.Ice, 2f, 0.16f);
			return;
		}
		fx.Glint(dagger.transform.position, 0.32f, Fx.Silver, 3f, 0.18f);
		if (heard)
		{
			world.PlaySound("glint", 0.18f, 1.4f);
		}
	}

	[Extra("putting the weapon away")]
	private void HideWeapon()
	{
		if (input.weaponMgr.curWeaponDisplayStatus == WeaponDisplayStatus.Melee && !input.cc.IsAnimatorTag("Attack"))
		{
			input.weaponMgr.SwitchWeapon(WeaponDisplayStatus.Hide);
		}
	}

	[Extra("raised hitbox")]
	private void RaiseHitbox()
	{
		float num = ((director != null) ? director.BodyLift : 0f);
		hitboxIsRaised = num > 0f;
		input.cc.colliderCenter = input.cc.colliderCenterDefault + Vector3.up * num;
	}

	[Extra("ending time stop early")]
	private void LetTimeGoOn()
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if ((bool)myInputMgr && myInputMgr.skill != null && myInputMgr.skill.WasPressedThisFrame())
		{
			world.stopLeft = (world.slowLeft = 0f);
		}
	}

	private void UpdateEyes()
	{
		float eyesClosed = director.EyesClosed;
		if (eyesClosed > 0f || eyesShut)
		{
			eyesShut = eyesClosed > 0f;
			Guard.Run("closed eyes", closeEyes, eyesClosed);
		}
	}

	[Extra("closed eyes")]
	private void CloseEyes(float weight)
	{
		if ((bool)vrm)
		{
			vrm.Runtime.Expression.SetWeight(ExpressionKey.Blink, weight);
		}
	}

	private IEnumerator Greet()
	{
		yield return new WaitForSeconds(4f);
		if (InLobby() && (page == null || CharacterBook.Shows(page)))
		{
			string text = ((page == null) ? "Sakuya Izayoi" : string.Join(", ", CharacterBook.All().ConvertAll((CharacterBook.Page p) => p.Name)));
			Notify("Press F6 to choose a character", text);
		}
	}

	private static void Notify(string title, string text)
	{
		Guard.Run("messages", ShowMessage, new string[2] { title, text });
	}

	[Extra("messages")]
	private static void ShowMessage(string[] lines)
	{
		myUtils.instance.HeadNotificationText(lines[0], lines[1], "", 3.5f);
	}

	[Extra("loading screen")]
	private static void ShowLoadingScreen()
	{
		GlobalVar.uiNotifyMgr.ShowLoading();
	}

	[Extra("loading screen")]
	private static void HideLoadingScreen()
	{
		GlobalVar.uiNotifyMgr.HideLoading();
	}

	private static bool InLobby()
	{
		if (!GlobalVar.isInRaid)
		{
			return Guard.Ask("lobby check", IsNothingGoingOn, about: true, otherwise: true);
		}
		return false;
	}

	[Extra("lobby check")]
	private static bool IsNothingGoingOn(bool _)
	{
		if (!GlobalVar.isInBattle && !GlobalVar.isInResetGame)
		{
			return !GlobalVar.isInTutorial;
		}
		return false;
	}

	[Extra("lobby check")]
	private bool IsChangingModel(bool _)
	{
		if ((bool)input)
		{
			return input.cc.humanModelMgr.isInModelChange;
		}
		return false;
	}

	[Extra("character menu")]
	private void StartCharacterMenu()
	{
		page = CharacterBook.Add(10, "Sakuya Izayoi", "Chief maid with silver knives who stops time", new Color(0.42f, 0.6f, 0.96f), () => Guard.Ask("portraits in the character menu", askFace, about: true, null) ?? CharacterData.Icon, "Youmu Konpaku", () => Guard.Ask("portraits in the character menu", askFace, about: false, null), () => IsPlayed, () => busy, () =>
		{
			ChangeTo(CharacterData.Name);
		}, () =>
		{
			ChangeTo("Youmu");
		});
		CharacterMenu characterMenu = new CharacterMenu(page, InLobby, Notify);
		closeMenu = characterMenu.Close;
		EveryFrame("character menu", characterMenu.Update);
	}

	[Extra("portraits in the character menu")]
	private static Sprite AskFace(bool hers)
	{
		return CharacterFaces.Find(hers ? GlobalVar.SakuyaImg : GlobalVar.YoumuImg);
	}

	private void CloseCharacterMenu()
	{
		if (page != null)
		{
			Guard.Undo("character menu", closeMenu);
			CharacterBook.Remove(page);
			page = null;
		}
	}

	private void ChangeTo(string who)
	{
		if (!busy && InLobby())
		{
			StartCoroutine(Switch(who));
		}
	}

	private void Toggle()
	{
		if (!busy)
		{
			if (!InLobby())
			{
				Notify("Not here", "Characters can only be changed in the lobby");
			}
			else
			{
				StartCoroutine(Switch(IsPlayed ? "Youmu" : CharacterData.Name));
			}
		}
	}

	private void ChangeCharacter(string who)
	{
		try
		{
			input.cc.playerAttributeMgr.SwitchCharacter(who);
		}
		finally
		{
			GlobalVar.saveMgr.SaveCurCharacter((who == CharacterData.Name) ? "Youmu" : who);
		}
		PlayerPrefs.SetInt("SakuyaIzayoi.Playing", (who == CharacterData.Name) ? 1 : 0);
		PlayerPrefs.Save();
	}

	private IEnumerator Switch(string who)
	{
		busy = true;
		bool shown = Guard.Run("loading screen", ShowLoadingScreen);
		yield return new WaitForSecondsRealtime(0.3f);
		if (who == CharacterData.Name && !template)
		{
			yield return LoadBossModel();
			if (!template)
			{
				BorrowSafeModel();
			}
		}
		if (who != CharacterData.Name || (bool)template)
		{
			bool flag = true;
			try
			{
				ChangeCharacter(who);
			}
			catch (Exception e)
			{
				flag = false;
				LogOnce("switch", e);
				Notify("The change failed", "The log has the details");
			}
			if (flag)
			{
				yield return new WaitForSecondsRealtime(0.7f);
				float end = Time.realtimeSinceStartup + 10f;
				while (Guard.Ask("lobby check", IsChangingModel, about: true, otherwise: false) && Time.realtimeSinceStartup < end)
				{
					yield return null;
				}
				Log("playing " + who);
				if (who == CharacterData.Name)
				{
					Say("Selected");
					Notify("Sakuya Izayoi", "F6 or a character in the lobby to change");
				}
			}
		}
		else
		{
			Notify("Her model could not be loaded", "The log has the details");
		}
		if (shown)
		{
			Guard.Run("loading screen", HideLoadingScreen);
		}
		busy = false;
	}

	public void Say(string moment)
	{
		if (IsPlayed && voices != null)
		{
			Guard.Run("voice lines", voices.Say, moment);
		}
	}

	private void SayIdleLines()
	{
		if (!(Time.time <= nextIdleLine))
		{
			nextIdleLine = Time.time + UnityEngine.Random.Range(20f, 40f);
			if (InLobby())
			{
				Say("Lobby");
			}
		}
	}

	[Extra("voice lines")]
	private void MakeVoices()
	{
		voices = new Voices(this, stage);
		voices.Route(myUtils.instance.GetAudioOutput(Output.VoiceChat));
	}

	[Extra("voice lines")]
	private void LoadVoices()
	{
		List<string> folders = new List<string> { Path.Combine(assets, "voices") };
		Guard.Run("voice and sound packs of other mods", () =>
		{
			AddPacks(folders, "sakuya_voices");
		});
		voices.Load(folders);
	}

	[Extra("sounds of her own")]
	private void LoadSounds()
	{
		List<string> folders = new List<string> { Path.Combine(assets, "sounds") };
		Guard.Run("voice and sound packs of other mods", () =>
		{
			AddPacks(folders, "sakuya_sounds");
		});
		sounds.Load(folders);
	}

	[Extra("voice and sound packs of other mods")]
	private void AddPacks(List<string> folders, string name)
	{
		List<ModMgr.ModInfo> list = (GlobalVar.modMgr ? GlobalVar.modMgr.GetSortedModInfos() : null);
		if (list == null)
		{
			return;
		}
		foreach (ModMgr.ModInfo item in list)
		{
			if (item != null && item.isOn && !string.IsNullOrEmpty(item.contentPath) && item.contentPath != modFolder)
			{
				folders.Add(Path.Combine(item.contentPath, name));
			}
		}
	}

	[Extra("voice lines")]
	private void ListenForVoiceMoments()
	{
		mvThirdPersonController body = input.cc;
		PlayerEventMgr playerEventMgr = body.playerEventMgr;
		playerEventMgr.onDodge.AddListener((vDamage _) =>
		{
			Say("PerfectDodge");
		});
		playerEventMgr.onHoldingStart.AddListener(() =>
		{
			Say("ChargeStart");
		});
		playerEventMgr.onPerfectHolding.AddListener(() =>
		{
			Say("ChargePerfect");
		});
		body.OnStagger.AddListener(() =>
		{
			Say("Hurt");
		});
		body.OnKnockBack.AddListener(() =>
		{
			Say("HurtHeavy");
		});
		body.onDead.AddListener((GameObject _) =>
		{
			if (body.playerAttributeMgr.GetAttrReviveCount() <= 0)
			{
				Say("Defeat");
			}
		});
		body.misGroundDash.OnStartAction.AddListener(() =>
		{
			Say("Dodge");
		});
		body.misAirDash.OnStartAction.AddListener(() =>
		{
			Say("Dodge");
		});
		if (globalMomentsHooked)
		{
			return;
		}
		globalMomentsHooked = true;
		GlobalEvent globalEvent = GlobalVar.globalEvent;
		globalEvent.onRaidStart.AddListener(() =>
		{
			Say("RunStart");
		});
		globalEvent.onEnemyShieldBreak.AddListener(() =>
		{
			Say("ShieldBreak");
		});
		globalEvent.onBeatBoss.AddListener((string _, float __) =>
		{
			Say("BossDown");
		});
		globalEvent.onRoomFinish.AddListener(() =>
		{
			if (!GlobalVar.missionMgr.IsBossRoom())
			{
				Say("RoomClear");
			}
		});
		globalEvent.onLinkAttack.AddListener(() =>
		{
			Say("LinkAttack");
		});
	}

	private static void Log(string text)
	{
		ModBehaviour.Log(text);
	}

	private static void LogOnce(string what, Exception e)
	{
		ModBehaviour.LogOnce(what, e);
	}

	public void Begin(string folder)
	{
		modFolder = folder;
		assets = Path.Combine(folder, "assets");
		try
		{
			OldFiles.LayOut(assets, Log);
			OldFiles.PutAside(assets, Log);
		}
		catch (Exception e)
		{
			LogOnce("folders", e);
		}
		ReadAnimations();
		vault = new GameObject("Sakuya vault").transform;
		vault.gameObject.SetActive(value: false);
		UnityEngine.Object.DontDestroyOnLoad(vault.gameObject);
		stage = new GameObject("Sakuya stage").transform;
		UnityEngine.Object.DontDestroyOnLoad(stage.gameObject);
		moves = Director.Book();
		InstallData();
		PrepareGuardedSteps();
		Guard.Run("unfinished runs", StartUnfinishedRuns);
		InstallPoseHook(on: true);
		Application.quitting += GuardUnfinishedRun;
		Log("loaded, " + pack.clips.Count + " animations");
	}

	private void ReadAnimations()
	{
		string folder = Path.Combine(assets, "animations");
		string text = Pack.StateOf(folder);
		if (text != readAnimations)
		{
			pack = Pack.LoadFolder(folder, Log);
			readAnimations = text;
		}
	}

	public void End()
	{
		try
		{
			CloseCharacterMenu();
			GuardUnfinishedRun();
			Application.quitting -= GuardUnfinishedRun;
			TakeOff();
			if (giveBackAchievements != null)
			{
				Guard.Undo("no Steam achievements while she is played", giveBackAchievements);
			}
			if (removeClockSwitch != null)
			{
				Guard.Undo("switch between stopping and slowing", removeClockSwitch);
			}
			if (removeSwitchKey != null)
			{
				Guard.Undo("key of that switch in the settings", removeSwitchKey);
			}
			InstallPoseHook(on: false);
			if (IsPlayed)
			{
				ChangeCharacter("Youmu");
			}
		}
		catch (Exception e)
		{
			LogOnce("stop", e);
		}
	}

	private void GuardUnfinishedRun()
	{
		if (watchUnfinishedRuns != null)
		{
			Guard.Run("unfinished runs", watchUnfinishedRuns, IsPlayed);
		}
	}

	private void InstallData()
	{
		if (!dataReady)
		{
			dataReady = CharacterData.Install(moves, vault, assets);
			if (dataReady)
			{
				Log("tricks, talents and weapon are in the game's data");
			}
		}
	}

	private void AddExtras()
	{
		Guard.Run("character menu", StartCharacterMenu);
		Guard.Run("mirror button", StartMirrorButton);
		Guard.Run("no Steam achievements while she is played", StartAchievements);
		Guard.Run("boss theme", StartBossTheme);
		Guard.Run("her own song", LoadSong);
		Guard.Run("companion log", StartCompanionLog);
		Guard.Run("sounds of the game", BorrowGameSounds);
		Guard.Run("key of that switch in the settings", StartSwitchKey);
		Guard.Run("switch between stopping and slowing", StartClockSwitch);
	}

	[Extra("key of that switch in the settings")]
	private void StartSwitchKey()
	{
		SwitchKey switchKey = (SwitchKey)(this.switchKey = new SwitchKey());
		removeSwitchKey = switchKey.Remove;
		EveryFrame("key of that switch in the settings", switchKey.Update);
	}

	[Extra("switch between stopping and slowing")]
	private void StartClockSwitch()
	{
		if (switchKey != null)
		{
			ClockSwitch clock = new ClockSwitch((SwitchKey)switchKey);
			removeClockSwitch = clock.Remove;
			EveryFrame("switch between stopping and slowing", () =>
			{
				clock.Update(MaySwitch() ? director : null, (world != null) ? new Action<string, float, float>(world.PlaySound) : null);
			});
		}
	}

	[Extra("switch between stopping and slowing")]
	private bool MaySwitch()
	{
		if (director != null && IsPlayed && GlobalVar.isInputActive)
		{
			return director.HasBothHalves;
		}
		return false;
	}

	[Extra("unfinished runs")]
	private void StartUnfinishedRuns()
	{
		watchUnfinishedRuns = UnfinishedRuns.Watch;
	}

	[Extra("no Steam achievements while she is played")]
	private void StartAchievements()
	{
		Achievements achievements = new Achievements();
		giveBackAchievements = achievements.GiveBack;
		EveryFrame("no Steam achievements while she is played", () =>
		{
			achievements.Update(IsPlayed);
		});
	}

	[Extra("mirror button")]
	private void StartMirrorButton()
	{
		EveryFrame("mirror button", new MirrorButton(this).Update);
	}

	[Extra("her own song")]
	private void LoadSong()
	{
		StartCoroutine(HerSong.Load(assets));
	}

	[Extra("boss theme")]
	private void StartBossTheme()
	{
		EveryFrame("boss theme", new BossTheme(this).Update);
	}

	[Extra("companion log")]
	private void StartCompanionLog()
	{
		EveryFrame("companion log", new CompanionLog(this).Update);
	}

	[Extra("sounds of the game")]
	private void BorrowGameSounds()
	{
		GameSounds.Borrow(sounds);
	}

	private void EveryFrame(string extra, Action action)
	{
		everyFrame.Add(new KeyValuePair<string, Action>(extra, action));
	}

	private void Update()
	{
		if (!dataReady && Time.unscaledTime > nextTry)
		{
			nextTry = Time.unscaledTime + 0.5f;
			try
			{
				InstallData();
			}
			catch (Exception e)
			{
				LogOnce("data", e);
				nextTry = float.MaxValue;
			}
		}
		if (!FindPlayer())
		{
			return;
		}
		if (!connected && dataReady && input.cc.playerAttributeMgr.isInited && input.cc.humanModelMgr.isInited)
		{
			try
			{
				Connect();
			}
			catch (Exception e2)
			{
				LogOnce("wiring", e2);
				connected = true;
			}
		}
		GuardUnfinishedRun();
		if (!connected)
		{
			return;
		}
		Keyboard current = Keyboard.current;
		if (current != null && current.f6Key.wasPressedThisFrame && Guard.IsResting("character menu"))
		{
			Toggle();
		}
		foreach (KeyValuePair<string, Action> item in everyFrame)
		{
			Guard.Run(item.Key, item.Value);
		}
		if (director == null || !IsPlayed)
		{
			return;
		}
		SayIdleLines();
		try
		{
			UpdatePlaying(Time.deltaTime);
			failedFrames = 0;
		}
		catch (Exception e3)
		{
			LogOnce("update", e3);
			if (++failedFrames >= 120)
			{
				StepBack();
			}
		}
	}

	private bool FindPlayer()
	{
		if ((bool)input && input == GlobalVar.tp)
		{
			return true;
		}
		if (!GlobalVar.tp || !GlobalVar.tp.isInit)
		{
			return false;
		}
		input = GlobalVar.tp;
		connected = false;
		return true;
	}

	private void StepBack()
	{
		failedFrames = 0;
		TakeOff();
		if (InLobby())
		{
			ChangeCharacter("Youmu");
		}
		Notify("Sakuya had to step back", "Something of hers keeps failing, the log has the details");
	}

	private void LateUpdate()
	{
		if (fx == null || world == null)
		{
			return;
		}
		try
		{
			Camera camera = (GlobalVar.mainCamera ? GlobalVar.mainCamera : Camera.main);
			if ((bool)camera)
			{
				fx.cameraPosition = camera.transform.position;
				fx.cameraRotation = camera.transform.rotation;
			}
			float deltaTime = Time.deltaTime;
			fx.Update(deltaTime);
			world.knives?.Update(deltaTime);
			world.LateTick(deltaTime);
		}
		catch (Exception e)
		{
			LogOnce("effects", e);
		}
	}

	private void InstallPoseHook(bool on)
	{
		self = (on ? this : null);
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
		{
			if (currentPlayerLoop.subSystemList[i].type != typeof(PreLateUpdate))
			{
				continue;
			}
			List<PlayerLoopSystem> list = currentPlayerLoop.subSystemList[i].subSystemList.Where((PlayerLoopSystem s) => s.type != typeof(SakuyaPose)).ToList();
			if (on)
			{
				int b = list.FindIndex((PlayerLoopSystem s) => s.type == typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate));
				list.Insert(Mathf.Max(0, b), new PlayerLoopSystem
				{
					type = typeof(SakuyaPose),
					updateDelegate = PoseHook
				});
			}
			currentPlayerLoop.subSystemList[i].subSystemList = list.ToArray();
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	private static void PoseHook()
	{
		if ((bool)self)
		{
			self.ApplyPose();
		}
	}

	private void ApplyPose()
	{
		if (director == null || !IsPlayed || (Time.timeScale <= 0f && !director.overlay.Busy))
		{
			return;
		}
		try
		{
			Guard.Run("own facing", enforceFacing);
			director.overlay.Apply(Time.deltaTime);
		}
		catch (Exception e)
		{
			LogOnce("pose", e);
		}
	}

	private void Connect()
	{
		connected = true;
		PlayerEventMgr playerEventMgr = input.cc.playerEventMgr;
		playerEventMgr.onTrickStart.AddListener(OnTrickStart);
		playerEventMgr.onTrickEnd.AddListener(OnTrickEnd);
		playerEventMgr.onSwitchCharacter.AddListener(OnSwitchCharacter);
		playerEventMgr.onChangeModelFinish.AddListener(OnModelChanged);
		input.onAnimatorMove += ApplyMovement;
		Guard.Run("parry", ListenForParries);
		Guard.Run("charge effects", ListenForCharges);
		Guard.Run("rune circle barrage", ListenForBarrage);
		Guard.Run("afterimages", ListenForCancels);
		Guard.Run("clicks of the basic attack", ListenForClicks);
		if (sounds == null)
		{
			sounds = new Audio(this, stage);
			Guard.Run("sound mixer", RouteSounds);
			AddExtras();
		}
		if (voices == null)
		{
			Guard.Run("voice lines", MakeVoices);
		}
		Guard.Run("voice lines", ListenForVoiceMoments);
		Guard.Run("animation check", CheckAnimations);
		Log("ready");
		if (PlayerPrefs.GetInt("SakuyaIzayoi.Playing", 0) == 1 && InLobby())
		{
			StartCoroutine(Switch(CharacterData.Name));
		}
		else if (!greeted)
		{
			greeted = true;
			StartCoroutine(Greet());
		}
	}

	private void OnSwitchCharacter()
	{
		if (!IsPlayed)
		{
			PlayerPrefs.SetInt("SakuyaIzayoi.Playing", 0);
			PlayerPrefs.Save();
			TakeOff();
		}
	}

	private void OnModelChanged(GameObject prefab)
	{
		if (!IsPlayed)
		{
			return;
		}
		try
		{
			PutOn(prefab);
		}
		catch (Exception e)
		{
			LogOnce("body", e);
		}
	}

	[Extra("sound mixer")]
	private void RouteSounds()
	{
		sounds.Route(myUtils.instance.GetAudioOutput(Output.SFX));
	}

	[Extra("animation check")]
	private void CheckAnimations()
	{
		Animator animator = input.cc.animator;
		int layer = input.cc.fullbodyLayer;
		List<Move> list = moves.Where((Move m) => m.gameAnimation != null).ToList();
		List<Move> usable = list.Where((Move m) => animator.HasState(layer, Animator.StringToHash(m.gameAnimation))).ToList();
		string[] foundBefore = PlayerPrefs.GetString("SakuyaIzayoi.Carriers", "").Split('|');
		if (!Checkup.IsNewGame)
		{
			string text = string.Join("|", usable.Select((Move m) => m.gameAnimation).Distinct());
			if (text != string.Join("|", foundBefore))
			{
				Log("carrier animations: " + usable.Count + " of " + list.Count + " found");
				PlayerPrefs.SetString("SakuyaIzayoi.Carriers", text);
				PlayerPrefs.Save();
			}
			return;
		}
		foreach (Move lost in from m in list.Except(usable)
			where foundBefore.Contains(m.gameAnimation) && usable.Count > 0
			select m)
		{
			Move move = usable.OrderBy((Move m) => Mathf.Abs(m.gameAnimationLength - lost.gameAnimationLength)).First();
			CharacterData.UseCarrier(lost, move);
			Log("the game no longer has " + lost.gameAnimation + ", " + lost.title + " borrows " + move.gameAnimation);
		}
	}
}
