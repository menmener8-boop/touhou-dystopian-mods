// Director.cs (Reimu): THE MOVES: what each attack and skill does, and when it hits.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ReimuHakurei;

public class Director
{
	private class HeavenOrb
	{
		public Fx.Orb ball;

		public Color own;

		public float angle;

		public float place;

		public float called = -1f;
	}

	private class Wall
	{
		public Vector3 way;

		public float reach;

		public Fx.Border seen;

		public float lastRipple = -9f;
	}

	private class Outburst
	{
		public Vector3 centre;

		public float age;

		public readonly Wall[] walls = new Wall[5];

		public readonly HashSet<object> struck = new HashSet<object>();

		public readonly HashSet<object> others = new HashSet<object>();
	}

	private class Pushed
	{
		public object who;

		public Vector3 way;

		public float left;

		public Vector3 last;
	}

	private class Flying
	{
		public Fx.Orb orb;

		public Vector3 from;

		public Vector3 bend;

		public Vector3 to;

		public object target;

		public float age;

		public float seconds;

		public Action<Vector3, object> arrives;
	}

	private struct Scheduled
	{
		public float at;

		public Action run;
	}

	public const int AnsweringStrikes = 3;

	public const int AnswersLast = 10;

	private readonly Paper[] charges = new Paper[3];

	private int answersLeft;

	private float answersEnd;

	private float answersAge;

	public const float FloatHeight = 0.78f;

	private const float Swoop = 0.45f;

	public const float FasterFire = 2f;

	public const float FloatSeconds = 6f;

	private bool onlyCaught;

	private float floatWhole = 6f;

	public bool floating;

	public float floatLeft;

	public bool untouchable;

	private float floatAge;

	private bool landing;

	private string floatClip;

	private float dashLeft;

	private Fx.Seal beneath;

	private float nextWisp;

	private float nextEvadedFlash;

	public Vector3 drift;

	public bool sprinting;

	private const float LingersInTheAir = 0.5f;

	private const int HeavenOrbs = 8;

	private const float ShortestCircling = 4f;

	private const float LitSeconds = 1.05f;

	private const float DrawnInSeconds = 0.3f;

	private const float NextAfter = 1.02f;

	private const float ShareOfTheStage = 0.5f;

	private const float GivenBackByOrb = 0.0625f;

	private const float DamageOfOrb = 1.75f;

	private const float DamageOfAnAmulet = 0.15f;

	private const int BlowsInTheBurst = 5;

	private const int BlowsInTheWave = 3;

	private readonly List<HeavenOrb> heaven = new List<HeavenOrb>();

	private bool heavenLit;

	private float heavenAge;

	private float heavenTurn;

	private float heavenHigh;

	private int explosions;

	private int exploded;

	private int calledFor;

	private float heavenPace;

	private float firstExplosion;

	private float nextPattern;

	private float nextDome;

	private float patternTurn;

	private int patternCount;

	private bool holding;

	private float recoil;

	private const float FarAway = 2.1f;

	private const float Wave = 1.42f;

	private static readonly Color HeavenPink = new Color(1f, 0.3f, 0.78f);

	private static readonly Color HeavenViolet = new Color(0.6f, 0.3f, 1f);

	private static readonly Color HeavenShade = new Color(0.42f, 0.26f, 0.85f);

	private Blow amuletOfHeaven;

	private const float LargerByNature = 1.5f;

	public const float LongestHold = 3f;

	public const float LargestSwelling = 0.3f;

	private const float OrbHeldAt = 1.8f;

	public const float OrbThrownAt = 2.26f;

	private const float Struggles = 0.55f;

	private const float StruggleSeconds = 1.5f;

	private const float AlmostStill = 0.01f;

	public Func<bool> holdsUltimate;

	private float orbHeld;

	private bool orbReleased;

	private int orbSwellings;

	private Vector3 orbRaisedAt;

	private Fx.Seal orbOnPalm;

	private bool holdsOrb;

	public const float HaloShotEvery = 0.22f;

	private const float HaloTurnsPerSecond = 240f;

	public const float EnergyPerEvasion = 5f;

	private const float FasterWithNature = 0.4f;

	public const float FasterPerEvasion = 0.05f;

	public const float FastestFlight = 20f;

	private int evasions;

	public const int MostQuickenings = 10;

	private static readonly float[] HaloSpots = new float[7] { -105f, 105f, -70f, 70f, -35f, 35f, 0f };

	private const float BetweenReplies = 0.09f;

	private float nextReply;

	private int haloSpot;

	private float nextHaloShot;

	private static readonly string[,] Swerves = new string[2, 2]
	{
		{ "Dodge_Left_1", "Dodge_Left_2" },
		{ "Dodge_Right_1", "Dodge_Right_2" }
	};

	private const float BetweenSwerves = 0.16f;

	private const int SwervesAtOnce = 3;

	private float nextSwerve;

	private int swerveSide;

	private int swerveKind;

	private const float FarthestAcross = 42f;

	private const float FarthestOut = 98f;

	private const float FarthestUp = 62f;

	private const float GivesUp = 34f;

	private const float KickDegrees = 3.2f;

	public Func<Vector3> aimAhead;

	public bool aims;

	private bool points;

	private Vector3 firedAt;

	private object firedAtWhom;

	private float firedLast = -9f;

	private float kick;

	private const float PalmsPush = 3f;

	private const float PalmsPushPerSeal = 0.6f;

	private const float KickPush = 1f;

	private const float ShaftPush = 0.5f;

	private const float PalmOrbPush = 1f;

	private const float PalmOrbPushPerSeal = 0.1f;

	private const float TagPush = 0f;

	private const float RetreatOrbPush = 2f;

	private const float UltimatePush = 5f;

	public const int Barriers = 5;

	private const float BarrierDamage = 4f;

	private const float BarrierReach = 3.5f;

	private const float BarrierReachPerSeal = 0.25f;

	private const float BarrierPush = 1f;

	private const float BarrierPushPerSeal = 0.4f;

	private readonly List<Outburst> waves = new List<Outburst>();

	private const float WallsBeginAt = 0.7f;

	private static readonly Quaternion Upright = Quaternion.identity;

	public Gohei gohei;

	public bool charging;

	private const float ThrowSeconds = 0.68f;

	private const float SpinRadius = 2.3f;

	private const int SpinHits = 6;

	private bool thrown;

	private float thrownAge;

	private float spinTurn;

	private int spinHits;

	private Vector3 thrownFrom;

	private Vector3 spinCentre;

	private object spinTarget;

	private readonly HashSet<object> spinStruck = new HashSet<object>();

	private int shoveSeals;

	private object shoveTarget;

	private const float LongestSlide = 1.8f;

	private readonly List<Pushed> pushed = new List<Pushed>();

	private const float CrashOfTheHeavy = 0.5f;

	private readonly List<Flying> flying = new List<Flying>();

	private static readonly Color[] FantasySeal = new Color[8]
	{
		Fx.Vermilion,
		Fx.Gold,
		Fx.Paper,
		Fx.Jade,
		Fx.Sky,
		Fx.Violet,
		Fx.Rose,
		Fx.Vermilion
	};

	private readonly HashSet<object> blasted = new HashSet<object>();

	public const float DashEvades = 0.2f;

	private const float PalmParriesFrom = 0.2f;

	private const float PalmParriesTo = 0.64f;

	public float evadesUntil;

	private bool parried;

	private const float BehindTheBack = 1.9f;

	private bool keepsSeals;

	private float riftUntil = -1f;

	private const float VolleySeconds = 8f;

	private int volley;

	private float volleyLeft;

	private float volleyAge;

	private readonly Paper[] rowBehind = new Paper[5];

	private Vector3 rowAt;

	private Vector3 lastSpot;

	private int shotsFired;

	public const float ShotEvery = 0.2f;

	public const int ShotsPerBlow = 3;

	private const float BetweenAnswers = 0.09f;

	private const float EnergyOfAnAnswer = 0.5f;

	public const float StrengthOfAnEcho = 0.6f;

	private const float EchoAfter = 0.045f;

	private const float EnergyOfAnAmulet = 0.3f;

	private const float EnergyInAVolley = 0.11f;

	public const float HeldAmulet = 0.8f;

	private const float EarnedAmulet = 1.2f;

	private const float AmuletOfAVolley = 0.44f;

	private const float HeldAmuletOfAVolley = 0.36f;

	private const float WidestFan = 7.5f;

	private const float NarrowestFan = 1f;

	private const float Company = 4.5f;

	private readonly List<object> aroundTarget = new List<object>();

	public const float BarrierAt = 0.77f;

	private const float BorderSize = 1.35f;

	private const float BorderSeconds = 3f;

	private Fx.Border border;

	private const float BounceOnTheSame = 0.5f;

	private const float VulnerableSeconds = 8f;

	private const float VulnerableShare = 0.15f;

	private object tagged;

	private const float TagBurns = 0.27f;

	public const float NeedleCritical = 0.35f;

	private const float NeedleDamage = 0.62f;

	private const float EnergyOfALacedNeedle = 0.05f;

	private const float NeedlesApart = 0.12f;

	public const float SharperPerSeal = 0.4f;

	private Paper held;

	private float heldAge;

	private const float DrawnRadius = 2.25f;

	private const float BorrowedRadius = 4.4f;

	private const float AbovePalm = 2.15f;

	private bool borrowed;

	private const float GreatGrows = 1.45f;

	private const float GreatFalls = 0.48f;

	private const float GreatLiftsAt = 1.92f;

	private const float GreatGrinds = 1.7f;

	private const int GreatGrindHits = 12;

	private const float GreatGrindDamage = 7.5f;

	private const float GreatImplodes = 0.16f;

	private Fx.Orb grownOrb;

	private Fx.Seal orbBelow;

	private Vector3 orbHome;

	private Vector3 orbFrom;

	private Vector3 orbTo;

	private object orbTarget;

	private float orbSentAt;

	private int orbHits;

	private bool orbSent;

	public const float PowerPerSeal = 0.03f;

	public const float LongerCircling = 0.5f;

	private int orbSeals;

	public readonly World game;

	public readonly Pack pack;

	public readonly Rig rig;

	public readonly Overlay overlay;

	public readonly Seals seals;

	public readonly Dictionary<string, Move> moves = new Dictionary<string, Move>();

	public Move current;

	public float time;

	public float travelTime;

	public float playbackSpeed = 1f;

	public Vector3 facing;

	public Vector3 heading;

	public bool grounded = true;

	public object target;

	public Action onFinished;

	public Func<bool> nextIsComing;

	private const float WaitsForNext = 0.1f;

	public Action<Move> onBegin;

	public Func<bool> standing;

	private const float WaitForGround = 0.465f;

	private readonly HashSet<int> done = new HashSet<int>();

	private readonly Dictionary<int, HashSet<object>> alreadyHit = new Dictionary<int, HashSet<object>>();

	private readonly HashSet<object> struckBefore = new HashSet<object>();

	private readonly List<object> everybody = new List<object>();

	private Clip clip;

	private float reachScale = 1f;

	private float airTime;

	private bool ended;

	private static readonly Vector3[] inner = new Vector3[20];

	private static readonly Vector3[] outer = new Vector3[20];

	private readonly List<Scheduled> scheduled = new List<Scheduled>();

	private float FloatTime => 6f + game.TalentValue("ReimuLastingFlight");

	public float FloatLeft
	{
		get
		{
			if (!floating || onlyCaught)
			{
				return -1f;
			}
			return Mathf.Clamp01(floatLeft / floatWhole);
		}
	}

	public bool UpdateFloatNeeded
	{
		get
		{
			if (!floating)
			{
				return landing;
			}
			return true;
		}
	}

	private float Lift
	{
		get
		{
			if (!floating)
			{
				return 0f;
			}
			return 0.78f;
		}
	}

	private float BlowLift
	{
		get
		{
			if (current == null || !current.floats)
			{
				return 0f;
			}
			return 0.32999998f;
		}
	}

	public bool Casting
	{
		get
		{
			if (current != null)
			{
				return current.kind == Trick.Skill;
			}
			return false;
		}
	}

	public bool TimeStands
	{
		get
		{
			if (!Casting && (current == null || current.kind != Trick.Grap))
			{
				if (HeavenIsOpen)
				{
					return !onlyCaught;
				}
				return false;
			}
			return true;
		}
	}

	private bool GoesAhead => Vector3.Dot(drift.normalized, game.player.forward) > 0.55f;

	private float CirclingSeconds => 4f + 0.5f * game.TalentValue("ReimuGatheringPower") / 0.03f;

	public bool HeavenIsOpen { get; private set; }

	public bool InHeaven
	{
		get
		{
			if (current != null)
			{
				return current.title == "ReimuHeaven";
			}
			return false;
		}
	}

	public bool Shielded => heaven.Count > 0;

	public float HeavenLeft
	{
		get
		{
			if (HeavenIsOpen && exploded <= 0)
			{
				return Mathf.Clamp01((heavenLit ? (firstExplosion - heavenAge) : (CirclingSeconds - heavenAge + 1.05f)) / (CirclingSeconds + 1.05f));
			}
			return -1f;
		}
	}

	private int OrbsEachTime
	{
		get
		{
			if (!(game.TalentValue("ReimuConcentrate") > 0f))
			{
				return 4;
			}
			return 2;
		}
	}

	private float Fullness => Mathf.Clamp01((heavenLit ? 0.45f : (heavenAge / CirclingSeconds * 0.45f)) + game.suffered / Mathf.Max(1f, game.FullHealth) + game.dealt / Mathf.Max(1f, game.FullHealth * 25f));

	private float BlastRadius => game.StageRadius * Mathf.Sqrt(0.5f) * (1f + 0.25f * Mathf.Clamp01(game.suffered / Mathf.Max(1f, game.FullHealth * 0.6f)));

	private bool IsKishin => game.TalentValue("ReimuKishinOrb") > 0f;

	private float Swelling => Mathf.Clamp01(orbHeld / 3f);

	private float OrbSize => (IsKishin ? 1.5f : 1f) * (1f + 0.3f * Swelling);

	private float OrbStrength => StrengthOfTheOrb(orbSeals, game.TalentValue("ReimuGatheringPower"), game.TalentValue("ReimuKishinOrb"), game.TalentValue("ReimuSwellingOrb") * Swelling);

	public bool HoldsTheOrb
	{
		get
		{
			if (holdsOrb)
			{
				return RaisesTheOrb;
			}
			return false;
		}
	}

	public bool RaisesTheOrb
	{
		get
		{
			if (current != null && current.title.StartsWith("ReimuGreatOrb"))
			{
				return time < 2.26f;
			}
			return false;
		}
	}

	private float Clearance => 2.15f + (IsKishin ? (0.9f + 0.2f * (GreatRadius - GreatRadius / OrbSize)) : 0f);

	private float Quickness => 1f + game.TalentValue("ReimuQuickeningEvasion") * (float)Mathf.Min(evasions, 10);

	public float AttackSpeed
	{
		get
		{
			if (!HoldsTheOrb)
			{
				if (!floating || evasions <= 0 || current == null || (current.kind != Trick.Combo && current.kind != Trick.Dash && current.kind != Trick.Air && current.kind != Trick.Holding))
				{
					return 1f;
				}
				return Quickness;
			}
			return 0.01f;
		}
	}

	private Vector3 Chest => Position + Vector3.up * (1.2f + Lift);

	public bool GoheiBusy
	{
		get
		{
			if (!thrown)
			{
				return overlay.Settling;
			}
			return true;
		}
	}

	public bool Parries
	{
		get
		{
			if (current != null && current.kind == Trick.Dash && !parried && time >= 0.2f && time <= 0.64f)
			{
				return Time.time >= evadesUntil;
			}
			return false;
		}
	}

	public int Volley => volley;

	private float VolleyTime => 8f + game.TalentValue("ReimuLastingVolley");

	private float GreatRadius => (borrowed ? 4.4f : 2.25f) * OrbSize;

	private Color GreatLight
	{
		get
		{
			if (!borrowed)
			{
				return Fx.Vermilion;
			}
			return Fx.Sky;
		}
	}

	private Vector3 OrbHome => orbRaisedAt + Vector3.up * (Clearance + Lift + GreatRadius);

	private float GreatBlast => (borrowed ? 7f : 5.4f) * OrbSize;

	private Quaternion FacingRotation => Quaternion.LookRotation(facing);

	private Vector3 Position => game.player.position;

	public void ReadyAnswers()
	{
		if (game.TalentValue("ReimuAnsweringStrikes") <= 0f || game.TalentValue("ReimuDanmakuArts") <= 0f)
		{
			return;
		}
		answersLeft = 3;
		answersEnd = Time.time + 10f;
		answersAge = 0f;
		for (int i = 0; i < charges.Length; i++)
		{
			if (charges[i] == null)
			{
				charges[i] = game.fx.papers.Take(Position + Vector3.up * (1.2f + Lift));
				charges[i].size = 0.001f;
				charges[i].word = i;
			}
		}
		Vector3 pos = Position + Vector3.up * (1.2f + Lift);
		game.PlaySound("bell", 0.7f, 1.42f);
		game.fx.Ring(pos, Fx.Floor, 0.3f, 1.7f, 0.45f, Fx.Gold, 3f, "brush_ring");
		game.fx.Glint(pos, 1.1f, Fx.Gold, 4f, 0.26f);
	}

	private bool SpendAnAnswer()
	{
		if (answersLeft == 0)
		{
			return false;
		}
		answersLeft--;
		Vector3 position = charges[answersLeft].position;
		Release(answersLeft);
		game.fx.Glint(position, 0.8f, Fx.Gold, 4.5f, 0.24f);
		game.fx.Burst(position, 9, 5f, Fx.Gold, 0.32f);
		game.fx.Ring(Position + facing * 0.9f + Vector3.up * (1.2f + BlowLift), FacingRotation, 0.2f, 1.5f, 0.36f, Fx.Gold, 3f, "brush_ring");
		return true;
	}

	private void Release(int i)
	{
		if (charges[i] != null)
		{
			charges[i].free = true;
			charges[i] = null;
		}
	}

	private void ForgetAnswers()
	{
		answersLeft = 0;
		for (int i = 0; i < charges.Length; i++)
		{
			Release(i);
		}
	}

	private void UpdateAnswers(float dt)
	{
		if (answersLeft == 0)
		{
			return;
		}
		float num = answersEnd - Time.time;
		if (num <= 0f)
		{
			ForgetAnswers();
			return;
		}
		answersAge += dt;
		Vector3 vector = Position + Vector3.up * (1.15f + Lift);
		for (int i = 0; i < answersLeft; i++)
		{
			Paper obj = charges[i];
			float f = (float)i * MathF.PI * 2f / 3f + answersAge * 2.6f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			obj.position = vector + vector2 * (0.78f * Fx.Out(answersAge / 0.3f)) + Vector3.up * (0.06f * Mathf.Sin(answersAge * 3f + (float)i * 2f));
			obj.along = (Vector3.up + vector2 * 0.12f).normalized;
			obj.face = vector2;
			obj.size = 0.15f * Fx.Snap(answersAge / 0.24f);
			obj.bend = 0.06f * Mathf.Sin(answersAge * 6f + (float)i * 2f);
			obj.halo = Fx.Gold;
			obj.haloStrength = 2.8f + 0.8f * Mathf.Sin(answersAge * 8f + (float)i);
			obj.alpha = ((num < 1.5f) ? (0.6f + 0.4f * Mathf.Sin(answersAge * 24f)) : 1f);
		}
	}

	private void ShowRising()
	{
		game.PlaySound("float", 0.9f);
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f) + Vector3.up * 0.05f;
		Fx.Seal seal = game.fx.Rune(vector, Fx.Floor, 1.5f, 1.3f, Fx.Vermilion);
		seal.speed = 4f;
		seal.strength = 2f;
		seal.fadeOut = 0.6f;
		game.fx.Pillar(vector, 3.2f, 0.75f, 0.8f, Fx.Vermilion, 1.3f);
		for (int i = 0; i < 22; i++)
		{
			float f = (float)i / 22f * 6.283f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			game.fx.motes.Add(vector + vector2 * Any(0.4f, 1.3f), Vector3.up * Any(1f, 2.8f), Any(0.6f, 1.1f), 0.03f, (i % 3 == 0) ? Fx.Paper : Fx.Vermilion, 5f, 0f, 0.6f);
		}
	}

	private void StartFloating()
	{
		floating = true;
		landing = false;
		untouchable = false;
		ForgetEvasions();
		floatLeft = (floatWhole = FloatTime);
		onlyCaught = false;
		floatAge = 0f;
		floatClip = null;
		dashLeft = 0f;
		game.fx.Petals(Position + Vector3.up * 0.4f, 14, 0.7f, 2.4f);
		beneath?.End(0.2f);
		beneath = game.fx.Rune(Position, Fx.Floor, 0.72f, 0f, Fx.Vermilion);
		beneath.speed = 2.4f;
		beneath.fadeIn = 0.3f;
		beneath.strength = 1.5f;
		beneath.tick = (Fx.Seal s) =>
		{
			s.pos = game.GroundBelow(Position + Vector3.up * 0.4f) + Vector3.up * 0.05f;
			s.strength = (untouchable ? 2.6f : 1.5f);
			s.color = (untouchable ? Fx.Violet : Fx.Vermilion);
			s.speed = 2.4f + 0.5f * (float)Mathf.Min(evasions, 16);
			s.radius = (untouchable ? 0.9f : 0.72f) + 0.02f * (float)Mathf.Min(evasions, 16) + 0.03f * Mathf.Sin(s.age * 4f);
			s.alpha = ((floatLeft < 1f) ? (0.5f + 0.5f * Mathf.Sin(s.age * 22f)) : 1f);
		};
	}

	private bool HoldsHerUp(string title)
	{
		if (moves.TryGetValue(title, out var value))
		{
			if (value.kind != Trick.Skill)
			{
				return value.kind == Trick.Grap;
			}
			return true;
		}
		return false;
	}

	public void CatchInTheAir()
	{
		if (!floating)
		{
			StartFloating();
			floatLeft = 0.5f;
			onlyCaught = true;
		}
	}

	public void FloatOn()
	{
		floatLeft = (floatWhole = FloatTime);
		onlyCaught = false;
		game.PlaySound("float", 0.6f, 1.2f);
		game.fx.Ring(Position + Vector3.up * 0.3f, Fx.Floor, 0.3f, 1.8f, 0.5f, Fx.Vermilion, 2.4f, "brush_ring");
		if (InHeaven || Casting || (current != null && current.kind == Trick.Grap) || !Begin("ReimuFloatAgain"))
		{
			RenewVolley();
			SendBarriers();
		}
	}

	public void StopFloating(bool gently)
	{
		if (!floating)
		{
			return;
		}
		floating = (untouchable = false);
		ForgetEvasions();
		overlay.lean = Quaternion.identity;
		beneath?.End(0.35f);
		beneath = null;
		if (current == null)
		{
			if (gently)
			{
				ComeDown();
			}
			else
			{
				overlay.Stop(0.24f);
			}
		}
	}

	private void ComeDown()
	{
		landing = true;
		overlay.Play(pack["Float_Land"], 0f, 0.22f);
		game.PlaySound("land", 0.35f);
	}

	public void Dashed()
	{
		dashLeft = 0.62f;
		floatClip = null;
		game.AfterImage(0.36f, 0.045f);
		game.PlaySound("vanish", 0.4f, 1.3f);
		for (int i = 0; i < 7; i++)
		{
			Vector3 pos = Position + Vector3.up * Any(0.8f, 1.9f) + UnityEngine.Random.insideUnitSphere * 0.4f;
			game.fx.Cut(pos, facing, Any(1.2f, 2.6f), 0.022f, 0.3f, (i % 2 == 0) ? Fx.Vermilion : Fx.Paper, 2.6f);
		}
	}

	public void UpdateFloat(float dt, bool steering, bool holding)
	{
		if (landing)
		{
			if (current != null)
			{
				landing = false;
			}
			else if (steering)
			{
				landing = false;
				overlay.Stop(0.3f);
			}
			else if (overlay.time >= 0.9f)
			{
				landing = false;
				overlay.Settle(0.45f);
			}
		}
		else
		{
			if (!floating)
			{
				return;
			}
			floatAge += dt;
			if (!TimeStands)
			{
				floatLeft -= dt;
			}
			dashLeft -= dt;
			if (floatLeft <= 0f && current == null && !holding)
			{
				StopFloating(gently: true);
				return;
			}
			if (floatLeft < ((current != null) ? (-2.4f) : (-1.2f)))
			{
				StopFloating(current == null);
				return;
			}
			if (Time.time > nextWisp)
			{
				nextWisp = Time.time + (untouchable ? 0.03f : 0.09f);
				float f = Any(0f, 6.283f);
				Vector3 vector = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
				game.fx.motes.Add(Position + vector * Any(0.2f, 0.6f) + Vector3.up * Any(0.1f, 0.5f), -drift * 0.15f + Vector3.up * Any(0.3f, 1f), Any(0.4f, 0.8f), 0.022f, untouchable ? Fx.Violet : Fx.Vermilion, 4f, 0f, 0.5f);
				if (drift.magnitude > 2f && UnityEngine.Random.value < 0.5f)
				{
					game.fx.petals.Add(Position + Vector3.up * Any(0.6f, 1.8f) - drift.normalized * 0.3f, -drift * 0.08f, Any(0.8f, 1.4f), 0.034f, Color.white, 1f, 0.5f, 1f);
				}
			}
			UpdateHalo();
			overlay.loose = (((current != null) | holding) ? 0f : 1f);
			if (current == null && !holding)
			{
				ShowFloating(0.28f);
			}
			float magnitude = drift.magnitude;
			Quaternion b = (((((current != null) | holding) || !GoesAhead) && dashLeft <= 0f && magnitude > 0.3f) ? Quaternion.AngleAxis(Mathf.Min(15f, magnitude * 3f), Vector3.Cross(Vector3.up, drift / magnitude)) : Quaternion.identity);
			if (recoil > 0f)
			{
				recoil -= dt * 2.6f;
				b = Quaternion.AngleAxis(-7f * Mathf.Max(0f, recoil), Vector3.Cross(Vector3.up, facing));
			}
			overlay.lean = Quaternion.Slerp(overlay.lean, b, 1f - Mathf.Exp((0f - ((recoil > 0.6f) ? 30f : 6f)) * dt));
		}
	}

	private void ShowFloating(float blend)
	{
		float magnitude = new Vector2(drift.x, drift.z).magnitude;
		string text;
		if (dashLeft > 0f)
		{
			text = "Float_Dash";
		}
		else if (magnitude > 5.2f && sprinting)
		{
			text = "Float_Sprint_Loop";
		}
		else
		{
			text = ((magnitude > 0.9f && GoesAhead) ? "Float_Move_Loop" : "Float_Loop");
		}
		Clip clip = pack[text];
		if (!(text == floatClip) || overlay.clip != clip)
		{
			bool flag = text == "Float_Dash";
			floatClip = text;
			overlay.Play(clip, flag ? 0.14f : 0f, flag ? 0.09f : blend);
		}
	}

	public void ShowEvaded(Vector3 from)
	{
		SwerveAside();
		if (!(Time.time < nextEvadedFlash))
		{
			nextEvadedFlash = Time.time + 0.16f;
			Vector3 vector = Position + Vector3.up * 1.98f;
			game.PlaySound("evade", 0.9f, Any(0.95f, 1.08f));
			game.AfterImage(0.12f, 0.03f);
			game.fx.Shell(vector, 0.9f, 1.5f, 0.3f, Fx.Violet, 0.9f);
			game.fx.Ring(vector, game.fx.cameraRotation, 0.2f, 1.5f, 0.4f, Fx.Paper, 2f, "brush_ring");
			game.fx.Scraps(vector, 5, 3f, 0.8f);
			game.fx.Petals(vector, 6, 0.4f, 3f, 1.2f);
		}
	}

	private void CallHeavenOrbs()
	{
		ClearHeaven();
		for (int i = 0; i < 8; i++)
		{
			Fx.Orb orb = game.fx.YinYang(Chest, 0.01f, FantasySeal[i]);
			orb.axis = UnityEngine.Random.onUnitSphere;
			orb.spin = 260f;
			orb.auraStrength = 1.6f;
			heaven.Add(new HeavenOrb
			{
				ball = orb,
				own = FantasySeal[i],
				angle = (float)i * 45f,
				place = (float)i * 45f
			});
		}
		HeavenIsOpen = true;
		heavenAge = (heavenTurn = 0f);
		exploded = 0;
		heavenHigh = Lift;
		game.dealt = (game.suffered = 0f);
		game.storing = true;
		Vector3 pos = (rig.AmuletNow(out var at, out var _, out var _) ? at : (Position + Vector3.up * (2f + Lift)));
		game.fx.Glint(pos, 2f, Fx.Paper, 6f, 0.4f);
		game.fx.Ring(Chest, Fx.Floor, 0.2f, 2.4f, 0.5f, Fx.Vermilion, 3f, "brush_ring");
		game.fx.Shell(Chest, 0.3f, 1.9f, 0.5f, Fx.Paper, 2f);
		game.fx.Petals(Chest, 26, 0.6f, 4f, 2.2f);
		game.PlaySound("bell", 1f, 0.75f);
		game.PlaySound("orb", 0.8f, 1.1f);
		game.ShakeScreen(0.6f);
	}

	private float ExplosionAt(int n)
	{
		return firstExplosion + (float)n * 1.65f * 1.02f * heavenPace;
	}

	private void UpdateHeaven(float dt)
	{
		if (!HeavenIsOpen)
		{
			return;
		}
		heavenAge += dt;
		if (!heavenLit)
		{
			bool flag = current == null || (current.kind != Trick.Grap && current.kind != Trick.Skill && !current.airborne);
			if (heavenAge >= CirclingSeconds && (flag || heavenAge > CirclingSeconds + 2.5f))
			{
				LightUp();
			}
			else if (UnityEngine.Random.value < dt * (6f + 40f * Fullness))
			{
				Fx.Orb ball = heaven[UnityEngine.Random.Range(0, heaven.Count)].ball;
				game.fx.motes.Add(ball.pos, UnityEngine.Random.onUnitSphere * 0.7f, 0.5f, 0.03f + 0.05f * Fullness, ball.aura, 5f, 0f, 1f);
			}
			return;
		}
		if (calledFor < explosions && heavenAge >= ExplosionAt(calledFor) - 0.3f)
		{
			calledFor++;
			CallIntoHer(8 / explosions);
		}
		if (exploded < explosions && heavenAge >= ExplosionAt(exploded))
		{
			Explode(exploded++);
		}
		if (exploded > 0 && heavenAge < ExplosionAt(explosions - 1) + 1.65f * heavenPace * 0.6f)
		{
			ShootPattern(dt);
		}
		if (exploded == explosions && heavenAge > ExplosionAt(explosions - 1) + 1.65f * heavenPace * 0.92f)
		{
			CloseHeaven();
		}
	}

	private void LightUp()
	{
		heavenLit = true;
		heavenAge = 0f;
		explosions = 8 / OrbsEachTime;
		exploded = (calledFor = (patternCount = 0));
		heavenPace = ((explosions > 2) ? 0.76f : 1f);
		firstExplosion = 1.05f;
		nextPattern = (nextDome = 0f);
		patternTurn = Any(0f, 360f);
		game.storing = false;
		foreach (HeavenOrb item in heaven)
		{
			item.ball.picture = "orb_blue";
			game.fx.Glint(item.ball.pos, 0.8f, Fx.Sky, 5f, 0.3f);
		}
		game.PlaySound("rune", 1f, 0.6f);
		game.PlaySound("gather", 1f, 1.35f);
		game.PlaySound("bell", 0.8f, 1.3f);
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f);
		game.fx.Ring(vector + Vector3.up * 0.08f, Fx.Floor, 0.3f, 3.4f, 0.7f, Fx.Sky, 3f, "brush_ring");
		float num = ExplosionAt(explosions - 1) + 1.65f * heavenPace;
		Fx.Seal seal = game.fx.Rune(vector + Vector3.up * 0.07f, Fx.Floor, 3.2f, num, Fx.Sky);
		seal.fadeIn = 0.6f;
		seal.fadeOut = 0.6f;
		seal.speed = 5f;
		seal.strength = 1.8f;
		game.StepBack(BlastRadius / 1.42f * 2.1f, num);
		game.Smile(num);
		if (!floating)
		{
			CatchInTheAir();
		}
		floatLeft = Mathf.Max(floatLeft, 0.5f);
		holding = true;
		Begin("ReimuHeaven");
	}

	private void CallIntoHer(int count)
	{
		List<HeavenOrb> list = (from o in heaven
			where o.called < 0f
			orderby o.angle
			select o).ToList();
		int num = Mathf.Max(1, list.Count / count);
		for (int num2 = 0; num2 < count && num2 * num < list.Count; num2++)
		{
			list[num2 * num].called = heavenAge;
		}
		list.RemoveAll((HeavenOrb o) => o.called >= 0f);
		if (list.Count > 0)
		{
			float apart = 360f / (float)list.Count;
			float num3 = list.Select((HeavenOrb o, int i) => o.angle - (float)i * apart).Average();
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				list[num4].place = num3 + (float)num4 * apart;
			}
		}
		game.PlaySound("vanish", 0.7f, 0.8f);
	}

	private void PlaceHeavenOrbs(float dt)
	{
		if (heaven.Count == 0)
		{
			return;
		}
		float fullness = Fullness;
		float num = (heavenLit ? Fx.Smooth(heavenAge / 0.45f) : 0f);
		heavenTurn += dt * Mathf.Lerp(95f + 60f * fullness, 330f, num);
		float num2 = (heavenLit ? 1f : Fx.Out(heavenAge / 0.5f));
		float num3 = Mathf.Lerp(1.38f, 2.05f, num) * num2;
		heavenHigh = Mathf.Lerp(heavenHigh, Lift, 1f - Mathf.Exp(-7f * dt));
		float num4 = 1.12f + heavenHigh + 0.18f * num;
		for (int num5 = heaven.Count - 1; num5 >= 0; num5--)
		{
			HeavenOrb heavenOrb = heaven[num5];
			Fx.Orb ball = heavenOrb.ball;
			heavenOrb.angle = Mathf.Lerp(heavenOrb.angle, heavenOrb.place, 1f - Mathf.Exp(-6f * dt));
			float num6 = ((heavenOrb.called < 0f) ? 0f : Mathf.Clamp01((heavenAge - heavenOrb.called) / 0.3f));
			float num7 = (heavenTurn + heavenOrb.angle + 150f * num6 * num6) * (MathF.PI / 180f);
			float num8 = Mathf.Lerp(0.24f, 0.16f, num) * Mathf.Sin(num7 * 2f + heavenAge * 1.8f) * (1f - num6);
			float num9 = num3 * (1f - Fx.In(num6));
			Vector3 vector = new Vector3(Mathf.Cos(num7), 0f, Mathf.Sin(num7));
			_ = ball.pos;
			ball.pos = Position + vector * num9 + Vector3.up * (num4 + num8);
			ball.radius = (0.19f + 0.09f * fullness + 0.05f * num) * (heavenLit ? 1f : Fx.Snap((heavenAge - (float)num5 * 0.03f) / 0.25f)) * (1f + 0.5f * num6 * (1f - num6) - 0.6f * Fx.In(num6));
			ball.aura = Color.Lerp(heavenOrb.own, Fx.Sky, num);
			ball.auraStrength = 1.5f + 3f * fullness + 2.4f * num + 3f * num6;
			ball.brightness = 1f + 0.3f * fullness + 0.55f * num + num6;
			ball.spin = 260f + 640f * num;
			if (num > 0.2f)
			{
				Vector3 vector2 = ball.pos;
				for (int i = 1; i <= 7; i++)
				{
					float num10 = num7 - (float)i * 9f * num * (MathF.PI / 180f);
					Vector3 vector3 = Position + new Vector3(Mathf.Cos(num10), 0f, Mathf.Sin(num10)) * (num3 * (1f - 0.8f * Fx.In(num6))) + Vector3.up * (num4 + Mathf.Lerp(0.24f, 0.16f, num) * Mathf.Sin(num10 * 2f + heavenAge * 1.8f) * (1f - num6));
					Vector3 vector4 = vector2 - vector3;
					if (i > 1)
					{
						game.fx.rays.Add(vector2, vector4.normalized, vector4.magnitude * 2.2f, ball.radius * (0.62f - 0.06f * (float)i), Fx.Sky, num * (1f - (float)i / 8f) * 0.3f);
					}
					vector2 = vector3;
				}
			}
			if (num6 >= 1f)
			{
				ball.dead = true;
				heaven.RemoveAt(num5);
			}
		}
	}

	private void Explode(int n)
	{
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f);
		Vector3 at = vector + Vector3.up * 1.2f;
		float reach = BlastRadius;
		bool last = n == explosions - 1;
		Color c = Color.Lerp(HeavenPink, HeavenViolet, (explosions < 2) ? 0f : ((float)n / ((float)explosions - 1f) * 0.7f));
		recoil = 1f;
		game.fx.Heaven(Chest, vector, reach / 1.42f, reach, c, HeavenShade, heavenPace);
		game.fx.ImpactFrame(Chest, reach, Fx.Vermilion);
		game.ScreenEffect("burst");
		game.PlaySound("sun", 1f, 0.92f - 0.05f * (float)n);
		game.PlaySound("blast", 1f, 0.6f + 0.05f * (float)n);
		game.ShakeScreen(1f);
		int num = 8 / explosions;
		float num2 = ((game.TalentValue("ReimuConcentrate") > 0f) ? 2f : 1f);
		float damage = 1.75f * (float)num * num2 / 8f;
		float points = game.dealt * 0.0625f * (float)num * num2 / 8f;
		for (int i = 0; i < 8; i++)
		{
			int blow = i;
			Schedule(0.25f + ((i < 5) ? (0.05f * (float)i) : ((0.6f + 0.06f * (float)(i - 5)) * heavenPace)), () =>
			{
				if (blow == 5)
				{
					game.ShakeScreen(0.7f);
					game.PlaySound("blast", 0.8f, 0.85f);
				}
				StrikeAround(at, reach, damage, Trick.Skill, "fantasy heaven", c, (last && blow == 7) ? 5f : 0f, points, fromTheMiddle: true);
			});
		}
		float num3 = Any(0f, 360f);
		for (int num4 = 0; num4 < 36; num4++)
		{
			ShootAmulet(num3 + (float)num4 * 10f, 0f, 12.5f, (num4 % 2 == 0) ? 16f : (-16f), (num4 % 2 == 0) ? Fx.Vermilion : Fx.Sky);
		}
		for (int num5 = 0; num5 < 20; num5++)
		{
			ShootAmulet(num3 + (float)num5 * 18f, 26f, 11f, -12f, Fx.Violet);
		}
		for (int num6 = 0; num6 < 12; num6++)
		{
			ShootAmulet(num3 + (float)num6 * 30f, 52f, 10f, 12f, Fx.Rose);
		}
	}

	private void ShootPattern(float dt)
	{
		nextPattern -= dt;
		nextDome -= dt;
		while (nextPattern <= 0f)
		{
			nextPattern += 0.125f;
			patternTurn += 13f;
			for (int i = 0; i < 6; i++)
			{
				ShootAmulet(patternTurn + (float)i * 60f, 0f, 8.5f, 20f, Fx.Vermilion);
				ShootAmulet(0f - patternTurn + (float)i * 60f + 30f, 0f, 8.5f, -20f, Fx.Sky);
			}
			if (++patternCount % 4 == 0)
			{
				game.PlaySound("paper", 0.45f, Any(0.72f, 0.82f));
			}
		}
		while (nextDome <= 0f)
		{
			nextDome += 0.3f;
			bool flag = patternCount % 2 == 0;
			for (int j = 0; j < 10; j++)
			{
				ShootAmulet(patternTurn * 0.5f + (float)j * 36f, flag ? 48f : 22f, 9f, flag ? (-14f) : 14f, flag ? Fx.Rose : Fx.Violet);
			}
		}
	}

	private void ShootAmulet(float turn, float up, float speed, float curve, Color c)
	{
		amuletOfHeaven = amuletOfHeaven ?? new Blow
		{
			id = "heaven amulet",
			kind = Trick.Skill,
			damage = 0.15f,
			stagger = 0.1f,
			quiet = true,
			silent = true,
			unpaid = true
		};
		Vector3 vector = Quaternion.Euler(0f - up, turn, 0f) * Vector3.forward;
		Shot shot = game.amulets.Throw(Chest + vector * 0.8f, vector, 0f, speed, amuletOfHeaven, null);
		if (shot != null)
		{
			shot.pattern = true;
			shot.curve = curve;
			shot.color = c;
			shot.reach = Mathf.Min(17f, BlastRadius * 1.35f);
			if (up <= 0f)
			{
				shot.level = Position.y + 1.05f;
			}
		}
	}

	public void CloseHeaven()
	{
		bool inHeaven = InHeaven;
		ClearHeaven();
		if (inHeaven)
		{
			End(0.5f);
		}
	}

	private void ClearHeaven()
	{
		foreach (HeavenOrb item in heaven)
		{
			item.ball.dead = true;
		}
		heaven.Clear();
		HeavenIsOpen = (heavenLit = (holding = false));
		recoil = 0f;
		game.storing = false;
	}

	public static float StrengthOfTheOrb(int seals, float gathering, float kishin, float swelling)
	{
		return (1f + (gathering + kishin) * (float)seals) * (1f + swelling);
	}

	private void PrepareOrb()
	{
		orbHeld = 0f;
		orbSwellings = 0;
		orbReleased = false;
		orbRaisedAt = Position;
		orbOnPalm?.End(0.1f);
		orbOnPalm = null;
		game.HoldGreatOrb(held: false);
	}

	private void OpenRuneOnPalm(Fx.Orb orb)
	{
		if (IsKishin || !borrowed)
		{
			bool kishin = IsKishin;
			Fx.Seal seal = (orbOnPalm = game.fx.Rune(rig.LeftPalmNow(out var _), Fx.Floor, 0.1f, 0f, kishin ? Fx.Violet : Fx.Vermilion));
			seal.second = Fx.Vermilion;
			seal.speed = 4f;
			seal.fadeIn = 0.25f;
			seal.tick = (Fx.Seal s) =>
			{
				float num = Fx.Smooth(orb.age / 1.45f);
				s.pos = rig.LeftPalmNow(out var _) + Vector3.up * 0.2f;
				s.radius = (kishin ? 1.15f : 0.85f) * (0.35f + 0.65f * num) * (1f + 0.55f * Swelling);
				s.strength = 1.9f + 1.1f * Swelling + 0.1f * (float)orbSeals;
			};
		}
	}

	private bool HoldTheOrb(Move m, float dt)
	{
		holdsOrb = false;
		if (orbReleased || orbSent || grownOrb == null || (time < 1.8f && orbHeld <= 0f) || !m.title.StartsWith("ReimuGreatOrb"))
		{
			return false;
		}
		bool flag = orbHeld >= 3f;
		if (((game.TalentValue("ReimuSwellingOrb") <= 0f) | flag) || holdsUltimate == null || !holdsUltimate())
		{
			orbReleased = true;
			if (orbHeld > 0f)
			{
				time = (travelTime = 1.8f);
				overlay.Play(clip, time, 0.12f);
				game.HoldGreatOrb(held: false);
				game.ScreenEffect("great throw");
			}
			return false;
		}
		if (orbHeld <= 0f)
		{
			game.HoldGreatOrb(held: true);
			game.ScreenEffect("great hold");
		}
		holdsOrb = true;
		orbHeld += dt;
		time = (travelTime = 1.8f - 0.275f * (1f - Mathf.Cos(orbHeld / 1.5f * MathF.PI * 2f)));
		int num = (int)(Swelling * 3f + 0.001f);
		if (num > orbSwellings)
		{
			orbSwellings = num;
			ShowSwelling(num);
		}
		return true;
	}

	private void ShowSwelling(int step)
	{
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f) + Vector3.up * 0.06f;
		Vector3 vector2 = rig.LeftPalmNow(out var _);
		Color c = ((step == 3) ? Fx.Gold : Fx.Violet);
		game.PlaySound("bell", 0.75f, 0.9f + 0.16f * (float)step);
		game.PlaySound("rune", 0.8f, 0.7f + 0.1f * (float)step);
		game.ShakeScreen(0.25f + 0.2f * (float)step);
		game.fx.Ring(vector, Fx.Floor, 0.5f, 2.6f + 1.2f * (float)step, 0.6f, c, 3f, "brush_ring");
		game.fx.Ring(vector2 + Vector3.up * 0.25f, Fx.Floor, 0.4f, 1.6f + 0.5f * (float)step, 0.45f, c, 3f, "brush_ring");
		game.fx.Glint(vector2, 0.9f + 0.35f * (float)step, Fx.Paper, 5f, 0.3f);
		game.fx.Petals(vector, 8 + 5 * step, 1.2f, 4f);
	}

	private void SwallowSeals(Vector3 centre)
	{
		if (!IsKishin)
		{
			return;
		}
		everybody.Clear();
		game.FindAll(centre, GreatBlast, everybody);
		foreach (object item in everybody)
		{
			seals.Spend(item);
		}
	}

	public static List<Move> Book()
	{
		Director director = new Director();
		director.DefineMoves();
		return new List<Move>(director.moves.Values);
	}

	private Director()
	{
	}

	// ---- MOVE LIST: every move is set up from here ----
	private void DefineMoves()
	{
		BasicAttack(aloft: false);
		BasicAttack(aloft: true);
		DashAttack(aloft: false);
		DashAttack(aloft: true);
		JumpAttack();
		Charges();
		Retreats();
		Grapple(aloft: false);
		Grapple(aloft: true);
		Float();
		Ultimates(aloft: false);
		Ultimates(aloft: true);
		Heaven();
	}

	// ---- Lands one hit ----
	private Move Strike(bool aloft, string title, string clip, string host, float hostLength, float from, float to, Trick kind, float act, float open)
	{
		Move move = (aloft ? Add(title + "Air", clip, null, 0f, from, to, kind, act, open) : Add(title, clip, host, hostLength, from, to, kind, act, open));
		move.floats = aloft;
		return move;
	}

	private static Hit At(bool aloft, Hit hit)
	{
		if (aloft)
		{
			hit.offset.y += 0.198f;
			hit.radius += 0.2f;
		}
		return hit;
	}

	// ---- Basic attack strings ----
	private void BasicAttack(bool aloft)
	{
		string text = (aloft ? "Combo_Air" : "Combo");
		Move move = Strike(aloft, "ReimuCombo1", text, "WandCombo1", 1.07f, 0f, 0.53f, Trick.Combo, 0.5f, 0.62f);
		move.reach = 1.15f;
		move.reachedAt = 0.45f;
		move.hits.Add(At(aloft, new Hit(0.4f, With.LeftHand, 1.2f, 1.45f, 1.15f, Trick.Combo, 0f, 0.9f)
		{
			sound = "punch"
		}));
		Move move2 = Strike(aloft, "ReimuCombo2", text, "WandCombo2", 1.2f, 0.66f, 1.17f, Trick.Combo, 0.44f, 0.58f);
		move2.reach = 1.04f;
		move2.reachedAt = 1.1f;
		move2.hits.Add(At(aloft, new Hit(0.98f, With.Gohei, 1.45f, 1.9f, 1.15f, Trick.Combo, 0.55f, 1.05f)
		{
			sound = "swish1"
		}));
		Move move3 = Strike(aloft, "ReimuCombo3", text, "combo_04_2", 1.17f, 1.2f, 1.71f, Trick.Combo, 0.42f, 0.56f);
		move3.reach = 1.03f;
		move3.reachedAt = 1.63f;
		move3.hits.Add(At(aloft, new Hit(1.51f, With.Gohei, 1.7f, 2.1f, 1.15f, Trick.Combo, 0.75f, 1.2f)
		{
			sound = "swish2"
		}));
		Move move4 = Strike(aloft, "ReimuCombo4", text, "combo_02_4", 1.37f, 1.76f, 2.84f, Trick.Combo, 1.05f, 1.12f);
		move4.reach = 1.75f;
		move4.reachedAt = 2.24f;
		move4.cues.Add(new Cue(2.1f, ThrowGohei));
		Move move5 = Strike(aloft, "ReimuCombo5", text, "attack_02", 2.53f, 2.88f, 5.05f, Trick.Combo, 1.16f, 1.28f);
		move5.rest = 0.55f;
		move5.reach = 1.72f;
		move5.reachedAt = 3.5f;
		Hit hit = At(aloft, new Hit(3.4f, With.BothHands, 2.7f, 2f, 1.35f, Trick.Combo, 0f, 1.8f)
		{
			sound = "shove",
			shake = 0.9f,
			struck = Shoved
		});
		hit.blow.shove = (object who) => PushOfThePalms(seals.On(who));
		move5.hits.Add(hit);
		move5.cues.Add(new Cue(3.22f, () =>
		{
			game.AfterImage(0.2f, 0.05f);
		}));
		move5.cues.Add(new Cue(3.32f, PrepareShove));
		move5.cues.Add(new Cue(3.4f, ShowShove));
	}

	// ---- Dash attack ----
	private void DashAttack(bool aloft)
	{
		Move move = Strike(aloft, "ReimuDash", aloft ? "Dash_Air" : "Dash_Palm", "attack_02", 2.53f, 0f, 1.75f, Trick.Dash, 0.92f, 1.06f);
		move.rest = 0.55f;
		move.reach = 2.46f;
		move.reachedAt = 0.6f;
		move.hits.Add(At(aloft, new Hit(0.285f, With.LeftHand, 0.8f, 1.6f, 1.2f, Trick.Dash, 0f, 1.1f)
		{
			sound = "punch"
		}));
		move.cues.Add(new Cue(0.04f, () =>
		{
			game.AfterImage(0.3f, 0.05f);
			game.PlaySound("vanish", 0.35f, 1.2f);
		}));
		move.cues.Add(new Cue(0.285f, PlacePalmOrb));
	}

	// ---- Jump attack ----
	private void JumpAttack()
	{
		Move move = Add("ReimuAir", "Jump_Dropkick", "atk_5", 4.67f, 0f, 1.7f, Trick.Air, 3.2f, 3.4f);
		move.rest = 0.55f;
		move.airborne = true;
		move.reach = 1.75f;
		move.reachedAt = 0.62f;
		move.hits.Add(new Hit(0.505f, With.Feet, 2.6f, 2.5f, 0.85f, Trick.Air, 0f, 1.7f)
		{
			sound = "slam",
			shake = 1f
		}.Push(1f, outwards: true));
		move.cues.Add(new Cue(0.33f, () =>
		{
			game.PlaySound("kickair", 0.8f);
			game.AfterImage(0.18f, 0.04f);
		}));
		move.cues.Add(new Cue(0.51f, ShowSlam));
	}

	// ---- Charge attacks ----
	private void Charges()
	{
		for (int i = 1; i <= 2; i++)
		{
			int now = i;
			Move move = Add("ReimuCharge" + i, "Charge_" + i, (i == 1) ? "stinger_01" : "RollForwardFencing", (i == 1) ? 1.5f : 1.67f, 0f, (i == 1) ? 1.42f : 1.66f, Trick.Holding, 0.09f, (i == 1) ? 0.46f : 0.7f);
			move.rest = 0.55f;
			move.cues.Add(new Cue((i == 1) ? 0.34f : 0.58f, () =>
			{
				StartVolley(now);
			})
			{
				always = true
			});
			Move move2 = Add("ReimuCharge" + i + "Air", "Float_Charge", null, 0f, 0f, 1.15f, Trick.Holding, 0f, 0f);
			move2.floats = true;
			move2.cues.Add(new Cue(0.32f, () =>
			{
				StartVolley(now);
			})
			{
				always = true
			});
		}
	}

	// ---- Retreat shots ----
	private void Retreats()
	{
		Move move = Add("ReimuRetreat", "Retreat_Barrier", "atk_5", 4.67f, 0f, 1.9f, Trick.Combo, 1.1f, 1.4f);
		move.rest = 0.55f;
		move.cues.Add(new Cue(0.05f, () =>
		{
			LeapBack(1f);
		}));
		move.cues.Add(new Cue(0.77f, PlaceBarrier));
		Move move2 = Add("ReimuPowerRetreat", "Retreat_Orbs", "atk_5", 4.67f, 0f, 2.05f, Trick.Combo, 1.15f, 1.38f);
		move2.rest = 0.55f;
		move2.cues.Add(new Cue(0.05f, () =>
		{
			LeapBack(1.5f);
		}));
		move2.cues.Add(new Cue(0.6f, () =>
		{
			GatherAtPalm(0.22f);
		}));
		move2.cues.Add(new Cue(0.82f, SendOrbs));
	}

	// ---- Grab ----
	private void Grapple(bool aloft)
	{
		Move move = Strike(aloft, "ReimuGrap", aloft ? "Grapple_Air" : "Grapple", "atk_2", 2.67f, 0f, 1.78f, Trick.Grap, 1.06f, 1.16f);
		move.rest = 0.55f;
		move.reach = 3.04f;
		move.reachedAt = 0.87f;
		move.hits.Add(At(aloft, new Hit(0.54f, With.LeftHand, 1f, 1.9f, 1f, Trick.Grap, 0f, 1.1f)
		{
			sound = "slap",
			struck = SlapSeal
		}));
		move.hits.Add(At(aloft, new Hit(1f, With.BothHands, 2.2f, 2.1f, 1.2f, Trick.Grap, 0f, 1.6f)
		{
			sound = "shove",
			shake = 0.8f
		}.Push(0.5f)));
		move.cues.Add(new Cue(0.3f, () =>
		{
			game.AfterImage(0.35f, 0.05f);
			game.ScreenEffect("focus");
		}));
		move.cues.Add(new Cue(0.71f, WakeSeal));
		move.cues.Add(new Cue(1f, LightTheTag)
		{
			always = true
		});
	}

	// ---- Special: Barrier Flight ----
	private void Float()
	{
		Move move = Add("ReimuFloat", "Float_Rise", "SuperNova", 2.67f, 0f, 1.4f, Trick.Special, 0.46f, 0.56f);
		move.floats = true;
		move.cues.Add(new Cue(0.02f, ShowRising));
		move.cues.Add(new Cue(0.33f, SendBarriers)
		{
			always = true
		});
		move.cues.Add(new Cue(0.34f, StartFloating)
		{
			always = true
		});
		Move move2 = Add("ReimuFloatAgain", "Float_Shove", null, 0f, 0f, 1.2f, Trick.Special, 0f, 0f);
		move2.floats = true;
		move2.joins = 0.1f;
		move2.cues.Add(new Cue(0.29f, SendBarriers)
		{
			always = true
		});
		Move move3 = Add("ReimuNeedles", "Float_Needles", "stinger_01", 1.5f, 0.02f, 1.22f, Trick.Air, 0.54f, 0.6f);
		move3.floats = true;
		move3.joins = 0.11f;
		move3.cues.Add(new Cue(0.1f, () =>
		{
			GatherAtPalm(0.14f);
		}));
		move3.cues.Add(new Cue(0.25f, ThrowNeedles));
		move3.cues.Add(new Cue(0.34f, () =>
		{
			GatherAtPalm(0.1f);
		}));
		move3.cues.Add(new Cue(0.455f, ThrowNeedles));
	}

	// ---- T: the ultimates ----
	private void Ultimates(bool aloft)
	{
		Move move = Strike(aloft, "ReimuGreatOrb", aloft ? "T_Orb_Air" : "T_Orb", "atk_5", 4.67f, 0f, 3.86f, Trick.Skill, 2.95f, 3.15f);
		move.rest = 0.55f;
		move.cues.Add(new Cue(0f, () =>
		{
			game.ScreenEffect("look up");
		}));
		move.cues.Add(new Cue(0.72f, GatherGreatOrb));
		move.cues.Add(new Cue(2.26f, SendGreatOrb));
		Move move2 = Strike(aloft, "ReimuEightOrbs", aloft ? "T_Orbs_Air" : "T_Orbs", "SuperNova", 2.67f, 0f, 2.1f, Trick.Skill, 1.3f, 1.48f);
		move2.rest = 0.55f;
		move2.cues.Add(new Cue(0f, () =>
		{
			game.ScreenEffect("gather");
		}));
		move2.cues.Add(new Cue(0.1f, ShowSealAtHerFeet));
		move2.cues.Add(new Cue(0.84f, CallHeavenOrbs));
	}

	// ---- Ultimate: Fantasy Heaven ----
	private void Heaven()
	{
		Move move = Add("ReimuHeaven", "T_Heaven", null, 0f, 0f, 3.96f, Trick.Skill, 0f, 0f);
		move.floats = true;
		move.joins = 0.26f;
		move.holdFrom = 1f;
		move.holdTo = 3.4f;
	}

	private Move Add(string title, string clip, string host, float hostLength, float from, float to, Trick kind, float act, float open)
	{
		Move move = new Move
		{
			title = title,
			clip = clip,
			gameAnimation = host,
			gameAnimationLength = hostLength,
			from = from,
			to = to,
			kind = kind,
			activeUntil = act,
			cancelFrom = open
		};
		moves[title] = move;
		return move;
	}

	private void ForgetEvasions()
	{
		if (evasions > 0)
		{
			evasions = 0;
			game.StopQuickening();
		}
	}

	public float PaceWithNature(float pace)
	{
		return Hasten(pace, evasions);
	}

	public static float Hasten(float pace, int evasions)
	{
		return Mathf.Min(20f, pace * (1.4f + 0.05f * (float)evasions));
	}

	private void UpdateHalo()
	{
		if (untouchable && !TimeStands && !(Time.time < nextHaloShot))
		{
			nextHaloShot = Time.time + 0.22f / Quickness;
			object targetKey = game.TargetKey;
			Vector3 vector = ((targetKey != null && game.CentreOf(targetKey, out var centre)) ? centre : (Chest + facing * 12f));
			Vector3 vector2 = vector - Chest;
			vector2.y = 0f;
			Quaternion quaternion = Quaternion.LookRotation((vector2.sqrMagnitude > 0.01f) ? vector2 : facing);
			float f = HaloSpots[haloSpot++ % HaloSpots.Length] * (MathF.PI / 180f);
			Vector3 place = Vector3.up * Lift + quaternion * new Vector3(Mathf.Sin(f) * 1.25f, 1.4f + Mathf.Cos(f) * 0.95f, -0.35f);
			Shoot(Position + place, vector, targetKey, 0, 0.5f, 1f, 240f, Fx.Violet, 0.95f).tick = (Fx.Seal s) =>
			{
				s.pos = Position + place;
			};
		}
	}

	public void AnswerEvasion(object attacker)
	{
		evasions++;
		float num = game.TalentValue("ReimuQuickeningEvasion");
		if (num > 0f)
		{
			game.Quicken(num);
		}
		float num2 = Mathf.Max(Time.time, nextReply);
		nextReply = num2 + 0.09f;
		Schedule(num2 - Time.time, () =>
		{
			Reply(attacker);
		});
	}

	private void SwerveAside()
	{
		float num = Mathf.Max(Time.time, nextSwerve);
		if (num - Time.time < 0.39999998f)
		{
			nextSwerve = num + 0.16f;
			Schedule(num - Time.time, Swerve);
		}
	}

	private void Swerve()
	{
		if (floating && !Casting && (current == null || current.kind != Trick.Grap))
		{
			swerveSide = 1 - swerveSide;
			if (swerveSide == 0)
			{
				swerveKind = 1 - swerveKind;
			}
			overlay.AddSwerve(pack[Swerves[swerveSide, swerveKind]]);
		}
	}

	private void Reply(object attacker)
	{
		object obj = ((attacker != null && game.CentreOf(attacker, out var _)) ? attacker : game.TargetKey);
		if (obj != null && game.CentreOf(obj, out var centre2))
		{
			Shoot(SpotForSeal((centre2 - Chest).normalized), centre2, obj, 2, 0.5f, 1f, 240f, Fx.Violet, 0.36f);
		}
	}

	private void PointAt(Vector3 at, object whom)
	{
		firedAt = at;
		firedAtWhom = whom;
		firedLast = Time.time;
		kick = 1f;
	}

	private void UpdatePointing(float dt)
	{
		kick *= Mathf.Exp(-13f * dt);
		bool flag = aims && current == null && !charging && !landing;
		Vector3 vector = Vector3.zero;
		if (flag)
		{
			vector = WayToPoint(out var inReach);
			flag = inReach;
		}
		if (flag != points)
		{
			points = flag;
			if (points)
			{
				overlay.pointWay = vector;
				overlay.Arms(pack["Barrage_Point"], 0f, 0.2f);
			}
			else
			{
				overlay.ArmsDown((current != null || charging) ? 0.12f : 0.5f);
			}
		}
		if (points)
		{
			overlay.armTime += dt;
			overlay.pointWay = Vector3.Slerp(overlay.pointWay, vector, 1f - Mathf.Exp(-16f * dt)).normalized;
		}
		overlay.pointKick = kick * 3.2f;
	}

	private Vector3 WayToPoint(out bool inReach)
	{
		Vector3 centre;
		if (Time.time - firedLast > 0.8f)
		{
			centre = ((aimAhead != null) ? aimAhead() : (Chest + facing * 12f));
		}
		else if (firedAtWhom == null || !game.CentreOf(firedAtWhom, out centre))
		{
			centre = firedAt;
		}
		Vector3 forward = rig.root.forward;
		forward.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation((forward.sqrMagnitude > 0.01f) ? forward : facing);
		Vector3 vector = Quaternion.Inverse(quaternion) * (centre - rig.LeftShoulderNow()).normalized;
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float value = Mathf.Asin(Mathf.Clamp(vector.y, -1f, 1f)) * 57.29578f;
		float num2 = 34f + (points ? 10f : 0f);
		inReach = num < 42f + num2 && num > -98f - num2;
		num = Mathf.Clamp(num, -98f, 42f);
		value = Mathf.Clamp(value, -62f, 62f);
		return quaternion * Quaternion.Euler(0f - value, num, 0f) * Vector3.forward;
	}

	public static float PushOfThePalms(int seals)
	{
		return 3f + 0.6f * (float)seals;
	}

	public static float ReachOfABarrier(int seals)
	{
		return 3.5f + 0.25f * (float)seals;
	}

	public static float ThrownTo(int seals)
	{
		return ReachOfABarrier(seals) + 1f + 0.4f * (float)seals;
	}

	private static float BarrierSeconds(float reach)
	{
		return 0.34f + 0.05f * (reach - 3.5f);
	}

	private static float Along(float age, float reach)
	{
		return 1f - Mathf.Pow(1f - Mathf.Clamp01(age / BarrierSeconds(reach)), 1.35f);
	}

	private static float WallAt(Wall w, float age)
	{
		return Mathf.Lerp(0.7f, w.reach, Along(age, w.reach));
	}

	private void SendBarriers()
	{
		Outburst outburst = new Outburst
		{
			centre = Position
		};
		float num = 3.5f;
		for (int i = 0; i < 5; i++)
		{
			Wall wall = new Wall
			{
				way = Quaternion.AngleAxis(72f * (float)i, Vector3.up) * facing,
				reach = 3.5f
			};
			outburst.walls[i] = wall;
		}
		everybody.Clear();
		game.FindAll(Chest, ReachOfABarrier(10) + 1f, everybody);
		foreach (object item in everybody)
		{
			float num2 = ReachOfABarrier(seals.On(item));
			if (GapTo(outburst.centre, item, out var way) <= num2)
			{
				Wall wall2 = Nearest(outburst, way);
				wall2.reach = Mathf.Max(wall2.reach, num2);
				num = Mathf.Max(num, num2);
			}
		}
		Wall[] walls = outburst.walls;
		foreach (Wall w in walls)
		{
			Raise(outburst.centre, w);
		}
		waves.Add(outburst);
		ShowOutburst(num);
	}

	private float GapTo(Vector3 from, object who, out Vector3 way)
	{
		if (!game.CentreOf(who, out var centre))
		{
			way = facing;
			return float.MaxValue;
		}
		way = centre - from;
		way.y = 0f;
		float magnitude = way.magnitude;
		way = ((magnitude > 0.05f) ? (way / magnitude) : facing);
		return Mathf.Max(0f, magnitude - game.RadiusOf(who));
	}

	private static Wall Nearest(Outburst wave, Vector3 way)
	{
		Wall wall = wave.walls[0];
		Wall[] walls = wave.walls;
		foreach (Wall wall2 in walls)
		{
			if (Vector3.Dot(wall2.way, way) > Vector3.Dot(wall.way, way))
			{
				wall = wall2;
			}
		}
		return wall;
	}

	private void UpdateWaves(float dt)
	{
		for (int num = waves.Count - 1; num >= 0; num--)
		{
			Outburst outburst = waves[num];
			outburst.age += dt;
			Push(outburst);
			bool flag = true;
			Wall[] walls = outburst.walls;
			foreach (Wall wall in walls)
			{
				flag &= outburst.age > BarrierSeconds(wall.reach);
			}
			if (flag)
			{
				waves.RemoveAt(num);
			}
		}
	}

	private void Push(Outburst wave)
	{
		everybody.Clear();
		game.FindAll(wave.centre + Vector3.up, ReachOfABarrier(10) + 1f, everybody);
		for (int i = 0; i < everybody.Count; i++)
		{
			object obj = everybody[i];
			wave.others.Add(obj);
			float num = GapTo(wave.centre, obj, out var way);
			Wall w = Nearest(wave, way);
			if (num <= WallAt(w, wave.age) && wave.struck.Add(obj))
			{
				Catch(wave, w, obj, way, num);
			}
		}
		float radius = Mathf.Lerp(0.7f, 3.5f, Along(wave.age, 3.5f));
		game.Strike(wave.centre + Vector3.up, radius, OfABarrier((object _) => 2f), wave.others);
	}

	private static Blow OfABarrier(Func<object, float> push)
	{
		return new Blow
		{
			id = "barrier",
			kind = Trick.Special,
			damage = 4f,
			stagger = 2f,
			hitStop = 0.05f,
			hitStopSpeed = 0.05f,
			effectSize = 1.3f,
			color = Fx.Violet,
			blunt = true,
			shove = push,
			outwards = true
		};
	}

	private void Catch(Outburst wave, Wall w, object who, Vector3 way, float gap)
	{
		int num = seals.Spend(who);
		float far = Mathf.Max(1.5f, ThrownTo(num) - gap);
		game.CentreOf(who, out var centre);
		game.ApplyBlow(who, centre - way * (game.RadiusOf(who) * 0.8f), OfABarrier((object _) => far));
		if (w.seen != null && !w.seen.dead && Time.time - w.lastRipple > 0.08f)
		{
			w.lastRipple = Time.time;
			w.seen.struck = w.seen.age;
			game.fx.Ring(centre, Quaternion.LookRotation(way), 0.1f, 1.5f, 0.34f, Fx.Violet, 2.6f);
			game.fx.Scraps(centre, 3, 4f, 0.7f);
		}
		if (!game.CanBePushed(who))
		{
			PayWithTheShield(who, centre, num);
		}
		else if (num > 0)
		{
			FlyAlong(who, way, num);
		}
	}

	private void PayWithTheShield(object who, Vector3 at, int seals)
	{
		game.WearShield(who, 2.4f + 0.4f * (float)seals);
		game.fx.Ring(at, game.fx.cameraRotation, 0.3f, 1.7f, 0.4f, Fx.Gold, 3f, "brush_ring");
		game.fx.Burst(at, 18, 8f, Fx.Gold, 0.45f);
	}

	private void FlyAlong(object who, Vector3 way, int seals)
	{
		if (!game.CentreOf(who, out var centre))
		{
			return;
		}
		Fx.Seal seal = game.fx.Rune(centre, Quaternion.LookRotation(way), 1.05f + 0.09f * (float)seals, 0.75f + 0.04f * (float)seals, Fx.Vermilion);
		seal.speed = 7f;
		seal.strength = 2f + 0.12f * (float)seals;
		seal.fadeOut = 0.45f;
		seal.tick = (Fx.Seal s) =>
		{
			if (game.CentreOf(who, out var centre2))
			{
				s.pos = centre2 - way * 0.35f;
			}
		};
		game.fx.Glint(centre, 1.4f, Fx.Paper, 5f, 0.28f);
	}

	private void Raise(Vector3 centre, Wall w)
	{
		Vector3 ground = game.GroundBelow(centre + Vector3.up * 0.4f);
		float seconds = BarrierSeconds(w.reach);
		float full = Mathf.Clamp(0.46f * w.reach, 1.6f, 2.5f);
		Quaternion rot = Quaternion.LookRotation(w.way);
		w.seen = game.fx.Barrier(centre + w.way * 0.7f + Vector3.up, rot, 0.6f, seconds + 0.1f);
		w.seen.fade = 0.1f;
		bool burst = false;
		w.seen.tick = (Fx.Border b) =>
		{
			float t = Along(b.age, w.reach);
			float num = WallAt(w, b.age);
			b.size = Mathf.Lerp(0.55f, full, t);
			b.pos = new Vector3(centre.x, ground.y, centre.z) + w.way * num + Vector3.up * (b.size * 0.96f + 0.04f);
			b.alpha = Fx.Smooth(((b.pos - game.fx.cameraPosition).magnitude - 1.8f) / 2.6f);
			if (Any(0f, 1f) < 0.5f)
			{
				Vector3 p = b.pos + rot * Vector3.right * (Any(-1f, 1f) * b.size) - Vector3.up * (b.size * 0.9f);
				game.fx.motes.Add(p, w.way * Any(2f, 5f) + Vector3.up * Any(0.5f, 2f), Any(0.25f, 0.5f), 0.026f, (Any(0f, 1f) < 0.5f) ? Fx.Violet : Fx.Vermilion, 5f, 2f, 2f);
			}
			if (!burst && b.age >= seconds)
			{
				burst = true;
				if (!(b.alpha < 0.8f))
				{
					game.fx.Scraps(b.pos, 5, 5f, 0.8f);
					game.fx.Ring(b.pos, rot, b.size * 0.6f, b.size * 1.5f, 0.26f, Fx.Vermilion, 2f, "brush_ring");
				}
			}
		};
	}

	private void ShowOutburst(float farthest)
	{
		Vector3 pos = game.GroundBelow(Position + Vector3.up * 0.4f) + Vector3.up * 0.05f;
		Vector3 vector = Position + Vector3.up * 1.3f;
		float num = BarrierSeconds(farthest);
		game.PlaySound("barrier", 1f, 0.92f);
		game.PlaySound("shove", 1f, 0.9f);
		game.ShakeScreen(0.95f);
		game.ScreenEffect("push");
		game.fx.Shell(vector, 0.9f, 2.1f, 0.26f, Fx.Violet, 0.8f);
		game.fx.Ring(pos, Fx.Floor, 0.4f, farthest + 0.6f, num + 0.12f, Fx.Vermilion, 3.2f, "brush_ring");
		game.fx.Ring(pos, Fx.Floor, 0.2f, farthest * 0.8f, num + 0.2f, Fx.Violet, 2.4f);
		Fx.Seal seal = game.fx.Rune(pos, Fx.Floor, 2.3f, 0.8f, Fx.Violet);
		seal.speed = 8f;
		seal.strength = 2.2f;
		seal.fadeOut = 0.5f;
		game.fx.Petals(vector, 26, 0.6f, 7f);
		if (farthest > 3.5f)
		{
			game.PlaySound("rune", 0.9f, 0.9f);
		}
	}

	private static float Any(float a, float b)
	{
		return UnityEngine.Random.Range(a, b);
	}

	private void ThrowGohei()
	{
		if (gohei == null)
		{
			return;
		}
		thrown = true;
		thrownAge = 0f;
		spinHits = 0;
		spinTurn = 0f;
		thrownFrom = gohei.Grip;
		spinTarget = game.TargetKey;
		float num = game.RoomTowards(Chest, facing, 3.6f);
		spinCentre = Position + facing * num + Vector3.up * 1.15f;
		if (spinTarget != null && game.CentreOf(spinTarget, out var centre) && (centre - Position).magnitude < 8f)
		{
			spinCentre = centre;
		}
		else
		{
			spinTarget = null;
		}
		game.PlaySound("spin", 0.9f);
		AnswerWithBarrage(closeBy: true);
		LaceWithNeedles();
		game.AfterImage(0.14f, 0.04f);
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			game.fx.Quad((n == 2) ? "glow" : "brush_ring", spinCentre, Fx.Floor, 0f, 0.68f, (Fx.Piece p, float k) =>
			{
				float num2 = Fx.Out((k - 0.16f) / 0.16f) * (1f - Fx.Smooth((k - 0.74f) / 0.2f));
				float num3 = ((n == 0) ? 2.3f : ((n == 1) ? 1.518f : 2.875f));
				p.tr.position = spinCentre + Vector3.up * (0.05f * Mathf.Sin(p.age * 30f + (float)n));
				p.tr.rotation = Quaternion.Euler(90f + 7f * Mathf.Sin(p.age * 17f), 0f, 0f) * Quaternion.AngleAxis(p.age * ((n == 1) ? 1900f : (-1500f)), Vector3.forward);
				p.tr.localScale = Vector3.one * (num3 * num2);
				game.fx.Paint(p.mr, (n == 1) ? Fx.Paper : Fx.Vermilion, (n == 0) ? 3.4f : ((n == 1) ? 2.2f : 0.8f), num2);
			}, add: true, (n == 2) ? 2 : 6);
		}
	}

	private void UpdateGohei(float dt)
	{
		if (!thrown)
		{
			return;
		}
		thrownAge += dt;
		float num = thrownAge / 0.68f;
		if (spinTarget != null && game.CentreOf(spinTarget, out var centre))
		{
			spinCentre = centre;
		}
		spinTurn += dt * 360f * 7.5f;
		int num2 = ((!(num < 0.25f)) ? Mathf.Min(6, 1 + (int)((num - 0.25f) / 0.47000003f * 6f)) : 0);
		while (spinHits < num2)
		{
			spinHits++;
			spinStruck.Clear();
			Blow blow = new Blow
			{
				id = "spin",
				kind = Trick.Combo,
				damage = 0.58f,
				stagger = 0.5f,
				energy = 0.5f,
				hitStop = 0.02f,
				effectSize = 0.8f,
				melee = true,
				cutDirection = Quaternion.AngleAxis(spinTurn, Vector3.up) * Vector3.right
			};
			if (game.Strike(spinCentre, 2.3f, blow, spinStruck) > 0)
			{
				Landed();
			}
			float f = Any(0f, 6.28f);
			Vector3 vector = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			game.fx.scraps.Add(spinCentre + vector * 1.2f, vector * 3f + Vector3.up * 1.5f, 0.7f, 0.04f, Fx.Paper, 1f, 3f, 2f);
			game.fx.motes.Add(spinCentre + vector * 2.3f * 0.8f, new Vector3(0f - vector.z, 0.1f, vector.x) * 7f, 0.3f, 0.05f, Fx.Vermilion, 5f, 0f, 2f);
		}
		if (num >= 1f)
		{
			thrown = false;
			if (gohei != null && current != null && current.armed)
			{
				game.fx.Glint(gohei.Grip, 0.4f, Fx.Paper, 3f, 0.16f);
				game.PlaySound("catch", 0.5f);
			}
		}
	}

	public void LateUpdate(float dt)
	{
		PlaceHeldAmulet();
		PlaceHeavenOrbs(dt);
		if (gohei == null)
		{
			return;
		}
		bool flag = rig.GoheiNow(out var grip, out var dir, out var side);
		gohei.Show(shown: true);
		if (thrown)
		{
			float num = Mathf.Clamp01(thrownAge / 0.68f);
			float t;
			if (num < 0.26f)
			{
				t = Fx.Smooth(num / 0.26f);
			}
			else
			{
				t = ((num > 0.7f) ? (1f - Fx.Smooth((num - 0.7f) / 0.3f)) : 1f);
			}
			Vector3 vector = Vector3.Lerp(((num < 0.5f) ? thrownFrom : grip) + dir * 0.17f, spinCentre, t) + Vector3.up * (0.05f * Mathf.Sin(num * MathF.PI));
			Vector3 normalized = (Quaternion.AngleAxis(spinTurn, Vector3.up) * Vector3.forward + Vector3.up * (0.1f * Mathf.Sin(spinTurn * (MathF.PI / 180f)))).normalized;
			float t2 = Fx.Smooth((num - 0.88f) / 0.12f);
			Vector3 vector2 = Vector3.Lerp(normalized, dir, t2);
			gohei.Place(vector - vector2 * 0.17f, (vector2.sqrMagnitude > 0.01f) ? vector2 : dir, Vector3.up, rig.scale * Mathf.Lerp(1.35f, 1f, t2));
		}
		else if (flag)
		{
			gohei.Place(grip, dir, side, rig.scale);
		}
		gohei.Update(dt);
	}

	private void PrepareShove()
	{
		shoveTarget = game.TargetKey;
		shoveSeals = seals.On(shoveTarget);
	}

	private void ShowShove()
	{
		Vector3 vector = Position + facing * 1f + Vector3.up * (1.2f + BlowLift);
		game.fx.Thud(vector, facing, 1.7f, Fx.Vermilion);
		game.fx.Ring(vector + facing * 0.2f, FacingRotation, 0.2f, 2.2f, 0.42f, Fx.Vermilion, 2.8f, "brush_ring");
		game.fx.Ring(vector + facing * 0.6f, FacingRotation, 0.1f, 1.4f, 0.5f, Fx.Paper, 2f);
		game.fx.Petals(vector, 10, 0.3f, 4f);
		if (shoveSeals != 0 && game.CentreOf(shoveTarget, out var centre) && !((centre - Position).magnitude > 4.5f))
		{
			Vector3 from = centre;
			Vector3 way = facing;
			Fx.Seal seal = game.fx.Rune(from, FacingRotation, 1.05f + 0.09f * (float)shoveSeals, 0.95f, Fx.Vermilion);
			seal.speed = 7f;
			seal.strength = 2f + 0.12f * (float)shoveSeals;
			seal.fadeOut = 0.5f;
			float far = PushOfThePalms(shoveSeals);
			seal.tick = (Fx.Seal s) =>
			{
				s.pos = from + way * (far * Fx.Out(s.age / 0.7f) - 0.35f);
			};
			game.fx.Glint(from, 1.4f, Fx.Paper, 5f, 0.28f);
			game.PlaySound("rune", 0.9f, 0.9f);
			game.ScreenEffect("push");
		}
	}

	private void Shoved(object who)
	{
		if (!game.CentreOf(who, out var centre))
		{
			return;
		}
		if (!game.CanBePushed(who))
		{
			PayWithTheShield(who, centre, seals.On(who));
			if (game.TalentValue("ReimuWallCrashing") > 0f)
			{
				Collide(who, centre, 0.5f);
			}
		}
		else if (game.TalentValue("ReimuWallCrashing") > 0f)
		{
			pushed.Add(new Pushed
			{
				who = who,
				way = facing,
				left = 1.8f,
				last = centre
			});
		}
	}

	private void UpdatePushed(float dt)
	{
		for (int num = this.pushed.Count - 1; num >= 0; num--)
		{
			Pushed pushed = this.pushed[num];
			pushed.left -= dt;
			if (pushed.left <= 0f || !game.CentreOf(pushed.who, out var centre))
			{
				this.pushed.RemoveAt(num);
			}
			else
			{
				Vector3 vector = centre - pushed.last;
				vector.y = 0f;
				pushed.last = centre;
				if (vector.magnitude < dt * 1.5f && pushed.left < 1.65f)
				{
					float num2 = game.RadiusOf(pushed.who);
					if (game.RoomTowards(centre, pushed.way, num2 + 0.7f) < num2 + 0.5f)
					{
						Collide(pushed.who, centre + pushed.way * num2);
					}
					this.pushed.RemoveAt(num);
				}
				else
				{
					everybody.Clear();
					game.FindAll(centre, game.RadiusOf(pushed.who) + 0.55f, everybody);
					everybody.Remove(pushed.who);
					if (everybody.Count > 0)
					{
						Collide(pushed.who, centre);
						Collide(everybody[0], centre);
						this.pushed.RemoveAt(num);
					}
				}
			}
		}
	}

	private void Collide(object who, Vector3 at, float share = 1f)
	{
		game.ApplyBlow(who, at, new Blow
		{
			id = "wall",
			kind = Trick.Combo,
			damage = share * game.TalentValue("ReimuWallCrashing"),
			stagger = 2f,
			blunt = true,
			effectSize = 1.3f
		});
		game.fx.Scraps(at, 6, 4f);
		game.PlaySound("slam", 0.6f, 1.2f);
	}

	private void SendOrb(Vector3 from, Vector3 bend, Vector3 to, object target, float radius, float seconds, Color aura, Action<Vector3, object> arrives)
	{
		Fx.Orb orb = game.fx.YinYang(from, 0.01f, aura);
		orb.spin = 900f;
		orb.axis = UnityEngine.Random.onUnitSphere;
		orb.tick = (Fx.Orb o) =>
		{
			o.radius = radius * Fx.Snap(o.age / 0.12f);
		};
		flying.Add(new Flying
		{
			orb = orb,
			from = from,
			bend = bend,
			to = to,
			target = target,
			seconds = seconds,
			arrives = arrives
		});
	}

	private void UpdateOrbs(float dt)
	{
		for (int num = this.flying.Count - 1; num >= 0; num--)
		{
			Flying flying = this.flying[num];
			flying.age += dt;
			if (flying.target != null && game.CentreOf(flying.target, out var centre))
			{
				flying.to = centre;
			}
			float num2 = Mathf.Clamp01(flying.age / flying.seconds);
			float t = num2 * num2 * (1.6f - 0.6f * num2);
			Vector3 pos = flying.orb.pos;
			flying.orb.pos = Vector3.Lerp(Vector3.Lerp(flying.from, flying.from + flying.bend, t), Vector3.Lerp(flying.from + flying.bend, flying.to, t), t);
			Vector3 vector = flying.orb.pos - pos;
			if (vector.sqrMagnitude > 1E-05f)
			{
				game.fx.motes.Add(flying.orb.pos + UnityEngine.Random.insideUnitSphere * flying.orb.radius * 0.6f, -vector.normalized * 0.6f, 0.32f, flying.orb.radius * 0.34f, flying.orb.aura, 3.2f, 0f, 2f);
			}
			if (!(num2 < 1f))
			{
				this.flying.RemoveAt(num);
				flying.orb.dead = true;
				flying.arrives(flying.orb.pos, flying.target);
			}
		}
		UpdateGreatOrb(dt);
		UpdateHeaven(dt);
	}

	private void Explode(Vector3 at, float radius, float damage, Trick kind, string id, Color c, float push)
	{
		game.fx.Blast(at, radius, c);
		game.PlaySound("blast", Mathf.Clamp(0.45f + radius * 0.14f, 0.5f, 1f), Mathf.Clamp(1.35f - radius * 0.12f, 0.8f, 1.2f) * Any(0.95f, 1.05f));
		game.ShakeScreen(Mathf.Clamp(0.25f + radius * 0.2f, 0.3f, 1f));
		StrikeAround(at, radius, damage, kind, id, c, push, 0f);
	}

	private void StrikeAround(Vector3 at, float radius, float damage, Trick kind, string id, Color c, float push, float points, bool fromTheMiddle = false)
	{
		blasted.Clear();
		game.Strike(at, radius, new Blow
		{
			id = id,
			kind = kind,
			damage = damage,
			points = points,
			stagger = 2f,
			hitStop = 0.06f,
			effectSize = 1.2f,
			color = c,
			shove = ((push > 0f) ? ((Func<object, float>)((object _) => push)) : null),
			outwards = true,
			epicentre = (fromTheMiddle ? new Vector3?(at) : ((Vector3?)null)),
			silent = true,
			unpaid = (kind == Trick.Skill)
		}, blasted);
	}

	private void GatherAtPalm(float seconds)
	{
		for (int i = 0; i < 16; i++)
		{
			Vector3 vector = rig.LeftPalmNow(out var _);
			Vector3 vector2 = UnityEngine.Random.onUnitSphere * Any(0.5f, 0.9f);
			game.fx.motes.Add(vector + vector2, -vector2 / seconds, seconds, 0.028f, (i % 3 == 0) ? Fx.Paper : Fx.Vermilion, 5f, 0f, 0f);
		}
	}

	public void ShowParried()
	{
		parried = true;
		Vector3 vector = Position + facing * 0.95f + Vector3.up * (1.2f + BlowLift);
		game.PlaySound("block", 1f, 1.1f);
		game.ShakeScreen(0.6f);
		game.fx.Glint(vector, 1.8f, Fx.Paper, 5f, 0.3f);
		game.fx.Ring(vector, FacingRotation, 0.2f, 1.9f, 0.4f, Fx.Gold, 3.2f, "brush_ring");
		Fx.Seal seal = game.fx.Rune(vector, FacingRotation, 0.85f, 0.45f, Fx.Gold);
		seal.speed = -8f;
		seal.strength = 2.4f;
		game.fx.Burst(vector, 16, 7f, Fx.Gold, 0.4f);
		game.fx.Scraps(vector, 5, 3.4f);
	}

	private void PlacePalmOrb()
	{
		object who = game.TargetKey;
		Vector3 at = Position + facing * 1.15f + Vector3.up * (1.2f + BlowLift);
		if (who != null && game.CentreOf(who, out var centre) && (centre - Position).magnitude < 3f)
		{
			Vector3 vector = centre - Position;
			vector.y = 0f;
			at = centre - vector.normalized * Mathf.Min(vector.magnitude * 0.5f, game.RadiusOf(who) + 0.12f);
		}
		else
		{
			who = null;
		}
		int waiting = seals.On(who);
		bool keeps = keepsSeals;
		Fx.Seal seal = game.fx.Rune(at, FacingRotation, 0.95f + 0.07f * (float)waiting, 0.52f, Fx.Vermilion);
		seal.speed = 9f;
		seal.strength = 2.4f;
		seal.fadeIn = 0.1f;
		seal.fadeOut = 0.16f;
		game.PlaySound("rune", 0.8f, 1.15f);
		Fx.Orb orb = game.fx.YinYang(at, 0.05f, Fx.Vermilion);
		orb.spin = 1300f;
		orb.tick = (Fx.Orb o) =>
		{
			float num2 = Mathf.Clamp01(o.age / 0.33f);
			o.radius = 0.12f + (0.3f + 0.03f * (float)waiting) * Fx.In(num2);
			o.brightness = 1f + 1.2f * Fx.In(num2);
			o.auraStrength = 1.5f + 4f * num2;
		};
		for (int num = 0; num < 14; num++)
		{
			Vector3 vector2 = UnityEngine.Random.onUnitSphere * Any(0.8f, 1.5f);
			game.fx.motes.Add(at + vector2, -vector2 / 0.3f, 0.3f, 0.034f, (num % 3 == 0) ? Fx.Paper : Fx.Vermilion, 5f, 0f, 0f);
		}
		Schedule(0.335f, () =>
		{
			orb.dead = true;
			int num2 = (keeps ? seals.On(who) : seals.Spend(who));
			float radius = 2.5f + 0.26f * (float)num2;
			if (who != null && game.CentreOf(who, out var centre2))
			{
				at = Vector3.Lerp(at, centre2, 0.5f);
			}
			Explode(at, radius, 1.8f + 0.6f * (float)num2, Trick.Dash, "palm orb", Fx.Vermilion, 1f + 0.1f * (float)num2);
			if (num2 > 0)
			{
				game.fx.Crown(at, 4 + num2, radius * 0.8f, Fx.Vermilion, 1f);
			}
			int left = (int)game.TalentValue("ReimuSealScatteringOrb");
			Schedule(0.12f, () =>
			{
				seals.Spread(at, radius, left);
			});
		});
	}

	public void StepThroughRift(object who)
	{
		if (game.CentreOf(who, out var centre))
		{
			riftUntil = Time.time + 0.5f;
			game.Insist(who, 1.2f);
			if (game.SpotBehind(who, game.RadiusOf(who) + 1.9f, out var spot))
			{
				Vector3 position = Position;
				Vector3 vector = centre - spot;
				vector.y = 0f;
				vector = vector.normalized;
				game.LeaveImage();
				ShowRift(position, Quaternion.LookRotation(vector), arrives: false);
				game.Teleport(spot, vector);
				facing = vector;
				ShowRift(spot, Quaternion.LookRotation(vector), arrives: true);
				game.PlaySound("vanish", 0.8f, 1.12f);
				game.PlaySound("evade", 0.6f, 0.82f);
				game.ScreenEffect("focus");
			}
		}
	}

	private void ShowRift(Vector3 feet, Quaternion across, bool arrives)
	{
		Vector3 vector = feet + Vector3.up * (1.15f + Lift);
		Fx.Seal seal = game.fx.Rune(vector, across, arrives ? 1.25f : 1.05f, arrives ? 0.42f : 0.3f, Fx.Violet);
		seal.second = Fx.Vermilion;
		seal.speed = (arrives ? 9f : (-9f));
		seal.strength = 2.6f;
		seal.fadeIn = 0.04f;
		seal.fadeOut = 0.2f;
		game.fx.Ring(vector, across, arrives ? 0.2f : 1.5f, arrives ? 1.9f : 0.2f, 0.34f, Fx.Violet, 3f, "brush_ring");
		game.fx.Glint(vector, arrives ? 1.7f : 1.2f, Fx.Paper, 5f, 0.24f);
		for (int i = 0; i < 9; i++)
		{
			float num = Any(-0.55f, 0.55f);
			Vector3 pos = vector + across * new Vector3(num, Any(-0.3f, 0.3f), 0f);
			game.fx.Cut(pos, Vector3.up, Any(1.1f, 2.2f) * (1f - 0.5f * Mathf.Abs(num)), 0.03f, Any(0.2f, 0.34f), (i % 3 == 0) ? Fx.Paper : Fx.Violet, 3.4f);
		}
		game.fx.Scraps(vector, 6, 3.4f, 0.9f);
		game.fx.Petals(vector, arrives ? 10 : 6, 0.4f, 3f, 1.2f);
	}

	private void ShowSlam()
	{
		Vector3 vector = game.GroundBelow(Position + facing * 0.6f + Vector3.up * 0.4f) + Vector3.up * 0.05f;
		Fx.Seal seal = game.fx.Rune(vector, Fx.Floor, 1.9f, 0.75f, Fx.Vermilion);
		seal.fadeIn = 0.08f;
		seal.fadeOut = 0.45f;
		seal.speed = 4f;
		seal.strength = 2.2f;
		game.fx.Ring(vector, Fx.Floor, 0.3f, 2.9f, 0.45f, Fx.Paper, 2.2f);
		game.fx.Ring(vector + Vector3.up * 0.04f, Fx.Floor, 0.2f, 2.3f, 0.55f, Fx.Vermilion, 2.8f, "brush_ring");
		for (int i = 0; i < 9; i++)
		{
			float f = (float)i / 9f * 6.283f + Any(-0.2f, 0.2f);
			Vector3 vector2 = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			game.fx.Billow(vector + vector2 * 0.5f + Vector3.up * 0.1f, vector2 * 3.2f, Any(0.26f, 0.42f), Any(0.4f, 0.6f), Fx.Rose, 0.4f);
		}
		game.fx.Petals(vector, 16, 0.8f, 4.5f);
		game.fx.Scraps(vector, 6, 4f);
		seals.Spread(Position, 4.2f, (int)game.TalentValue("ReimuDescendingKick"));
	}

	private void StartVolley(int level)
	{
		EndVolley();
		volley = level;
		volleyAge = 0f;
		volleyLeft = VolleyTime;
		rowAt = Position;
		for (int i = 0; i < rowBehind.Length; i++)
		{
			(rowBehind[i] = game.fx.papers.Take(Position + Vector3.up * 1.9f)).size = 0.001f;
		}
		Vector3 vector = (rig.AmuletNow(out var at, out var _, out var _) ? at : (Position + Vector3.up * 2f));
		game.PlaySound("bell", 0.9f, (level == 1) ? 1f : 1.12f);
		game.fx.Glint(vector + Vector3.up * 0.12f, 0.95f, Fx.Paper, 4f, 0.24f);
		game.fx.Ring(vector, game.fx.cameraRotation, 0.1f, 1.5f, 0.45f, Fx.Vermilion, 3f, "brush_ring");
		Fx.Seal seal = game.fx.Rune(Position + Vector3.up * 0.05f, Fx.Floor, 1.25f + 0.25f * (float)level, 0.9f, Fx.Vermilion);
		seal.fadeOut = 0.5f;
		seal.speed = 5f;
		seal.strength = 2.2f;
		game.fx.Petals(vector, 8, 0.2f, 2.4f);
	}

	private void RenewVolley()
	{
		if (volley != 0 && !(game.TalentValue("ReimuRenewedVolley") <= 0f))
		{
			volleyAge = 0f;
			volleyLeft = VolleyTime;
			Vector3 pos = Position + Vector3.up * (1.7f + Lift) - facing * 0.4f;
			game.PlaySound("bell", 0.5f, (volley == 1) ? 1.2f : 1.34f);
			game.fx.Ring(pos, game.fx.cameraRotation, 0.2f, 1.3f, 0.4f, (volley == 1) ? Fx.Vermilion : Fx.Violet, 2.6f, "brush_ring");
			game.fx.Glint(pos, 0.8f, Fx.Paper, 4f);
		}
	}

	private void EndVolley()
	{
		volley = 0;
		for (int i = 0; i < rowBehind.Length; i++)
		{
			if (rowBehind[i] != null)
			{
				rowBehind[i].free = true;
				rowBehind[i] = null;
			}
		}
	}

	private void UpdateVolley(float dt)
	{
		if (volley == 0)
		{
			return;
		}
		volleyAge += dt;
		if (!Casting || game.TalentValue("ReimuRenewedVolley") <= 0f)
		{
			volleyLeft -= dt;
		}
		if (volleyLeft <= 0f)
		{
			for (int i = 0; i < rowBehind.Length; i++)
			{
				Vector3 position = rowBehind[i].position;
				game.fx.Glint(position, 0.3f, Fx.Vermilion, 2f, 0.2f);
			}
			EndVolley();
			return;
		}
		Vector3 vector = ((current != null) ? facing : game.player.forward);
		vector.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation((vector.sqrMagnitude > 0.01f) ? vector : Vector3.forward);
		rowAt = Vector3.Lerp(rowAt, Position + Vector3.up * Lift, 1f - Mathf.Exp(-14f * dt));
		for (int j = 0; j < rowBehind.Length; j++)
		{
			Paper obj = rowBehind[j];
			float num = (float)j - 2f;
			float num2 = Fx.Snap((volleyAge - (float)j * 0.045f) / 0.24f);
			Vector3 vector2 = ((volley == 1) ? new Vector3(num * 0.25f, 1.98f + 0.03f * Mathf.Sin(volleyAge * 3f + (float)j), -0.42f) : new Vector3(Mathf.Sin(num * 0.42f) * 0.72f, 1.38f + Mathf.Cos(num * 0.42f) * 0.74f + 0.02f * Mathf.Sin(volleyAge * 3f + (float)j), -0.42f));
			obj.position = rowAt + quaternion * vector2;
			obj.along = quaternion * ((volley == 1) ? Vector3.up : new Vector3(Mathf.Sin(num * 0.42f), Mathf.Cos(num * 0.42f), 0f));
			obj.face = quaternion * Vector3.back;
			obj.size = 0.135f * num2;
			obj.halo = ((volley == 1) ? Fx.Vermilion : Fx.Violet);
			obj.bend = 0.08f * Mathf.Sin(volleyAge * 4f + (float)j);
			obj.haloStrength = 1.9f + 0.7f * Mathf.Sin(volleyAge * 7f - (float)j);
			obj.alpha = ((volleyLeft < 1f) ? (0.55f + 0.45f * Mathf.Sin(volleyAge * 24f)) : 1f);
		}
	}

	private Vector3 SpotForSeal(Vector3 dir)
	{
		Vector3 vector = dir;
		vector.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation((vector.sqrMagnitude > 0.001f) ? vector : facing);
		Vector3 vector2 = Position + Vector3.up * Lift;
		Vector3 result = vector2 + quaternion * new Vector3(1f, 1.5f, 0.3f);
		for (int i = 0; i < 40; i++)
		{
			float num = ((UnityEngine.Random.value < 0.5f) ? (-1f) : 1f);
			Vector3 vector3 = vector2 + quaternion * new Vector3(num * Any(0.8f, 1.5f), Any(0.75f, 2.1f), Any(-0.1f, 0.6f));
			if ((vector3 - lastSpot).magnitude > 0.6f)
			{
				result = vector3;
				break;
			}
		}
		lastSpot = result;
		return result;
	}

	public void SealShot(Vector3 aim)
	{
		object who = game.TargetKey;
		bool aimed = who != null && game.CentreOf(who, out var centre) && (centre - aim).magnitude < 0.6f;
		PointAt(aim, aimed ? who : null);
		Fire(aim, 1f, 1f, 0.8f);
		if (!floating)
		{
			return;
		}
		float num = 0.2f / Mathf.Max(1f, game.BarrageSpeed);
		for (int i = 1; i < 2; i++)
		{
			Schedule(num * (float)i / 2f, () =>
			{
				Fire((aimed && game.CentreOf(who, out var centre2)) ? centre2 : aim, 1f, 1f, 0.8f);
			});
		}
	}

	private void AnswerWithBarrage(bool closeBy)
	{
		if (game.TalentValue("ReimuDanmakuArts") <= 0f)
		{
			return;
		}
		object who = game.TargetKey;
		float echo = ((closeBy && floating) ? game.TalentValue("ReimuEchoingAmulets") : 0f);
		int num = ((!closeBy || !SpendAnAnswer()) ? 1 : 2);
		for (int i = 0; i < 3 * num; i++)
		{
			Schedule(0.09f * (float)i / (float)num, () =>
			{
				FireAt(who, 1f);
			});
			if (echo > 0f)
			{
				Schedule((0.09f * (float)i + 0.045f) / (float)num, () =>
				{
					FireAt(who, echo);
				});
			}
		}
	}

	private void FireAt(object who, float strength)
	{
		Fire((who != null && game.CentreOf(who, out var centre)) ? centre : (Chest + facing * 12f), 0.5f * strength, strength);
	}

	private void Fire(Vector3 aim, float pays = 1f, float strength = 1f, float single = 1.2f)
	{
		Color c;
		if (strength < 1f)
		{
			c = Fx.Rose;
		}
		else
		{
			c = ((volley == 2) ? Fx.Violet : Fx.Vermilion);
		}
		Shoot(SpotForSeal((aim - Chest).normalized), aim, game.TargetKey, volley, pays, strength, (game.TalentValue("ReimuHoming") > 0f) ? 170f : 0f, c, (volley > 0) ? 0.5f : 0.42f, single);
	}

	private float FanFor(object target, Vector3 from, Vector3 aim)
	{
		if (target == null || !game.CentreOf(target, out var centre) || (centre - aim).magnitude > 1f)
		{
			return 7.5f;
		}
		aroundTarget.Clear();
		game.FindAll(centre, 4.5f, aroundTarget);
		foreach (object item in aroundTarget)
		{
			if (item != target)
			{
				return 7.5f;
			}
		}
		return FanThatHits(game.RadiusOf(target), (centre - from).magnitude);
	}

	public static float FanThatHits(float radius, float distance)
	{
		return Mathf.Clamp(Mathf.Atan2(Mathf.Max(0f, radius * 0.65f - 0.12f), Mathf.Max(0.1f, distance)) * 57.29578f, 1f, 7.5f);
	}

	private Fx.Seal Shoot(Vector3 p, Vector3 aim, object key, int volley, float pays, float strength, float homing, Color c, float stays, float single = 1.2f)
	{
		shotsFired++;
		Vector3 normalized = (aim - p).normalized;
		Quaternion quaternion = Quaternion.LookRotation(normalized);
		bool flag = volley > 0;
		Fx.Seal seal = game.fx.Rune(p, quaternion, (flag ? 0.78f : 0.42f) * Mathf.Lerp(0.5f, 1f, strength), stays, c, flag);
		seal.fadeIn = 0.1f;
		seal.fadeOut = 0.24f;
		seal.speed = 10f;
		seal.strength = 2.3f;
		game.PlaySound("seal", (flag ? 0.85f : 0.7f) * strength, Any(0.96f, 1.04f) * ((strength < 1f) ? 1.12f : 1f));
		HashSet<object> sealed_ = (flag ? new HashSet<object>() : null);
		int num = ((!flag) ? 1 : 5);
		float energy = (flag ? 0.11f : 0.3f) * pays;
		float num2 = ((volley == 2) ? FanFor(key, p, aim) : 0f);
		for (int i = 0; i < num; i++)
		{
			float num3 = (float)i - (float)(num - 1) * 0.5f;
			Vector3 pos = p + normalized * 0.06f + quaternion * Vector3.right * (num3 * ((volley == 1) ? 0.3f : 0.12f));
			Vector3 dir = ((volley == 2) ? (Quaternion.AngleAxis(num3 * num2, quaternion * Vector3.up) * normalized) : normalized);
			Blow blow = new Blow
			{
				id = (flag ? "volley" : "amulet"),
				kind = Trick.Servant,
				damage = ((!flag) ? single : ((single == 0.8f) ? 0.36f : 0.44f)) * strength,
				stagger = -1f,
				quiet = true,
				energy = energy,
				charged = flag,
				color = c
			};
			Shot shot = game.amulets.Throw(pos, dir, 0.09f + (flag ? (Mathf.Abs(num3) * 0.012f) : 0f), 31f, blow, key);
			if (shot == null)
			{
				continue;
			}
			shot.color = c;
			shot.homing = homing;
			shot.onHit = (Shot x, object who, Vector3 at) =>
			{
				game.GainEnergy(who, energy);
				if (sealed_ == null || sealed_.Add(who))
				{
					seals.Add(who, 1, at);
				}
			};
		}
		return seal;
	}

	private void LeapBack(float power)
	{
		game.AfterImage(0.3f * power, 0.05f);
		game.PlaySound("vanish", 0.35f, 1.35f);
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f) + Vector3.up * 0.05f;
		game.fx.Ring(vector, Fx.Floor, 0.2f, 1.5f * power, 0.4f, Fx.Vermilion, 2f, "brush_ring");
		game.fx.Scraps(vector + Vector3.up * 0.3f, 4, 2.4f, 0.7f);
	}

	private void PlaceBarrier()
	{
		if (border != null)
		{
			border.dead = true;
		}
		Vector3 vector = Position + facing * 1.02f + Vector3.up * 1.22f;
		border = game.fx.Barrier(vector, FacingRotation, 1.35f, 3f + game.TalentValue("ReimuLastingBarrier"));
		game.PlaySound("barrier");
		game.ShakeScreen(0.3f);
		game.fx.Glint(vector, 1.7f, Fx.Paper, 5f, 0.3f);
		game.fx.Ring(vector, FacingRotation, 0.3f, 2f, 0.4f, Fx.Violet, 2.4f);
		game.fx.Petals(vector, 8, 0.8f, 2f);
	}

	public bool Blocks(Vector3 from, out Vector3 at)
	{
		at = Chest;
		if (border == null || !border.Stands)
		{
			return false;
		}
		Vector3 vector = border.rot * Vector3.forward;
		Vector3 vector2 = Chest - border.pos;
		float num = 0f - Vector3.Dot(vector2, vector);
		if (num < -0.35f || num > 3f || (vector2 + vector * num).magnitude > 1.6875f)
		{
			return false;
		}
		bool num2 = current != null && current.title == "ReimuRetreat" && time >= 0.74f && time <= 1.44f;
		Vector3 vector3 = from - Chest;
		vector3.y = 0f;
		float num3 = Vector3.Dot(vector3.normalized, vector);
		at = Vector3.Lerp(border.pos, Chest + vector3.normalized * 0.9f, 0.4f);
		if (num2 && num3 > -0.1f)
		{
			return true;
		}
		float num4 = Vector3.Dot(from - border.pos, vector);
		if (num4 < 0f)
		{
			return false;
		}
		at = Vector3.Lerp(from, Chest, num4 / Mathf.Max(0.01f, num4 + num));
		return InsideBorder(at, 1.12f);
	}

	private bool InsideBorder(Vector3 p, float margin)
	{
		Vector3 vector = Quaternion.Inverse(border.rot) * (p - border.pos);
		float num = 1.431f * margin;
		if (Mathf.Abs(vector.x) < num)
		{
			return Mathf.Abs(vector.y) < num;
		}
		return false;
	}

	public void ShowBlocked(Vector3 at)
	{
		game.fx.Ripple(border, at);
		game.PlaySound("block", 1f, Any(0.95f, 1.06f));
		game.ShakeScreen(0.45f);
	}

	private bool PassesBorder(Vector3 from, Vector3 to)
	{
		if (border == null || !border.Stands || game.TalentValue("ReimuDoublingBarrier") <= 0f)
		{
			return false;
		}
		Vector3 rhs = border.rot * Vector3.forward;
		float num = Vector3.Dot(from - border.pos, rhs);
		float num2 = Vector3.Dot(to - border.pos, rhs);
		if (num > 0f || num2 <= 0f || !InsideBorder(Vector3.Lerp(from, to, num / (num - num2)), 1.15f))
		{
			return false;
		}
		border.struck = Mathf.Max(border.struck, border.age - 0.2f);
		return true;
	}

	private void SendOrbs()
	{
		object who = game.TargetKey;
		Vector3 palm = rig.LeftPalmNow(out var _) + facing * 0.25f;
		Vector3 to = Position + facing * 6.5f + Vector3.up;
		if (who != null)
		{
			game.CentreOf(who, out to);
		}
		int num = seals.Spend(who);
		game.PlaySound("orb");
		game.ShakeScreen(0.5f);
		game.fx.Glint(palm, 1.4f, Fx.Paper, 5f, 0.28f);
		Fx.Seal seal = game.fx.Rune(palm + facing * 0.1f, FacingRotation, 0.8f, 0.6f, Fx.Vermilion);
		seal.speed = 8f;
		seal.strength = 2.4f;
		Quaternion q = FacingRotation;
		Color c = default;
		for (int i = 0; i < 2 + num; i++)
		{
			bool extra = i >= 2;
			float side = ((i % 2 == 0) ? (-1f) : 1f);
			float num2 = (extra ? Any(1.2f, 3.2f) : 1.5f);
			Vector3 bend = q * new Vector3(side * num2, extra ? Any(0.6f, 2.6f) : 0.5f, 2f);
			ref Color reference = ref c;
			Color color;
			if (extra)
			{
				color = FantasySeal[i % FantasySeal.Length];
			}
			else
			{
				color = ((i == 0) ? Fx.Vermilion : Fx.Paper);
			}
			reference = color;
			Color burst = ((i == 1) ? Fx.Vermilion : c);
			Schedule(extra ? (0.05f * (float)(i - 1)) : 0f, () =>
			{
				SendOrb(palm + q * new Vector3(side * 0.22f, 0f, 0f), bend, to, who, extra ? 0.2f : 0.32f, extra ? 0.46f : 0.42f, c, (Vector3 at, object hit) =>
				{
					OrbArrives(at, hit, extra ? 1.4f : 2.4f, extra ? 1.7f : 2.4f, burst, !extra);
				});
			});
		}
	}

	private void OrbArrives(Vector3 at, object hit, float damage, float radius, Color c, bool mayBounce)
	{
		Explode(at, radius, damage, Trick.Combo, "orb", c, 2f);
		if (!mayBounce || game.TalentValue("ReimuBouncingOrbs") <= 0f)
		{
			return;
		}
		object obj = game.FindAnother(hit, at, 11f);
		bool flag = obj == null;
		if (flag)
		{
			obj = hit;
		}
		if (obj != null && game.CentreOf(obj, out var centre))
		{
			Vector3 bend = (flag ? (Vector3.up * 7.5f) : ((centre - at) * 0.3f + Vector3.up * 2.4f));
			float share = (flag ? 0.5f : 1f);
			game.PlaySound("orb", 0.6f, 1.2f);
			SendOrb(at, bend, centre, obj, 0.3f, flag ? 0.72f : 0.46f, c, (Vector3 p, object who) =>
			{
				OrbArrives(p, who, damage * share, radius, c, mayBounce: false);
			});
		}
	}

	private void SlapSeal(object who)
	{
		tagged = who;
		float num = game.TalentValue("ReimuExtermination");
		seals.MakeVulnerable(who, (num > 0f) ? num : 0.15f, 8f);
		if (game.CentreOf(who, out var centre))
		{
			game.fx.Glint(centre - facing * 0.4f, 1.1f, Fx.Paper, 5f, 0.24f);
			game.fx.Ring(centre - facing * 0.4f, FacingRotation, 0.1f, 1.3f, 0.4f, Fx.Violet, 3f, "brush_ring");
		}
	}

	private void WakeSeal()
	{
		if (tagged == null || !game.CentreOf(tagged, out var centre))
		{
			return;
		}
		object who = tagged;
		Vector3 last = centre;
		Fx.Seal seal = game.fx.Rune(centre, FacingRotation, 1.25f, 0.56f, Fx.Violet);
		seal.second = Fx.Vermilion;
		seal.speed = 6f;
		seal.strength = 2.3f;
		seal.fadeOut = 0.16f;
		seal.tick = (Fx.Seal s) =>
		{
			if (game.CentreOf(who, out var centre2))
			{
				last = centre2;
			}
			s.pos = last - facing * 0.2f;
			s.strength = 1.8f + 2.2f * s.age;
		};
		game.PlaySound("rune", 1f, 0.8f);
	}

	private void LightTheTag()
	{
		object who = tagged;
		tagged = null;
		if (who != null || !(time < current.reachedAt))
		{
			Vector3 ahead = Position + facing * 2.4f + Vector3.up;
			Schedule(0.27f, () =>
			{
				ExplodeTag(who, ahead);
			});
		}
	}

	private void ExplodeTag(object who, Vector3 at)
	{
		if (who != null && game.CentreOf(who, out var centre))
		{
			at = centre;
		}
		Explode(at, 2.7f, 6f, Trick.Grap, "tag", Fx.Vermilion, 0f);
		game.fx.Crown(at, 9, 2f, Fx.Violet, 1f);
		game.ScreenEffect("push");
	}

	public static float DamageOfANeedle(float sharpened, int sealsOnTarget)
	{
		return 0.62f * (1f + sharpened * (1f + 0.4f * (float)sealsOnTarget));
	}

	private void ThrowNeedles()
	{
		AnswerWithBarrage(closeBy: false);
		ThrowNeedles(1f, (volley > 0) ? 10 : 5);
	}

	private void LaceWithNeedles()
	{
		float num = game.TalentValue("ReimuNeedleLacedStrikes");
		if (floating && num > 0f)
		{
			ThrowNeedles(num, 5);
		}
	}

	private void ThrowNeedles(float share, int n)
	{
		Vector3 vector = rig.LeftPalmNow(out var _) + facing * 0.12f;
		object targetKey = game.TargetKey;
		Vector3 centre = Position + facing * 11f + Vector3.up * 1f;
		if (targetKey != null)
		{
			game.CentreOf(targetKey, out centre);
		}
		Quaternion quaternion = Quaternion.LookRotation((centre - vector).normalized);
		float damage = share * DamageOfANeedle(game.TalentValue("ReimuSharpenedNeedles"), seals.On(targetKey));
		for (int i = 0; i < n; i++)
		{
			float num = (float)(i % 5) - 2f;
			int num2 = i / 5;
			Vector3 vector2 = vector + quaternion * new Vector3(num * 0.15f, (float)num2 * 0.16f, -0.05f * Mathf.Abs(num));
			Vector3 vector3 = centre + quaternion * new Vector3(num * 0.12f, ((n > 5) ? ((float)num2 - 0.5f) : 0f) * 0.2f, 0f);
			Blow blow = new Blow
			{
				id = "needle",
				kind = Trick.Air,
				damage = damage,
				critical = 0.35f,
				stagger = 0.6f * share,
				energy = ((share < 1f) ? 0.05f : 0.5f),
				quiet = (i % 5 != 2),
				effectSize = 0.8f,
				color = Fx.Gold
			};
			Shot shot = game.amulets.Throw(vector2, vector3 - vector2, 0.008f * Mathf.Abs(num), 48f, blow, targetKey, needle: true);
			if (shot != null)
			{
				shot.color = Fx.Gold;
			}
		}
		game.fx.Glint(vector, 0.8f, Fx.Paper, 5f, 0.2f);
		game.fx.Ring(vector, quaternion, 0.05f, 0.8f, 0.26f, Fx.Gold, 2.6f);
		game.fx.Cut(vector, quaternion * Vector3.right, 0.9f, 0.03f, 0.2f, Fx.Paper, 4f);
	}

	private void UpdateHeldAmulet()
	{
		bool flag = current != null && ((current.clip == "Charge_1" && time > 0.1f && time < 1.04f) || (current.clip == "Charge_2" && time > 0.14f && time < 1.2f) || (current.clip == "Float_Charge" && time > 0.1f && time < 0.88f) || (current.clip.StartsWith("T_Orbs") && time > 0.12f && time < 1.6f));
		if (flag && held == null)
		{
			held = game.fx.papers.Take(Position);
			held.word = 3;
			held.size = 0.001f;
			heldAge = 0f;
		}
		else if (!flag && held != null)
		{
			Paper p = held;
			held = null;
			float from = p.size;
			game.fx.Quad("glow", p.position, Quaternion.identity, 0f, 0.2f, (Fx.Piece _, float k) =>
			{
				p.alpha = 1f - k;
				p.heat = 1f;
				p.size = from * (1f + 0.5f * k);
				p.position += Vector3.up * 0.01f;
			}).done = () =>
			{
				p.free = true;
			};
		}
	}

	private void PlaceHeldAmulet()
	{
		if (held != null && rig.AmuletNow(out var at, out var along, out var face))
		{
			heldAge += Time.deltaTime;
			bool flag = current != null && time > (current.clip.StartsWith("T_Orbs") ? 0.84f : ((current.clip == "Charge_2") ? 0.56f : 0.34f));
			held.position = at;
			held.along = along;
			held.face = face;
			held.size = 0.088f * rig.scale * Fx.Smooth(heldAge / 0.1f);
			held.heat = (flag ? 0.35f : 0f);
			held.haloStrength = (flag ? (3.4f + 1.2f * Mathf.Sin(heldAge * 16f)) : 1.2f);
		}
	}

	private void ShowSealAtHerFeet()
	{
		Fx.Seal seal = game.fx.Rune(game.GroundBelow(Position + Vector3.up * 0.3f) + Vector3.up * 0.05f, Fx.Floor, 1.9f, 1.9f, Fx.Vermilion);
		seal.speed = 3f;
		seal.fadeOut = 0.6f;
		seal.strength = 2.1f;
		game.PlaySound("rune", 0.9f, 0.8f);
	}

	private void GatherGreatOrb()
	{
		if (grownOrb != null)
		{
			grownOrb.dead = true;
		}
		ShowSealAtHerFeet();
		orbSent = false;
		orbHits = (orbSeals = 0);
		PrepareOrb();
		Transform transform = game.GreatOrbBody(out var size);
		borrowed = transform;
		orbHome = OrbHome;
		Fx.Orb orb = (grownOrb = game.fx.YinYang(orbHome, 0.02f, Fx.Vermilion, !transform));
		orb.body = transform;
		orb.bodySize = size;
		if ((bool)transform)
		{
			transform.localScale = Vector3.zero;
			transform.position = orbHome;
			transform.gameObject.SetActive(value: false);
			transform.gameObject.SetActive(value: true);
			game.PlayGameSound("Summon");
		}
		orb.spin = 90f;
		orb.axis = new Vector3(0.35f, 1f, 0.15f);
		orb.auraStrength = 2f;
		OpenRuneOnPalm(orb);
		orbBelow = game.fx.Rune(game.GroundBelow(orbHome) + Vector3.up * 0.06f, Fx.Floor, 3.3f * OrbSize, 0f, Fx.Vermilion);
		orbBelow.strength = 1.5f;
		orbBelow.speed = 1.6f;
		orbBelow.fadeIn = 0.7f;
		game.PlaySound("gather");
	}

	private void SendGreatOrb()
	{
		if (grownOrb == null)
		{
			return;
		}
		orbSent = true;
		orbSentAt = 0f;
		game.HoldGreatOrb(held: false);
		orbFrom = grownOrb.pos;
		orbTarget = game.TargetKey;
		orbTo = Position + facing * Mathf.Max(5f, game.RoomTowards(Chest, facing, 9f) - 1f) + Vector3.up * 1f;
		Vector3 faces;
		if (orbTarget != null && game.CentreOf(orbTarget, out var centre))
		{
			faces = centre - Position;
			if (faces.magnitude < 30f)
			{
				orbTo = centre;
				goto IL_00ed;
			}
		}
		orbTarget = null;
		goto IL_00ed;
		IL_00ed:
		orbOnPalm?.End(0.16f);
		orbBelow?.End(0.3f);
		orbOnPalm = (orbBelow = null);
		Vector3 pos = rig.LeftPalmNow(out faces);
		game.fx.Glint(pos, 1.2f, Fx.Paper, 5f, 0.3f);
		game.fx.Ring(pos, FacingRotation, 0.1f, 1.3f, 0.4f, Fx.Vermilion, 3f, "brush_ring");
		game.PlaySound("orb", 1f, 0.6f);
		game.ShakeScreen(0.6f);
	}

	private void UpdateGreatOrb(float dt)
	{
		Fx.Orb orb = grownOrb;
		if (orb == null)
		{
			return;
		}
		orbSeals = Mathf.Max(orbSeals, seals.On(orbSent ? orbTarget : game.TargetKey));
		if (!orbSent)
		{
			if (current == null || !current.title.StartsWith("ReimuGreatOrb"))
			{
				SendGreatOrb();
				return;
			}
			orbHome = OrbHome;
			float num = Mathf.Clamp01(orb.age / 1.45f);
			orb.radius = GreatRadius * (0.06f + 0.94f * Fx.Smooth(num)) * (1f + 0.012f * Mathf.Sin(orb.age * 24f));
			float num2 = Fx.Smooth((time - 1.92f) / 0.3f);
			orb.pos = orbHome + Vector3.up * (0.1f * Mathf.Sin(orb.age * 2f) + 0.85f * num2) - facing * (0.7f * num2);
			orb.auraStrength = (1.6f + 1.6f * num) * Mathf.Min(2f, OrbStrength);
			for (int i = 0; i < 2; i++)
			{
				Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
				float num3 = orb.radius + Any(1.4f, 3.4f);
				game.fx.motes.Add(orb.pos + onUnitSphere * num3, -onUnitSphere * ((num3 - orb.radius * 0.8f) / 0.5f) + Vector3.Cross(onUnitSphere, Vector3.up) * 2.2f, 0.5f, Any(0.04f, 0.08f), (UnityEngine.Random.value < 0.3f) ? Fx.Paper : GreatLight, 5f, 0f, 0f);
			}
			return;
		}
		orbSentAt += dt;
		if (orbTarget != null && game.CentreOf(orbTarget, out var centre))
		{
			orbTo = centre;
		}
		Vector3 vector = orbTo;
		vector.y = Mathf.Max(orbTo.y + 0.35f, game.GroundBelow(orbTo + Vector3.up).y + orb.radius * (borrowed ? 0.6f : 0.72f));
		if (orbSentAt < 0.48f)
		{
			float num4 = orbSentAt / 0.48f;
			float num5 = num4 * num4 * (0.55f + 0.45f * num4);
			Vector3 vector2 = new Vector3(vector.x, orbFrom.y + 1.1f, vector.z);
			Vector3 pos = orb.pos;
			orb.pos = Vector3.Lerp(Vector3.Lerp(orbFrom, vector2, num5), Vector3.Lerp(vector2, vector, num5), num5);
			orb.spin = 260f + 900f * num5;
			Vector3 vector3 = orb.pos - pos;
			for (int j = 0; j < 4; j++)
			{
				if (!(vector3.sqrMagnitude > 0.001f))
				{
					break;
				}
				Vector3 vector4 = Vector3.ProjectOnPlane(UnityEngine.Random.onUnitSphere, vector3.normalized).normalized * (orb.radius * Any(0.75f, 1.05f));
				game.fx.Cut(orb.pos + vector4, vector3.normalized, Any(1.2f, 2.8f), 0.035f, 0.22f, (j % 2 == 0) ? GreatLight : Fx.Paper, 2.8f);
			}
			return;
		}
		float num6 = (orbSentAt - 0.48f) / 1.7f;
		if (orbHits == 0)
		{
			Vector3 vector5 = game.GroundBelow(vector) + Vector3.up * 0.06f;
			float num7 = (borrowed ? 1.6f : 1f);
			game.fx.Ring(vector5, Fx.Floor, 0.6f, 5.5f * num7, 0.55f, Fx.Paper, 2.4f);
			game.fx.Ring(vector5 + Vector3.up * 0.04f, Fx.Floor, 0.5f, 4.4f * num7, 0.7f, GreatLight, 2.8f, "brush_ring");
			game.ShakeScreen(1f);
			game.fx.Crown(vector5 + Vector3.up * 0.3f, 12, GreatRadius * 0.8f, GreatLight, 1f);
			game.fx.Scraps(vector5 + Vector3.up * 0.4f, 12, 7f, 1.2f);
			game.PlaySound("slam", 1f, 0.7f);
			game.PlaySound("gather", 0.7f, 0.7f);
		}
		orb.pos = vector + UnityEngine.Random.insideUnitSphere * (0.05f + 0.08f * num6);
		orb.spin = 1200f + 900f * num6;
		orb.radius = GreatRadius * (1f + 0.05f * Mathf.Sin(orbSentAt * 40f) * num6 + 0.06f * num6 - 0.42f * Fx.In((num6 - 1f + 0.16f) / 0.16f));
		orb.brightness = 1f + 1.6f * Fx.In(num6);
		orb.auraStrength = 3f + 5f * num6;
		for (int k = 0; k < 3; k++)
		{
			Vector3 onUnitSphere2 = UnityEngine.Random.onUnitSphere;
			game.fx.motes.Add(orb.pos + onUnitSphere2 * 4.2f, -onUnitSphere2 * 9f + Vector3.Cross(onUnitSphere2, Vector3.up) * 4f, 0.36f, 0.06f, (k == 0 && !borrowed) ? Fx.Gold : GreatLight, 5f, 0f, 0f);
		}
		int num8 = Mathf.Min(12, 1 + (int)(num6 * (0.45f + 0.55f * num6) * 12f));
		while (orbHits < num8)
		{
			orbHits++;
			StrikeAround(orb.pos, GreatRadius + 0.5f, 0.625f * OrbStrength, Trick.Skill, "great orb", GreatLight, 0f, 0f);
			ShowGrinding(orb, num6);
		}
		if (num6 < 1f)
		{
			return;
		}
		orb.dead = true;
		grownOrb = null;
		Vector3 ground = game.GroundBelow(orbTo + Vector3.up);
		game.ShakeScreen(1f);
		if (StormAt(ground, GreatBlast + 1f))
		{
			for (int l = 1; l <= 2; l++)
			{
				float wider = 1f + 0.3f * (float)l;
				Schedule(0.24f * (float)l, () =>
				{
					game.fx.Ring(ground + Vector3.up * 0.1f, Fx.Floor, 1f, GreatBlast * wider, 0.6f, Fx.Sky, 2.6f, "brush_ring");
					game.ShakeScreen(0.5f);
				});
			}
			game.fx.Ring(ground + Vector3.up * 0.1f, Fx.Floor, 1f, GreatBlast * 1.25f, 0.6f, Fx.Paper, 3f);
			game.fx.Ring(ground + Vector3.up * 0.14f, Fx.Floor, 0.6f, GreatBlast, 0.8f, Fx.Sky, 3f, "brush_ring");
			game.fx.Crown(ground + Vector3.up * 1.4f, 16, GreatBlast * 0.5f, Fx.Sky, 1.3f);
			game.fx.Burst(ground + Vector3.up * 1.5f, 60, 16f, Fx.Sky, 0.9f, 0.045f, 5.5f);
			game.PlaySound("sun", 0.6f, 1.15f);
		}
		else
		{
			game.ScreenEffect("sun");
			game.PlaySound("sun");
			game.fx.Sun(ground + Vector3.up * 1.7f, ground, 4.6f * OrbSize, Fx.Vermilion, great: true);
		}
		game.fx.ImpactFrame(orbTo, GreatBlast + 1f, borrowed ? Fx.Sky : Fx.Vermilion);
		StrikeAround(orbTo, GreatBlast, 17f * OrbStrength, Trick.Skill, "great orb burst", GreatLight, 5f, 0f, fromTheMiddle: true);
		SwallowSeals(orbTo);
	}

	private void ShowGrinding(Fx.Orb orb, float g)
	{
		Vector3 vector = game.GroundBelow(orbTo + Vector3.up) + Vector3.up * 0.08f;
		game.PlaySound("hit", 0.7f, 0.75f + 0.05f * (float)orbHits);
		game.ShakeScreen(0.25f + 0.4f * g);
		game.fx.Burst(orb.pos + UnityEngine.Random.onUnitSphere * orb.radius, 7, 7f, GreatLight, 0.4f);
		game.fx.Burst(vector, 6 + orbHits, 6f + 6f * g, GreatLight, 0.45f);
		if (orbHits % 2 == 0)
		{
			game.fx.Ring(vector, Fx.Floor, orb.radius * 0.4f, orb.radius * (0.9f + 0.8f * g), 0.4f, (orbHits % 4 == 0) ? Fx.Paper : GreatLight, 2f + 1.4f * g, "brush_ring");
		}
		for (int i = 0; i < 3; i++)
		{
			float f = Any(0f, 6.283f);
			Vector3 vector2 = new Vector3(Mathf.Cos(f), Any(0.05f, 0.5f), Mathf.Sin(f));
			game.fx.Cut(vector + vector2 * (orb.radius * 0.7f), vector2, Any(1.4f, 3.4f) * (1f + g), 0.05f, 0.22f, (i == 0) ? Fx.Paper : GreatLight, 3.4f);
		}
	}

	private bool StormAt(Vector3 ground, float radius)
	{
		if (!borrowed || !game.BurstGreatOrb(ground, radius))
		{
			return false;
		}
		game.ScreenEffect("sun");
		game.PlayGameSound("ThunderBomb");
		game.PlayGameSound("ExplosionLong");
		return true;
	}

	private void ClearOrbs()
	{
		foreach (Flying item in flying)
		{
			item.orb.dead = true;
		}
		flying.Clear();
		if (grownOrb != null)
		{
			grownOrb.dead = true;
			grownOrb = null;
		}
		orbOnPalm?.End(0.1f);
		orbBelow?.End(0.1f);
		orbOnPalm = (orbBelow = null);
		holdsOrb = false;
		ClearHeaven();
	}

	private float EndOf(Move m)
	{
		if (m.kind != Trick.Combo || m.floats || !(m.title != "ReimuCombo5") || nextIsComing == null || !nextIsComing())
		{
			return m.to;
		}
		return m.to + 0.1f;
	}

	public Director(World world, Pack pack, Rig rig)
	{
		game = world;
		this.pack = pack;
		this.rig = rig;
		overlay = new Overlay(rig);
		seals = new Seals(world);
		facing = game.player.forward;
		game.amulets.passesBorder = PassesBorder;
		game.hurt = seals.Heal;
		DefineMoves();
	}

	public bool Begin(string title)
	{
		PayWhatIsOwed();
		bool flag = floating && floatLeft <= 0f && !title.StartsWith("ReimuCharge") && !HoldsHerUp(title);
		if (flag)
		{
			StopFloating(gently: false);
		}
		if (floating && moves.ContainsKey(title + "Air"))
		{
			title += "Air";
		}
		if (title == "ReimuNeedles" && !floating)
		{
			title = "ReimuCombo1";
		}
		if (!moves.TryGetValue(title, out var value))
		{
			return false;
		}
		keepsSeals = Time.time < riftUntil && title.StartsWith("ReimuDash");
		riftUntil = -1f;
		Move move = current;
		float num = time;
		current = value;
		clip = pack[value.clip];
		time = (travelTime = value.from);
		ended = (parried = (holdsOrb = false));
		airTime = 0f;
		done.Clear();
		foreach (HashSet<object> value2 in alreadyHit.Values)
		{
			value2.Clear();
		}
		bool flag2 = move != null && move.clip == value.clip && Mathf.Abs(num - value.from) < 0.16f;
		if (flag2)
		{
			time = (travelTime = Mathf.Min(num, value.from + 0.08f));
		}
		if ((value.kind == Trick.Special || value.kind == Trick.Skill) && value.title != "ReimuHeaven")
		{
			RenewVolley();
		}
		landing = false;
		float num2 = ((value.joins > 0f) ? value.joins : Mathf.Clamp(((value.hits.Count > 0) ? (value.hits[0].time - value.from) : 0.3f) * 0.7f, 0.1f, 0.2f));
		Overlay overlay = this.overlay;
		Clip c = clip;
		float at = time;
		float blend;
		if (flag)
		{
			blend = 0.24f;
		}
		else
		{
			blend = (flag2 ? 0.1f : num2);
		}
		overlay.Play(c, at, blend);
		Aim(value);
		target = game.TargetKey;
		if (floating && !value.floats)
		{
			StopFloating(gently: false);
		}
		onBegin?.Invoke(value);
		return true;
	}

	private void Aim(Move m)
	{
		reachScale = 1f;
		facing = ((heading.sqrMagnitude > 0.01f) ? heading : game.player.forward);
		heading = Vector3.zero;
		if (game.FindTarget(out var centre, out var radius, out var _))
		{
			Vector3 vector = centre - Position;
			vector.y = 0f;
			float num = vector.magnitude;
			if (num > 0.05f && num < 14f)
			{
				facing = vector / num;
			}
			if (m.kind == Trick.Grap)
			{
				num = Mathf.Min(num, 2f);
			}
			if (m.reach > 0f && num < 14f)
			{
				float num2 = clip.TravelAt(m.reachedAt).z - clip.TravelAt(m.from).z;
				float num3 = m.reach - num2 + Mathf.Max(0f, radius - 0.35f);
				reachScale = Mathf.Clamp((num - num3) / (num2 * rig.scale), 0.04f, 1.5f);
			}
		}
	}

	private void PayWhatIsOwed()
	{
		if (current == null)
		{
			return;
		}
		for (int i = 0; i < current.cues.Count; i++)
		{
			if (current.cues[i].always && done.Add(100 + i))
			{
				current.cues[i].run();
			}
		}
	}

	public void End(float fade = 0.26f)
	{
		if (current != null)
		{
			PayWhatIsOwed();
			float rest = current.rest;
			bool num = current.floats && !floating && current.title != "ReimuFloat";
			current = null;
			if (num)
			{
				ComeDown();
			}
			else
			{
				ReturnToIdle(fade, rest);
			}
		}
	}

	public void ReturnToIdle(float fade, float rest = 1f)
	{
		if (floating)
		{
			ShowFloating((new Vector2(drift.x, drift.z).magnitude > 0.9f || dashLeft > 0f) ? 0.28f : 0.7f);
		}
		else if (standing != null && standing())
		{
			overlay.Settle(rest);
		}
		else
		{
			overlay.Stop(fade);
		}
	}

	public void Update(float dt)
	{
		dt *= game.fx.Stillness;
		if (current == null)
		{
			if (overlay.clip != null)
			{
				overlay.time += dt * playbackSpeed;
			}
			return;
		}
		Move move = current;
		float num = dt * playbackSpeed;
		if (HoldTheOrb(move, dt))
		{
			overlay.time = time;
			return;
		}
		if (move.airborne && !grounded && time >= 0.445f)
		{
			time = 0.465f;
			airTime += dt;
			grounded = airTime > 2.5f;
		}
		else
		{
			time = Mathf.Min(EndOf(move), time + num);
			if (move.holdTo > 0f && holding && time >= move.holdTo)
			{
				time = (travelTime = time - move.holdTo + move.holdFrom);
			}
		}
		for (int i = 0; i < move.cues.Count; i++)
		{
			if (time >= move.cues[i].time && done.Add(100 + i))
			{
				move.cues[i].run();
				if (current != move)
				{
					return;
				}
			}
		}
		for (int j = 0; j < move.hits.Count; j++)
		{
			Hit hit = move.hits[j];
			if (time >= hit.time - 0.08f && done.Add(j))
			{
				DrawBlow(hit);
			}
			if (time < hit.time - 0.02f || time > hit.time + 0.06f + num)
			{
				continue;
			}
			if (done.Add(200 + j))
			{
				if (hit.sound != null)
				{
					game.PlaySound(hit.sound, 0.9f, UnityEngine.Random.Range(0.95f, 1.06f));
				}
				if (hit.shake > 0f)
				{
					game.ShakeScreen(hit.shake);
				}
				if (move.kind == Trick.Combo || move.kind == Trick.Dash)
				{
					AnswerWithBarrage(closeBy: true);
					LaceWithNeedles();
				}
			}
			if (!alreadyHit.TryGetValue(j, out var value))
			{
				value = (alreadyHit[j] = new HashSet<object>());
			}
			LandHit(hit, value);
		}
		overlay.time = time;
		if (time >= EndOf(move) && !ended)
		{
			ended = true;
			End(0.32f);
			onFinished?.Invoke();
		}
	}

	private void LandHit(Hit h, HashSet<object> struck)
	{
		struckBefore.Clear();
		struckBefore.UnionWith(struck);
		h.blow.color = current.color;
		Vector3 centre = Position + FacingRotation * h.offset;
		if (game.Strike(centre, h.radius, h.blow, struck) == 0)
		{
			return;
		}
		Landed();
		if (h.struck == null)
		{
			return;
		}
		foreach (object item in struck)
		{
			if (!struckBefore.Contains(item))
			{
				h.struck(item);
			}
		}
	}

	private void Landed()
	{
		float num = game.TalentValue("ReimuCriticalIntuition");
		if (num > 0f)
		{
			game.SharpenIntuition(num);
		}
	}

	public Vector3 Travel(float dt, out bool falling)
	{
		falling = false;
		if (current == null || dt <= 0f)
		{
			return Vector3.zero;
		}
		float t = Mathf.Min(travelTime + dt * playbackSpeed, Mathf.Max(time, travelTime), current.to);
		Vector3 vector = (clip.TravelAt(t) - clip.TravelAt(travelTime)) * rig.scale;
		travelTime = t;
		Vector3 centre;
		float radius;
		Vector3 feet;
		if (current.reach > 0f && travelTime <= current.reachedAt)
		{
			vector *= reachScale;
		}
		else if (vector.z > 0f && game.FindTarget(out centre, out radius, out feet))
		{
			Vector3 vector2 = feet - Position;
			vector2.y = 0f;
			float num = vector2.magnitude - radius;
			if (num < 1f && Vector3.Dot(vector2.normalized, facing) > 0.3f)
			{
				vector.z *= Mathf.Clamp01((num - 0.5f) / 0.5f);
			}
		}
		Vector3 result = FacingRotation * vector / dt;
		if (current.airborne && !grounded)
		{
			falling = true;
			float y;
			if (time < 0.28f)
			{
				y = Mathf.Lerp(3.4f, 0f, time / 0.28f);
			}
			else
			{
				y = ((time < 0.36f) ? (-1.5f) : (-19f));
			}
			result.y = y;
		}
		return result;
	}

	private void DrawBlow(Hit h)
	{
		switch (h.with)
		{
		case With.Gohei:
			DrawGohei(h);
			break;
		case With.LeftHand:
			DrawLimb(h, "leftHand", "leftUpperArm", 0.2f);
			break;
		case With.BothHands:
			DrawLimb(h, "leftHand", "leftUpperArm", 0.2f);
			DrawLimb(h, "rightHand", "rightUpperArm", 0.2f);
			break;
		case With.Feet:
			DrawLimb(h, "leftToes", "leftUpperLeg", 0.3f);
			DrawLimb(h, "rightToes", "rightUpperLeg", 0.3f);
			break;
		}
	}

	private void DrawGohei(Hit h)
	{
		int num = outer.Length;
		Quaternion facingRotation = FacingRotation;
		Vector3 vector = clip.TravelAt(time) * rig.scale;
		for (int i = 0; i < num; i++)
		{
			float t = Mathf.Lerp(h.time - 0.13f, h.time + 0.09f, (float)i / ((float)num - 1f));
			rig.GoheiPose(clip, t, out var grip, out var dir);
			Vector3 vector2 = clip.TravelAt(t) * rig.scale - vector;
			float num2 = (current.floats ? 0.32999998f : 0f);
			Vector3 vector3 = grip - new Vector3(0f, 1.15f + num2, 0f);
			vector3.y *= 0.5f;
			Vector3 normalized = (dir * 0.8f + vector3.normalized * 0.45f).normalized;
			inner[i] = grip + vector2 + normalized * 0.12f;
			outer[i] = grip + vector2 + normalized * (0.62f + h.extraLength);
		}
		for (int j = 0; j < 3; j++)
		{
			Vector3 vector4 = outer[0];
			Vector3 vector5 = inner[0];
			for (int k = 1; k < num - 1; k++)
			{
				Vector3 vector6 = outer[k];
				Vector3 vector7 = inner[k];
				outer[k] = (vector4 + vector6 * 2f + outer[k + 1]) * 0.25f;
				inner[k] = (vector5 + vector7 * 2f + inner[k + 1]) * 0.25f;
				vector4 = vector6;
				vector5 = vector7;
			}
		}
		ToWorld(facingRotation);
		h.blow.cutDirection = outer[num - 1] - outer[0];
		game.fx.Brush(inner, outer, current.color, 0.26f + 0.06f * h.power, 1.4f + 0.5f * h.power, game.player);
	}

	private void DrawLimb(Hit h, string end, string root, float beyond)
	{
		int num = outer.Length;
		Vector3 vector = clip.TravelAt(time) * rig.scale;
		for (int i = 0; i < num; i++)
		{
			float t = Mathf.Lerp(h.time - 0.11f, h.time + 0.03f, (float)i / ((float)num - 1f));
			Vector3 vector2 = clip.TravelAt(t) * rig.scale - vector;
			Vector3 vector3 = rig.BonePose(clip, t, end, out var w);
			Vector3 normalized = (vector3 - rig.BonePose(clip, t, root, out w)).normalized;
			Vector3 vector4 = Vector3.Cross(normalized, Vector3.right).normalized * (0.1f + 0.06f * h.power);
			inner[i] = vector3 + vector2 - normalized * 0.3f + vector4;
			outer[i] = vector3 + vector2 + normalized * beyond - vector4 * 0.6f;
		}
		ToWorld(FacingRotation);
		h.blow.cutDirection = outer[num - 1] - outer[num - 6];
		game.fx.Sweep(inner, outer, 0.24f, game.player);
	}

	private void ToWorld(Quaternion q)
	{
		for (int i = 0; i < outer.Length; i++)
		{
			inner[i] = Position + q * inner[i];
			outer[i] = Position + q * outer[i];
		}
	}

	public void Schedule(float seconds, Action what)
	{
		scheduled.Add(new Scheduled
		{
			at = Time.time + seconds,
			run = what
		});
	}

	private void RunScheduled()
	{
		for (int i = 0; i < scheduled.Count; i++)
		{
			if (Time.time >= scheduled[i].at)
			{
				Action run = scheduled[i].run;
				scheduled.RemoveAt(i--);
				run();
			}
		}
	}

	public void UpdateSurroundings(float dt)
	{
		dt *= game.fx.Stillness;
		RunScheduled();
		seals.Update(dt);
		UpdateGohei(dt);
		UpdateVolley(dt);
		UpdateAnswers(dt);
		UpdateOrbs(dt);
		UpdatePushed(dt);
		UpdateWaves(dt);
		UpdateHeldAmulet();
		UpdatePointing(dt);
	}

	public void ClearAll()
	{
		scheduled.Clear();
		seals.Clear();
		pushed.Clear();
		waves.Clear();
		EndVolley();
		ForgetAnswers();
		ClearOrbs();
		if (border != null)
		{
			border.dead = true;
			border = null;
		}
		if (held != null)
		{
			held.free = true;
			held = null;
		}
		StopFloating(gently: false);
		thrown = false;
		grownOrb = null;
	}
}
