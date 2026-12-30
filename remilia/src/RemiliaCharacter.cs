// RemiliaCharacter.cs (Remilia): REMILIA ON THE PLAYER: model, input, facing, Blood and defence.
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

namespace RemiliaScarlet;

public class RemiliaCharacter : MonoBehaviour
{
	private class Face
	{
		public Vector3 eye = new Vector3(0.034f, 0.066f, 0.125f);

		public Vector3[] hat;

		public Dictionary<string, ImportedModel.Look> looks;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct RemiliaPose
	{
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct RemiliaCameraBack
	{
	}

	private float unit;

	private float unitUntil;

	private int fragments;

	private float nextArmour;

	private bool exposed;

	private static readonly string[] givenByTheGame = new string[2] { "Trick", "CustomTrickFadeIn" };

	private Vrm10Instance vrm;

	private Skirt skirt;

	private float heldYaw;

	private float largestPush;

	private bool facingIsOurs;

	private bool holdFacing;

	private Vector3 lastPosition;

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

	private const float LandingOpensAt = 1.6f;

	private GameObject template;

	private string ownModelName = "none";

	private static readonly Face theGames = new Face
	{
		hat = new Vector3[3]
		{
			new Vector3(-0.14f, 0.085f, 0.148f),
			new Vector3(-0.055f, 0.195f, 0.1f),
			new Vector3(-0.36f, -0.06f, 0.1f)
		}
	};

	private static readonly Face theSubscribed = new Face
	{
		eye = new Vector3(0.046f, 0.097f, 0.13f),
		hat = new Vector3[3]
		{
			new Vector3(-0.152f, 0.182f, 0.172f),
			new Vector3(-0.06f, 0.3f, 0.14f),
			new Vector3(-0.36f, 0.03f, 0.1f)
		},
		looks = new Dictionary<string, ImportedModel.Look>
		{
			{
				"足(透過)",
				ImportedModel.Look.Hidden
			},
			{
				"下着（透過）",
				ImportedModel.Look.Hidden
			},
			{
				"靴下（透過）",
				ImportedModel.Look.Hidden
			},
			{
				"モーフ",
				ImportedModel.Look.Clear
			},
			{
				"目影",
				ImportedModel.Look.Clear
			},
			{
				"アイライン",
				ImportedModel.Look.CutOut
			},
			{
				"瞳",
				ImportedModel.Look.CutOut
			},
			{
				"羽",
				ImportedModel.Look.CutOut
			}
		}
	};

	private Face face = new Face();

	private const string KnownModel = "Miy_RemiliaScarlet";

	private bool loading;

	private GameObject found;

	private static readonly string[] leftWing = new string[2] { "J_Bip_L_Shoulder.001", "左羽根" };

	private static readonly string[] leftTip = new string[2] { "J_Bip_L_Shoulder.002", "左羽骨3" };

	private static readonly string[] rightWing = new string[2] { "J_Bip_R_Shoulder.001", "右羽根" };

	private static readonly string[] rightTip = new string[2] { "J_Bip_R_Shoulder.002", "右羽骨3" };

	private static readonly Dictionary<string, ExpressionKey> expressions = new Dictionary<string, ExpressionKey>();

	private readonly List<KeyValuePair<SkinnedMeshRenderer, int>> wideEyes = new List<KeyValuePair<SkinnedMeshRenderer, int>>();

	private readonly List<KeyValuePair<SkinnedMeshRenderer, int>> flatMouth = new List<KeyValuePair<SkinnedMeshRenderer, int>>();

	private readonly List<string> tags = new List<string>();

	private float endedAt;

	private static readonly FieldInfo isJumping = typeof(vThirdPersonMotor).GetField("isJumping", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly Func<bool, Vector3> wantedDirection = WantedDirection;

	private const float GrappleProtects = 1.3f;

	private const string Winding = "RemiliaCharge";

	private float chargeLetGo = -1f;

	private ComboClicks clicks;

	private static readonly Func<RemiliaCharacter, bool> hasNext = HasNext;

	private string barrage;

	private float barrageUntil;

	private bool raised;

	private float raisedFor;

	private int raisedLevel;

	private const float ArmIsUp = 0.7f;

	private Action enforceFacing;

	private Action<float> updateFacing;

	private Action updateReturnToIdle;

	private Action updateLanding;

	private Action keepClicks;

	private Action forgetClicks;

	private Action stringEnds;

	private Action hideWeapon;

	private Action tellChargeSteps;

	private Action updateRaisedArm;

	private Action updateRunning;

	private Action stopRunning;

	private Action hastenCharging;

	private Action slowDownCharging;

	private Action updateDemonKey;

	private Action hearTheThrow;

	private Action expose;

	private Func<bool, string> whyBusy;

	private Func<bool, bool> isCharging;

	private Func<bool, bool> isAiming;

	private Func<string, bool> releaseByItself;

	private Pace pace = new Pace();

	private const float RampageDrags = 0.15f;

	private bool hastens;

	private bool passes;

	private float chargesAt = 1f;

	private static readonly Func<PlayerAttributeMgr, bool> askGauge = AskGauge;

	private CharacterBook.Page page;

	private Action closeMenu;

	private static readonly Func<bool, Sprite> askFace = AskFace;

	public const string VoicePackFolder = "remilia_voices";

	public const string SoundPackFolder = "remilia_sounds";

	private const int VoiceMixerGroup = 6;

	private float nextIdleLine;

	private bool globalMomentsHooked;

	private const string PlayingFlag = "RemiliaScarlet.Playing";

	private const string CarriersFlag = "RemiliaScarlet.Carriers";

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

	private WheelKey wheelKey;

	private static readonly Func<bool, bool> inAMenu = InAMenu;

	private Action removeWheel;

	private Action removeWheelKey;

	private Action showBlood;

	private Action hideBlood;

	private readonly FrameCost cost = new FrameCost();

	private static RemiliaCharacter self;

	private const float CameraIsBackAfter = 1.5f;

	private string cameraWasAway;

	private float cameraAsked;

	private string Business => Guard.Ask("return to idle", whyBusy, about: true, "unknown");

	private float GroundSpeed => new Vector2(input.cc._rigidbody.velocity.x, input.cc._rigidbody.velocity.z).magnitude;

	private string ShownModel => Guard.Ask("imported models", AskShownModel, about: true, "");

	private bool IsCharging => Guard.Ask("charge effects", isCharging, about: true, otherwise: false);

	private bool WindsUp
	{
		get
		{
			if (director.current != null)
			{
				return director.current.title == "RemiliaCharge";
			}
			return false;
		}
	}

	private bool DemonIsReady
	{
		get
		{
			if (director.blood.IsFull && world.TalentValue("RemiliaSpeedingDemon") > 0f)
			{
				return director.PreyCount > 0;
			}
			return false;
		}
	}

	private bool GaugeIsFull => Guard.Ask("Speeding Demon at the press of E", askGauge, input.cc.playerAttributeMgr, otherwise: true);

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

	private bool MayTurnTheWheel
	{
		get
		{
			if (IsPlayed && director != null && director.HasWheel && !director.Aiming && !input.cc.isDead && Time.timeScale > 0f)
			{
				return !Guard.Ask("Blood Wheel", inAMenu, about: true, otherwise: false);
			}
			return false;
		}
	}

	private static Camera Eye
	{
		get
		{
			if (!GlobalVar.mainCamera)
			{
				return Camera.main;
			}
			return GlobalVar.mainCamera;
		}
	}

	[Extra("her Blood")]
	private void ListenForDamageDealt()
	{
		input.cc.playerEventMgr.onDealDamage.AddListener(OnDealDamage);
		input.cc.playerEventMgr.onReceiveAttack.AddListener(OnReceiveAttack);
		input.cc.onReceiveDamage.AddListener(OnHurt);
	}

	[Extra("her Blood")]
	private float OneBlow()
	{
		if (Time.time > unitUntil || unit <= 0f)
		{
			unitUntil = Time.time + 1f;
			unit = Mathf.Max(1f, input.cc.playerAttributeMgr.GetDamage(ReleaseTrickType.Combo).damageValue);
		}
		return unit;
	}

	// ---- When she deals damage ----
	[Extra("her Blood")]
	private void OnDealDamage(vDamage damage)
	{
		if (director == null || !IsPlayed || damage == null || damage.isInvalid || damage.damageValue <= 0f || !damage.receiver || !damage.receiver.GetComponent<AIUnitMgr>())
		{
			return;
		}
		Blow landing = world.landing;
		float damage2 = damage.damageValue / OneBlow();
		if (landing == null || !landing.Fed)
		{
			bool flag = world.TalentValue("RemiliaLonePrey") > 0f && director.IsLonePrey(damage.receiver.GetComponent<AIUnitMgr>().transform);
			director.blood.Gain(damage2, world.TalentValue("RemiliaThirst") + (flag ? 1f : 0f));
		}
		if (landing != null && landing.melee)
		{
			float num = director.blood.Feed(damage2);
			if (num > 0f)
			{
				world.Heal(num, damage.receiver);
			}
		}
	}

	// ---- Blood meter each frame ----
	private void UpdateBlood()
	{
		int whole = director.blood.Whole;
		if (whole > fragments)
		{
			director.Flare((whole == 5) ? 1.4f : 0.6f);
			world.PlaySound((whole == 5) ? "blood_full" : "blood", 1f, 1f + 0.07f * (float)whole);
			if (whole == 5)
			{
				Vector3 vector = player.position + Vector3.up;
				fx.Ring(vector, fx.Facing(vector), 0.3f, 2.4f, 0.4f, Fx.Blood, 3f, "torn_ring");
				fx.Bats(vector, 7, 4f, Vector3.up, 0.8f, 0.12f);
				Say("BloodFull");
			}
		}
		fragments = whole;
	}

	private void OnBlood(string what)
	{
		director.Flare((what == "spent") ? 0.8f : 1.5f);
		switch (what)
		{
		case "slam":
		case "grand castle":
			world.PlaySound("blood_full", 1f, 0.8f);
			break;
		case "gift":
		case "guarded":
			world.PlaySound("blood", 1f, 1.3f);
			break;
		}
	}

	// ---- When an enemy attacks her ----
	[Extra("her Blood")]
	private void OnReceiveAttack(vDamage damage)
	{
		if (director != null && IsPlayed && damage != null && !damage.isInvalid && !(damage.damageValue <= 0f) && director.Untouchable)
		{
			damage.isInvalid = true;
			if ((bool)damage.sender || (bool)damage.sourceObject)
			{
				director.Blocked(damage.sender ? damage.sender.position : damage.sourceObject.transform.position);
			}
		}
	}

	[Extra("her Blood")]
	private void OnHurt(vDamage damage)
	{
		if (director != null && IsPlayed && damage != null && (bool)damage.sender && damage.sender != player && director.blood.LoseToAHit(world.TalentValue("RemiliaBloodReserve")))
		{
			fx.Spill(player.position + Vector3.up, Vector3.up * 1.5f, 12, 1.4f);
		}
	}

	private void UpdateProtection()
	{
		if (director.Untouchable && Time.time >= nextArmour)
		{
			nextArmour = Time.time + 0.1f;
			world.Protect(fully: true, 0.2f, "RemiliaUntouchable");
		}
		if (!exposed && director.current != null && director.current.kind == Trick.Skill && director.time > director.current.safeTo)
		{
			exposed = true;
			Guard.Run("armour during moves", expose);
		}
	}

	[Extra("armour during moves")]
	private void Expose()
	{
		string[] array = givenByTheGame;
		foreach (string source in array)
		{
			input.cc.playerAttributeMgr.UpdateSuperArmor(SuperArmorType.None, source);
		}
	}

	// ---- Sets her up on the player model ----
	private void PutOn(GameObject prefab)
	{
		TakeOff();
		Animator animator = input.cc.animator;
		bool flag = prefab != template;
		vrm = input.GetComponentsInChildren<Vrm10Instance>().LastOrDefault();
		if (!vrm)
		{
			throw new Exception("no model on the player");
		}
		Transform root = vrm.transform;
		Transform rest = prefab.transform;
		if (fx == null)
		{
			fx = new Fx(stage, LoadTex);
			StartCoroutine(fx.LoadPictures(Directory.GetFiles(Path.Combine(assets, "textures"), "*.png").Select(Path.GetFileNameWithoutExtension).ToList()));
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
		ReadAnimations();
		Rig rig = Rig.Build(pack, root, rest, (string name) => HumanBone(name, animator), (Transform bone) => RestCounterpart(bone, root, rest));
		world.rig = rig;
		director = new Director(world, pack, rig)
		{
			onFinished = OnMoveFinished,
			goesOn = NextIsComing,
			release = ReleaseByItself,
			bloodDoes = OnBlood
		};
		world.director = director;
		world.speaks = (string word) =>
		{
			Say((word == "voice_hey_mister") ? "HeyMister" : "WannaDie");
		};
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
		FitTheFace(!flag);
		MakeSkirt(root, rest, rig);
		Guard.Run("refreshing visibility", RefreshVisibility);
		Log("body " + (flag ? (prefab.name + " (imported)") : ownModelName) + " ready, scale " + rig.scale.ToString("0.000") + ", bones " + rig.bone.Count((Transform b) => b) + "/" + rig.bone.Length);
	}

	// ---- Removes her again ----
	private void TakeOff()
	{
		director?.ClearAll();
		director = null;
		skirt = null;
		if (world != null)
		{
			world.camera.PutBack();
			world.Dispose();
			world = null;
		}
		fx?.Clear();
		ClearTags();
		Guard.Undo("clicks of the basic attack", forgetClicks);
		if ((bool)input && (bool)input.cc && (bool)input.cc.animator)
		{
			input.cc.animator.speed = 1f;
		}
		pace = new Pace();
		Guard.Undo("running speed", stopRunning);
		Guard.Undo("faster charging", slowDownCharging);
		if (CharacterData.Ready)
		{
			CharacterData.Fit(slam: false, castle: false, "RemiliaUltimate", demon: false);
		}
	}

	private Transform HumanBone(string name, Animator a)
	{
		if (name.Contains("Wing"))
		{
			return WingBone(name);
		}
		string text = char.ToUpper(name[0]) + name.Substring(1);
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
		string modelName = input.cc.humanModelMgr.modelName;
		bool flag = IsKnown(modelName);
		if (flag)
		{
			ImportedModel.Hide(vrm.gameObject, theSubscribed.looks);
		}
		ImportedModel.FixMaterials(vrm.gameObject, modelName, flag ? theSubscribed.looks : null);
		if ((bool)input.cc.highlightEffect)
		{
			input.cc.highlightEffect.Refresh(discardCachedMeshes: true);
		}
		if (flag)
		{
			Guard.Run("calmer cloth", FreeTheSkirt, vrm.gameObject);
		}
		ImportedModel.CalmCloth(vrm, live: true);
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
		texture2D.wrapMode = ((!n.StartsWith("aura")) ? TextureWrapMode.Clamp : TextureWrapMode.Repeat);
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
				return;
			}
			float deltaTime = Time.deltaTime;
			if (deltaTime <= 0f)
			{
				return;
			}
			mvThirdPersonController cc = input.cc;
			director.grounded = cc.isGrounded;
			Vector3 vector = director.Travel(deltaTime, out var falling);
			if (director.exact)
			{
				Vector3 vector2 = player.position + vector * deltaTime;
				vector2.y = world.GroundBelow(vector2 + Vector3.up * 1.6f).y;
				player.position = vector2;
				cc._rigidbody.position = vector2;
				cc.SetVelocity(Vector3.zero);
			}
			else
			{
				if (!falling)
				{
					vector.y = Mathf.Min(0f, cc._rigidbody.velocity.y);
				}
				cc.SetVelocity(vector);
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
		if (business == null && director.current == null && !overlay.Playing && !overlay.Settling)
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
			if (lastMoveTitle != "RemiliaJump")
			{
				landingOpened = false;
			}
			else if (director.time < 0.5f)
			{
				landingOpened = false;
			}
			else if (!landingOpened && director.time >= 1.6f && director.grounded && input.cc.isGrounded)
			{
				landingOpened = true;
				input.trickMgr.ForceFadeOut();
			}
		}
		else
		{
			MyInputMgr myInputMgr = GlobalVar.myInputMgr;
			if (!(lastMoveTitle != "RemiliaJump") && !(Time.time - endedAt > 0.4f) && !(myInputMgr == null) && myInputMgr.aim != null && myInputMgr.aim.WasPressedThisFrame() && input.cc.isGrounded && !input.cc.isInReaction && !input.trickMgr.curTrick && !IsCharging)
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

	private static bool IsKnown(string file)
	{
		if (!string.IsNullOrEmpty(file))
		{
			return Path.GetFileName(file).StartsWith("Miy_RemiliaScarlet");
		}
		return false;
	}

	// ---- Borrows the model from the game ----
	private IEnumerator LoadBossModel()
	{
		if (loading)
		{
			yield break;
		}
		if (!Application.CanStreamedLevelBeLoaded("Remilia_Boss_BF"))
		{
			Log("the game has no scene called Remilia_Boss_BF");
			yield break;
		}
		loading = true;
		Scene room = default;
		found = null;
		UnityAction<Scene, LoadSceneMode> look = (Scene scene, LoadSceneMode _) =>
		{
			if (scene.name == "Remilia_Boss_BF")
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
		yield return SceneManager.LoadSceneAsync("Remilia_Boss_BF", LoadSceneMode.Additive);
		yield return null;
		SceneManager.sceneLoaded -= look;
		if ((bool)found)
		{
			face = theGames;
			TryPrepare(() =>
			{
				PrepareModel(found);
			});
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
				if ((bool)challengePoint.modelPrefab && (!found || (challengePoint.bossTitle ?? "").Contains("Remilia")))
				{
					found = challengePoint.modelPrefab;
				}
			}
		}
	}

	private void Finish(GameObject made, string name)
	{
		CharacterData.Model.modelPrefab = made;
		template = made;
		ownModelName = name;
		Log("model " + name + " ready");
	}

	private void BorrowSafeModel()
	{
		GameObject theirs = Guard.Ask("the model of the safe character", AskSafeModel, "Youmu", null);
		if (!theirs)
		{
			Log("neither her own model nor that of Youmu can be found");
			return;
		}
		face = new Face();
		Log("her own model is out of reach, borrowing that of Youmu");
		TryPrepare(() =>
		{
			PrepareModel(theirs);
		});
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

	private void TryPrepare(Action prepare)
	{
		try
		{
			prepare();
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
		gameObject.name = "RemiliaScarletModel";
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
		EmptyHands(component);
		Guard.Run("calmer cloth", CalmCloth, gameObject);
		Guard.Run("calmer cloth", FreeTheSkirt, gameObject);
		Finish(gameObject, prefab.name);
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
		foreach (Vrm10InstanceSpringBone.Spring spring in componentInChildren.SpringBone.Springs)
		{
			foreach (VRM10SpringBoneJoint joint in spring.Joints)
			{
				if ((bool)joint && !joint.name.Contains("Bust"))
				{
					bool flag = (bool)boneTransform && joint.transform.IsChildOf(boneTransform);
					Settle(joint, flag ? 2.4f : 4f, flag ? 0.75f : 0.85f, flag ? 0.15f : 0.3f);
				}
			}
			spring.Center = componentInChildren.transform;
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

	private static bool IsSkirt(Transform t)
	{
		if ((bool)t && t.name.StartsWith("Skirt"))
		{
			return !t.name.Contains("リボン");
		}
		return false;
	}

	private static List<Transform> Strands(Transform model)
	{
		return (from t in model.GetComponentsInChildren<Transform>(includeInactive: true)
			where IsSkirt(t) && !IsSkirt(t.parent)
			select t).ToList();
	}

	private static Transform Below(Transform t)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			if (IsSkirt(t.GetChild(i)))
			{
				return t.GetChild(i);
			}
		}
		return null;
	}

	[Extra("calmer cloth")]
	private static void FreeTheSkirt(GameObject g)
	{
		List<Transform> list = Strands(g.transform);
		Vrm10Instance componentInChildren = g.GetComponentInChildren<Vrm10Instance>(includeInactive: true);
		if (list.Count < 3 || !componentInChildren)
		{
			return;
		}
		componentInChildren.SpringBone.Springs.RemoveAll((Vrm10InstanceSpringBone.Spring s) => s.Joints.Any((VRM10SpringBoneJoint j) => (bool)j && IsSkirt(j.transform)));
		List<List<Transform>> list2 = new List<List<Transform>>();
		foreach (Transform item in list)
		{
			List<Transform> list3 = new List<Transform>();
			Transform transform = item;
			while ((bool)transform)
			{
				list3.Add(transform);
				transform = Below(transform);
			}
			list2.Add(list3);
		}
		Animator component = g.GetComponent<Animator>();
		int num = 0;
		SkinnedMeshRenderer[] componentsInChildren = g.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if ((bool)skinnedMeshRenderer.sharedMesh && skinnedMeshRenderer.sharedMesh.isReadable)
			{
				num += GiveBackToTheStrands(skinnedMeshRenderer, list2, component);
			}
		}
		Log("skirt: " + list2.Count + " strands, " + num + " points given back to them");
	}

	private static int GiveBackToTheStrands(SkinnedMeshRenderer part, List<List<Transform>> lines, Animator body)
	{
		Transform[] bones = part.bones;
		int[][] array = lines.Select((List<Transform> l) => l.Select((Transform t) => Array.IndexOf(bones, t)).ToArray()).ToArray();
		if (array.Any((int[] l) => l.Length < 3 || l.Take(l.Length - 1).Any((int i) => i < 0)))
		{
			return 0;
		}
		Matrix4x4[] bind = part.sharedMesh.bindposes;
		Vector3[][] at = array.Select((int[] l) =>
		{
			Vector3[] array5 = l.Select((int i) => (i >= 0) ? bind[i].inverse.MultiplyPoint3x4(Vector3.zero) : Vector3.zero).ToArray();
			int num6 = array5.Length - 1;
			if (l[num6] < 0)
			{
				array5[num6] = array5[num6 - 1] * 2f - array5[num6 - 2];
			}
			return array5;
		}).ToArray();
		BoneWeight[] boneWeights = part.sharedMesh.boneWeights;
		int[] array2 = new int[boneWeights.Length * 4];
		float[] weight = new float[boneWeights.Length * 4];
		for (int num = 0; num < boneWeights.Length; num++)
		{
			array2[num * 4] = boneWeights[num].boneIndex0;
			array2[num * 4 + 1] = boneWeights[num].boneIndex1;
			array2[num * 4 + 2] = boneWeights[num].boneIndex2;
			array2[num * 4 + 3] = boneWeights[num].boneIndex3;
			weight[num * 4] = boneWeights[num].weight0;
			weight[num * 4 + 1] = boneWeights[num].weight1;
			weight[num * 4 + 2] = boneWeights[num].weight2;
			weight[num * 4 + 3] = boneWeights[num].weight3;
		}
		int[] leg = new int[2]
		{
			Array.IndexOf(bones, body.GetBoneTransform(HumanBodyBones.LeftUpperLeg)),
			Array.IndexOf(bones, body.GetBoneTransform(HumanBodyBones.RightUpperLeg))
		};
		int num2 = SkirtWeights.Rework(part.sharedMesh.vertices, array2, weight, at, array, leg);
		if (num2 == 0)
		{
			return 0;
		}
		BoneWeight[] array3 = new BoneWeight[boneWeights.Length];
		int[] array4 = new int[4] { 0, 1, 2, 3 };
		for (int num3 = 0; num3 < boneWeights.Length; num3++)
		{
			int k = num3 * 4;
			for (int num4 = 0; num4 < 4; num4++)
			{
				if (array2[k + num4] < 0)
				{
					array2[k + num4] = 0;
					weight[k + num4] = 0f;
				}
			}
			Array.Sort(array4, (int a, int b) => weight[k + b].CompareTo(weight[k + a]));
			float num5 = Mathf.Max(1E-05f, weight[k] + weight[k + 1] + weight[k + 2] + weight[k + 3]);
			array3[num3] = new BoneWeight
			{
				boneIndex0 = array2[k + array4[0]],
				weight0 = weight[k + array4[0]] / num5,
				boneIndex1 = array2[k + array4[1]],
				weight1 = weight[k + array4[1]] / num5,
				boneIndex2 = array2[k + array4[2]],
				weight2 = weight[k + array4[2]] / num5,
				boneIndex3 = array2[k + array4[3]],
				weight3 = weight[k + array4[3]] / num5
			};
		}
		Mesh mesh = UnityEngine.Object.Instantiate(part.sharedMesh);
		mesh.boneWeights = array3;
		part.sharedMesh = mesh;
		return num2;
	}

	private void MakeSkirt(Transform root, Transform unposed, Rig rig)
	{
		skirt = null;
		List<Transform> roots = Strands(root);
		if ((vrm.name.StartsWith("RemiliaScarletModel") || IsKnown(ShownModel)) && roots.Count >= 3)
		{
			Guard.Run("calmer cloth", () =>
			{
				Tailor(root, unposed, rig, roots);
			});
		}
	}

	[Extra("calmer cloth")]
	private void Tailor(Transform root, Transform unposed, Rig rig, List<Transform> roots)
	{
		List<KeyValuePair<Transform, Quaternion>> list = new List<KeyValuePair<Transform, Quaternion>>();
		Quaternion rotation = root.rotation;
		root.rotation = Quaternion.identity;
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			Transform transform2 = ((transform == root) ? null : RestCounterpart(transform, root, unposed));
			if ((bool)transform2)
			{
				list.Add(new KeyValuePair<Transform, Quaternion>(transform, transform.localRotation));
				transform.localRotation = transform2.localRotation;
			}
		}
		try
		{
			bool flag = roots.Count == 8;
			Skirt skirt = new Skirt(flag ? roots[0].parent : rig.bone[0], roots, Below, rig.scale)
			{
				room = (flag ? 0f : 0.06f)
			};
			for (int j = 0; j < 2; j++)
			{
				string text = ((j == 1) ? "left" : "right");
				skirt.SetLeg(j, rig.bone[pack.IndexOf(text + "UpperLeg")], rig.bone[pack.IndexOf(text + "LowerLeg")], rig.bone[pack.IndexOf(text + "Foot")]);
			}
			this.skirt = skirt;
		}
		finally
		{
			foreach (KeyValuePair<Transform, Quaternion> item in list)
			{
				item.Key.localRotation = item.Value;
			}
			root.rotation = rotation;
		}
	}

	private void MoveSkirt(float dt)
	{
		if (skirt != null)
		{
			skirt.floor = world.GroundBelow(player.position + Vector3.up * 0.5f).y;
			skirt.streams = director.Trails(out skirt.streamWay);
			skirt.Update(dt);
		}
	}

	private Transform WingBone(string name)
	{
		string[] called = name switch
		{
			"rightWing" => rightWing, 
			"leftWingTip" => leftTip, 
			"leftWing" => leftWing, 
			_ => rightTip, 
		};
		if (!vrm)
		{
			return null;
		}
		return vrm.GetComponentsInChildren<Transform>(includeInactive: true).FirstOrDefault((Transform t) => called.Contains(t.name));
	}

	[Extra("imported models")]
	private string AskShownModel(bool _)
	{
		return input.cc.humanModelMgr.modelName ?? "";
	}

	private void FitTheFace(bool own)
	{
		Face face;
		if (own)
		{
			face = this.face;
		}
		else
		{
			face = (IsKnown(ShownModel) ? theSubscribed : new Face());
		}
		director.eye = face.eye;
		director.hatHold = face.hat;
		Guard.Run("her face", FindFace);
	}

	[Extra("her face")]
	private void FindFace()
	{
		if (expressions.Count == 0)
		{
			expressions["a"] = ExpressionKey.Aa;
			expressions["i"] = ExpressionKey.Ih;
			expressions["u"] = ExpressionKey.Ou;
			expressions["o"] = ExpressionKey.Oh;
			expressions["joy"] = ExpressionKey.Happy;
			expressions["fun"] = ExpressionKey.Relaxed;
			expressions["angry"] = ExpressionKey.Angry;
			expressions["sorrow"] = ExpressionKey.Sad;
			expressions["blink"] = ExpressionKey.Blink;
		}
		wideEyes.Clear();
		flatMouth.Clear();
		SkinnedMeshRenderer[] componentsInChildren = vrm.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if ((bool)skinnedMeshRenderer.sharedMesh)
			{
				Note(skinnedMeshRenderer, "びっくり", wideEyes);
				Note(skinnedMeshRenderer, "えー", flatMouth);
			}
		}
		world.showFace = (string what, float weight) =>
		{
			Guard.Run("her face", ShowFace, new KeyValuePair<string, float>(what, weight));
		};
	}

	private static void Note(SkinnedMeshRenderer part, string name, List<KeyValuePair<SkinnedMeshRenderer, int>> into)
	{
		int blendShapeIndex = part.sharedMesh.GetBlendShapeIndex(name);
		if (blendShapeIndex >= 0)
		{
			into.Add(new KeyValuePair<SkinnedMeshRenderer, int>(part, blendShapeIndex));
		}
	}

	[Extra("her face")]
	private void ShowFace(KeyValuePair<string, float> what)
	{
		if (!vrm)
		{
			return;
		}
		if (expressions.TryGetValue(what.Key, out var value))
		{
			vrm.Runtime.Expression.SetWeight(value, Mathf.Clamp01(what.Value));
			return;
		}
		foreach (KeyValuePair<SkinnedMeshRenderer, int> item in (what.Key == "wide") ? wideEyes : flatMouth)
		{
			if ((bool)item.Key)
			{
				item.Key.SetBlendShapeWeight(item.Value, Mathf.Clamp01(what.Value) * 100f);
			}
		}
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
			ClearTags();
			exposed = false;
			director.holding = false;
			director.heading = Guard.Ask("own facing", wantedDirection, about: true, Vector3.zero);
			if (!director.Begin(trick.title))
			{
				director.End();
				return;
			}
			if (director.current.airborne)
			{
				isJumping?.SetValue(input.cc, false);
			}
			director.overlay.ArmsDown(0.1f);
			Guard.Run("state tags", AddTags);
		}
		catch (Exception e)
		{
			LogOnce("trick " + trick.title, e);
		}
	}

	private void OnMoveBegan(Move move)
	{
		Say(move.title.Substring("Remilia".Length));
		if (director.headroom < ((move.clip == "Castle") ? 40f : 15f))
		{
			LogLimited(move.title + " under a ceiling, " + director.headroom.ToString("0.0") + " m");
		}
		switch (move.kind)
		{
		case Trick.Holding:
			if (move.title != "RemiliaCharge")
			{
				world.Protect(fully: false, move.Length, "RemiliaCharge");
			}
			break;
		case Trick.Grap:
			world.Protect(fully: true, 1.3f, "RemiliaGrap");
			world.Protect(fully: false, move.activeUntil, "RemiliaDrinks");
			break;
		}
	}

	private void OnTrickEnd(bool moving, myTrick trick)
	{
		if (!((director == null) | moving))
		{
			endedAt = Time.time;
			ClearTags();
			if (director.current != null && director.current.title != "RemiliaCharge")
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
		foreach (string text in array)
		{
			AddTag(text);
		}
	}

	[Extra("state tags")]
	private void AddTag(string tag)
	{
		input.cc.animatorStateInfos.AddStateInfo(tag, input.cc.poseLayer);
		tags.Add(tag);
	}

	private void ClearTags()
	{
		if (tags.Count > 0)
		{
			Guard.Undo("state tags", RemoveTags);
			tags.Clear();
			passes = false;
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
		bool flag = IsCharging;
		if (flag)
		{
			Guard.Run("charge effects", tellChargeSteps);
		}
		if (flag && director.current == null)
		{
			director.heading = Guard.Ask("own facing", wantedDirection, about: true, Vector3.zero);
			director.Begin("RemiliaCharge");
			director.holding = true;
		}
		else if (!flag && WindsUp)
		{
			if (chargeLetGo < 0f)
			{
				chargeLetGo = Time.time;
				return;
			}
			if (!(Time.time - chargeLetGo > 0.12f))
			{
				string business = Business;
				if (business == null || !(business != "moving") || !(business != "unknown"))
				{
					return;
				}
			}
			endedAt = Time.time;
			director.holding = false;
			director.End();
			return;
		}
		chargeLetGo = -1f;
	}

	[Extra("charge effects")]
	private void TellChargeSteps()
	{
		director.stepsOpen = Mathf.Clamp(input.holdingMgr.GetUnlockHoldingLevel(), 1, 3);
		for (int i = 0; i < 3; i++)
		{
			director.chargeSteps[i] = input.holdingMgr.GetNeedHoldingTime(Mathf.Min(i + 1, input.holdingMgr.holdingLevelList.Count - 1)) - input.holdingMgr.startHoldingDelay;
		}
	}

	[Extra("charge effects")]
	private void ListenForCharges()
	{
		input.cc.playerEventMgr.onPerfectHolding.AddListener(OnPerfectCharge);
	}

	private void OnPerfectCharge()
	{
		if (director != null && IsPlayed)
		{
			world.PlaySound("perfect");
			director.Flare(1f);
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
		clicks?.Update(current != null && (current.kind == Trick.Combo || current.kind == Trick.Dash) && !director.Rampaging, current == null);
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
	private static bool HasNext(RemiliaCharacter she)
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
		if (director != null && IsPlayed && (!(title != "RemiliaBarrageShot1") || !(title != "RemiliaBarrageShot2")))
		{
			barrage = ((title == "RemiliaBarrageShot1") ? "RemiliaBarrage1" : "RemiliaBarrage2");
			barrageUntil = Time.time + 0.35f;
		}
	}

	private void UpdateBarrage()
	{
		if (barrage != null && (Time.time > barrageUntil || ReleaseByItself(barrage)))
		{
			barrage = null;
		}
	}

	private bool ReleaseByItself(string title)
	{
		return Guard.Ask("moves that begin by themselves", releaseByItself, title, otherwise: false);
	}

	[Extra("moves that begin by themselves")]
	private bool AskRelease(string title)
	{
		if (input.cc.isDead || input.cc.isInReaction || !input.trickMgr || input.trickMgr.IsBeforePowerTrickAct())
		{
			return false;
		}
		input.cc.playerStateMgr.TeleportPlayerToGround();
		input.cc.playerStateMgr.OnCancelTrick(noTrail: true, "Dash");
		input.trickMgr.ReleaseTrick(title, (title == "RemiliaRampage") ? ReleaseTrickType.Special : ReleaseTrickType.Holding);
		return true;
	}

	[Extra("barrage")]
	private void UpdateRaisedArm()
	{
		ServantTrickMgr servantTrickMgr = input.cc.servantTrickMgr;
		bool flag = (bool)servantTrickMgr && servantTrickMgr.isAiming && servantTrickMgr.IsInHolding() && director.current == null;
		if (flag != raised)
		{
			raised = flag;
			raisedFor = 0f;
			raisedLevel = 0;
			if (flag)
			{
				director.overlay.Arms(pack["Arrows"], 0.7f, 0.24f);
			}
			else
			{
				director.overlay.ArmsDown(0.2f);
			}
		}
		if (!flag)
		{
			return;
		}
		raisedFor += Time.deltaTime;
		Transform transform = world.rig.bone[pack.IndexOf("rightHand")];
		if ((bool)transform)
		{
			int curHoldingLevel = servantTrickMgr.GetCurHoldingLevel();
			fx.Gather(transform.position + Vector3.up * 0.12f, Mathf.Clamp01(((float)curHoldingLevel + servantTrickMgr.GetHoldingPercent()) / (float)Mathf.Max(1, servantTrickMgr.GetMaxHoldingLevel())), raisedFor);
			if (curHoldingLevel > raisedLevel)
			{
				raisedLevel = curHoldingLevel;
				fx.ChargeStep(transform.position, world.GroundBelow(player.position + Vector3.up * 0.3f), curHoldingLevel);
				world.PlaySound("charge" + Mathf.Min(curHoldingLevel + 1, 3));
			}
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
		tellChargeSteps = TellChargeSteps;
		updateRaisedArm = UpdateRaisedArm;
		updateRunning = UpdateRunning;
		stopRunning = StopRunning;
		hastenCharging = HastenCharging;
		slowDownCharging = SlowDownCharging;
		updateDemonKey = UpdateDemonKey;
		hearTheThrow = HearTheThrow;
		expose = Expose;
		whyBusy = WhyBusy;
		isCharging = AskCharging;
		isAiming = AskAiming;
		releaseByItself = AskRelease;
	}

	private void UpdatePlaying(float dt)
	{
		Animator animator = input.cc.animator;
		animator.logWarnings = false;
		KeepTime(animator);
		world.Tick(dt);
		Guard.Run("aiming from the sky", hearTheThrow);
		director.UpdateSurroundings(dt);
		director.Update(dt);
		world.ghosts?.Update(dt);
		UpdateCharging();
		UpdateBarrage();
		Guard.Run("barrage", updateRaisedArm);
		Guard.Run("faster charging", hastenCharging);
		Guard.Run("running speed", updateRunning);
		UpdateBlood();
		UpdateProtection();
		FitTheWeapon();
		SheatheWeapon();
		Guard.Run("clicks of the basic attack", keepClicks);
		Guard.Run("return to idle", updateReturnToIdle);
		Guard.Run("retreat shot after landing", updateLanding);
	}

	private void KeepTime(Animator animator)
	{
		float attackSpeed = director.AttackSpeed;
		float wanted = ((director.current == null || WindsUp) ? 1f : Mathf.Max(0.01f, attackSpeed * director.Pace * (director.Rampaging ? 0.15f : 1f)));
		float speed = animator.speed;
		float num = pace.Next(speed, wanted, Time.time);
		ref float playbackSpeed = ref director.playbackSpeed;
		float num2;
		if (director.current == null)
		{
			num2 = 1f;
		}
		else
		{
			num2 = (pace.Frozen ? Mathf.Clamp(speed, 0f, 2f) : attackSpeed);
		}
		playbackSpeed = num2;
		if (speed != num)
		{
			animator.speed = num;
		}
	}

	[Extra("running speed")]
	private void UpdateRunning()
	{
		if (input.cc.humanActionMgr.isInRideAction)
		{
			return;
		}
		Vector3 way = ((director.current == null) ? WantedDirection(_: true) : Vector3.zero);
		bool flag = way.sqrMagnitude > 0.01f;
		float num = director.StepSpeed * (flag ? director.RunningSpeed(way) : 1f);
		if (num > 1.005f || hastens)
		{
			hastens = num > 1.005f;
			input.cc.playerAttributeMgr.SetMoveSpeedMultiplier(num);
		}
		if (flag && input.cc.isGrounded)
		{
			director.RunsThrough(input.cc._rigidbody.velocity, Time.deltaTime);
		}
		bool flag2 = flag && director.PassesThrough;
		if (flag2 && !passes && tags.Count == 0)
		{
			passes = true;
			AddTag("IgnoreCollision");
		}
		else if (!flag2 && passes)
		{
			passes = false;
			if (director.current == null)
			{
				ClearTags();
			}
		}
	}

	[Extra("running speed")]
	private void StopRunning()
	{
		passes = false;
		if (hastens && (bool)input && (bool)input.cc)
		{
			hastens = false;
			input.cc.playerAttributeMgr.SetMoveSpeedMultiplier(1f);
		}
	}

	[Extra("faster charging")]
	private void HastenCharging()
	{
		SetChargeSpeed(director.ChargeSpeed);
	}

	[Extra("faster charging")]
	private void SlowDownCharging()
	{
		if ((bool)input && (bool)input.holdingMgr)
		{
			SetChargeSpeed(1f);
		}
	}

	[Extra("faster charging")]
	private void SetChargeSpeed(float speed)
	{
		if (!(Mathf.Abs(speed - chargesAt) < 0.01f))
		{
			chargesAt = speed;
			List<HoldingMgr.HoldingLevelCfg> holdingLevelList = input.holdingMgr.holdingLevelList;
			for (int i = 0; i < holdingLevelList.Count; i++)
			{
				holdingLevelList[i].time = (float)i * CharacterData.SecondsPerStep / speed;
			}
		}
	}

	private void FitTheWeapon()
	{
		string ultimate;
		if (world.TalentValue("RemiliaPiercingGungnir") > 0f)
		{
			ultimate = "RemiliaUltimatePiercing";
		}
		else
		{
			ultimate = ((world.TalentValue("RemiliaSkyfallGungnir") > 0f) ? "RemiliaUltimateSkyfall" : "RemiliaUltimate");
		}
		CharacterData.Fit(world.TalentValue("RemiliaGungnirSlam") > 0f, world.TalentValue("RemiliaNightlessCastle") > 0f, ultimate, DemonIsReady);
		Guard.Run("Speeding Demon at the press of E", updateDemonKey);
	}

	[Extra("Speeding Demon at the press of E")]
	private static bool AskGauge(PlayerAttributeMgr hers)
	{
		return hers.IsSpAttackValid();
	}

	[Extra("Speeding Demon at the press of E")]
	private void UpdateDemonKey()
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if ((bool)myInputMgr && myInputMgr.specialAttack != null && myInputMgr.specialAttack.WasPressedThisFrame() && DemonIsReady && !GaugeIsFull && !input.cc.isDead)
		{
			input.weaponMgr.TryReleaseSpAttack(isForce: true);
		}
	}

	[Extra("aiming from the sky")]
	private void HearTheThrow()
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (director.Aiming && (bool)myInputMgr && ((myInputMgr.attack != null && myInputMgr.attack.WasPressedThisFrame()) || (myInputMgr.skill != null && myInputMgr.skill.WasPressedThisFrame())))
		{
			director.strikes = true;
		}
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

	private void SheatheWeapon()
	{
		if (director.current == null && Time.time - endedAt > 0.25f)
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
			string text = ((page == null) ? "Remilia Scarlet" : string.Join(", ", CharacterBook.All().ConvertAll((CharacterBook.Page p) => p.Name)));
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
		page = CharacterBook.Add(30, "Remilia Scarlet", "Vampire of claws, scarlet spears and Blood", new Color(0.86f, 0.1f, 0.22f), () => Guard.Ask("portraits in the character menu", askFace, about: true, null) ?? CharacterData.Icon, "Youmu Konpaku", () => Guard.Ask("portraits in the character menu", askFace, about: false, null), () => IsPlayed, () => busy, () =>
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
		return CharacterFaces.Find(hers ? GlobalVar.RemiliaImg : GlobalVar.YoumuImg);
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
		PlayerPrefs.SetInt("RemiliaScarlet.Playing", (who == CharacterData.Name) ? 1 : 0);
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
					Notify("Remilia Scarlet", "F6 or a character in the lobby to change");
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
			AddPacks(folders, "remilia_voices");
		});
		voices.Load(folders);
	}

	[Extra("sounds of her own")]
	private void LoadSounds()
	{
		List<string> folders = new List<string> { Path.Combine(assets, "sounds") };
		Guard.Run("voice and sound packs of other mods", () =>
		{
			AddPacks(folders, "remilia_sounds");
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
		vault = new GameObject("Remilia vault").transform;
		vault.gameObject.SetActive(value: false);
		UnityEngine.Object.DontDestroyOnLoad(vault.gameObject);
		stage = new GameObject("Remilia stage").transform;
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
			if (hideBlood != null)
			{
				Guard.Undo("bar of her Blood", hideBlood);
			}
			if (removeWheel != null)
			{
				Guard.Undo("Blood Wheel", removeWheel);
			}
			if (removeWheelKey != null)
			{
				Guard.Undo("key of the Blood Wheel in the settings", removeWheelKey);
			}
			Guard.Undo("talents of vampires", TalentList.ReturnTheirs);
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
		Guard.Run("bar of her Blood", StartBloodBar);
		Guard.Run("key of the Blood Wheel in the settings", StartWheelKey);
		Guard.Run("Blood Wheel", StartBloodWheel);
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

	[Extra("bar of her Blood")]
	private void StartBloodBar()
	{
		BloodBar bar = new BloodBar();
		showBlood = () =>
		{
			bar.Update((IsPlayed && director != null) ? director : null);
		};
		hideBlood = bar.Remove;
	}

	[Extra("key of the Blood Wheel in the settings")]
	private void StartWheelKey()
	{
		wheelKey = new WheelKey();
		removeWheelKey = wheelKey.Remove;
		EveryFrame("key of the Blood Wheel in the settings", wheelKey.Update);
	}

	[Extra("Blood Wheel")]
	private void StartBloodWheel()
	{
		if (wheelKey != null)
		{
			BloodWheel wheel = new BloodWheel(wheelKey);
			removeWheel = wheel.Remove;
			EveryFrame("Blood Wheel", () =>
			{
				wheel.Update(MayTurnTheWheel ? director : null);
			});
		}
	}

	[Extra("Blood Wheel")]
	private static bool InAMenu(bool _)
	{
		if ((bool)GlobalVar.mainSceneUICtrl && (bool)GlobalVar.mainSceneUICtrl.pauseMenuManager)
		{
			return GlobalVar.mainSceneUICtrl.pauseMenuManager.isOn;
		}
		return false;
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
		Notify("Remilia had to step back", "Something of hers keeps failing, the log has the details");
	}

	private void LateUpdate()
	{
		if (showBlood != null)
		{
			Guard.Run("bar of her Blood", showBlood);
		}
		if (fx != null && world != null)
		{
			cost.Begin();
			try
			{
				SeeThroughTheCamera();
				float deltaTime = Time.deltaTime;
				fx.Update(deltaTime);
			}
			catch (Exception e)
			{
				LogOnce("effects", e);
			}
			cost.EndFrame(Time.unscaledDeltaTime, director?.current?.title, (director != null) ? director.time : 0f);
		}
	}

	private void InstallPoseHook(bool on)
	{
		self = (on ? this : null);
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
		{
			if (currentPlayerLoop.subSystemList[i].type == typeof(EarlyUpdate))
			{
				List<PlayerLoopSystem> list = currentPlayerLoop.subSystemList[i].subSystemList.Where((PlayerLoopSystem s) => s.type != typeof(RemiliaCameraBack)).ToList();
				if (on)
				{
					list.Insert(0, new PlayerLoopSystem
					{
						type = typeof(RemiliaCameraBack),
						updateDelegate = CameraBackHook
					});
				}
				currentPlayerLoop.subSystemList[i].subSystemList = list.ToArray();
			}
			if (currentPlayerLoop.subSystemList[i].type != typeof(PreLateUpdate))
			{
				continue;
			}
			List<PlayerLoopSystem> list2 = currentPlayerLoop.subSystemList[i].subSystemList.Where((PlayerLoopSystem s) => s.type != typeof(RemiliaPose)).ToList();
			if (on)
			{
				int b = list2.FindIndex((PlayerLoopSystem s) => s.type == typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate));
				list2.Insert(Mathf.Max(0, b), new PlayerLoopSystem
				{
					type = typeof(RemiliaPose),
					updateDelegate = PoseHook
				});
			}
			currentPlayerLoop.subSystemList[i].subSystemList = list2.ToArray();
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	private static void CameraBackHook()
	{
		if ((bool)self && self.world != null)
		{
			self.world.camera.PutBack();
		}
	}

	private void SeeThroughTheCamera()
	{
		Camera eye = Eye;
		if ((bool)eye)
		{
			fx.cameraPosition = eye.transform.position;
			fx.cameraRotation = eye.transform.rotation;
			fx.cameraOpening = eye.fieldOfView;
			fx.cameraShape = eye.aspect;
			fx.cameraNear = eye.nearClipPlane;
		}
	}

	private void WatchTheCamera()
	{
		Move current = director.current;
		if (current != null && (current.clip == "Slam" || current.clip == "Skyfall" || current.clip == "Castle"))
		{
			cameraWasAway = current.title;
			cameraAsked = Time.time + 1.5f;
			return;
		}
		if (current != null)
		{
			cameraWasAway = null;
		}
		if (cameraWasAway != null && Time.time > cameraAsked)
		{
			LogLimited("camera after " + cameraWasAway + ": " + world.camera.Strays.ToString("0.00") + " m from where the game has it, " + (Eye.transform.position - player.position).magnitude.ToString("0.0") + " m from her");
			cameraWasAway = null;
		}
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
			float deltaTime = Time.deltaTime;
			Guard.Run("own facing", enforceFacing);
			director.overlay.Apply(deltaTime);
			MoveSkirt(deltaTime);
			SeeThroughTheCamera();
			director.FollowHands(deltaTime);
			world.camera.Shift(Eye ? Eye.transform : null, deltaTime);
			SeeThroughTheCamera();
			WatchTheCamera();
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
		Guard.Run("her Blood", ListenForDamageDealt);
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
		if (PlayerPrefs.GetInt("RemiliaScarlet.Playing", 0) == 1 && InLobby())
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
			PlayerPrefs.SetInt("RemiliaScarlet.Playing", 0);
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
		string[] foundBefore = PlayerPrefs.GetString("RemiliaScarlet.Carriers", "").Split('|');
		if (!Checkup.IsNewGame)
		{
			string text = string.Join("|", usable.Select((Move m) => m.gameAnimation).Distinct());
			if (text != string.Join("|", foundBefore))
			{
				Log("carrier animations: " + usable.Count + " of " + list.Count + " found");
				PlayerPrefs.SetString("RemiliaScarlet.Carriers", text);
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
