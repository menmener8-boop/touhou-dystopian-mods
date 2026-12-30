// ReimuCharacter.cs (Reimu): REIMU ON THE PLAYER: model, input, facing, floating and defence.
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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UniVRM10;

namespace ReimuHakurei;

public class ReimuCharacter : MonoBehaviour
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct ReimuPose
	{
	}

	private Gohei gohei;

	private SkinnedMeshRenderer skin;

	private Vrm10Instance vrm;

	private Material goheiLook;

	private float heldYaw;

	private float largestPush;

	private bool facingIsOurs;

	private bool holdFacing;

	private Vector3 lastPosition;

	private const float PaceWhileActing = 3.6f;

	private const float PullWhileStriking = 1.2f;

	private const float Pace = 5f;

	private const float PaceInHeaven = 1.8f;

	private const float SprintingPace = 9f;

	private const float ReachesHer = 0.95f;

	private const float HitsHerFeet = 0.45f;

	private Vector3 airVelocity;

	private bool wasFloating;

	private bool jumpIsOff;

	private float offTheGround = -9f;

	private float armouredAt;

	private float nextNatureFlash;

	private bool counted;

	private float floated;

	private float untouched;

	private float energyAtFirst;

	private int evaded;

	private int struck;

	private string lastStrike;

	public const int EnergizingHitsPerSecond = 5;

	private float nextEnergizingHit;

	private float energyOwed;

	private Pace pace = new Pace();

	private float nextOrbArmour;

	private static readonly Func<bool, bool> askUltimateKey = AskUltimateKey;

	private const string GivenByTheGame = "Trick";

	private bool exposed;

	private const float FarthestRift = 26f;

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

	private const float LandingOpensAt = 0.92f;

	private GameObject template;

	private float smile;

	private readonly List<string> tags = new List<string>();

	private float endedAt;

	private static readonly FieldInfo isJumping = typeof(vThirdPersonMotor).GetField("isJumping", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private const float GrappleProtects = 1.3f;

	private int endCarrierAt = -1;

	private ComboClicks clicks;

	private static readonly Func<ReimuCharacter, bool> hasNext = HasNext;

	private bool charging;

	private Fx.Seal chargeSeal;

	private Action enforceFacing;

	private Action<float> updateFacing;

	private Action updateReturnToIdle;

	private Action updateLanding;

	private Action keepClicks;

	private Action forgetClicks;

	private Action stringEnds;

	private Action hideWeapon;

	private Action floatControls;

	private Action startComboAnew;

	private Action updateFace;

	private Func<bool, bool> askJump;

	private Func<bool, bool> isStaggered;

	private Func<bool, bool> isSprinting;

	private Func<bool, bool> isDashing;

	private Func<bool, string> whyBusy;

	private Func<bool, bool> isCharging;

	private Func<bool, bool> isAiming;

	private CharacterBook.Page page;

	private Action closeMenu;

	private static readonly Func<bool, Sprite> askFace = AskFace;

	public const string VoicePackFolder = "reimu_voices";

	public const string SoundPackFolder = "reimu_sounds";

	private const int VoiceMixerGroup = 6;

	private float nextIdleLine;

	private bool globalMomentsHooked;

	private const string PlayingFlag = "ReimuHakurei.Playing";

	private const string CarriersFlag = "ReimuHakurei.Carriers";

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

	private Action giveBackAchievements;

	private CompanionOrb companionOrb;

	private QuickStacks quickStacks;

	private CritStacks critStacks;

	private Action countDown;

	private readonly FrameCost cost = new FrameCost();

	private static ReimuCharacter self;

	private bool HasNature => world.TalentValue("ReimuFantasyNature") > 0f;

	private bool WantsToMove => Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero).sqrMagnitude > 0.01f;

	private bool JumpIsHeld => Guard.Ask("controls while floating", askJump, about: true, otherwise: false);

	private string Business => Guard.Ask("return to idle", whyBusy, about: true, "unknown");

	private float GroundSpeed => new Vector2(input.cc._rigidbody.velocity.x, input.cc._rigidbody.velocity.z).magnitude;

	private bool IsCharging => Guard.Ask("charge effects", isCharging, about: true, otherwise: false);

	private bool IsAiming => Guard.Ask("barrage", isAiming, about: true, otherwise: false);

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
			StartCoroutine(fx.LoadPictures((from n in Directory.GetFiles(Path.Combine(assets, "textures"), "*.png").Select(Path.GetFileNameWithoutExtension)
				where !n.StartsWith("status_") && n != "gohei" && n != "skin"
				select n).ToList()));
			StartCoroutine(WarmUp.Compile());
		}
		fx.ground = (Vector3 at) => (world == null) ? (-9999f) : world.GroundBelow(at + Vector3.up * 0.2f).y;
		world = new GameWorld(input, sounds)
		{
			fx = fx
		};
		facingIsOurs = (holdFacing = false);
		previousBaseState = 0;
		wasRunning = false;
		world.amulets = new Amulets(world, stage);
		ReadAnimations();
		Rig rig = Rig.Build(pack, root, rest, (string name) => HumanBone(name, animator), (Transform bone) => RestCounterpart(bone, root, rest));
		world.rig = rig;
		director = new Director(world, pack, rig)
		{
			nextIsComing = NextIsComing,
			onFinished = OnMoveFinished,
			holdsUltimate = UltimateIsHeld,
			aimAhead = AheadOfTheCamera
		};
		world.director = director;
		world.orbOfTheGame = companionOrb;
		world.critStacks = critStacks;
		world.quickStacks = quickStacks;
		vrm = vrm10Instance;
		Guard.Run("afterimages", MakeGhosts);
		Guard.Run("impact frames of the ultimates", MakeCutOuts);
		if (flag)
		{
			Guard.Run("imported models", SettleImportedModel);
		}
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
		MakeGohei(root);
		Guard.Run("refreshing visibility", RefreshVisibility);
		Log("body " + (flag ? (prefab.name + " (imported)") : "hers") + " ready, scale " + rig.scale.ToString("0.000") + ", bones " + rig.bone.Count((Transform b) => b) + "/" + rig.bone.Length);
	}

	private void MakeGohei(Transform model)
	{
		if (!goheiLook)
		{
			goheiLook = Guard.Ask("look of the gohei", PaintGohei, LoadTex("gohei"), null);
			if (!goheiLook)
			{
				goheiLook = fx.MaterialFor("gohei", add: false);
			}
		}
		skin = (from s in model.GetComponentsInChildren<SkinnedMeshRenderer>()
			where s.enabled && (bool)s.sharedMesh
			orderby s.sharedMesh.vertexCount descending
			select s).FirstOrDefault();
		gohei = new Gohei(stage, goheiLook, skin ? skin.gameObject.layer : input.gameObject.layer);
		director.overlay.HoldInRightHand(pack["Idle_Loop"]);
		director.gohei = gohei;
	}

	[Extra("look of the gohei")]
	private static Material PaintGohei(Texture2D picture)
	{
		Shader shader = Shader.Find("VRM10/Universal Render Pipeline/MToon10");
		if (!shader)
		{
			return null;
		}
		Material material = new Material(shader)
		{
			name = "reimu gohei"
		};
		material.SetTexture("_MainTex", picture);
		material.SetColor("_Color", Color.white);
		material.SetColor("_ShadeColor", new Color(0.8f, 0.76f, 0.84f));
		material.SetColor("_OutlineColor", new Color(0.3f, 0.22f, 0.22f));
		material.SetFloat("_OutlineWidthMode", 1f);
		material.SetFloat("_AlphaMode", 0f);
		material.SetFloat("_DoubleSided", 1f);
		myUtils.instance.SwapToRealToon(new Material[1] { material });
		return material;
	}

	// ---- Removes her again ----
	private void TakeOff()
	{
		director?.ClearAll();
		director = null;
		companionOrb?.Hide();
		gohei?.Destroy();
		gohei = null;
		if (world != null)
		{
			world.Dispose();
			world = null;
		}
		fx?.Clear();
		ClearTags();
		Guard.Undo("clicks of the basic attack", forgetClicks);
		chargeSeal = null;
		wasFloating = false;
		energyOwed = 0f;
		exposed = false;
		if ((bool)input && (bool)input.cc && (bool)input.cc.animator)
		{
			input.cc.animator.speed = 1f;
		}
		pace = new Pace();
		Guard.Undo("controls while floating", floatControls);
		if (CharacterData.Ready)
		{
			CharacterData.SetNeedles(needles: false);
			CharacterData.SetUltimate(eightOrbs: false, busy: false);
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

	[Extra("impact frames of the ultimates")]
	private void MakeCutOuts()
	{
		GameWorld here = world;
		Transform body = vrm.transform;
		List<object> near = new List<object>();
		fx.her = world.rig.bone[0];
		world.cutOuts = new CutOuts(fx, stage, () => body, (Vector3 at, float reach, List<Transform> into) =>
		{
			near.Clear();
			here.FindAll(at, reach, near);
			foreach (object item2 in near)
			{
				if (item2 is Transform item)
				{
					into.Add(item);
				}
			}
		});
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

	[Extra("refreshing visibility")]
	private void RefreshVisibility()
	{
		if ((bool)input.cc.showHideMgr)
		{
			input.cc.showHideMgr.Refresh();
		}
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
			if (director.floating && (director.current == null || director.current.floats))
			{
				MoveInTheAir(Time.deltaTime);
				return;
			}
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
		}
		else if (holdFacing)
		{
			if (!IsSteering())
			{
				string business = Business;
				if ((business == null || !(business != "in the air")) && !IsAiming && !((player.position - lastPosition).sqrMagnitude > 6f) && (!(Time.time - endedAt > 8f) || input.cc.isStrafing))
				{
					goto IL_00d1;
				}
			}
			holdFacing = false;
		}
		goto IL_00d1;
		IL_00d1:
		lastPosition = player.position;
		if (!flag && !holdFacing)
		{
			facingIsOurs = false;
			if (director.floating)
			{
				director.facing = player.forward;
			}
			return;
		}
		if (!flag && Time.time - endedAt < 4f && director.target != null && world.CentreOf(director.target, out var centre))
		{
			Vector3 vector = centre - player.position;
			vector.y = 0f;
			float magnitude = vector.magnitude;
			if (magnitude > 0.2f && magnitude < 7f)
			{
				director.facing = vector / magnitude;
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

	// ---- Floating state ----
	private void UpdateFloating(float dt)
	{
		CountFloat(dt);
		if (!director.UpdateFloatNeeded)
		{
			if (wasFloating)
			{
				wasFloating = false;
				Guard.Run("controls while floating", floatControls);
			}
			return;
		}
		mvThirdPersonController cc = input.cc;
		if (cc.isDead || (!director.InHeaven && Guard.Ask("controls while floating", isStaggered, about: true, otherwise: false)))
		{
			director.StopFloating(gently: false);
		}
		Vector3 velocity = cc._rigidbody.velocity;
		director.drift = new Vector3(velocity.x, 0f, velocity.z);
		director.sprinting = Guard.Ask("controls while floating", isSprinting, about: true, otherwise: false);
		if (director.floating)
		{
			if (!wasFloating)
			{
				airVelocity = director.drift;
			}
			if (Time.time - armouredAt > 0.5f)
			{
				armouredAt = Time.time;
				world.Protect(fully: false, 0.8f, "ReimuFloat");
			}
			UpdateNature();
		}
		wasFloating = director.floating;
		if (!Guard.Run("controls while floating", floatControls) && jumpIsOff)
		{
			Guard.Undo("controls while floating", GiveBackJump);
		}
		director.UpdateFloat(dt, WantsToMove, charging);
	}

	[Extra("controls while floating")]
	private bool AskStaggered(bool _)
	{
		return input.cc.isInReaction;
	}

	[Extra("controls while floating")]
	private bool AskSprinting(bool _)
	{
		return input.cc.isSprinting;
	}

	[Extra("controls while floating")]
	private bool AskDashing(bool _)
	{
		if (!input.cc.misGroundDash.IsOnAction && !input.cc.misAirDash.IsOnAction)
		{
			return input.cc.misGrapplingRope.IsOnAction;
		}
		return true;
	}

	[Extra("controls while floating")]
	private void GiveBackJump()
	{
		jumpIsOff = false;
		GlobalVar.myInputMgr.jump.Enable();
	}

	private void UpdateNature()
	{
		bool flag = HasNature && director.FloatLeft >= 0f && world.Energy >= 5f;
		if (flag != director.untouchable)
		{
			director.untouchable = flag;
			if (flag && Time.time >= nextNatureFlash)
			{
				nextNatureFlash = Time.time + 1.2f;
				world.PlaySound("evade", 0.8f, 0.8f);
				fx.Shell(player.position + Vector3.up * 1.98f, 0.4f, 1.7f, 0.5f, Fx.Violet, 2.6f);
			}
		}
	}

	private void CountFloat(float dt)
	{
		if (director.floating && director.FloatLeft >= 0f && HasNature)
		{
			if (!counted)
			{
				counted = true;
				floated = (untouched = 0f);
				evaded = (struck = 0);
				energyAtFirst = world.Energy;
			}
			floated += dt;
			untouched += (director.untouchable ? dt : 0f);
		}
		else if (counted)
		{
			counted = false;
			Log("float: untouchable for " + untouched.ToString("F1") + " of " + floated.ToString("F1") + " s, energy " + energyAtFirst.ToString("F0") + " to " + world.Energy.ToString("F0") + ", evaded " + evaded + ", struck " + struck + ((struck > 0) ? (", last by " + lastStrike) : ""));
		}
	}

	[Extra("notes for the log")]
	private void NoteStrike(vDamage damage)
	{
		if (counted && input.cc.playerAttributeMgr.superArmorType != SuperArmorType.Immune)
		{
			struck++;
			lastStrike = (damage.sender ? damage.sender.name : "nobody") + " with " + (damage.sourceObject ? damage.sourceObject.name : "nothing") + ", " + (director.untouchable ? "while untouchable" : ("energy " + world.Energy.ToString("F1")));
		}
	}

	[Extra("controls while floating")]
	private void UpdateFloatControls()
	{
		bool flag = director != null && director.floating;
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (flag != jumpIsOff && (bool)myInputMgr && myInputMgr.jump != null)
		{
			jumpIsOff = flag;
			if (flag)
			{
				myInputMgr.jump.Disable();
			}
			else
			{
				myInputMgr.jump.Enable();
			}
		}
	}

	[Extra("controls while floating")]
	private bool AskJump(bool _)
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (!myInputMgr || myInputMgr.jump == null)
		{
			return false;
		}
		foreach (InputControl control in myInputMgr.jump.controls)
		{
			if (control is ButtonControl { isPressed: not false })
			{
				return true;
			}
		}
		return false;
	}

	[Extra("controls while floating")]
	private void StartComboAnew()
	{
		input.weaponMgr.curComboLevel = -1;
	}

	[Extra("controls while floating")]
	private void ListenForDashes()
	{
		input.cc.misGroundDash.OnStartAction.AddListener(OnDash);
		input.cc.misAirDash.OnStartAction.AddListener(OnDash);
	}

	private void OnDash()
	{
		if (director != null && IsPlayed && director.floating)
		{
			Vector3 vector = Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero);
			director.facing = ((vector.sqrMagnitude > 0.01f) ? vector : player.forward);
			director.Dashed();
		}
	}

	private void MoveInTheAir(float dt)
	{
		mvThirdPersonController cc = input.cc;
		Vector3 velocity = cc._rigidbody.velocity;
		if (director.current != null && director.current.reach > 0f && dt > 0f)
		{
			Vector3 b = Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero) * 1.2f;
			airVelocity = Vector3.Lerp(airVelocity, b, 1f - Mathf.Exp(-9f * dt));
			Vector3 vector = director.Travel(dt, out var _) + airVelocity;
			cc.SetVelocity(new Vector3(vector.x, Mathf.Min(0f, velocity.y), vector.z));
			return;
		}
		if (Guard.Ask("controls while floating", isDashing, about: true, otherwise: false))
		{
			airVelocity = new Vector3(velocity.x, 0f, velocity.z);
			return;
		}
		bool flag = director.current != null || charging;
		float num;
		if (director.InHeaven)
		{
			num = 1.8f;
		}
		else if (director.Casting)
		{
			num = 0f;
		}
		else if (flag)
		{
			num = 3.6f;
		}
		else
		{
			num = (director.sprinting ? 9f : 5f);
		}
		if (HasNature && !director.Casting)
		{
			num = director.PaceWithNature(num);
		}
		Vector3 b2 = Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero) * num;
		airVelocity = Vector3.Lerp(airVelocity, b2, 1f - Mathf.Exp((0f - ((b2.sqrMagnitude > 0.1f) ? 8f : 5f)) * dt));
		cc.SetVelocity(new Vector3(airVelocity.x, Mathf.Min(0f, velocity.y), airVelocity.z));
	}

	[Extra("barrier, evasion and float")]
	private void ListenForAttacks()
	{
		input.cc.playerEventMgr.onReceiveAttack.AddListener(OnReceiveAttack);
	}

	// ---- When an enemy attacks her ----
	[Extra("barrier, evasion and float")]
	private void OnReceiveAttack(vDamage damage)
	{
		if (director == null || !IsPlayed || damage == null || damage.isInvalid || damage.damageValue <= 0f || input.cc.isDead)
		{
			return;
		}
		try
		{
			Vector3 vector = (damage.sender ? (damage.sender.position + Vector3.up) : damage.hitPosition);
			bool flag = (bool)damage.sender || (bool)damage.sourceObject;
			if ((director.floating & flag) && PassesBeneath(damage))
			{
				damage.isInvalid = true;
			}
			else
			{
				if (flag && director.Parries && Guard.Run("parry and dodge of the dash attack", Parry, damage))
				{
					return;
				}
				Vector3 at;
				if (director.untouchable && (flag || damage.hitReaction))
				{
					evaded++;
					Deflect(damage);
					world.SpendEnergy(5f);
					director.ShowEvaded(vector);
					AIUnitMgr aIUnitMgr = (damage.sender ? damage.sender.GetComponentInParent<AIUnitMgr>() : null);
					director.AnswerEvasion(aIUnitMgr ? aIUnitMgr.transform : null);
					Say("Evaded");
				}
				else if (flag && (director.Blocks(vector, out at) || ((bool)damage.sourceObject && director.Blocks(damage.sourceObject.transform.position, out at))))
				{
					Deflect(damage);
					director.ShowBlocked(at);
					Say("Blocked");
				}
				else
				{
					if (director.Shielded)
					{
						damage.damageValue *= 0.5f;
					}
					Guard.Run("notes for the log", NoteStrike, damage);
				}
			}
		}
		catch (Exception e)
		{
			LogOnce("defence", e);
		}
	}

	[Extra("parry and dodge of the dash attack")]
	private void EvadeInADash()
	{
		input.cc.effectMgr.SetDodge(0.2f);
		director.evadesUntil = Time.time + 0.2f;
	}

	// ---- Parry ----
	[Extra("parry and dodge of the dash attack")]
	private void Parry(vDamage damage)
	{
		input.cc.effectMgr.OnBlock(damage, isHolding: false);
		Deflect(damage);
		director.ShowParried();
		Say("Blocked");
	}

	[Extra("barrier, evasion and float")]
	private void Deflect(vDamage damage)
	{
		damage.isInvalid = true;
		if (world.storing)
		{
			world.suffered += damage.damageValue;
		}
	}

	[Extra("barrier, evasion and float")]
	private bool PassesBeneath(vDamage damage)
	{
		float y = player.position.y;
		Collider collider = (damage.sourceObject ? damage.sourceObject.GetComponentInChildren<Collider>() : null);
		if ((bool)collider && collider.enabled && collider.bounds.size.y > 0.01f && collider.bounds.max.y < y + 0.95f)
		{
			return true;
		}
		if (damage.hitPosition.sqrMagnitude > 0.01f)
		{
			return Mathf.Abs(damage.hitPosition.y - y) < 0.45f;
		}
		return false;
	}

	[Extra("damage stored by the orbs")]
	private void ListenForDamageDealt()
	{
		input.cc.playerEventMgr.onDealDamage.AddListener(OnDealDamage);
	}

	// ---- When she deals damage ----
	[Extra("damage stored by the orbs")]
	private void OnDealDamage(vDamage damage)
	{
		if (world != null && world.storing && damage != null && IsPlayed)
		{
			world.dealt += damage.damageValue;
		}
	}

	[Extra("energy from damage while floating")]
	private void ListenForDamageInFlight()
	{
		input.cc.playerEventMgr.onDealDamage.AddListener(GatherEnergy);
	}

	[Extra("energy from damage while floating")]
	private void GatherEnergy(vDamage damage)
	{
		if (director != null && IsPlayed && !(director.FloatLeft < 0f) && !(Time.time < nextEnergizingHit) && damage != null && !damage.isInvalid && !(damage.damageValue <= 0f))
		{
			float num = world.TalentValue("ReimuEnergizingFlight");
			if (num > 0f)
			{
				nextEnergizingHit = Time.time + 0.2f;
				energyOwed += num;
			}
		}
	}

	private void PayEnergyOwed()
	{
		if (energyOwed > 0f)
		{
			world.RestoreEnergy(energyOwed);
			energyOwed = 0f;
		}
	}

	private void UpdateAttackSpeed(Animator animator)
	{
		float speed = animator.speed;
		float num = pace.Next(speed, director.AttackSpeed, Time.time);
		if (speed != num)
		{
			animator.speed = num;
		}
	}

	[Extra("holding the great orb")]
	private static bool AskUltimateKey(bool _)
	{
		if ((bool)GlobalVar.myInputMgr && GlobalVar.myInputMgr.skill != null)
		{
			return GlobalVar.myInputMgr.skill.IsPressed();
		}
		return false;
	}

	private static bool UltimateIsHeld()
	{
		return Guard.Ask("holding the great orb", askUltimateKey, about: true, otherwise: false);
	}

	private void GuardOrbBearer()
	{
		bool flag = director.HoldsTheOrb && world.TalentValue("ReimuOrbBearer") <= 0f;
		if (flag != exposed && Guard.Run("holding the great orb", Expose, flag))
		{
			exposed = flag;
		}
		if (director.HoldsTheOrb && Time.time >= nextOrbArmour)
		{
			nextOrbArmour = Time.time + 0.12f;
			world.Protect(fully: false, 0.3f, "ReimuKishin");
		}
	}

	[Extra("holding the great orb")]
	private void Expose(bool open)
	{
		PlayerAttributeMgr playerAttributeMgr = input.cc.playerAttributeMgr;
		string text = playerAttributeMgr.superArmorType.ToString();
		if (open)
		{
			playerAttributeMgr.UpdateSuperArmor(SuperArmorType.None, "Trick");
		}
		else if (director.current != null && director.current.kind == Trick.Skill && (bool)input.trickMgr.curTrick)
		{
			playerAttributeMgr.UpdateSuperArmor(SuperArmorType.Immune, "Trick");
		}
		Log("great orb " + (open ? "held without protection" : ("thrown, armour until now: " + text)));
	}

	[Extra("charged strikes after a perfect dodge")]
	private void ListenForAnswers()
	{
		input.cc.playerEventMgr.onDodge.AddListener((vDamage _) =>
		{
			if (director != null && IsPlayed)
			{
				director.ReadyAnswers();
			}
		});
	}

	[Extra("teleport after a perfect dodge")]
	private void ListenForDodges()
	{
		input.cc.playerEventMgr.onDodge.AddListener(OnPerfectDodge);
	}

	[Extra("teleport after a perfect dodge")]
	private void OnPerfectDodge(vDamage damage)
	{
		if (director == null || !IsPlayed || damage == null || !damage.sender)
		{
			return;
		}
		AIUnitMgr attacker = damage.sender.GetComponentInParent<AIUnitMgr>();
		bool flag = director.floating && HasNature;
		bool flag2 = (director.HeavenIsOpen && director.InHeaven) || (director.current != null && (director.current.kind == Trick.Skill || director.current.kind == Trick.Grap));
		if (world.TalentValue("ReimuDimensionalRift") > 0f && (bool)attacker && !flag2 && !flag)
		{
			director.Schedule(0.02f, () =>
			{
				StrikeFromBehind(attacker.transform);
			});
		}
	}

	private void StrikeFromBehind(Transform attacker)
	{
		if (IsPlayed && (bool)attacker && !input.cc.isDead && (attacker.position - player.position).magnitude < 26f)
		{
			Guard.Run("teleport after a perfect dodge", Rift, attacker);
		}
	}

	[Extra("teleport after a perfect dodge")]
	private void Rift(Transform attacker)
	{
		mvThirdPersonController cc = input.cc;
		if (!cc.isInReaction)
		{
			director.StepThroughRift(attacker);
			heldYaw = Yaw(director.facing);
			airVelocity = Vector3.zero;
			isJumping?.SetValue(cc, false);
			cc.isGrounded = true;
			CharacterData.SetNeedles(needles: false);
			input.weaponMgr.ReleaseTrickImmediately(ReleaseTrickType.Dash);
		}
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
		if (director != null && director.UpdateFloatNeeded)
		{
			return "floating";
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
			if (lastMoveTitle != "ReimuAir")
			{
				landingOpened = false;
			}
			else if (director.time < 0.5f)
			{
				landingOpened = false;
			}
			else if (!landingOpened && director.time >= 0.92f && director.grounded && input.cc.isGrounded)
			{
				landingOpened = true;
				input.trickMgr.ForceFadeOut();
			}
		}
		else
		{
			MyInputMgr myInputMgr = GlobalVar.myInputMgr;
			if (!(lastMoveTitle != "ReimuAir") && !(Time.time - endedAt > 0.4f) && !(myInputMgr == null) && myInputMgr.aim != null && myInputMgr.aim.WasPressedThisFrame() && input.cc.isGrounded && !input.cc.isInReaction && !input.trickMgr.curTrick && !charging)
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
			text = text + ", " + Mathf.Abs(Mathf.DeltaAngle(heldYaw, Yaw(v))).ToString("0") + " degrees off the enemy at " + new Vector2(v.x, v.z).magnitude.ToString("0.0") + " m";
		}
		if (largestPush > 1f)
		{
			text = text + "; the game had tried to turn her by " + largestPush.ToString("0");
		}
		largestPush = 0f;
		LogLimited(text + "; aim setting " + GlobalVar.autoLockEnemyType + (input.cc.isStrafing ? ", strafing" : "") + (input.cc.IsAnimatorTag("CustomAction") ? ", tagged busy" : ""));
	}

	private void FindModel()
	{
		GameObject gameObject = Guard.Ask("her own model", AskModel, "Reimu", null);
		if ((bool)gameObject)
		{
			TryPrepare(gameObject);
		}
		if (!template)
		{
			BorrowSafeModel();
		}
	}

	[Extra("her own model")]
	private static GameObject AskModel(string who)
	{
		NPCModel nPCModelCfg = myConfigMgr.instance.GetNPCModelCfg(who);
		if (!nPCModelCfg)
		{
			return null;
		}
		return nPCModelCfg.modelPrefab;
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
		gameObject.name = "ReimuHakureiModel";
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		Animator component = gameObject.GetComponent<Animator>();
		if (!component || !component.avatar || !component.avatar.isHuman)
		{
			throw new Exception("model has no humanoid avatar");
		}
		Log("model scripts: " + string.Join(", ", (from b in gameObject.GetComponentsInChildren<MonoBehaviour>(includeInactive: true)
			where b
			select b.GetType().Name).Distinct()));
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
		EmptyHands(component);
		Guard.Run("calmer cloth", CalmCloth, gameObject);
		CharacterData.Model.modelPrefab = gameObject;
		template = gameObject;
		Log("model " + prefab.name + " ready");
	}

	private static void EmptyHands(Animator body)
	{
		HumanBodyBones[] array = new HumanBodyBones[2]
		{
			HumanBodyBones.LeftHand,
			HumanBodyBones.RightHand
		};
		foreach (HumanBodyBones humanBoneId in array)
		{
			Transform boneTransform = body.GetBoneTransform(humanBoneId);
			if ((bool)boneTransform)
			{
				Renderer[] componentsInChildren = boneTransform.GetComponentsInChildren<Renderer>(includeInactive: true);
				foreach (Renderer renderer in componentsInChildren)
				{
					Log("put away: " + renderer.name);
					renderer.gameObject.SetActive(value: false);
				}
			}
		}
		Log("parts: " + string.Join(", ", from r in body.GetComponentsInChildren<Renderer>(includeInactive: true)
			select r.name + (r.gameObject.activeSelf ? "" : " (hidden)")));
	}

	[Extra("calmer cloth")]
	private static void CalmCloth(GameObject g)
	{
		Vrm10Instance componentInChildren = g.GetComponentInChildren<Vrm10Instance>(includeInactive: true);
		if (!componentInChildren)
		{
			return;
		}
		Transform boneTransform = g.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (Vrm10InstanceSpringBone.Spring spring in componentInChildren.SpringBone.Springs)
		{
			bool flag = false;
			foreach (VRM10SpringBoneJoint joint in spring.Joints)
			{
				if ((bool)joint && !joint.name.Contains("Bust"))
				{
					flag = true;
					if (joint.name.Contains("Skirt") || joint.name.Contains("AdditionalClothing"))
					{
						Settle(joint, 2.6f, 0.5f, 0.4f);
						num++;
					}
					else if ((bool)boneTransform && joint.transform.IsChildOf(boneTransform))
					{
						Settle(joint, 1.7f, 0.6f, 0.15f);
						num3++;
					}
					else
					{
						Settle(joint, 2.4f, 0.6f, 0.3f);
						num2++;
					}
				}
			}
			if (flag)
			{
				spring.Center = componentInChildren.transform;
			}
		}
		MonoBehaviour[] componentsInChildren = g.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if ((bool)monoBehaviour && monoBehaviour.GetType().Name == "MagicaCloth")
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
		}
		Log("cloth settled: " + num + " skirt, " + num2 + " sleeve and " + num3 + " hair joints");
	}

	[Extra("her smile")]
	private void UpdateFace()
	{
		float num = ((Time.time < world.smilesUntil) ? 1f : 0f);
		if ((bool)vrm && (smile != 0f || num != 0f))
		{
			smile = Mathf.MoveTowards(smile, num, Time.deltaTime * 4f);
			vrm.Runtime.Expression.SetWeight(ExpressionKey.Happy, smile);
		}
	}

	[Extra("calmer cloth")]
	private static void Settle(VRM10SpringBoneJoint joint, float stiffness, float drag, float weight)
	{
		joint.m_stiffnessForce = Mathf.Max(joint.m_stiffnessForce, stiffness);
		joint.m_dragForce = Mathf.Max(joint.m_dragForce, drag);
		joint.m_gravityPower = Mathf.Max(joint.m_gravityPower, weight);
		joint.m_gravityDir = Vector3.down;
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
			if (director.floating && AnsweredInTheAir(trick.title))
			{
				return;
			}
			if ((trick.title == "ReimuGreatOrb" || trick.title == "ReimuEightOrbs") && Time.time - offTheGround < 0.12f)
			{
				director.CatchInTheAir();
			}
			ClearTags();
			director.heading = Guard.Ask("own facing", WantedDirection, about: true, Vector3.zero);
			if (!director.Begin(trick.title))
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
			charging = false;
			PutOutChargeSeal(0.2f);
			Guard.Run("state tags", AddTags);
		}
		catch (Exception e)
		{
			LogOnce("trick " + trick.title, e);
		}
	}

	private void OnMoveBegan(Move move)
	{
		string text = move.title.Substring("Reimu".Length);
		if (move.title == "ReimuHeaven")
		{
			endCarrierAt = Time.frameCount + 1;
		}
		string moment;
		if (move.kind == Trick.Holding)
		{
			moment = "Charge";
		}
		else if (move.title == "ReimuFloatAgain")
		{
			moment = "Float";
		}
		else
		{
			moment = ((text.Length > 3 && text.EndsWith("Air")) ? text.Substring(0, text.Length - 3) : text);
		}
		Say(moment);
		if (move.kind == Trick.Holding)
		{
			world.Protect(fully: false, move.Length, "ReimuCharge");
		}
		else if (move.kind == Trick.Dash)
		{
			Guard.Run("parry and dodge of the dash attack", EvadeInADash);
		}
		else if (move.kind == Trick.Grap)
		{
			world.Protect(fully: true, 1.3f, "ReimuGrap");
		}
		else if (move.kind == Trick.Skill)
		{
			GameWorld gameWorld = world;
			float seconds;
			if (move.title.StartsWith("ReimuGreatOrb"))
			{
				seconds = 2.6f;
			}
			else
			{
				seconds = ((move.title == "ReimuHeaven") ? 8f : 1.4f);
			}
			gameWorld.Protect(fully: false, seconds, "ReimuUltimate");
		}
	}

	private bool AnsweredInTheAir(string title)
	{
		if (title == "ReimuFloat")
		{
			director.FloatOn();
		}
		else if (!director.InHeaven && title != "ReimuRetreat" && title != "ReimuPowerRetreat")
		{
			return false;
		}
		endCarrierAt = Time.frameCount + 1;
		return true;
	}

	private void OnTrickEnd(bool moving, myTrick trick)
	{
		if (!((director == null) | moving) && !director.InHeaven && (!director.floating || director.current == null || !trick || !(trick.title != director.current.title) || !(trick.title + "Air" != director.current.title)))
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
			world.PlaySound("bell", 0.7f, 1.5f);
		}
	}

	private void OnCharge(int level)
	{
		if (director != null && IsPlayed)
		{
			Color color = ((level >= 2) ? Fx.Violet : Fx.Vermilion);
			world.PlaySound("bell", 0.55f, 1f + (float)level * 0.14f);
			float num = (director.floating ? 0.78f : 0f);
			Vector3 vector = player.position + Vector3.up * 0.06f;
			fx.Ring(vector, Fx.Floor, 0.3f, 1.6f + 0.4f * (float)level, 0.45f, color, 2.8f, "brush_ring");
			fx.Ring(vector + Vector3.up * (1.05f + num), fx.cameraRotation, 0.2f, 0.9f + 0.2f * (float)level, 0.35f, color, 2.2f);
			fx.Glint(player.position + Vector3.up * (1.3f + num) + player.forward * 0.35f, 0.7f + 0.15f * (float)level, Fx.Paper, 4f, 0.24f);
			fx.Petals(player.position + Vector3.up * (1f + num), 6, 0.4f, 2.4f, 1.2f);
			if (chargeSeal != null)
			{
				chargeSeal.color = color;
				chargeSeal.radius = 1.05f + 0.28f * (float)level;
				chargeSeal.speed = 2f + (float)level * 2f;
				chargeSeal.strength = 1.3f + (float)level * 0.4f;
			}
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
	private static bool HasNext(ReimuCharacter she)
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

	[Extra("barrage")]
	private void ListenForBarrage()
	{
		input.cc.playerEventMgr.onSpawn.AddListener(OnSpawn);
	}

	[Extra("barrage")]
	private void OnSpawn(string title, GameObject shot)
	{
		if (title != "ReimuSealShot" || director == null || !IsPlayed || !shot)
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
			director.SealShot(aim);
		}
		catch (Exception e)
		{
			LogOnce("barrage", e);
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
		hideWeapon = HideWeapon;
		floatControls = UpdateFloatControls;
		startComboAnew = StartComboAnew;
		updateFace = UpdateFace;
		askJump = AskJump;
		isStaggered = AskStaggered;
		isSprinting = AskSprinting;
		isDashing = AskDashing;
		whyBusy = WhyBusy;
		isCharging = AskCharging;
		isAiming = AskAiming;
	}

	private void UpdatePlaying(float dt)
	{
		Animator animator = input.cc.animator;
		animator.logWarnings = false;
		PayEnergyOwed();
		GuardOrbBearer();
		UpdateAttackSpeed(animator);
		director.playbackSpeed = ((director.current != null) ? Mathf.Clamp(animator.speed, 0f, 2f) : 1f);
		world.Tick(dt);
		if (!input.cc.isGrounded && !director.floating)
		{
			offTheGround = Time.time;
		}
		if (input.cc.isDead && director.HeavenIsOpen)
		{
			director.CloseHeaven();
		}
		UpdateFloating(dt);
		director.aims = IsAiming;
		director.UpdateSurroundings(dt);
		director.Update(dt);
		world.ghosts?.Update(dt);
		UpdateCharging();
		SheatheWeapon();
		CharacterData.SetUltimate(world.TalentValue("ReimuFantasyHeaven") > 0f, director.HeavenIsOpen);
		if (CharacterData.SetNeedles(director.floating && JumpIsHeld))
		{
			Guard.Run("controls while floating", startComboAnew);
		}
		Guard.Run("her smile", updateFace);
		Guard.Run("clicks of the basic attack", keepClicks);
		Guard.Run("return to idle", updateReturnToIdle);
		Guard.Run("retreat shot after landing", updateLanding);
		if (endCarrierAt >= 0 && Time.frameCount >= endCarrierAt)
		{
			endCarrierAt = -1;
			Guard.Run("state tags", EndCarrier);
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
		director.charging = flag;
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
	}

	private void BeginCharging()
	{
		director.overlay.Play(pack[director.floating ? "Float_Hold_Loop" : "Charge_Hold_Loop"], 0f, 0.22f);
		chargeSeal = fx.Rune(player.position, Fx.Floor, 1.05f, 0f, Fx.Vermilion);
		chargeSeal.follow = player;
		chargeSeal.offset = Vector3.up * 0.05f;
		chargeSeal.strength = 1.3f;
		chargeSeal.speed = 2f;
		chargeSeal.fadeIn = 0.3f;
		world.PlaySound("rune", 0.45f, 0.9f);
	}

	private void EndCharging()
	{
		if (director.current == null)
		{
			director.ReturnToIdle(0.26f, 0.9f);
		}
		PutOutChargeSeal(0.25f);
	}

	private void PutOutChargeSeal(float seconds)
	{
		chargeSeal?.End(seconds);
		chargeSeal = null;
	}

	[Extra("barrage")]
	private bool AskAiming(bool _)
	{
		if ((bool)input.cc.servantTrickMgr)
		{
			return input.cc.servantTrickMgr.isAiming;
		}
		return false;
	}

	private Vector3 AheadOfTheCamera()
	{
		return fx.cameraPosition + fx.cameraRotation * Vector3.forward * 26f;
	}

	private void SheatheWeapon()
	{
		if (director.current == null && !charging && !director.GoheiBusy && Time.time - endedAt > 0.25f)
		{
			Guard.Run("putting the weapon away", hideWeapon);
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

	private IEnumerator Greet()
	{
		yield return new WaitForSeconds(4f);
		if (InLobby() && (page == null || CharacterBook.Shows(page)))
		{
			string text = ((page == null) ? "Reimu Hakurei" : string.Join(", ", CharacterBook.All().ConvertAll((CharacterBook.Page p) => p.Name)));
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
		page = CharacterBook.Add(20, "Reimu Hakurei", "Shrine maiden of seals, barriers and yin-yang orbs", new Color(0.93f, 0.22f, 0.24f), () => Guard.Ask("portraits in the character menu", askFace, about: true, null) ?? CharacterData.Icon, "Youmu Konpaku", () => Guard.Ask("portraits in the character menu", askFace, about: false, null), () => IsPlayed, () => busy, () =>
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
		return CharacterFaces.Find(hers ? GlobalVar.ReimuImg : GlobalVar.YoumuImg);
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
		PlayerPrefs.SetInt("ReimuHakurei.Playing", (who == CharacterData.Name) ? 1 : 0);
		PlayerPrefs.Save();
	}

	private IEnumerator Switch(string who)
	{
		busy = true;
		bool shown = Guard.Run("loading screen", ShowLoadingScreen);
		yield return new WaitForSecondsRealtime(0.3f);
		if (who == CharacterData.Name && !template)
		{
			FindModel();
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
					Notify("Reimu Hakurei", "F6 or a character in the lobby to change");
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
			AddPacks(folders, "reimu_voices");
		});
		voices.Load(folders);
	}

	[Extra("sounds of her own")]
	private void LoadSounds()
	{
		List<string> folders = new List<string> { Path.Combine(assets, "sounds") };
		Guard.Run("voice and sound packs of other mods", () =>
		{
			AddPacks(folders, "reimu_sounds");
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
		vault = new GameObject("Reimu vault").transform;
		vault.gameObject.SetActive(value: false);
		UnityEngine.Object.DontDestroyOnLoad(vault.gameObject);
		stage = new GameObject("Reimu stage").transform;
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
			if (countDown != null)
			{
				Guard.Undo("bars as countdowns", countDown);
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
		Guard.Run("great orb of the companion", BorrowGreatOrb);
		Guard.Run("seals on the boss bar", StartBossBar);
		Guard.Run("critical rate from close combat", MakeCritStacks);
		Guard.Run("faster barrage from evasions", MakeQuickStacks);
		Guard.Run("her own song", LoadSong);
		Guard.Run("bars as countdowns", StartCountdownBars);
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

	[Extra("boss theme")]
	private void StartBossTheme()
	{
		EveryFrame("boss theme", new BossTheme(this).Update);
	}

	[Extra("great orb of the companion")]
	private void BorrowGreatOrb()
	{
		companionOrb = CompanionOrb.Borrow(vault, stage);
		if (world != null)
		{
			world.orbOfTheGame = companionOrb;
		}
	}

	[Extra("her own song")]
	private void LoadSong()
	{
		StartCoroutine(HerSong.Load(assets));
	}

	[Extra("faster barrage from evasions")]
	private void MakeQuickStacks()
	{
		quickStacks = new QuickStacks();
		if (world != null)
		{
			world.quickStacks = quickStacks;
		}
	}

	[Extra("critical rate from close combat")]
	private void MakeCritStacks()
	{
		critStacks = new CritStacks();
		if (world != null)
		{
			world.critStacks = critStacks;
		}
	}

	[Extra("seals on the boss bar")]
	private void StartBossBar()
	{
		BossBar bar = new BossBar(assets);
		EveryFrame("seals on the boss bar", () =>
		{
			bar.Update((IsPlayed && director != null) ? director.seals : null);
		});
	}

	[Extra("bars as countdowns")]
	private void StartCountdownBars()
	{
		CountdownBars bars = new CountdownBars();
		countDown = () =>
		{
			bars.Update(IsPlayed ? director : null);
		};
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
		cost.Begin();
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
		cost.Pause();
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
		Notify("Reimu had to step back", "Something of hers keeps failing, the log has the details");
	}

	private void LateUpdate()
	{
		if (countDown != null)
		{
			Guard.Run("bars as countdowns", countDown);
		}
		if (fx == null || world == null)
		{
			return;
		}
		cost.Begin();
		try
		{
			Camera camera = (GlobalVar.mainCamera ? GlobalVar.mainCamera : Camera.main);
			if ((bool)camera)
			{
				fx.cameraPosition = camera.transform.position;
				fx.cameraRotation = camera.transform.rotation;
				fx.cameraOpening = camera.fieldOfView;
				fx.cameraShape = camera.aspect;
				fx.cameraNear = camera.nearClipPlane;
			}
			float deltaTime = Time.deltaTime;
			if (gohei != null && (bool)skin)
			{
				gohei.HideWith(skin.gameObject.layer, skin.gameObject.activeInHierarchy);
			}
			director?.LateUpdate(deltaTime);
			companionOrb?.Update(deltaTime);
			fx.Update(deltaTime);
			world.amulets?.Update(deltaTime);
		}
		catch (Exception e)
		{
			LogOnce("effects", e);
		}
		cost.EndFrame(Time.unscaledDeltaTime, director?.current?.title, (director != null) ? director.time : 0f);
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
			List<PlayerLoopSystem> list = currentPlayerLoop.subSystemList[i].subSystemList.Where((PlayerLoopSystem s) => s.type != typeof(ReimuPose)).ToList();
			if (on)
			{
				int b = list.FindIndex((PlayerLoopSystem s) => s.type == typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate));
				list.Insert(Mathf.Max(0, b), new PlayerLoopSystem
				{
					type = typeof(ReimuPose),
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
			cost.Begin();
			Guard.Run("own facing", enforceFacing);
			director.overlay.Apply(Time.deltaTime);
			cost.Pause();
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
		Guard.Run("barrier, evasion and float", ListenForAttacks);
		Guard.Run("damage stored by the orbs", ListenForDamageDealt);
		Guard.Run("energy from damage while floating", ListenForDamageInFlight);
		Guard.Run("charged strikes after a perfect dodge", ListenForAnswers);
		Guard.Run("teleport after a perfect dodge", ListenForDodges);
		Guard.Run("controls while floating", ListenForDashes);
		Guard.Run("charge effects", ListenForCharges);
		Guard.Run("barrage", ListenForBarrage);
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
		if (PlayerPrefs.GetInt("ReimuHakurei.Playing", 0) == 1 && InLobby())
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
			PlayerPrefs.SetInt("ReimuHakurei.Playing", 0);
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
		string[] foundBefore = PlayerPrefs.GetString("ReimuHakurei.Carriers", "").Split('|');
		if (!Checkup.IsNewGame)
		{
			string text = string.Join("|", usable.Select((Move m) => m.gameAnimation).Distinct());
			if (text != string.Join("|", foundBefore))
			{
				Log("carrier animations: " + usable.Count + " of " + list.Count + " found");
				PlayerPrefs.SetString("ReimuHakurei.Carriers", text);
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
