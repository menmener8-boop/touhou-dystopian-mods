// Director.cs (Remilia): THE MOVES: what each attack and skill does, and when it hits.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

public class Director
{
	private class Flight
	{
		public object who;

		public Vector3 from;

		public Vector3 way;

		public float far;

		public float age;
	}

	private class Drawn
	{
		public object who;

		public Vector3 from;

		public Vector3 to;
	}

	private enum Flying
	{
		Bursts,
		Pierces,
		Falls
	}

	private class Javelin
	{
		public Flying kind;

		public Fx.Spear spear;

		public Fx.Comet comet;

		public Vector3 tip;

		public Vector3 way;

		public float speed;

		public float length;

		public float left;

		public float flown;

		public float stands = -1f;

		public Vector3 ends;

		public Vector3 digs;

		public readonly HashSet<object> struck = new HashSet<object>();

		public int paid;

		public float size = 1f;

		public float extra;

		public readonly List<object> carried = new List<object>();

		public readonly List<object> wounded = new List<object>();
	}

	private class Heart
	{
		public float stuns;

		public Fx.HeartWave wave;

		public Vector3 from;

		public float age;

		public float far;

		public Blow blow;

		public readonly HashSet<object> struck = new HashSet<object>();
	}

	private class Volley
	{
		public object who;

		public Vector3 heart;

		public float age;

		public float loosed = -1f;

		public float fade = 1f;

		public int landed;

		public Blow blow;

		public int count;

		public Vector3[] way;

		public float[] far;
	}

	private class Prey
	{
		public object who;

		public float left;

		public Fx.Mark mark;
	}

	private class Wound
	{
		public object who;

		public float left;

		public float next;
	}

	private struct Scheduled
	{
		public float at;

		public Action run;
	}

	private const float BowIsDrawn = 0.945f;

	public const float AimsAtLeast = 0.3f;

	public const float AimsAtMost = 4f;

	private const float LooksDown = 0.4f;

	public bool strikes;

	private float aimedFor;

	private bool aimed;

	private Vector3 aimAt;

	private object aimOn;

	private float overShoulder;

	private bool handedOver;

	public const float AimsFrom = 15f;

	private Fx.Crosshair crosshair;

	private static readonly string[] seats = new string[15]
	{
		"leftFoot", "rightFoot", "leftLowerLeg", "rightLowerLeg", "hips", "leftUpperLeg", "rightUpperLeg", "chest", "leftUpperArm", "rightUpperArm",
		"leftLowerArm", "rightLowerArm", "leftHand", "rightHand", "neck"
	};

	private readonly List<Vector3> body = new List<Vector3>();

	private float shownBlood;

	private float flares;

	private const float BiteThrows = 0.17f;

	private const float BiteHolds = 0.265f;

	private const float BitePulls = 0.3f;

	private const float BiteImpales = 0.462f;

	private const float BiteRises = 0.62f;

	private const float BiteBites = 0.8f;

	private const float BiteStill = 0.845f;

	private const float BiteEnds = 1.56f;

	private const float BiteClenches = 1.985f;

	private const float BiteBursts = 2.085f;

	private const float BiteReach = 9f;

	private const float BurstReach = 7.5f;

	private static readonly float[] draughts = new float[3] { 0.03f, 0.03f, 0.04f };

	private Fx.Tether rope;

	private Fx.Ember fist;

	private Vector3 bittenFrom;

	private Vector3 bittenAt;

	private float bittenLean;

	public readonly float[] chargeSteps = new float[3] { 0.45f, 1.05f, 1.75f };

	private const float StepsUpFrom = 16f;

	private const float StepsUpFromAfar = 40f;

	public const float GaleReach = 10f;

	public const float GaleWidth = 3.1f;

	private Fx.Comet comet;

	private const float SpearComes = 0.555f;

	private const float SheAims = 0.76f;

	private const float DiveBegins = 1.05f;

	private const float SpearLands = 1.2f;

	private const float SheLands = 1.262f;

	private const float DiveEnds = 1.262f;

	private Vector3 diveWay = Vector3.down;

	private Vector3 diveStrikes;

	private Vector3 diveGoes;

	private Fx.Ember ember;

	private float charged;

	private int stepReached;

	public int stepsOpen = 3;

	private Fx.Spear spear;

	private Move spearOf;

	private float spearLength;

	private bool spearReversed;

	private float spearBehind;

	private float spearGrows;

	private float spearAge;

	private float spearFades;

	private Vector3 spearWay;

	private static readonly Vector3 RodInRightHand = new Vector3(-0.037f, 0.077f, 0.996f);

	private object captive;

	private object launched;

	private bool lifted;

	private const float FlightReach = 6.5f;

	private const float FlightLasts = 0.34f;

	private readonly List<Flight> flights = new List<Flight>();

	private static readonly string[] fingers = new string[4] { "Index", "Middle", "Ring", "Little" };

	private const int TearPoints = 14;

	private int echo;

	private Fx.GreatClaw giant;

	private float giantAge;

	private const float GiantOut = 0.1f;

	private const float GiantGrabs = 0.17f;

	private const float GiantHome = 0.36f;

	private const float GiantLives = 0.52f;

	public const float GiantReach = 3f;

	private const float GiantHeight = 1.18f;

	private const float RunsFrom = 0.7f;

	private const float OneRun = 0.3f;

	private const float RunsTo = 1.3f;

	private const float SheStops = 1.56f;

	private const float WebTears = 1.9f;

	public const float RampageSeconds = 4f;

	private const int Runs = 13;

	public const float RampageReach = 14f;

	public const float RunDamage = 0.9f;

	public const float WebDamage = 3f;

	public const float RunHeals = 0.01f;

	public const float WebHeals = 0.02f;

	private const float OffTheMiddle = 0.55f;

	private int runs;

	private Vector3 huntCentre;

	private Vector3 runFrom;

	private Vector3 runTo;

	private object runPrey;

	private bool runStruck;

	private readonly HashSet<object> runHit = new HashSet<object>();

	private readonly HashSet<object> torn = new HashSet<object>();

	private readonly Dictionary<object, int> visited = new Dictionary<object, int>();

	private Fx.Web web;

	private const float DragTakes = 0.42f;

	public const float EncoreStuns = 2f;

	private const float DrawnAtMost = 2.6f;

	private float freeUntil = -1f;

	private float encoreUntil = -1f;

	private Vector3 encoreAt;

	private readonly List<Drawn> drawn = new List<Drawn>();

	private float drawnFor;

	private Vector3 rentAt;

	private const float TetherThrown = 0.245f;

	private const float TetherHolds = 0.345f;

	private const float TetherPulls = 0.42f;

	private const float TetherTaken = 0.6f;

	private const float TetherWinds = 0.85f;

	private const float TetherFalls = 1.005f;

	private const float TetherLands = 1.141f;

	private const float TetherStays = 1.72f;

	public const float TetherReach = 9f;

	private Fx.Tether tether;

	private object caught;

	private bool heavy;

	private Vector3 caughtAt;

	public const float CharismaReach = 4.4f;

	private const float GuardBursts = 0.845f;

	public Vector3[] hatHold;

	public Vector3 eye = new Vector3(0.034f, 0.066f, 0.125f);

	private const float MoonRises = 0.16f;

	private const float MoonArmed = 0.6f;

	private const float MoonAims = 0.9f;

	private const float MoonThrown = 1.215f;

	private const float SkyThrown = 1.052f;

	private const float SkyLeaves = 2.402f;

	private const float MoonSpear = 6.4f;

	private const float PiercingSpear = 8.2f;

	private const float SkySpear = 9f;

	public const float MoonBlast = 6.5f;

	public const float PiercingBlast = 6f;

	public const float SkyBlast = 9.5f;

	public const float PiercingReach = 24f;

	private const float PiercingWaits = 0.55f;

	private const float MoonWaits = 0.34f;

	private const float StandsAt = 28f;

	private const float GoesIn = 0.85f;

	private const float Tips = 7f;

	private Fx.Moon moon;

	private float moonAge;

	private float moonFade;

	private Fx.Spear great;

	private Move greatOf;

	private float greatLength;

	private float greatAge;

	private readonly List<Javelin> javelins = new List<Javelin>();

	private Vector3 moonTop;

	private const float PreyBlast = 1.35f;

	private bool weighed;

	public const float HeartReach = 9f;

	private const float HeartSize = 2.9f;

	private const float HeartMeets = 0.46f;

	private const float HeartGoes = 0.872f;

	private const float HeartFlies = 0.54f;

	private Fx.Token token;

	private readonly List<Heart> hearts = new List<Heart>();

	private const float SecondHeart = 0.3f;

	private const int FewestArrows = 48;

	private const int ArrowsInWave = 6;

	private const float ArrowsCalled = 0.22f;

	private const float ArrowsLoosed = 0.905f;

	private const float ArrowRadius = 5.4f;

	private Volley volley;

	public const float CastleReach = 5.2f;

	private const float CastleGoes = 0.238f;

	private const float CastleOpens = 1.05f;

	private const float CastleOut = 2.56f;

	private const float CastleBeats = 0.125f;

	private const float CastleLeaves = 2.795f;

	private Fx.Cross cross;

	public const int MostPrey = 3;

	public const float PreyLasts = 10f;

	public const float WingsReach = 7f;

	public const float PreyWeakness = 0.25f;

	public const float HuntingSpeed = 0.6f;

	private const float WingsOpen = 1.3f;

	private readonly List<Prey> prey = new List<Prey>();

	private readonly List<object> around = new List<object>();

	private readonly Dictionary<object, float> runOver = new Dictionary<object, float>();

	private Fx.GreatWings wings;

	private float wingsAge;

	private float wingsFade;

	private float beat;

	private readonly Dictionary<string, float> faceIs = new Dictionary<string, float>();

	private static readonly string[] faceParts = new string[11]
	{
		"a", "i", "u", "o", "eh", "joy", "fun", "angry", "sorrow", "blink",
		"wide"
	};

	public readonly BloodMeter blood = new BloodMeter();

	private int paid;

	public int wager = 1;

	private float swell = 1f;

	private float boost;

	public Func<string, bool> release;

	public Action<string> bloodDoes;

	private static readonly Dictionary<string, string> titles = new Dictionary<string, string>();

	public bool dashDrinks = true;

	public const float ReserveSpares = 0.15f;

	public const float ReserveKeeps = 1f;

	public const float RacingStrikes = 0.3f;

	public const float RacingSteps = 0.25f;

	public const float ChargingFaster = 0.6f;

	public const float GrandCastleCosts = 40f;

	public const float GrandCastleSize = 1.35f;

	private const float GiantIsWider = 0.6f;

	public const float ImpaledFor = 5f;

	public const int SlamDrinks = 2;

	private readonly Dictionary<object, float> impaled = new Dictionary<object, float>();

	private float slamFed;

	public const float BlockGives = 1f;

	public const float CounterStuns = 2f;

	private bool answered;

	public const float BleedsFor = 3f;

	private const float BleedEvery = 0.5f;

	private readonly List<Wound> wounds = new List<Wound>();

	public readonly World game;

	public readonly Pack pack;

	public readonly Rig rig;

	public readonly Overlay overlay;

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

	public Func<bool> goesOn;

	private const float WaitsForNext = 0.1f;

	public Action<Move> onBegin;

	public Func<bool> standing;

	private readonly HashSet<int> done = new HashSet<int>();

	private readonly Dictionary<int, HashSet<object>> alreadyHit = new Dictionary<int, HashSet<object>>();

	private readonly HashSet<object> struckBefore = new HashSet<object>();

	private Clip clip;

	private float reachScale = 1f;

	private float raised = 1f;

	private bool ended;

	public bool holding;

	public float headroom = 999f;

	private Pause paused;

	private float pausedFor;

	public bool exact;

	private readonly List<Scheduled> scheduled = new List<Scheduled>();

	public bool Aiming { get; private set; }

	public int ChargeLevel => stepReached;

	private Vector3 SpearWay
	{
		get
		{
			if (spear == null)
			{
				return facing;
			}
			return spear.Along;
		}
	}

	private Vector3 SpearMiddle
	{
		get
		{
			if (spear == null)
			{
				return Grip(left: false);
			}
			return (spear.tail + spear.tip) * 0.5f;
		}
	}

	private Vector3 HeadInTheAir => (Vector3.up * 1.9f + facing).normalized;

	public bool Rampaging
	{
		get
		{
			if (current != null && current.clip == "Demon" && time >= 0.7f)
			{
				return time < 1.3f;
			}
			return false;
		}
	}

	public bool PassesThrough => prey.Count > 0;

	public int PreyCount => prey.Count;

	private bool IsDemon
	{
		get
		{
			if (current != null)
			{
				return current.clip == "Demon";
			}
			return false;
		}
	}

	public bool HasWheel => Has("BloodWheel");

	public bool HasDashChoice => Has("KillingRend");

	public float AttackSpeed
	{
		get
		{
			if (current == null || (current.kind != Trick.Combo && current.kind != Trick.Dash && current.kind != Trick.Air && current.kind != Trick.Grap) || !Has("RacingBlood"))
			{
				return 1f;
			}
			return 1f + 0.3f * blood.Share;
		}
	}

	public float StepSpeed
	{
		get
		{
			if (!Has("RacingBlood"))
			{
				return 1f;
			}
			return 1f + 0.25f * blood.Share;
		}
	}

	public float ChargeSpeed
	{
		get
		{
			if (!Has("ChargingBlood"))
			{
				return 1f;
			}
			return 1f + 0.6f * blood.Share;
		}
	}

	public bool Untouchable
	{
		get
		{
			if (current != null && current.safeTo > 0f && time >= current.safeFrom)
			{
				return time <= current.safeTo;
			}
			return false;
		}
	}

	private Quaternion FacingRotation => Quaternion.LookRotation(facing);

	private Vector3 Position => game.player.position;

	public float Pace
	{
		get
		{
			float num = (Aiming ? 0f : game.fx.Stillness);
			if (current != null)
			{
				foreach (Pause pause in current.pauses)
				{
					num *= pause.PaceAt(time);
				}
			}
			return num;
		}
	}

	private static bool AimsInTheAir(Move m)
	{
		if (m != null)
		{
			if (!(m.clip == "Slam"))
			{
				return m.clip == "Skyfall";
			}
			return true;
		}
		return false;
	}

	private static float AimEnds(Move m)
	{
		if (!(m.clip == "Slam"))
		{
			return 1.052f;
		}
		return 1.05f;
	}

	private Vector3 AimedPoint()
	{
		if (aimed)
		{
			return aimAt;
		}
		if (!game.AimPoint(current.clip == "Slam", out aimAt, out aimOn))
		{
			aimAt = game.GroundBelow(Position + facing * 8f + Vector3.up);
			aimOn = null;
		}
		return aimAt;
	}

	private void ForgetAim()
	{
		Aiming = (aimed = (strikes = false));
		aimedFor = 0f;
	}

	private void AimBeforehand(Vector3 at)
	{
		aimed = true;
		aimAt = game.PlaceToStand(at);
	}

	private bool WaitsForAim(float dt, float step)
	{
		if (!AimsInTheAir(current) || aimed || time + step < 0.945f)
		{
			return false;
		}
		if (!Aiming)
		{
			Aiming = true;
			strikes = false;
			aimedFor = 0f;
			time = 0.945f;
			overlay.Play(pack["Aim"], 0f, 0.16f);
			game.PlaySound("aim");
		}
		aimedFor += dt;
		AimedPoint();
		if (current.clip == "Skyfall")
		{
			SpearWaits(0.375f - 0.375f * Mathf.Cos(aimedFor * 2.8f));
		}
		if ((strikes || aimedFor >= 4f) && aimedFor >= 0.3f)
		{
			Aiming = false;
			aimed = true;
			crosshair?.Close();
			overlay.Play(clip, time, 0.07f);
			game.PlaySound("aim_set");
			return false;
		}
		overlay.time = Mathf.Repeat(aimedFor, pack["Aim"].Length);
		return true;
	}

	private void UpdateAiming(float dt)
	{
		bool flag = AimsInTheAir(current) && time > 0.4f && time < ((current.clip == "Slam") ? 1.0699999f : 2.24f);
		if (flag && overShoulder <= 0f)
		{
			Vector3 first;
			if (aimed)
			{
				first = aimAt;
			}
			else
			{
				first = ((game.FindTarget(out var _, out var _, out var feet) && Flat(feet - Position).magnitude > 1.5f) ? feet : (Position + facing * 10f));
			}
			game.BeginAim(BodyAt(time), first);
			handedOver = false;
		}
		overShoulder = Mathf.MoveTowards(overShoulder, flag ? 1f : 0f, dt * (flag ? 3.2f : 4.5f));
		if ((overShoulder > 0f) | flag)
		{
			Transform transform = rig.bone[0];
			game.LookOverHer(transform ? (transform.position + Vector3.up * (0.25f * rig.scale)) : (Position + Vector3.up), Fx.Smooth(overShoulder), flag && !aimed);
		}
		if (flag && aimed && !handedOver)
		{
			handedOver = true;
			game.KeepLookingThere();
		}
		game.HoldTheView(flag || (current != null && current.clip == "Castle"));
		if (!AimsInTheAir(current) || !(time > 0.62f) || aimed)
		{
			if (crosshair != null && !crosshair.closes)
			{
				crosshair.gone = true;
			}
			crosshair = null;
			return;
		}
		if (crosshair == null)
		{
			crosshair = game.fx.ShowCrosshair(new Fx.Crosshair());
		}
		crosshair.place = AimedPoint();
		crosshair.reach = ((current.clip == "Slam") ? 5.2f : 9.5f) * swell;
		crosshair.onSomebody = aimOn != null;
		crosshair.left = (Aiming ? (1f - aimedFor / 4f) : 1f);
	}

	public void Flare(float power)
	{
		flares = Mathf.Max(flares, power);
	}

	private void UpdateAura(float dt)
	{
		flares = Mathf.MoveTowards(flares, 0f, dt * 2.6f);
		shownBlood = Mathf.MoveTowards(shownBlood, blood.Share, dt * ((blood.Share > shownBlood) ? 0.9f : 1.8f));
		bool flag = current != null && (current.clip == "Castle" || Rampaging);
		body.Clear();
		string[] array = seats;
		foreach (string b in array)
		{
			Transform transform = rig.bone[rig.pack.IndexOf(b)];
			if ((bool)transform)
			{
				body.Add(transform.position);
			}
		}
		Transform transform2 = rig.bone[rig.pack.IndexOf("hips")];
		game.fx.Bloodlust(body, transform2 ? transform2.position : (Position + Vector3.up * (0.75f * rig.scale)), game.GroundBelow(Position + Vector3.up * 0.3f), flag ? 0f : shownBlood, rig.scale, flag ? 0f : flares, dt);
	}

	// ---- Grab ----
	private void VampiresBite()
	{
		Move move = Add("RemiliaGrap", "Bite", 0f, 3.45f, Trick.Grap, 2.42f, 2.34f);
		move.rest = 0.8f;
		move.through = true;
		move.cues.Add(new Cue(0.17f, ThrowRope));
		move.cues.Add(new Cue(0.265f, RopeCatches));
		move.cues.Add(new Cue(0.3f, () =>
		{
			game.PlaySound("tether_pull");
		}));
		Hit hit = new Hit(0.462f, With.Nothing, 1f, 1.1f, 0.85f, Trick.Grap, 0f, 1.4f)
		{
			sound = "impale",
			shake = 0.8f
		};
		hit.blow.silent = true;
		move.hits.Add(hit);
		move.cues.Add(new Cue(0.462f, GoesThrough));
		Hit hit2 = new Hit(0.8f, With.Nothing, 0.8f, 1.1f, 0.75f, Trick.Grap, 0f)
		{
			sound = "bite",
			shake = 0.4f
		};
		hit2.blow.silent = true;
		move.hits.Add(hit2);
		move.cues.Add(new Cue(0.77000004f, () =>
		{
			game.fx.Jaws(Throat() + facing * 0.05f, facing, 0.95f);
			game.fx.Dim(0.5f, 1.45f, 0.12f);
			game.fx.Seal(game.GroundBelow(Position + facing * 0.4f) + Vector3.up * 0.04f, Fx.Floor, 1.7f, 1.3f, 1.5f, 0f, 130f);
		}));
		for (int num = 0; num < 3; num++)
		{
			int n = num;
			float num2 = 1f + 0.21f * (float)num;
			Hit hit3 = new Hit(num2, With.Nothing, 0.7f, 1.1f, 0.75f, Trick.Grap, 0f, 0.6f)
			{
				sound = "drink"
			};
			hit3.blow.silent = true;
			hit3.blow.unpaid = true;
			move.hits.Add(hit3);
			move.cues.Add(new Cue(num2, () =>
			{
				if (caught != null)
				{
					game.fx.Draught(Lips(), game.GroundBelow(Position), Position + Vector3.up * 0.95f, n);
					float num3 = Worth("DeepBite");
					game.Heal(draughts[n] * (1f + num3), caught);
					if (num3 > 0f && IsPrey(caught))
					{
						blood.Add(num3 * 5f / (float)draughts.Length);
						game.fx.Spill(Position + Vector3.up * 0.95f, Vector3.up * 2f, 10, 1.2f);
					}
				}
			}));
		}
		move.cues.Add(new Cue(1.6199999f, () =>
		{
			game.fx.Spill(Lips(), Vector3.up * 2.2f - facing * 1.2f, 20, 1.5f);
		}));
		move.cues.Add(new Cue(1.8f, EyesFlash));
		move.cues.Add(new Cue(1.985f, FistCloses));
		move.cues.Add(new Cue(2.055f, () =>
		{
			game.StepBack(2.6f, 0.9f, 0.3f);
		}));
		Hit hit4 = new Hit(2.085f, With.Nothing, 1.6f, 1.5f, 0.9f, Trick.Grap, 0f, 1.8f)
		{
			sound = "crash",
			shake = 1.6f
		};
		hit4.blow.silent = true;
		move.hits.Add(hit4);
		move.cues.Add(new Cue(2.0870001f, BurstsInside));
		move.cues.Add(new Cue(2.72f, () =>
		{
			game.fx.Spill(Grip(left: true), -Vector3.Cross(facing, Vector3.up) * -4f + Vector3.up * 0.6f, 12, 1.2f);
		}));
	}

	private void ThrowRope()
	{
		caught = target;
		heavy = false;
		if (caught == null || !game.CentreOf(caught, out caughtAt) || (caughtAt - Position).magnitude > 9f)
		{
			caught = null;
			caughtAt = Position + facing * 3.4f + Vector3.up;
		}
		Vector3 vector = Grip(left: false);
		rope = game.fx.Throw(new Fx.Tether
		{
			hand = vector,
			end = caughtAt,
			reach = 0f,
			grip = 0f,
			girth = ((caught != null) ? (game.RadiusOf(caught) + 0.04f) : 0.3f)
		});
		game.fx.Glint(vector, 0.45f, Fx.Pale, 4f, 0.16f);
		game.fx.Ring(vector + facing * 0.2f, Quaternion.LookRotation(facing), 0.05f, 0.55f, 0.2f, Fx.Blood, 2.6f);
		game.PlaySound("tether");
	}

	private void RopeCatches()
	{
		if (caught != null)
		{
			game.CentreOf(caught, out caughtAt);
			captive = caught;
			lifted = game.CanBePushed(caught) && game.Seize(caught);
			heavy = !lifted;
			game.ShakeScreen(0.2f);
		}
		bittenFrom = caughtAt;
		game.fx.Burst(caughtAt, 0.7f, Fx.Blood, 3f, 0.18f);
		game.fx.Spill(caughtAt, Vector3.up, 8, 1f);
	}

	private void UpdateRope(float dt)
	{
		if (rope == null)
		{
			return;
		}
		if (current == null || current.clip != "Bite" || time > 0.462f)
		{
			rope.alpha -= dt * 11f;
			if (rope.alpha <= 0f)
			{
				rope.gone = true;
				rope = null;
			}
		}
		else
		{
			rope.hand = Grip(left: false);
			rope.reach = Fx.Out((time - 0.17f) / 0.07999998f);
			rope.grip = Fx.Out((time - 0.265f + 0.03f) / 0.06f);
			rope.end = ((caught != null && game.CentreOf(caught, out var centre)) ? centre : caughtAt);
			float num = 1f - Mathf.Clamp01((time - 0.17f) / 0.1f);
			rope.slack = Vector3.Cross(Vector3.up, facing) * (0.35f * num * Mathf.Sin(time * 60f)) + Vector3.up * (0.2f * num);
		}
	}

	private void GoesThrough()
	{
		Vector3 vector = Grip(left: true);
		Vector3 vector2 = vector + facing * 0.06f;
		Vector3 vector3 = Vector3.Cross(Vector3.up, facing);
		game.fx.Flash(Fx.Blood, 0.16f, 0.12f);
		game.fx.Burst(vector, 1f, Fx.Scarlet, 3.4f, 0.2f);
		game.fx.Glint(vector, 1f, Fx.Pale, 4.8f, 0.2f);
		game.fx.ThrustTrail(vector - facing * 0.7f, vector + facing * 1.9f, 0.26f, 0.24f);
		for (int i = 0; i < 7; i++)
		{
			float f = (float)i * 2.399f;
			Vector3 way = Quaternion.AngleAxis((i == 0) ? 0f : (18f + 6f * (float)i), vector3 * Mathf.Sin(f) - Vector3.up * Mathf.Cos(f)) * facing;
			game.fx.Thorn(vector2, way, (i == 0) ? 1.35f : 0.85f, 0.11f, 0.006f * (float)i, 0.03f);
		}
		game.fx.AirRing(vector2, facing, 0.8f, 0f);
		game.fx.Spill(vector2, facing * 6f + Vector3.up, 34, 2f);
		game.PlaySound("claw1", 1f, 0.7f);
	}

	private void KeepTheHandIn()
	{
		if (caught != null && !(time < 0.462f) && !(time > 2.085f) && game.CentreOf(caught, out var centre))
		{
			float weight = Fx.Smooth((time - 0.462f) / 0.1f);
			Vector3 vector = Vector3.Cross(Vector3.up, facing);
			float num = Mathf.Lerp(0.035f, -0.045f, Fx.Smooth((time - 1.66f) / 0.26f));
			Vector3 vector2 = centre + Vector3.up * 0.1f + facing * num;
			rig.ReachArm(left: true, vector2, facing + vector * 0.1f + Vector3.up * 0.1f, vector - Vector3.up * 0.5f, vector2 - facing * 0.3f - vector * 0.32f - Vector3.up * 0.3f, weight);
		}
	}

	private void FistCloses()
	{
		Vector3 vector = Grip(left: true);
		game.fx.Ring(vector, game.fx.Facing(vector), 0.7f, 0.06f, 0.1f, Fx.Blood, 3.2f);
		game.fx.Glint(vector, 0.8f, Fx.Pale, 4.6f, 0.12f);
		for (int i = 0; i < 6; i++)
		{
			Vector3 normalized = (UnityEngine.Random.onUnitSphere + facing * 0.6f + Vector3.up * 0.2f).normalized;
			game.fx.Thorn(vector, normalized, UnityEngine.Random.Range(0.55f, 0.9f), 0.075f, 0.008f * (float)i, 0.05f);
		}
		game.PlaySound("clench");
		game.ShakeScreen(0.4f);
	}

	private void BurstsInside()
	{
		Vector3 vector = Grip(left: true);
		float far = game.RoomTowards(Position, facing, 7.5f);
		game.fx.RedExplosion(vector, 1.35f, game.GroundBelow(vector));
		if (captive != null && lifted && game.CentreOf(captive, out var centre))
		{
			flights.Add(new Flight
			{
				who = captive,
				from = centre,
				way = (facing + Vector3.up * 0.09f).normalized,
				far = far
			});
			captive = null;
			lifted = false;
		}
		else
		{
			Release(Vector3.zero);
		}
	}

	private static Vector3 Flat(Vector3 v)
	{
		return new Vector3(v.x, 0f, v.z);
	}

	private Vector3 Embraced(out float lean)
	{
		if (time > 0.845f)
		{
			float num = Fx.Smooth((time - 1.56f - 0.02f) / 0.17f);
			lean = Mathf.Lerp(bittenLean, 5f, num);
			return bittenAt - facing * (0.13f * num);
		}
		float y = game.GroundBelow(Position).y;
		Vector3 vector = Position + facing * (Vector3.Dot(GripAt(0.462f, left: true) - Position, facing) - 0.1f);
		vector.y = y + 1.02f;
		if (time < 0.462f)
		{
			float num2 = Mathf.Clamp01((time - 0.3f) / 0.162f);
			num2 = num2 * num2 * (2.2f - 1.2f * num2);
			lean = 26f * Mathf.Sin(MathF.PI * Mathf.Min(1f, num2 * 1.1f));
			return Bend(bittenFrom, (bittenFrom + vector) * 0.5f + Vector3.up * 0.35f, vector, num2);
		}
		float num3 = Mathf.Sin(MathF.PI * Mathf.Clamp01((time - 0.462f) / 0.24f));
		float t = Fx.Smooth((time - 0.62f) / 0.16000003f);
		lean = (bittenLean = Mathf.Lerp(11f * num3, -11f, t));
		Vector3 vector2 = Vector3.Cross(Vector3.up, facing);
		Vector3 vector3 = Quaternion.AngleAxis(11f, vector2) * Vector3.up;
		Vector3 b = Lips() + facing * 0.06f - vector2 * 0.05f - vector3 * 0.42f;
		b.y = Mathf.Clamp(b.y, y + 0.93f, y + 1.12f);
		return bittenAt = Vector3.Lerp(vector + facing * (0.05f * num3), b, t);
	}

	private Vector3 Lips()
	{
		Transform transform = rig.bone[rig.pack.IndexOf("head")];
		if (!transform)
		{
			return Position + Vector3.up * 1.2f;
		}
		return transform.position + rig.UprightRotation(rig.pack.IndexOf("head")) * (new Vector3(0f, 0.012f, 0.115f) * rig.scale);
	}

	private Vector3 Throat()
	{
		Quaternion turned;
		return Vector3.Lerp(Lips(), PointAt(0.85f, "head", out turned) + turned * (new Vector3(0f, 0f, 0.13f) * rig.scale), 0.6f);
	}

	private void UpdateBite(float dt)
	{
		UpdateRope(dt);
		int num;
		if (current != null)
		{
			num = ((current.clip == "Bite") ? 1 : 0);
			if (num != 0)
			{
				KeepTheHandIn();
			}
		}
		else
		{
			num = 0;
		}
		float num2 = ((num != 0 && caught != null) ? Mathf.Clamp01((time - 1.68f) / 0.4050001f) : 0f);
		if (num2 > 0f && num2 < 1f)
		{
			fist = fist ?? game.fx.Kindle(new Fx.Ember
			{
				at = Grip(left: true)
			});
			fist.at = Grip(left: true);
			fist.full = num2 * 1.4f;
			game.fx.Gather(fist.at, num2, time);
		}
		else if (fist != null)
		{
			fist.gone = true;
			fist = null;
		}
		if (num != 0 && time > 0.8f && time < 1.56f && caught != null)
		{
			Vector3 vector = Lips();
			Vector3 vector2 = (game.CentreOf(caught, out var centre) ? centre : (vector - Vector3.up * 0.3f));
			float thirst = Fx.Smooth((time - 0.8f) / 0.12f) * (1f - Fx.Smooth((time - 1.56f + 0.1f) / 0.1f));
			game.fx.DrinkFrom(vector, vector2, vector, time, thirst);
		}
	}

	private void DropTheBitten()
	{
		if (rope != null)
		{
			rope.gone = true;
			rope = null;
		}
		if (fist != null)
		{
			fist.gone = true;
			fist = null;
		}
	}

	// ---- Charge attacks ----
	private void ChargeAttacks()
	{
		Move move = Add("RemiliaCharge", "Charge", 0f, 1.6f, Trick.Holding, 1.6f, 0.3f);
		move.holdFrom = 0.4f;
		move.holdTo = 1.6f;
		move.rest = 0.7f;
		move = Add("RemiliaCharge1", "Gale", 0f, 1.9f, Trick.Holding, 1.05f, 0.8f);
		move.color = Fx.Pale;
		move.joins = 0.08f;
		move.cues.Add(new Cue(0.1f, () =>
		{
			game.StepBack(2.6f, 1.5f, 0.15f);
		}));
		move.cues.Add(new Cue(0.292f, () =>
		{
			game.fx.ImpactFrame(Grip(left: false) + facing * 0.1f, 2.3f, 0.062f);
		}));
		move.cues.Add(new Cue(0.345f, () =>
		{
			game.fx.Shockwave(Grip(left: false), facing, 10f, 3.1f, game.GroundBelow(Position).y);
		}));
		for (int num = 0; num < 5; num++)
		{
			Hit hit = new Hit(0.35f + 0.022f * (float)num, With.Nothing, 2.8f, 1.3f + 0.42f * (float)num, 1.4f + 2f * (float)num, Trick.Holding, 0f, 1.7f)
			{
				part = 1
			};
			hit.Push(4f);
			hit.blow.stagger = 1.8f;
			hit.blow.effectSize = 0.75f;
			if (num == 0)
			{
				hit.sound = "haymaker";
				hit.shake = 1.7f;
			}
			move.hits.Add(hit);
		}
		move = Add("RemiliaCharge2", "Impale", 0f, 2.15f, Trick.Holding, 1.35f, 1.18f);
		move.joins = 0.08f;
		move.reach = 2.15f;
		move.reachedAt = 0.3f;
		move.cues.Add(new Cue(0.03f, () =>
		{
			TakeSpear(2.7f, 0.36f, 0.12f);
		}));
		move.cues.Add(new Cue(0.1f, StepsUpToThem));
		move.cues.Add(new Cue(0.11f, () =>
		{
			game.fx.SpearIsBorn(SpearMiddle, SpearWay, 2.7f);
		}));
		move.cues.Add(new Cue(0.29f, Thrust));
		move.cues.Add(new Cue(0.44f, () =>
		{
			game.StepBack(2.2f, 0.95f, 0.35f);
		}));
		move.cues.Add(new Cue(0.52f, () =>
		{
			game.fx.Dim(0.34f, 0.55f, 0.5f);
		}));
		move.cues.Add(new Cue(0.8f, () =>
		{
			game.StepBack(4.6f, 1.05f, 1.5f);
		}));
		move.cues.Add(new Cue(0.835f, SpearBursts));
		move.cues.Add(new Cue(1.1f, SpendSpear));
		move.hits.Add(new Hit(0.302f, With.Nothing, 1.6f, 1f, 1.9f, Trick.Holding, 0f, 1.1f)
		{
			sound = "impale",
			shake = 0.5f,
			struck = (object who) =>
			{
				RememberImpaled(who);
				Impaled(who);
			}
		});
		Hit hit2 = new Hit(0.862f, With.Nothing, 3f, 2.3f, 2.5f, Trick.Holding, 0f, 1.8f)
		{
			sound = "burst",
			shake = 1f
		};
		hit2.blow.shove = (object who) => (who != launched) ? 4.5f : 0f;
		hit2.blow.stagger = 2f;
		hit2.blow.silent = true;
		move.hits.Add(hit2);
		move = Add("RemiliaCharge3", "Slam", 0f, 3.1f, Trick.Holding, 2.35f, 2.15f);
		move.safeFrom = 0.225f;
		move.safeTo = 1.3219999f;
		move.joins = 0.06f;
		move.through = true;
		move.tags = new string[1] { "IgnoreCollision" };
		move.cues.Add(new Cue(0.1f, () =>
		{
			game.StepBack(2.2f, 0.85f);
		}));
		move.cues.Add(new Cue(0.225f, TakesOff));
		move.cues.Add(new Cue(0.555f, () =>
		{
			TakeSpear(4.6f, 0.34f, 0.2f, reversed: true);
		}));
		move.cues.Add(new Cue(0.605f, () =>
		{
			game.fx.SpearIsBorn(SpearMiddle, SpearWay, 3.2f);
		}));
		move.cues.Add(new Cue(0.7f, () =>
		{
			game.fx.Dim(0.42f, 0.56f, 0.3f);
		}));
		move.cues.Add(new Cue(0.99f, () =>
		{
			game.StepBack(4.4f, 0.42f);
		}));
		move.cues.Add(new Cue(1.05f, ComesDown));
		move.cues.Add(new Cue(1.128f, BreaksTheSoundBarrier));
		move.cues.Add(new Cue(1.2f, SlamDrinksBlood));
		move.cues.Add(new Cue(1.2f, SpearStrikesGround));
		move.cues.Add(new Cue(1.262f, LandsLikeAHero));
		move.cues.Add(new Cue(1.46f, () =>
		{
			game.StepBack(0.8f, 0.8f);
		}));
		move.cues.Add(new Cue(2.02f, SpendSpear));
		Hit hit3 = new Hit(1.262f, With.Nothing, 7.4f, 5.2f, 0.6f, Trick.Holding, 0f, 2.4f)
		{
			sound = "slam",
			shake = 2.4f
		};
		hit3.offset.y = 0.8f;
		hit3.blow.stagger = 3f;
		hit3.blow.more = MoreForTheImpaled;
		hit3.blow.silent = true;
		move.hits.Add(hit3);
		Hit hit4 = new Hit(1.4f, With.Nothing, 0.8f, 7.2f, 0.6f, Trick.Holding, 0f, 0.8f);
		hit4.offset.y = 0.8f;
		hit4.blow.silent = true;
		move.hits.Add(hit4.Push(2.6f, outwards: true));
	}

	private void StepsUpToThem()
	{
		object obj = game.TargetKey;
		if (obj == null)
		{
			around.Clear();
			game.FindAll(Position + Vector3.up, 16f, around);
			float num = float.MaxValue;
			foreach (object item in around)
			{
				if (game.CentreOf(item, out var centre))
				{
					Vector3 vector = centre - Position - Vector3.up;
					if (vector.magnitude < num && game.RoomTowards(Position + Vector3.up, vector.normalized, vector.magnitude) > vector.magnitude - 1f)
					{
						num = vector.magnitude;
						obj = item;
					}
				}
			}
		}
		if (obj != null && game.CentreOf(obj, out var centre2) && !((centre2 - Position).magnitude > 40f))
		{
			game.Insist(obj, 1.2f);
			target = obj;
			Vector3 vector2 = Flat(centre2 - Position);
			vector2 = ((vector2.magnitude > 0.2f) ? vector2.normalized : facing);
			float num2 = clip.TravelAt(current.reachedAt).z - clip.TravelAt(current.from).z;
			float num3 = (clip.TravelAt(current.reachedAt).z - clip.TravelAt(time).z) * rig.scale;
			float num4 = current.reach - num2 + Mathf.Max(0f, game.RadiusOf(obj) - 0.35f) + num3;
			Vector3 vector3 = game.PlaceToStand(game.GroundBelow(centre2) - vector2 * num4);
			Vector3 vector4 = Vector3.up * (0.95f * rig.scale);
			game.LeaveImage();
			game.fx.Blitz(Position + vector4, vector3 + vector4, 0.55f, 0.3f);
			game.fx.AirRing(Position + vector4, vector2, 1f, 0f);
			game.fx.Dust(game.GroundBelow(Position + Vector3.up * 0.3f), -vector2, 6, 1.3f);
			facing = vector2;
			reachScale = 1f;
			game.Teleport(vector3, facing);
			game.fx.Ring(game.GroundBelow(vector3 + Vector3.up * 0.3f) + Vector3.up * 0.05f, Fx.Floor, 0.2f, 1.6f, 0.28f, Fx.Blood, 3f, "torn_ring");
			game.PlaySound("blur");
		}
	}

	private void TakesOff()
	{
		Vector3 vector = game.GroundBelow(Position) + Vector3.up * 0.05f;
		Vector3 vector2 = BodyAt(0.225f);
		game.LeaveImage();
		game.fx.Dust(vector, -facing, 14, 1.3f);
		game.fx.Dust(vector, facing, 14, 1.3f);
		game.fx.Ring(vector, Fx.Floor, 0.2f, 3f, 0.38f, Fx.Blood, 3f, "torn_ring");
		game.fx.Ring(vector + Vector3.up * 0.02f, Fx.Floor, 0.2f, 2.4f, 0.28f, Fx.Pale, 2f);
		game.fx.Blitz(vector2, PointAt(0.4f, "chest", out var _), 0.75f, 0.42f);
		for (int i = 0; i < 4; i++)
		{
			game.fx.AirRing(vector2 + Vector3.up * (3f + 6.2f * (float)i), Vector3.up, 1.7f + 0.3f * (float)i, 0.03f + 0.028f * (float)i);
		}
		game.PlaySound("blur");
	}

	private void ComesDown()
	{
		AimDive();
		comet = game.fx.Fall(new Fx.Comet
		{
			way = diveWay
		});
		game.fx.Ring(Grip(left: false), Quaternion.LookRotation(diveWay), 0.1f, 1.6f, 0.24f, Fx.Blood, 3f, "torn_ring");
		game.PlaySound("throw");
	}

	private void AimDive()
	{
		diveStrikes = AimedPoint();
		Vector3 vector = GripAt(1.282f, left: false) - Position;
		float y = vector.y;
		vector.y = 0f;
		Vector3 vector2 = Grip(left: false);
		diveWay = (diveStrikes - vector2).normalized;
		diveGoes = diveStrikes - diveWay * (y / Mathf.Max(0.02f, 0f - diveWay.y)) - vector - Position;
		diveGoes.y = 0f;
	}

	private bool Dives(float to)
	{
		if (current != null && current.clip == "Slam" && to > 1.05f)
		{
			return travelTime < 1.262f;
		}
		return false;
	}

	private float DiveShare(float t)
	{
		float y = clip.HipsAt(1.05f).y;
		return Mathf.Clamp01((y - clip.HipsAt(Mathf.Clamp(t, 1.05f, 1.262f)).y) / (y - clip.HipsAt(1.262f).y));
	}

	private Vector3 DiveStep(float to)
	{
		Vector3 result = diveGoes * (DiveShare(to) - DiveShare(travelTime));
		travelTime = to;
		return result;
	}

	public float Trails(out Vector3 way)
	{
		way = Vector3.down;
		if (current == null || (current.clip != "Slam" && (!(current.clip == "Skyfall") || !(time < 0.4f))))
		{
			return 0f;
		}
		if (time < 0.4f)
		{
			return 0.55f * Mathf.Clamp01((time - 0.245f) / 0.02f) * Mathf.Clamp01((0.4f - time) / 0.06f);
		}
		int num = rig.pack.IndexOf("hips");
		int num2 = rig.pack.IndexOf("leftFoot");
		int num3 = rig.pack.IndexOf("rightFoot");
		if ((bool)rig.bone[num] && (bool)rig.bone[num2] && (bool)rig.bone[num3])
		{
			way = ((rig.bone[num2].position + rig.bone[num3].position) * 0.5f - rig.bone[num].position).normalized;
		}
		return Mathf.Clamp01((time - 1.05f) / 0.035f) * Mathf.Clamp01((1.245f - time) / 0.03f);
	}

	private void UpdateDive(float dt)
	{
		if (current == null || current.clip != "Slam")
		{
			overlay.lean = Quaternion.identity;
			return;
		}
		if (time > 0.3f && time < 1.05f)
		{
			Vector3 vector = AimedPoint();
			diveWay = (vector - ((spear != null) ? Grip(left: false) : BodyAt(time))).normalized;
			vector -= Position;
			vector.y = 0f;
			if (vector.magnitude > 0.8f)
			{
				facing = Vector3.RotateTowards(facing, vector.normalized, 9f * dt * playbackSpeed, 0f).normalized;
			}
		}
		float num = Fx.Smooth((time - 0.76f) / 0.2f) * (1f - Fx.Smooth((time - 1.2f) / 0.055f));
		Vector3 vector2 = Vector3.Cross(Vector3.down, diveWay);
		float num2 = Mathf.Asin(Mathf.Clamp(vector2.magnitude, 0f, 1f)) * 57.29578f;
		num2 *= Fx.Smooth((time - 1.035f) / 0.075f);
		overlay.lean = ((num2 < 0.1f) ? Quaternion.identity : Quaternion.AngleAxis(num2 * num, vector2.normalized));
	}

	private void SpearStrikesGround()
	{
		Vector3 vector = game.GroundBelow(diveStrikes + Vector3.up);
		float num = Mathf.Min(120f, BodyAt(1.05f).y - vector.y) / Mathf.Max(0.02f, 0f - diveWay.y);
		for (int i = 0; i < 4; i++)
		{
			game.fx.AirRing(vector - diveWay * (3.5f + 6.5f * (float)i), diveWay, 2.6f - 0.2f * (float)i, 0.012f * (float)i);
		}
		game.fx.ThrustTrail(vector - diveWay * (num * 0.9f), vector, 1.5f, 0.46f);
		game.fx.Glint(vector + Vector3.up * 0.2f, 2.6f, Fx.Pale, 5f, 0.16f);
		game.fx.Spill(vector, Vector3.up * 6f, 20, 2f);
		game.ShakeScreen(0.8f);
	}

	private void BreaksTheSoundBarrier()
	{
		game.fx.SoundBarrier(BodyAt(1.128f), diveWay);
		game.LeaveImage();
		game.PlaySound("boom");
		game.ShakeScreen(1.1f);
	}

	private void LandsLikeAHero()
	{
		Vector3 ground = game.GroundBelow(diveStrikes + Vector3.up);
		game.fx.Cataclysm(ground, facing, 6.4f * swell);
		for (int i = 0; i < 3; i++)
		{
			game.fx.Dust(game.GroundBelow(Position) + Vector3.up * 0.1f, Quaternion.AngleAxis(120f * (float)i, Vector3.up) * facing, 10, 1.6f);
		}
	}

	private Vector3 BodyAt(float t)
	{
		Quaternion turned;
		return PointAt(t, "chest", out turned);
	}

	private Vector3 PointAt(float t, string bone, out Quaternion turned)
	{
		Vector3 vector = rig.BonePose(clip, t, bone, out turned);
		Vector3 vector2 = clip.TravelAt(t) - clip.TravelAt(travelTime);
		turned = FacingRotation * turned;
		return Position + FacingRotation * (vector + vector2 * (rig.scale * ((current != null && current.reach > 0f) ? reachScale : 1f)));
	}

	private Vector3 GripAt(float t, bool left)
	{
		Quaternion turned;
		return PointAt(t, left ? "leftHand" : "rightHand", out turned) + turned * new Vector3(left ? (-0.063f) : 0.063f, -0.014f, 0f) * rig.scale;
	}

	private Vector3 Grip(bool left)
	{
		int num = rig.pack.IndexOf(left ? "leftHand" : "rightHand");
		Transform transform = rig.bone[num];
		if (!transform)
		{
			return Position + Vector3.up;
		}
		return transform.position + rig.UprightRotation(num) * new Vector3(left ? (-0.063f) : 0.063f, -0.014f, 0f) * rig.scale;
	}

	private void UpdateCharge(float dt)
	{
		if (current == null || !(current.title == "RemiliaCharge"))
		{
			if (ember != null)
			{
				ember.gone = true;
				ember = null;
			}
			return;
		}
		charged += dt;
		Vector3 at = Grip(left: false);
		float full = Mathf.Clamp01(charged / chargeSteps[Mathf.Clamp(stepsOpen, 1, 3) - 1]);
		if (ember == null)
		{
			ember = game.fx.Kindle(new Fx.Ember
			{
				at = at
			});
		}
		ember.at = at;
		ember.full = full;
		game.fx.Gather(at, full, charged);
		if (stepReached < stepsOpen && charged >= chargeSteps[stepReached])
		{
			stepReached++;
			game.fx.ChargeStep(at, game.GroundBelow(Position), stepReached);
			game.PlaySound("charge" + stepReached);
			game.ShakeScreen(0.12f * (float)stepReached);
		}
	}

	private void TakeSpear(float length, float behind, float grows, bool reversed = false)
	{
		spearReversed = reversed;
		if (spear != null)
		{
			spear.gone = true;
		}
		spearLength = length;
		spearBehind = behind;
		spearGrows = grows;
		spearAge = 0f;
		spearFades = 0f;
		spearOf = current;
		spearWay = facing;
		spear = new Fx.Spear
		{
			alpha = 0f,
			wild = 0.5f
		};
		HoldSpear(0f);
		game.fx.Conjure(spear);
		game.PlaySound("spear");
	}

	private void FistToTheGround()
	{
		float num = Fx.Smooth((time - 1.225f) / 0.035f) * (1f - Fx.Smooth((time - 1.93f) / 0.2f));
		int num2 = rig.pack.IndexOf("rightHand");
		int num3 = rig.pack.IndexOf("rightLowerArm");
		if (!(num <= 0f) && (bool)rig.bone[num2] && (bool)rig.bone[num3])
		{
			Quaternion quaternion = rig.UprightRotation(num2);
			Vector3 position = rig.bone[num2].position;
			position.y = game.GroundBelow(position + Vector3.up).y + 0.085f * rig.scale;
			rig.ReachArm(left: false, position, quaternion * Vector3.right, quaternion * Vector3.down, rig.bone[num3].position - facing * 0.1f, num);
		}
	}

	private void HoldSpear(float dt)
	{
		if (spearReversed)
		{
			FistToTheGround();
		}
		Vector3 vector = Grip(left: false);
		Vector3 vector2 = Grip(left: true);
		Vector3 vector3 = vector2 - vector;
		if (spearReversed)
		{
			if (time < 1.05f)
			{
				spearWay = Vector3.Slerp(HeadInTheAir, diveWay, Fx.Smooth((time - 0.76f) / 0.1f)).normalized;
			}
			else if (vector.y - diveStrikes.y > 0.9f * rig.scale && time < 1.3f)
			{
				spearWay = (diveStrikes - vector).normalized;
			}
			PointFist();
			vector2 = vector;
			vector3 = Vector3.zero;
		}
		if (vector3.magnitude > 0.07f * rig.scale)
		{
			spearWay = vector3.normalized;
		}
		float num = spearLength * (0.12f + 0.88f * Fx.Snap(spearAge / Mathf.Max(0.01f, spearGrows)));
		Vector3 vector4 = (vector2 + vector) * 0.5f;
		spear.tail = vector4 - spearWay * (num * spearBehind);
		spear.tip = vector4 + spearWay * (num * (1f - spearBehind));
	}

	private void PointFist()
	{
		int num = rig.pack.IndexOf("rightHand");
		if ((bool)rig.bone[num])
		{
			Quaternion b = Rig.RotationBetween((rig.UprightRotation(num) * RodInRightHand).normalized, -spearWay);
			float a = Quaternion.Angle(Quaternion.identity, b);
			float num2 = Fx.Smooth((time - 0.76f) / 0.1f) * (1f - Fx.Smooth((time - 1.98f) / 0.12f));
			rig.TurnHand(left: false, Quaternion.Slerp(Quaternion.identity, b, num2 * Mathf.Min(1f, 55f / Mathf.Max(a, 0.1f))));
		}
	}

	private void UpdateSpear(float dt)
	{
		if (spear == null)
		{
			return;
		}
		float num = dt * playbackSpeed;
		spearAge += num;
		if (current != spearOf)
		{
			spearFades += dt * 5f;
		}
		else
		{
			HoldSpear(num);
			if (spearFades > 0f)
			{
				spearFades += num * 4.2f;
			}
		}
		spear.alpha = Mathf.Clamp01(spearAge / 0.05f) * (1f - Fx.Smooth(spearFades));
		if (spearOf.clip == "Impale" && current == spearOf)
		{
			float num2 = Mathf.Clamp01((time - 0.46f) / 0.375f);
			float num3 = Mathf.Clamp01((time - 0.84f) / 0.22f);
			spear.heat = ((time < 0.84f) ? (1f + 1.5f * num2 * num2) : Mathf.Lerp(2.2f, 0.7f, num3));
			spear.wild = ((time < 0.84f) ? (0.35f + 0.65f * num2) : 0.4f);
			spear.breadth = 1f + ((time < 0.84f) ? (0.5f * num2 * num2) : (0.5f * (1f - num3)));
			if (num2 > 0f && time < 0.84f)
			{
				game.fx.Gather(spear.tip - spear.Along * 0.4f, num2, spearAge * 1.4f);
			}
		}
		else if (spearOf.clip == "Slam" && current == spearOf)
		{
			float num4 = Mathf.Clamp01((time - 0.76f) / 0.22f);
			spear.heat = ((time < 1.27f) ? (0.9f + 0.6f * num4) : Mathf.Lerp(1.9f, 0.8f, (time - 1.27f) / 0.6f));
			spear.wild = ((time < 1.27f) ? (0.5f + 0.5f * num4) : 0.7f);
			spear.breadth = 0.5f + 0.1f * num4;
			if (time > 0.7f && time < 0.98f)
			{
				game.fx.Gather(SpearMiddle, num4, spearAge);
			}
		}
		UpdateComet();
		if (spearFades >= 1f)
		{
			spear.gone = true;
			spear = null;
		}
	}

	private void UpdateComet()
	{
		if (comet != null)
		{
			if (spear == null || current != spearOf || time >= 1.262f)
			{
				comet.gone = true;
				comet = null;
			}
			else
			{
				comet.at = spear.tip;
				comet.way = spear.Along;
				comet.power = Mathf.Clamp01((time - 1.09f) / 0.04f);
			}
		}
	}

	private void SpendSpear()
	{
		if (spear != null && spearFades <= 0f)
		{
			spearFades = 0.01f;
			game.fx.SpearIsSpent(spear);
		}
	}

	private void Thrust()
	{
		if (spear != null)
		{
			Vector3 along = spear.Along;
			game.fx.ThrustTrail(spear.tail - along * 1.7f, spear.tip + along * 0.8f, 0.55f, 0.3f);
			game.fx.Ring(spear.tip - along * 0.7f, Quaternion.LookRotation(along), 0.1f, 0.95f, 0.24f, Fx.Blood, 3f, "torn_ring");
			game.fx.Ring(spear.tip - along * 1.3f, Quaternion.LookRotation(along), 0.1f, 0.65f, 0.2f, Fx.Pale, 1.8f);
			game.fx.Burst(spear.tip - along * 0.3f, 0.85f, Fx.Scarlet, 3f, 0.2f);
			game.fx.Spill(spear.tip, along * 5f, 18, 1.4f);
			game.fx.Dust(game.GroundBelow(Position), -facing, 6);
		}
	}

	private void SpearBursts()
	{
		Vector3 at = ((spear != null) ? (spear.tip - spear.Along * 0.45f) : (Position + facing * 2f + Vector3.up * 1.3f));
		Vector3 way = ((spear != null) ? spear.Along : facing);
		game.fx.ScarletBurst(at, way, 1.15f, game.GroundBelow(Position).y);
		launched = captive;
		if (captive != null && lifted && game.CentreOf(captive, out var centre))
		{
			way = way.normalized;
			flights.Add(new Flight
			{
				who = captive,
				from = centre,
				way = way,
				far = game.RoomTowards(centre, way, 6.5f)
			});
			captive = null;
			lifted = false;
		}
		else
		{
			Release(Vector3.zero);
		}
	}

	private void Impaled(object who)
	{
		if (captive == null || who == target)
		{
			captive = who;
			lifted = game.CanBePushed(who) && game.Seize(who);
		}
	}

	private void UpdateFlights(float dt)
	{
		for (int num = flights.Count - 1; num >= 0; num--)
		{
			Flight flight = flights[num];
			flight.age += dt;
			float num2 = Mathf.Clamp01(flight.age / 0.34f);
			if (!game.CentreOf(flight.who, out var _))
			{
				flights.RemoveAt(num);
			}
			else
			{
				float num3 = Mathf.Asin(Mathf.Clamp(flight.way.y, -1f, 1f)) * 57.29578f;
				game.Carry(flight.who, flight.from + flight.way * (flight.far * Fx.Out(num2)), Mathf.Lerp(-16f, num3 - 90f, Fx.Smooth(num2 * 3f)));
				if (num2 >= 1f)
				{
					game.LetGo(flight.who, flight.way * 3f);
					flights.RemoveAt(num);
				}
			}
		}
	}

	private void LandFlights()
	{
		foreach (Flight flight in flights)
		{
			game.LetGo(flight.who, Vector3.zero);
		}
		flights.Clear();
	}

	private void UpdateCaptive()
	{
		if (captive != null && lifted)
		{
			if (current == null || !HoldsCaptive())
			{
				Release(Vector3.zero);
			}
			else if (current.clip == "Impale" && spear != null)
			{
				float num = Fx.Smooth((time - 0.43f) / 0.19f);
				game.Carry(captive, spear.tip - spear.Along * 0.42f, -16f * num);
			}
			else if (current.clip == "Rend")
			{
				game.Carry(captive, (Grip(left: true) + Grip(left: false)) * 0.5f + facing * 0.18f, -5f);
			}
			else if (current.clip == "Tether")
			{
				game.Carry(captive, TetherPath(time, out var lean), lean);
			}
			else if (current.clip == "Bite")
			{
				game.Carry(captive, Embraced(out var lean2), lean2);
			}
		}
	}

	private bool HoldsCaptive()
	{
		return current.clip switch
		{
			"Impale" => time < 0.85f, 
			"Rend" => time < 0.7f, 
			"Tether" => time < 1.72f, 
			"Bite" => time < 2.115f, 
			_ => false, 
		};
	}

	private void Release(Vector3 velocity)
	{
		if (captive != null && lifted)
		{
			game.LetGo(captive, velocity);
		}
		captive = null;
		lifted = false;
	}

	private void ForgetWhatShePlanned()
	{
		Release(Vector3.zero);
		launched = null;
		if (current.title == "RemiliaCharge")
		{
			charged = 0f;
			stepReached = 0;
		}
	}

	private void DropEverything()
	{
		LandFlights();
		Release(Vector3.zero);
		DropTheNight();
		DropTheBitten();
		DropThePrey();
		DropTheMoon();
		DropTheWeb();
		if (spear != null)
		{
			spear.gone = true;
			spear = null;
		}
		if (comet != null)
		{
			comet.gone = true;
			comet = null;
		}
		if (tether != null)
		{
			tether.gone = true;
			tether = null;
		}
		if (ember != null)
		{
			ember.gone = true;
			ember = null;
		}
	}

	private void DrawBlow(Hit h)
	{
		switch (h.with)
		{
		case With.RightClaw:
			DrawClaw(h, left: false);
			break;
		case With.LeftClaw:
			DrawClaw(h, left: true);
			break;
		case With.Fist:
			DrawClaw(h, left: false);
			break;
		case With.BothClaws:
			DrawClaw(h, left: true);
			DrawClaw(h, left: false);
			break;
		}
	}

	private void DrawClaw(Hit h, bool left)
	{
		string text = (left ? "left" : "right");
		Vector3[][] array = new Vector3[4][];
		Vector3 vector = clip.TravelAt(time) * rig.scale;
		for (int i = 0; i < 4; i++)
		{
			array[i] = new Vector3[14];
		}
		for (int j = 0; j < 14; j++)
		{
			float t = Mathf.Lerp(h.time - h.drawnBefore, h.time + h.drawnAfter, (float)j / 13f);
			Vector3 vector2 = clip.TravelAt(t) * rig.scale - vector;
			Vector3 vector3 = rig.BonePose(clip, t, text + "UpperArm", out var w);
			rig.BonePose(clip, t, text + "Hand", out var w2);
			Vector3 vector4 = w2 * Vector3.forward;
			for (int k = 0; k < 4; k++)
			{
				Vector3 vector5 = rig.BonePose(clip, t, text + fingers[k] + "Distal", out w);
				Vector3 normalized = (vector5 - vector3).normalized;
				array[k][j] = vector5 + vector2 + normalized * h.extraLength + vector4 * ((1.5f - (float)k) * 0.115f * h.power * (0.55f + 0.45f * Mathf.Sin(MathF.PI * (float)j / 13f)));
			}
		}
		Quaternion facingRotation = FacingRotation;
		Vector3[][] array2 = array;
		foreach (Vector3[] array3 in array2)
		{
			if (h.clean)
			{
				Straighten(array3);
			}
			for (int m = 0; m < 14; m++)
			{
				array3[m] = Position + facingRotation * array3[m];
			}
		}
		h.blow.cutDirection = array[1][13] - array[1][4];
		float opens = (h.drawnBefore + h.drawnAfter) * 0.75f;
		game.fx.Tear(array, h.width * h.power, current.color, 2.2f, h.lasts, game.player, flat: false, opens);
		for (int n = 0; n < h.echoes; n++)
		{
			Echo(h, opens);
		}
	}

	private static void Straighten(Vector3[] line)
	{
		int num = line.Length - 1;
		for (int i = 1; i < line.Length; i++)
		{
			if ((line[i] - line[0]).sqrMagnitude > (line[num] - line[0]).sqrMagnitude)
			{
				num = i;
			}
		}
		Vector3 vector = line[0];
		Vector3 vector2 = line[num] - vector;
		Vector3 vector3 = line[num / 2] - vector - vector2 * 0.5f;
		vector3 -= vector2 * (Vector3.Dot(vector3, vector2) / Mathf.Max(vector2.sqrMagnitude, 0.0001f));
		vector3 *= Mathf.Min(1f, vector2.magnitude * 0.2f / Mathf.Max(vector3.magnitude, 0.0001f));
		for (int j = 0; j < line.Length; j++)
		{
			float num2 = (float)j / ((float)line.Length - 1f);
			line[j] = vector + vector2 * num2 + vector3 * (4f * num2 * (1f - num2));
		}
	}

	private void Echo(Hit h, float opens)
	{
		Vector3 vector = Vector3.Cross(Vector3.up, facing);
		Vector3 vector2 = Position + Vector3.up * UnityEngine.Random.Range(0.95f, 1.2f) + facing * UnityEngine.Random.Range(0.95f, 1.3f) + vector * UnityEngine.Random.Range(-0.2f, 0.2f);
		Quaternion quaternion = Quaternion.AngleAxis(((echo % 2 == 0) ? 1f : (-1f)) * UnityEngine.Random.Range(28f, 66f), facing);
		Vector3 vector3 = quaternion * Vector3.down;
		Vector3 vector4 = quaternion * vector;
		float num = UnityEngine.Random.Range(0.62f, 0.85f);
		Vector3[][] array = new Vector3[4][];
		for (int i = 0; i < 4; i++)
		{
			array[i] = new Vector3[14];
			for (int j = 0; j < 14; j++)
			{
				float num2 = (float)j / 13f * 2f - 1f;
				array[i][j] = vector2 + vector3 * (num2 * num) + facing * ((1f - num2 * num2) * 0.3f) + vector4 * (((float)i - 1.5f) * 0.125f * (0.65f + 0.35f * (1f - num2 * num2)));
			}
		}
		game.fx.Tear(array, h.width * h.power, (++echo % 2 == 0) ? Fx.Crimson : current.color, 1.9f, h.lasts * 1.1f, game.player, flat: false, opens);
	}

	private void ReachOut()
	{
		giantAge = 0f;
		giant = game.fx.Grow(new Fx.GreatClaw
		{
			size = 0.35f,
			alpha = 0f,
			wrist = Position,
			palm = Position + Vector3.up
		});
		UpdateGiantClaw(0f);
	}

	private void UpdateGiantClaw(float dt)
	{
		if (giant != null)
		{
			giantAge += dt * playbackSpeed;
			float num = giantAge;
			Transform transform = rig.bone[rig.pack.IndexOf("rightHand")];
			Vector3 wrist = (transform ? transform.position : (Position + Vector3.up));
			Vector3 vector = Vector3.Cross(Vector3.up, facing);
			float num2 = ((num < 0.17f) ? Mathf.Lerp(0.35f, 3f, Fx.Out(num / 0.1f)) : Mathf.Lerp(3f, 0.75f, Fx.Smooth((num - 0.17f) / 0.19000001f)));
			giant.wrist = wrist;
			float b = Mathf.Lerp(1.15f, 0.42f, Fx.Smooth((num - 0.05f) / 0.120000005f));
			float num3 = Mathf.Lerp(-0.3f, 0.34f, Fx.Smooth(num / 0.17f));
			giant.palm = Position + facing * num2 + vector * Mathf.Lerp(0.35f, b, Fx.Out(num / 0.1f)) + Vector3.up * 1.18f;
			giant.forward = facing - vector * num3;
			giant.up = vector + facing * num3;
			giant.size = Mathf.Lerp(0.5f, 2.1f, Fx.Out(num / 0.1f));
			giant.closed = ((num < 0.07f) ? 0.02f : Mathf.Lerp(0.02f, 0.74f, Fx.Smooth((num - 0.07f) / 0.1f)));
			giant.alpha = Mathf.Clamp01(num / 0.03f) * (1f - Fx.Smooth((num - 0.36f) / 0.15999997f));
			if (!(num < 0.52f))
			{
				game.fx.Embers(giant.palm, 10, 3f, Fx.Blood, 0.35f);
				giant.gone = true;
				giant = null;
			}
		}
	}

	// ---- Speeding Demon rampage ----
	private void SpeedingDemon()
	{
		Move move = Add("RemiliaRampage", "Demon", 0f, 3.3f, Trick.Special, 2.6f, 2.45f);
		move.rest = 0.8f;
		move.through = true;
		move.tags = new string[1] { "IgnoreCollision" };
		move.safeFrom = 0.0001f;
		move.safeTo = 2.1f;
		move.cues.Add(new Cue(0.02f, BeginRampage));
		move.cues.Add(new Cue(0.34f, () =>
		{
			EyesFlash(0.1f, 0.2f);
		}));
		move.cues.Add(new Cue(0.45f, LetsGo));
		move.cues.Add(new Cue(1.3199999f, TurnsAndSlides));
		move.cues.Add(new Cue(1.9f, TearTheWeb));
	}

	private void BeginRampage()
	{
		runs = 0;
		huntCentre = Position;
		visited.Clear();
		torn.Clear();
		runHit.Clear();
		runPrey = null;
		if (web != null)
		{
			web.gone = true;
		}
		web = new Fx.Web();
		game.fx.Nightfall(0.58f, 6.2f, 0.4f, 0.6f);
		game.StepBack(1.2f, 0.4f);
		game.PlaySound("heartbeat");
		game.PlaySound("gather");
	}

	private void LetsGo()
	{
		Vector3 at = BodyAt(time);
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f);
		game.fx.Flash(Fx.Blood, 0.3f, 0.16f);
		game.fx.RedExplosion(at, 1.5f, vector);
		game.fx.Ring(vector + Vector3.up * 0.06f, Fx.Floor, 0.3f, 5.5f, 0.5f, Fx.Blood, 3f, "torn_ring");
		game.fx.Bats(at, 26, 9f, Vector3.up * 2f, 1.1f, 0.16f);
		for (int i = 0; i < 8; i++)
		{
			game.fx.Dust(vector, Quaternion.AngleAxis((float)i * 45f, Vector3.up) * facing, 4, 1.7f);
		}
		WearWings();
		game.PlaySound("wings");
		game.PlaySound("demon");
		game.ShakeScreen(1.8f);
		game.StepBack(5.2f, 5.25f, 0.4f);
	}

	private void NextRun()
	{
		runFrom = Position;
		runHit.Clear();
		runStruck = false;
		runPrey = Quarry(out var at);
		Vector3 vector;
		if (runPrey != null)
		{
			visited[runPrey] = runs + 1;
			at.y = runFrom.y;
			vector = Flat(at - runFrom);
			if (vector.magnitude < 1.1f)
			{
				vector = facing;
			}
		}
		else
		{
			vector = ((heading.sqrMagnitude > 0.01f) ? heading : (Quaternion.AngleAxis(144f, Vector3.up) * facing));
			float b = game.RoomTowards(runFrom + Vector3.up, vector.normalized, 4f) - 0.5f;
			at = runFrom + vector.normalized * Mathf.Max(0.3f, b);
		}
		Vector3 vector2 = at + Vector3.Cross(Vector3.up, vector.normalized) * ((runPrey != null) ? 0.55f : 0f);
		vector = ((Flat(vector2 - runFrom).sqrMagnitude > 0.04f) ? Flat(vector2 - runFrom) : vector);
		Vector3 normalized = vector.normalized;
		float num = Mathf.Clamp(game.RoomTowards(vector2 + Vector3.up, normalized, 3.4f) - 0.5f, 0.2f, 2.9f);
		runTo = vector2 + normalized * num;
		facing = vector.normalized;
		heading = Vector3.zero;
		game.Teleport(runFrom, facing);
		game.LeaveImage();
		Vector3 vector3 = Vector3.up * (0.95f * rig.scale);
		game.fx.Weave(web, runFrom + vector3, runTo + vector3, 0.3f);
		game.fx.Blitz(runFrom + vector3, runTo + vector3, 0.5f, 0.26f);
		game.fx.Dust(game.GroundBelow(runFrom + Vector3.up * 0.3f), -facing, 7, 1.5f);
		game.fx.AirRing(runFrom + vector3, facing, 0.9f, 0f);
		game.PlaySound("rush", 0.9f, UnityEngine.Random.Range(0.92f, 1.12f));
		runs++;
	}

	private object Quarry(out Vector3 at)
	{
		at = Vector3.zero;
		around.Clear();
		game.FindAll(huntCentre + Vector3.up, 14f, around);
		object result = null;
		float num = float.MaxValue;
		foreach (object item in around)
		{
			if (game.CentreOf(item, out var centre))
			{
				visited.TryGetValue(item, out var value);
				float num2 = (float)value * 1f + (centre - Position).magnitude * 0.06f - (IsPrey(item) ? 1.6f : 0f);
				if (item == runPrey)
				{
					num2 += 2f;
				}
				if (num2 < num)
				{
					num = num2;
					result = item;
					at = centre;
				}
			}
		}
		return result;
	}

	private static float Along(float time)
	{
		float num = Mathf.Repeat(time - 0.7f, 0.3f) / 0.3f;
		return Mathf.Lerp(num, Fx.Smooth(num), 0.75f);
	}

	private Vector3 OnTheWay(float u)
	{
		return Vector3.Lerp(runFrom, runTo, u);
	}

	private bool Hunts(float dt, out Vector3 step)
	{
		step = Vector3.zero;
		if (!Rampaging || runs == 0)
		{
			return false;
		}
		step = OnTheWay(Along(time)) - Position;
		step.y = 0f;
		travelTime = time;
		return true;
	}

	private void TurnBackTheClock()
	{
		if (current == null || current.clip != "Demon" || time < 0.7f)
		{
			return;
		}
		if (runs == 0)
		{
			NextRun();
			return;
		}
		int num = (runs - 1) % 2;
		float num2 = 0.7f + (float)(num + 1) * 0.3f;
		if (time < num2 || runs > 13)
		{
			return;
		}
		if (runs == 13)
		{
			time = (travelTime = 1.3f);
			runs++;
			return;
		}
		if (num == 1)
		{
			time = (travelTime = time - 0.6f);
		}
		NextRun();
	}

	private void UpdateRampage(float dt)
	{
		if (!Rampaging || runs == 0)
		{
			return;
		}
		float u = Along(time);
		Vector3 vector = OnTheWay(u);
		Vector3 vector2 = Flat(runTo - runFrom);
		if (vector2.sqrMagnitude > 0.0001f)
		{
			facing = vector2.normalized;
		}
		Vector3 at = vector + Vector3.up * (0.9f * rig.scale);
		game.fx.AirRush(at, facing, 0.9f);
		LightOfHerEyes();
		around.Clear();
		game.FindAll(vector + Vector3.up, 1.25f, around);
		foreach (object item in around)
		{
			if (runHit.Add(item) && game.CentreOf(item, out var centre))
			{
				Claw(item, centre);
			}
		}
	}

	private void Claw(object who, Vector3 at)
	{
		bool flag = runs % 2 == 1;
		Vector3 vector = Vector3.Cross(Vector3.up, facing) * (flag ? (-1f) : 1f);
		Vector3 normalized = (facing * 0.55f + vector + Vector3.up * (flag ? (-0.45f) : 0.35f)).normalized;
		Blow blow = Mine(new Blow
		{
			kind = Trick.Special,
			damage = 0.9f,
			stagger = 0.9f,
			effectSize = 0.9f,
			cutDirection = normalized,
			silent = true,
			hitStop = 0.02f,
			melee = true
		});
		game.ApplyBlow(who, at, blow);
		Vector3 normalized2 = Vector3.Cross(normalized, facing).normalized;
		for (int i = -1; i <= 1; i++)
		{
			game.fx.Cut(at + normalized2 * (0.17f * (float)i) - facing * 0.25f, normalized, 1.5f - 0.25f * (float)Mathf.Abs(i), 0.085f, 0.24f, (i == 0) ? Fx.Pale : Fx.Blood, 4f, 0.06f);
		}
		game.fx.Spill(at, (normalized + facing * 0.6f) * 7f, 16, 1.5f);
		game.fx.Glint(at, 0.8f, Fx.Pale, 4.4f, 0.12f);
		game.PlaySound(flag ? "claw1" : "claw2", 0.9f, UnityEngine.Random.Range(0.95f, 1.15f));
		game.ShakeScreen(0.35f);
		torn.Add(who);
		RenewsTheMark(who);
		if (!runStruck)
		{
			runStruck = true;
			game.Heal(0.01f, who);
			for (int j = 0; j < 6; j++)
			{
				game.fx.motes.Add(at + UnityEngine.Random.insideUnitSphere * 0.25f, facing * UnityEngine.Random.Range(9f, 17f) + UnityEngine.Random.insideUnitSphere * 1.5f, UnityEngine.Random.Range(0.16f, 0.3f), UnityEngine.Random.Range(0.02f, 0.045f), (j == 0) ? Fx.Pale : Fx.Blood, 4.6f, 0f, 1.5f);
			}
		}
	}

	private void RenewsTheMark(object who)
	{
		Prey prey = (Has("UnendingHunt") ? this.prey.Find((Prey q) => q.who == who) : null);
		if (prey != null)
		{
			prey.left = 10f;
			prey.mark.jump = 1f;
			game.MakeVulnerable(who, 0.25f, 10f);
		}
	}

	private void LightOfHerEyes()
	{
		Transform transform = rig.bone[rig.pack.IndexOf("head")];
		if ((bool)transform)
		{
			Quaternion quaternion = rig.UprightRotation(rig.pack.IndexOf("head"));
			for (int i = -1; i <= 1; i += 2)
			{
				Vector3 vector = transform.position + quaternion * (new Vector3(eye.x * (float)i, eye.y, eye.z) * rig.scale);
				game.fx.rays.Add(vector - facing * 0.9f, facing, 0.95f, 0.016f, Fx.Blood, 2.6f);
				game.fx.rays.Add(vector - facing * 0.3f, facing, 0.32f, 0.01f, Fx.Pale, 2.2f);
			}
		}
	}

	private void TurnsAndSlides()
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		foreach (object item in torn)
		{
			if (game.CentreOf(item, out var centre))
			{
				zero += centre;
				num++;
			}
		}
		Vector3 vector = ((num > 0) ? Flat(zero / num - Position) : (-facing));
		facing = ((vector.magnitude > 0.3f) ? vector.normalized : (-facing));
		game.Teleport(Position, facing);
		game.LeaveImage();
		game.StepBack(4.4f, 1.15f, 0.2f);
		game.PlaySound("skid");
	}

	private void UpdateSlide()
	{
		if (current != null && !(current.clip != "Demon") && !(time < 1.3f) && !(time > 1.7199999f))
		{
			float num = 1f - Fx.Smooth((time - 1.3f) / 0.41999996f);
			Vector3 vector = Grip(left: false);
			Vector3 vector2 = game.GroundBelow(vector + Vector3.up * 0.3f);
			for (int i = 0; i < 4; i++)
			{
				Vector3 vector3 = facing * UnityEngine.Random.Range(2f, 7f) + Vector3.up * UnityEngine.Random.Range(0.8f, 4f) + Vector3.Cross(Vector3.up, facing) * UnityEngine.Random.Range(-1.6f, 1.6f);
				game.fx.sparks.Add(vector2 + Vector3.up * 0.05f, vector3 * num, UnityEngine.Random.Range(0.2f, 0.5f), UnityEngine.Random.Range(0.01f, 0.02f), (i == 0) ? Fx.Pale : Fx.Blood, 5f, 9f, 1.2f);
			}
			game.fx.Dust(game.GroundBelow(Position + Vector3.up * 0.3f), facing, 1, 1.4f * num);
		}
	}

	private void TearTheWeb()
	{
		if (web == null)
		{
			return;
		}
		web.torn = true;
		web = null;
		game.fx.Flash(Fx.Blood, 0.3f, 0.16f);
		game.PlaySound("web");
		game.PlaySound("boom", 0.9f, 1.2f);
		game.ShakeScreen(2.2f);
		bool flag = false;
		foreach (object item in new List<object>(torn))
		{
			if (game.CentreOf(item, out var centre))
			{
				Blow blow = Mine(new Blow
				{
					kind = Trick.Special,
					damage = 3f,
					stagger = 3f,
					hitStop = 0.07f,
					hitStopSpeed = 0.05f,
					effectSize = 1.4f,
					silent = true
				});
				blow.shove = (object _) => 2.4f;
				game.ApplyBlow(item, centre, blow);
				RenewsTheMark(item);
				game.fx.RedExplosion(centre, 1.35f, game.GroundBelow(centre));
				game.fx.Spill(centre, Vector3.up * 5f, 26, 2.2f);
				if (!flag)
				{
					flag = true;
					game.Heal(0.02f, item);
				}
			}
		}
		torn.Clear();
	}

	private void DropTheWeb()
	{
		if (web != null)
		{
			web.gone = true;
			web = null;
		}
		torn.Clear();
		runs = 0;
	}

	private void AsksForAnEncore(Vector3 where, float reach)
	{
		encoreAt = where;
		encoreUntil = Time.time + 1.6f;
		LetTheDrawnGo();
		drawnFor = 0f;
		around.Clear();
		game.FindAll(where + Vector3.up * 0.5f, reach, around);
		foreach (object item in around)
		{
			if (game.CentreOf(item, out var centre))
			{
				game.Stun(item, 2f);
				if (game.CanBePushed(item) && game.Seize(item))
				{
					float f = (float)drawn.Count * 2.4f;
					Vector3 vector = game.GroundBelow(where + Vector3.up);
					Vector3 to = vector + new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * (0.3f + 0.22f * Mathf.Sqrt(drawn.Count));
					to.y = vector.y + Mathf.Max(0.6f, centre.y - game.GroundBelow(centre).y);
					drawn.Add(new Drawn
					{
						who = item,
						from = centre,
						to = to
					});
				}
			}
		}
		Vector3 vector2 = where + Vector3.up * 0.8f;
		game.fx.Ring(vector2, game.fx.Facing(vector2), reach * 0.9f, 0.3f, 0.42f, Fx.Blood, 3f, "torn_ring");
		game.fx.Seal(game.GroundBelow(where + Vector3.up) + Vector3.up * 0.05f, Fx.Floor, 5.2f, 1.5f, 2f, 0f, -240f);
		game.PlaySound("tether", 1f, 0.7f);
	}

	private void UpdateEncore()
	{
		if (!(Time.time >= encoreUntil) && release != null)
		{
			freeUntil = Time.time + 0.5f;
			if (release("RemiliaCharge3"))
			{
				encoreUntil = -1f;
			}
		}
	}

	private void UpdateDrawn()
	{
		if (this.drawn.Count == 0)
		{
			return;
		}
		drawnFor += Time.deltaTime * game.fx.Stillness;
		bool num = current != null && current.clip == "Slam" && time >= 1.2f;
		bool flag = (current == null || !(current.clip == "Slam")) && drawnFor > 1f && Time.time >= encoreUntil;
		if ((num | flag) || drawnFor > 2.6f)
		{
			LetTheDrawnGo();
			return;
		}
		float num2 = Mathf.Clamp01(drawnFor / 0.42f);
		float num3 = num2 * num2 * (3f - 2f * num2);
		game.fx.DrawIn(encoreAt + Vector3.up * 0.8f, 0.35f + 0.65f * num2, drawnFor);
		foreach (Drawn item in this.drawn)
		{
			Vector3 vector = Vector3.Lerp(item.from, item.to, num3) + Vector3.up * (0.45f * Mathf.Sin(MathF.PI * num3) + 0.012f * Mathf.Sin(drawnFor * 70f) * num2);
			game.Carry(item.who, vector, 16f * Mathf.Sin(MathF.PI * num3) + 6f);
			if (num2 < 1f)
			{
				game.fx.rays.Add(vector, (encoreAt + Vector3.up * 0.8f - vector).normalized, 1.6f, 0.02f, Fx.Blood, 1.6f);
			}
		}
	}

	private void LetTheDrawnGo()
	{
		foreach (Drawn item in this.drawn)
		{
			game.LetGo(item.who, Vector3.zero);
		}
		drawn.Clear();
	}

	// ---- Dash attack ----
	private void RendingDash()
	{
		Move move = Add("RemiliaDash", "Rend", 0f, 2.8f, Trick.Dash, 1.42f, 1.25f);
		move.joins = 0.06f;
		move.reach = 2.8f;
		move.reachedAt = 0.36f;
		move.through = true;
		move.rest = 0.8f;
		move.tags = new string[1] { "IgnoreCollision" };
		move.cues.Add(new Cue(0.2f, () =>
		{
			game.LeaveImage();
			game.fx.Blitz(BodyAt(0.195f), BodyAt(0.3f), 0.42f, 0.28f);
			game.fx.Dust(game.GroundBelow(Position), -facing, 8, 1.1f);
			game.AfterImage(0.11f, 0.034f);
			game.PlaySound("blur");
		}));
		move.cues.Add(new Cue(0.322f, () =>
		{
			game.fx.RunThrough(GripAt(0.33f, left: false) + facing * 0.14f, facing);
		}));
		for (int num = 0; num < 3; num++)
		{
			move.cues.Add(new Cue(0.44f + 0.08f * (float)num, () =>
			{
				game.fx.Spill((Grip(left: true) + Grip(left: false)) * 0.5f + facing * 0.1f, facing * 1.4f + Vector3.up * 0.8f, 7, 0.9f);
			}));
		}
		move.cues.Add(new Cue(0.692f, () =>
		{
			rentAt = (Grip(left: true) + Grip(left: false)) * 0.5f + facing * 0.22f;
			game.fx.RipApart(rentAt, facing, 1.15f);
			Release(Vector3.zero);
		}));
		move.cues.Add(new Cue(0.835f, () =>
		{
			game.LeaveImage();
			game.fx.Blitz(BodyAt(0.828f), BodyAt(0.985f), 0.6f, 0.4f);
			game.AfterImage(0.15f, 0.036f);
			game.PlaySound("blur", 1f, 0.85f);
		}));
		for (int num2 = 0; num2 < 6; num2++)
		{
			move.cues.Add(new Cue(0.945f + 0.042f * (float)num2, () =>
			{
				game.fx.Dust(game.GroundBelow(Position), facing, 4, 0.8f);
			}));
		}
		move.cues.Add(new Cue(1.16f, () =>
		{
			game.fx.LateCross(rentAt, 1.1f);
			game.ShakeScreen(0.7f);
			game.PlaySound("rend");
		}));
		move.cues.Add(new Cue(1.955f, () =>
		{
			game.fx.Spill(Grip(left: false), Vector3.down * 2.5f + Vector3.Cross(Vector3.up, facing) * 2.8f, 14, 1.1f);
		}));
		move.hits.Add(new Hit(0.322f, With.Nothing, 1f, 1f, 0.85f, Trick.Dash, 0f, 1.2f)
		{
			sound = "impale",
			shake = 0.6f,
			struck = (object who) =>
			{
				Impaled(who);
			}
		});
		Hit rip = new Hit(0.7f, With.Nothing, 1.7f, 1.5f, 0.95f, Trick.Dash, 0f, 1.7f)
		{
			sound = "rip",
			shake = 1f
		};
		rip.blow.stagger = 1.6f;
		rip.struck = (object who) =>
		{
			Blow late = rip.blow.Copy();
			late.damage = 0.7f;
			late.silent = true;
			late.hitStop = 0f;
			late.color = Fx.Blood;
			Schedule(0.46f, () =>
			{
				if (game.CentreOf(who, out var centre))
				{
					game.ApplyBlow(who, centre, late);
				}
			});
		};
		move.hits.Add(rip);
	}

	// ---- Jump attack ----
	private void BloodTetherSlam()
	{
		Move move = Add("RemiliaJump", "Tether", 0.04f, 2.78f, Trick.Air, 1.78f, 1.58f);
		move.joins = 0.06f;
		move.airborne = true;
		move.rest = 0.8f;
		move.cues.Add(new Cue(0.09f, () =>
		{
			game.fx.Gust(Position + Vector3.up * 0.5f, Vector3.down, 1.2f);
		}));
		move.cues.Add(new Cue(0.13f, () =>
		{
			game.StepBack(1.5f, 1.45f);
		}));
		move.cues.Add(new Cue(0.245f, ThrowTether));
		move.cues.Add(new Cue(0.345f, TetherCatches));
		move.cues.Add(new Cue(0.42f, () =>
		{
			game.PlaySound("tether_pull");
		}));
		move.cues.Add(new Cue(0.47f, () =>
		{
			game.fx.Gust(BodyAt(0.47f), Vector3.down, 1.8f);
			game.fx.AirRing(BodyAt(0.47f) - Vector3.up * 0.7f, Vector3.up, 1.1f, 0f);
			DrawTheirWay(0.43f, 0.6f, 0.34f);
		}));
		move.cues.Add(new Cue(0.6f, TakesThem));
		move.cues.Add(new Cue(1.02f, () =>
		{
			game.LeaveImage();
			DrawTheirWay(1.005f, 1.141f, 0.42f);
			game.fx.Blitz(BodyAt(1.02f), BodyAt(1.13f), 0.55f, 0.34f);
			game.AfterImage(0.1f, 0.03f);
			game.PlaySound("blur", 1f, 0.8f);
		}));
		move.cues.Add(new Cue(1.141f, () =>
		{
			Vector3 vector = GripAt(1.141f, left: false);
			Vector3 vector2 = game.GroundBelow(new Vector3(vector.x, Position.y + 1f, vector.z));
			game.fx.Cataclysm(vector2, facing, 3.4f * swell, grand: false);
			game.fx.AirRing(vector2 + Vector3.up * 1.6f, Vector3.up, 1.7f, 0f);
			game.fx.Spill(vector2 + Vector3.up * 0.3f, Vector3.up * 3.4f, 44, 2.6f);
		}));
		move.cues.Add(new Cue(1.5f, () =>
		{
			game.fx.Spill(Grip(left: false), Vector3.up * 1.4f, 9, 1f);
		}));
		Hit hit = new Hit(1.141f, With.Nothing, 2.8f, 2.8f, 1f, Trick.Air, 0f, 1.9f)
		{
			sound = "crash",
			shake = 1.5f
		};
		hit.offset.y = 0.7f;
		hit.blow.stagger = 2.2f;
		hit.blow.silent = true;
		move.hits.Add(hit);
	}

	private void TakesThem()
	{
		Vector3 vector = Grip(left: false);
		game.fx.Glint(vector, 0.75f, Fx.Pale, 4.4f, 0.2f);
		game.fx.Burst(vector, 0.8f, Fx.Blood, 3f, 0.2f);
		game.fx.Ring(vector, game.fx.Facing(vector), 0.1f, 1f, 0.24f, Fx.Blood, 2.8f, "torn_ring");
		game.ShakeScreen(0.35f);
		game.PlaySound("impale", 0.8f, 1.2f);
		if (lifted)
		{
			game.PlayGameSound("GrapNeck");
		}
	}

	private void ThrowTether()
	{
		caught = target;
		heavy = false;
		if (caught == null || !game.CentreOf(caught, out caughtAt) || (caughtAt - Position).magnitude > 9f)
		{
			caught = null;
			caughtAt = Position + facing * 3.4f + Vector3.up * 0.8f;
		}
		tether = game.fx.Throw(new Fx.Tether
		{
			hand = Grip(left: false),
			end = caughtAt,
			reach = 0f,
			grip = 0f,
			girth = ((caught != null) ? (game.RadiusOf(caught) + 0.04f) : 0.3f)
		});
		game.fx.Glint(Grip(left: false), 0.45f, Fx.Pale, 4f, 0.16f);
		game.fx.Ring(Grip(left: false) + facing * 0.2f, Quaternion.LookRotation(facing), 0.05f, 0.55f, 0.2f, Fx.Blood, 2.6f);
		game.PlaySound("tether");
	}

	private void TetherCatches()
	{
		game.fx.Burst(caughtAt, 0.8f, Fx.Blood, 3f, 0.2f);
		game.fx.Glint(caughtAt, 0.6f, Fx.Pale, 4.2f, 0.18f);
		game.fx.Spill(caughtAt, Vector3.up, 12, 1.2f);
		if (caught != null)
		{
			captive = caught;
			lifted = game.CanBePushed(caught) && game.Seize(caught);
			heavy = !lifted;
			game.ShakeScreen(0.25f);
		}
	}

	private Vector3 TetherPath(float t, out float lean)
	{
		lean = Mathf.Lerp(0f, 118f, Fx.Smooth((t - 0.85f) / 0.15499997f));
		lean = Mathf.Lerp(lean, 90f, Fx.Smooth((t - 1.005f) / 0.116000056f));
		Vector3 vector = Vector3.down * Mathf.Cos(lean * (MathF.PI / 180f)) + facing * Mathf.Sin(lean * (MathF.PI / 180f));
		Vector3 vector2 = GripAt(Mathf.Min(t, 1.441f), left: false) + vector * 0.44f;
		if (t > 1.005f)
		{
			vector2.y = Mathf.Max(vector2.y, game.GroundBelow(Position).y + 0.3f);
		}
		if (t >= 0.6f)
		{
			return vector2;
		}
		float num = Mathf.Clamp01((t - 0.42f) / 0.18000004f);
		num = num * num * (2.4f - 1.4f * num);
		lean = -28f * Mathf.Sin(MathF.PI * num);
		Vector3 vector3 = caughtAt + Vector3.up * (0.12f * Fx.Smooth((t - 0.345f) / 0.07499999f));
		return Bend(vector3, (vector3 + vector2) * 0.5f + Vector3.up * 0.9f + facing * 0.5f, vector2, num);
	}

	private void DrawTheirWay(float from, float to, float life)
	{
		Vector3[] array = new Vector3[12];
		Vector3[] array2 = new Vector3[12];
		Vector3 vector = Position + Vector3.up * 2.1f - facing * 0.8f;
		for (int i = 0; i < 12; i++)
		{
			Vector3 vector2 = TetherPath(Mathf.Lerp(from, to, (float)i / 11f), out var _);
			Vector3 normalized = (vector2 - vector).normalized;
			array[i] = vector2 - normalized * 0.5f;
			array2[i] = vector2 + normalized * 0.45f;
		}
		game.fx.Swing(array, array2, life, null);
	}

	private static Vector3 Bend(Vector3 a, Vector3 b, Vector3 c, float t)
	{
		return Vector3.Lerp(Vector3.Lerp(a, b, t), Vector3.Lerp(b, c, t), t);
	}

	private void UpdateTether(float dt)
	{
		if (tether == null)
		{
			return;
		}
		if (current == null || current.clip != "Tether" || time > 0.62f)
		{
			tether.alpha -= dt * 9f;
			if (tether.alpha <= 0f)
			{
				tether.gone = true;
				tether = null;
			}
			return;
		}
		tether.hand = Grip(left: false);
		tether.reach = Fx.Out((time - 0.245f) / 0.07999998f);
		tether.grip = Fx.Out((time - 0.345f + 0.03f) / 0.07f);
		Vector3 vector = Vector3.Cross(Vector3.up, facing);
		float lean;
		Vector3 centre;
		if (lifted)
		{
			tether.end = TetherPath(time, out lean);
		}
		else if (caught != null && game.CentreOf(caught, out centre))
		{
			tether.end = centre;
		}
		else if (caught == null)
		{
			tether.end = TetherPath(time, out lean);
		}
		float num = 1f - Mathf.Clamp01((time - 0.245f) / 0.11f);
		float num2 = Mathf.Clamp01((time - 0.42f) / 0.06f) * (1f - Mathf.Clamp01((time - 0.42f) / 0.18000004f));
		tether.slack = vector * (0.45f * num * Mathf.Sin(time * 60f)) + Vector3.up * (0.25f * num) + facing * (0.35f * num2);
	}

	private Vector3 Hauled(float dt)
	{
		if (!heavy || current == null || caught == null)
		{
			return Vector3.zero;
		}
		if (current.clip == "Bite" && time > 1.5799999f && time < 1.76f)
		{
			return facing * (0.24f * rig.scale / 0.18f * playbackSpeed);
		}
		bool flag = current.clip == "Bite" && time >= 0.3f && time < 0.462f;
		bool flag2 = current.clip == "Tether" && time >= 0.42f && time <= 1.141f;
		if ((!flag && !flag2) || !game.CentreOf(caught, out var centre))
		{
			return Vector3.zero;
		}
		Vector3 vector = centre - Position;
		vector.y = 0f;
		float num = vector.magnitude - (flag ? (-0.06f + (clip.TravelAt(0.8f).z - clip.TravelAt(travelTime).z) * rig.scale) : 1.45f) - game.RadiusOf(caught);
		if (!(num <= 0f))
		{
			return vector.normalized * Mathf.Min(num / Mathf.Max(dt, 0.001f), 26f * playbackSpeed);
		}
		return Vector3.zero;
	}

	// ---- Charisma Guard ----
	private void CharismaGuard()
	{
		Move move = Add("RemiliaRetreat", "Guard", 0f, 2.5f, Trick.Holding, 1.45f, 1.25f);
		move.joins = 0.05f;
		move.rest = 0.7f;
		move.safeFrom = 0.06f;
		move.safeTo = 1.62f;
		move.cues.Add(new Cue(0.62f, EyesFlash));
		move.cues.Add(new Cue(0.74f, () =>
		{
			game.StepBack(1.9f, 0.75f);
		}));
		move.cues.Add(new Cue(0.845f, () =>
		{
			game.fx.Charisma(game.GroundBelow(Position), 4.4f * swell);
		}));
		move.cues.Add(new Cue(1.1f, EyesFlash));
		Hit hit = new Hit(0.85300004f, With.Nothing, 1f, 3.9f, 0f, Trick.Holding, 0f, 1.2f)
		{
			sound = "charisma",
			shake = 1f
		};
		hit.offset.y = 0.8f;
		hit.Push(3.4f, outwards: true);
		hit.blow.stagger = 2f;
		move.hits.Add(hit);
	}

	private void UpdateGuard()
	{
		if (current != null && current.clip == "Guard")
		{
			HoldTheHat(Fx.Smooth((time - 0.075f) / 0.085f) * (1f - Fx.Smooth((time - 1.58f) / 0.22f)));
		}
		if (current != null && current.clip == "Guard" && time > 0.5f && time < 0.845f)
		{
			float num = (time - 0.5f) / 0.34500003f;
			game.fx.Gather(Position + Vector3.up * 0.45f, num * num, time);
		}
	}

	private void HoldTheHat(float weight)
	{
		int num = rig.pack.IndexOf("head");
		if (hatHold != null && !(weight <= 0f) && (bool)rig.bone[num])
		{
			Vector3 position = rig.bone[num].position;
			Quaternion quaternion = rig.UprightRotation(num);
			for (int i = 0; i < 2; i++)
			{
				bool left = i == 0;
				float num2 = 0.004f * Mathf.Sin(time * 74f + (float)i * 1.9f) * rig.scale;
				Vector3 vector = position + quaternion * Side(hatHold[0]) + Vector3.up * num2;
				Vector3 vector2 = position + quaternion * Side(hatHold[1]) + Vector3.up * num2;
				rig.ReachArm(left, vector, vector2 - vector, quaternion * Side(new Vector3(0.12f, -0.12f, -1f)), position + quaternion * Side(hatHold[2]), weight);
				Vector3 Side(Vector3 v)
				{
					return new Vector3(left ? v.x : (0f - v.x), v.y, v.z);
				}
			}
		}
	}

	private void EyesFlash()
	{
		EyesFlash(0.15f, 0.34f);
	}

	private void EyesFlash(float size, float life)
	{
		Vector3 vector = PointAt(time, "head", out var turned);
		for (int i = -1; i <= 1; i += 2)
		{
			game.fx.Glint(vector + turned * (new Vector3(eye.x * (float)i, eye.y, eye.z) * rig.scale), size, Fx.Blood, 4.6f, life, 25f);
		}
	}

	// ---- T: the ultimates ----
	private void Ultimates()
	{
		MoonThrow("RemiliaUltimate", 6.4f, Flying.Bursts);
		MoonThrow("RemiliaUltimatePiercing", 8.2f, Flying.Pierces);
		Move move = Add("RemiliaUltimateSkyfall", "Skyfall", 0f, 3.3f, Trick.Skill, 2.8f, 2.7f);
		move.joins = 0.06f;
		move.rest = 0.8f;
		move.airborne = true;
		move.safeFrom = 0.0001f;
		move.safeTo = 2.4819999f;
		move.cues.Add(new Cue(0.06f, () =>
		{
			RaiseMoon(above: true);
		}));
		move.cues.Add(new Cue(0.1f, () =>
		{
			game.StepBack(3.4f, 1f);
		}));
		move.cues.Add(new Cue(0.225f, TakesOff));
		move.cues.Add(new Cue(0.555f, () =>
		{
			TakeGreatSpear(9f);
		}));
		move.cues.Add(new Cue(1.052f, () =>
		{
			LetGo(Flying.Falls);
		}));
		move.cues.Add(new Cue(1.112f, () =>
		{
			game.StepBack(2.6f, 1.5f);
		}));
		move.pauses.Add(new Pause
		{
			from = 0.64f,
			to = 0.7f,
			seconds = 0.55f,
			during = SpearWeighs
		});
		move.cues.Add(new Cue(2.402f, ComesHome));
	}

	private void MoonThrow(string title, float length, Flying kind)
	{
		Move move = Add(title, "Moon", 0f, 3.2f, Trick.Skill, 2.1f, 2f);
		move.rest = 0.9f;
		move.safeFrom = 0.0001f;
		move.safeTo = 1.245f;
		move.cues.Add(new Cue(0.16f, () =>
		{
			RaiseMoon(above: false);
		}));
		move.cues.Add(new Cue(0.12f, () =>
		{
			game.StepBack(3f, 1.02f, 0.9f);
		}));
		move.cues.Add(new Cue(0.6f, () =>
		{
			TakeGreatSpear(length);
		}));
		move.pauses.Add(new Pause
		{
			from = 0.69f,
			to = 0.76f,
			seconds = 0.55f,
			during = SpearWeighs
		});
		move.pauses.Add(new Pause
		{
			from = 1.08f,
			to = 1.13f,
			seconds = 0.6f,
			during = SpearWaits
		});
		move.cues.Add(new Cue(1.02f, () =>
		{
			game.fx.Dust(game.GroundBelow(Position), -facing, 8, 1.2f);
		}));
		move.cues.Add(new Cue(1.215f, () =>
		{
			LetGo(kind);
		}));
		move.cues.Add(new Cue(1.235f, () =>
		{
			game.StepBack(5.5f, 1.25f, 0.7f);
		}));
	}

	private void RaiseMoon(bool above)
	{
		if (moon != null)
		{
			moon.gone = true;
		}
		moonAge = (moonFade = 0f);
		game.fx.Nightfall(above ? 0.46f : 0.52f, above ? 3.5f : 3.4f, 0.45f, 0.6f);
		float num = Mathf.Min(19f, game.RoomTowards(Position + Vector3.up * 3f, facing, 19f));
		float num2 = Mathf.Min(24f, headroom);
		moon = new Fx.Moon
		{
			size = (above ? (num2 * 0.27f) : (num * 0.24f)),
			at = (above ? (Position + facing * (num2 * 0.85f) + Vector3.up * (num2 * 0.85f)) : (Position + facing * num + Vector3.up * (num * 0.36f)))
		};
		moonTop = moon.at;
		moon = game.fx.CallMoon(moon);
		game.PlaySound("moon");
	}

	private void UpdateMoon(float dt)
	{
		if (moon == null)
		{
			return;
		}
		moonAge += dt;
		if (current == null || ((!(current.clip == "Moon") || !(time < 1.72f)) && (!(current.clip == "Skyfall") || !(time < 1.95f))))
		{
			if (moonFade <= 0f)
			{
				game.fx.MoonBreaks(moon);
			}
			moonFade += dt * 1.9f;
			if (moonFade >= 1f)
			{
				moon.gone = true;
				moon = null;
				return;
			}
		}
		moon.risen = Fx.Out(moonAge / 0.55f);
		moon.at = moonTop + Vector3.down * (moon.size * 0.9f * (1f - moon.risen));
		moon.alpha = 1f - Fx.Smooth(moonFade);
		moon.heat = 1f + 0.5f * ((great != null) ? Mathf.Clamp01(greatAge / 0.5f) : 0f);
	}

	private void TakeGreatSpear(float length)
	{
		if (great != null)
		{
			great.gone = true;
		}
		greatOf = current;
		greatLength = length;
		greatAge = 0f;
		great = new Fx.Spear
		{
			alpha = 0f,
			wild = 0.8f
		};
		HoldGreatSpear();
		game.fx.Conjure(great);
		game.PlaySound("great_spear");
		if (length == 9f && swell > 1f)
		{
			Vector3 pos = Vector3.Lerp(great.tail, great.tip, 0.5f);
			for (int i = 0; i < 3; i++)
			{
				game.fx.Ring(pos, Quaternion.LookRotation(great.Along), 0.4f, (3.2f + 1.3f * (float)i) * swell, 0.3f + 0.07f * (float)i, (i == 1) ? Fx.Pale : Fx.Blood, 3f, "torn_ring");
			}
			game.ShakeScreen(0.9f);
		}
	}

	private Vector3 Meant(out Vector3 ground)
	{
		if (FirstPrey(out var _, out var centre) || game.FindTarget(out centre, out var _, out var _))
		{
			ground = game.GroundBelow(centre);
			return centre;
		}
		ground = game.GroundBelow(Position + facing * 12f + Vector3.up);
		return ground + Vector3.up;
	}

	private void HoldGreatSpear()
	{
		Vector3 vector = Grip(left: false);
		int i = rig.pack.IndexOf("rightHand");
		bool flag = current.clip == "Skyfall";
		Vector3 ground;
		Vector3 a;
		if (!flag)
		{
			ground = Vector3.up * 1.25f + facing;
			a = ground.normalized;
		}
		else
		{
			a = HeadInTheAir;
		}
		Vector3 normalized = ((flag ? AimedPoint() : Meant(out ground)) - vector).normalized;
		float num = (flag ? Fx.Smooth((time - 0.76f) / 0.1f) : Fx.Smooth((time - 0.9f) / 0.14f));
		Vector3 normalized2 = Vector3.Slerp(a, normalized, num).normalized;
		Quaternion b = Rig.RotationBetween((rig.UprightRotation(i) * RodInRightHand).normalized, -normalized2);
		float a2 = Quaternion.Angle(Quaternion.identity, b);
		rig.TurnHand(left: false, Quaternion.Slerp(Quaternion.identity, b, num * Mathf.Min(1f, 40f / Mathf.Max(a2, 0.1f))));
		vector = Grip(left: false);
		float num2 = 0.08f + 0.92f * Fx.Snap(greatAge / 0.24f);
		float num3 = greatLength * num2;
		if (flag)
		{
			num3 *= swell;
		}
		float num4 = num3 * 0.4f;
		if (!flag && normalized2.y > 0.01f)
		{
			num4 = Mathf.Clamp((vector.y - game.GroundBelow(Position).y - 0.12f) / normalized2.y, 0.3f, num4);
		}
		great.tail = vector - normalized2 * num4;
		great.tip = great.tail + normalized2 * num3;
		great.breadth = Mathf.Lerp(0.62f, 0.8f, Fx.Smooth(greatAge / 0.5f)) * (flag ? swell : 1f);
		great.heat = 1f + 0.7f * Fx.In((greatAge - 0.1f) / 0.5f);
	}

	private void UpdateGreatSpear(float dt)
	{
		bool flag = current != null && current.clip == "Skyfall";
		if (moon != null && current != null && moonAge > 0.22f && time < (flag ? 0.95f : 1.02f))
		{
			Vector3 hand = ((great != null) ? (great.tail + (great.tip - great.tail) * 0.6f) : Grip(left: false));
			float power = Fx.Smooth((moonAge - 0.22f) / 0.2f) * ((great != null) ? 1f : 0.7f);
			game.fx.Moonlight(moon, hand, power, moonAge);
		}
		if (great != null)
		{
			greatAge += dt * playbackSpeed;
			if (current != greatOf)
			{
				game.fx.SpearIsSpent(great);
				great.gone = true;
				great = null;
			}
			else
			{
				HoldGreatSpear();
				great.alpha = Mathf.Clamp01(greatAge / 0.06f);
				float full = Mathf.Clamp01(greatAge / 0.45f);
				game.fx.Gather(great.tip - great.Along * (greatLength * 0.12f), full, greatAge);
			}
		}
	}

	private void LetGo(Flying kind)
	{
		if (great != null)
		{
			bool flag = kind == Flying.Falls;
			Vector3 vector = GripAt(time, left: false);
			Vector3 vector2 = (flag ? AimedPoint() : WhereItSticks(kind, vector));
			Vector3 normalized = (vector2 - vector).normalized;
			Javelin javelin = new Javelin
			{
				paid = paid,
				extra = boost,
				size = swell,
				kind = kind,
				spear = great,
				way = normalized,
				tip = vector + normalized * (greatLength * swell * 0.45f),
				length = greatLength * swell,
				ends = vector2,
				digs = (flag ? normalized : Digs(normalized))
			};
			ref float speed = ref javelin.speed;
			float num;
			if (flag)
			{
				num = 270f;
			}
			else
			{
				num = ((kind == Flying.Pierces) ? 62f : 92f);
			}
			speed = num;
			Vector3 centre = vector2 - javelin.tip;
			javelin.left = Mathf.Max(0.3f, centre.magnitude);
			if (kind == Flying.Pierces && FirstPrey(out var _, out centre))
			{
				javelin.size *= 1.35f;
			}
			javelin.spear.breadth = ((kind == Flying.Pierces) ? 0.72f : 0.95f);
			javelin.spear.heat = 1.7f;
			javelin.spear.wild = 1f;
			javelin.comet = game.fx.Fall(new Fx.Comet
			{
				way = normalized,
				at = javelin.tip,
				power = 0f
			});
			javelins.Add(javelin);
			great = null;
			if (kind == Flying.Pierces)
			{
				Pierce(javelin, vector + normalized * 0.3f, javelin.tip);
			}
			game.fx.Hurled(vector, normalized, flag ? (Vector3.down * 99999f) : game.GroundBelow(Position), flag ? 1.4f : 1.15f);
			game.LeaveImage();
			game.PlaySound("hurl");
			game.PlaySound("boom", 0.8f);
			game.ShakeScreen(1.4f);
		}
	}

	private Vector3 WhereItSticks(Flying kind, Vector3 hand)
	{
		Vector3 vector = Meant(out var ground);
		if (kind != Flying.Pierces || FirstPrey(out var _, out var _))
		{
			return ground;
		}
		Vector3 normalized = Flat(vector - hand).normalized;
		float num = Mathf.Max(3f, game.RoomTowards(Position + Vector3.up, normalized, 24f) - 0.6f);
		return game.GroundBelow(Position + normalized * num + Vector3.up);
	}

	private static Vector3 Digs(Vector3 way)
	{
		Vector3 normalized = Flat(way).normalized;
		float f = Mathf.Max(28f, Mathf.Asin(Mathf.Clamp(0f - way.y, -1f, 1f)) * 57.29578f) * (MathF.PI / 180f);
		return (normalized * Mathf.Cos(f) + Vector3.down * Mathf.Sin(f)).normalized;
	}

	private void Sticks(Javelin j)
	{
		j.stands = 0f;
		j.left = 0f;
		j.tip = j.ends + j.digs * 0.85f;
		PlaceJavelin(j);
		bool flag = j.kind == Flying.Pierces;
		game.fx.DrivenIn(j.ends, j.digs, flag ? 2.3f : 2.7f);
		game.fx.Seal(j.ends + Vector3.up * 0.05f, Fx.Floor, (flag ? 6f : 6.5f) * j.size * 0.8f, (flag ? 0.55f : 0.34f) + 0.08f, 2f, 0f, 260f);
		game.PlaySound("sticks");
		game.ShakeScreen(1.4f);
	}

	private void UpdateJavelins(float dt)
	{
		for (int num = javelins.Count - 1; num >= 0; num--)
		{
			Javelin javelin = javelins[num];
			if (javelin.stands >= 0f)
			{
				Stands(javelin, dt);
			}
			else
			{
				Flies(javelin, dt);
			}
			if (javelin.spear == null)
			{
				javelins.RemoveAt(num);
			}
		}
	}

	private void Flies(Javelin j, float dt)
	{
		float num = Mathf.Min(j.speed * dt, j.left);
		Vector3 tip = j.tip;
		Vector3 vector = tip + j.way * num;
		j.left -= num;
		j.flown += num;
		if (j.kind == Flying.Bursts && game.Sweep(tip - j.way * (j.length * 0.3f), vector, 0.55f, null, out var _, out var at, out var _))
		{
			j.ends = game.GroundBelow(at + Flat(j.way).normalized * 0.35f + Vector3.up * 0.5f);
			Sticks(j);
			return;
		}
		j.tip = vector;
		if (j.kind == Flying.Pierces)
		{
			Pierce(j, tip, vector);
		}
		PlaceJavelin(j);
		if (j.kind == Flying.Pierces)
		{
			game.fx.ThrustTrail(tip - j.way * j.length, vector, 0.55f, 0.22f);
			for (int i = 0; i < 5; i++)
			{
				game.fx.rays.Add(vector - j.way * UnityEngine.Random.Range(0f, j.length) + Vector3.Cross(j.way, UnityEngine.Random.onUnitSphere).normalized * UnityEngine.Random.Range(0.3f, 1.1f), j.way, UnityEngine.Random.Range(1.5f, 4f), 0.016f, (i % 2 == 0) ? Fx.Pale : Fx.Blood, 1f);
			}
		}
		else
		{
			game.fx.ThrustTrail(tip - j.way * j.length, vector, (j.kind == Flying.Falls) ? 1.7f : 1f, 0.34f);
		}
		CarryAlong(j);
		if (!(j.left > 0f))
		{
			if (j.kind == Flying.Falls)
			{
				Bursts(j, j.ends + Vector3.up * 0.4f, 9.5f * j.size, 17f, pillar: true);
			}
			else
			{
				Sticks(j);
			}
		}
	}

	private void PlaceJavelin(Javelin j)
	{
		Vector3 vector = ((j.kind == Flying.Falls) ? j.way : Vector3.Slerp(j.way, j.digs, Fx.Smooth(1f - j.left / 7f)).normalized);
		j.spear.tip = j.tip;
		j.spear.tail = j.tip - vector * j.length;
		if (j.comet != null)
		{
			j.comet.at = j.tip;
			j.comet.power = ((j.kind == Flying.Falls) ? 1f : 0.5f) * Fx.Smooth((j.flown - 2f) / 7f);
			j.comet.way = j.way;
		}
	}

	private void Pierce(Javelin j, Vector3 from, Vector3 to)
	{
		int num = Mathf.Max(1, Mathf.CeilToInt((to - from).magnitude / 0.7f));
		for (int i = 0; i <= num; i++)
		{
			around.Clear();
			game.FindAll(Vector3.Lerp(from, to, (float)i / (float)num), 0.95f, around);
			foreach (object item in around)
			{
				if (j.struck.Add(item) && game.CentreOf(item, out var centre))
				{
					Blow blow = new Blow
					{
						paid = j.paid,
						extra = j.extra,
						kind = Trick.Skill,
						damage = 4f,
						stagger = 2f,
						hitStop = 0.03f,
						effectSize = 1.5f,
						silent = true
					};
					game.ApplyBlow(item, centre, blow);
					game.fx.Burst(centre, 1.3f, Fx.Scarlet, 3.4f, 0.2f);
					game.fx.Glint(centre, 1.1f, Fx.Pale, 4.6f, 0.18f);
					game.fx.Spill(centre, j.way * 8f, 24, 2f);
					game.fx.AirRing(centre, j.way, 1.1f, 0f);
					game.PlaySound("impale", 1f, UnityEngine.Random.Range(0.95f, 1.1f));
					game.ShakeScreen(0.6f);
					if (j.carried.Count < 8 && game.CanBePushed(item) && game.Seize(item))
					{
						j.carried.Add(item);
					}
					else
					{
						j.wounded.Add(item);
					}
				}
			}
		}
	}

	private void CarryAlong(Javelin j)
	{
		for (int i = 0; i < j.carried.Count; i++)
		{
			Vector3 along = j.spear.Along;
			Vector3 vector = j.tip - along * (j.length * 0.22f + 0.62f * (float)i) + Vector3.Cross(Vector3.up, j.way) * (0.1f * ((i % 2 == 0) ? 1f : (-1f)));
			vector.y = Mathf.Max(vector.y, game.GroundBelow(vector).y + 0.75f);
			game.Carry(j.carried[i], vector, 24f + 9f * (float)(i % 3));
		}
	}

	private void Stands(Javelin j, float dt)
	{
		j.stands += dt;
		bool flag = j.kind == Flying.Pierces;
		float num = Mathf.Clamp01(j.stands / (flag ? 0.55f : 0.34f));
		if (j.comet != null)
		{
			j.comet.gone = true;
			j.comet = null;
		}
		float num2 = Mathf.Exp((0f - j.stands) * 9f) * 0.1f;
		Vector3 normalized = Vector3.Cross(Vector3.up, j.digs).normalized;
		j.spear.tip = j.tip;
		j.spear.tail = j.tip - j.digs * j.length + (normalized + Vector3.up * 0.5f) * (num2 * 4f * Mathf.Sin(j.stands * 90f + 2f));
		j.spear.heat = 1f + 2.4f * num * num;
		j.spear.breadth = (flag ? 0.72f : 0.95f) + 0.8f * num * num;
		Vector3 vector = j.ends + Vector3.up * 0.5f - j.digs * (flag ? (j.length * 0.2f) : 0.4f);
		game.fx.DrawIn(vector, num, j.stands * 1.6f);
		CarryAlong(j);
		foreach (object item in j.wounded)
		{
			if (game.CentreOf(item, out var centre))
			{
				game.fx.Gather(centre, num, j.stands);
			}
		}
		if (num < 1f)
		{
			return;
		}
		foreach (object item2 in j.wounded)
		{
			if (game.CentreOf(item2, out var centre2) && (centre2 - vector).magnitude > 6f * j.size)
			{
				Blow blow = new Blow
				{
					paid = j.paid,
					extra = j.extra,
					kind = Trick.Skill,
					damage = 9f,
					stagger = 3f,
					silent = true
				};
				game.ApplyBlow(item2, centre2, blow);
				game.fx.RedExplosion(centre2, 1.5f, game.GroundBelow(centre2));
			}
		}
		foreach (object item3 in j.carried)
		{
			game.LetGo(item3, Vector3.zero);
		}
		j.carried.Clear();
		if (!flag)
		{
			Bursts(j, vector, 6.5f * j.size, 12f, pillar: true);
			return;
		}
		bool flag2 = Has("EncoreSlam") && release != null;
		Bursts(j, vector, 6f * j.size, 9f, pillar: false, flag2);
		if (flag2)
		{
			AsksForAnEncore(j.ends, 6f * j.size);
		}
	}

	private void Bursts(Javelin j, Vector3 at, float reach, float damage, bool pillar, bool drawsIn = false)
	{
		Vector3 ground = game.GroundBelow(at + Vector3.up);
		Vector3 forward = ((Flat(j.way).sqrMagnitude > 0.01f) ? Flat(j.way).normalized : facing);
		if (j.stands < 0f)
		{
			j.tip = at;
			PlaceJavelin(j);
		}
		game.fx.SpearIsSpent(j.spear, 5f);
		j.spear.gone = true;
		j.spear = null;
		if (j.comet != null)
		{
			j.comet.gone = true;
			j.comet = null;
		}
		game.fx.ScarletRuin(at, ground, forward, reach, pillar);
		game.fx.ImpactFrame(at, reach + 1f, Fx.Blood);
		Blow blow = new Blow
		{
			paid = j.paid,
			extra = j.extra,
			kind = Trick.Skill,
			damage = damage,
			stagger = 4f,
			hitStop = 0.28f,
			hitStopSpeed = 0.03f,
			effectSize = 2f,
			silent = true,
			epicentre = at,
			outwards = true
		};
		if (!drawsIn)
		{
			blow.shove = (object _) => 5f;
		}
		game.Strike(at, reach, blow, new HashSet<object>());
		MoonGives();
		game.PlaySound((j.kind == Flying.Falls) ? "skyfall" : "ruin");
		game.ShakeScreen((j.kind == Flying.Falls) ? 3.4f : 2.6f);
	}

	private void SpearWeighs(float k)
	{
		if (great != null)
		{
			if (k < 0.04f && !weighed)
			{
				weighed = true;
				Vector3 pos = Vector3.Lerp(great.tail, great.tip, 0.5f);
				game.fx.Ring(pos, Quaternion.LookRotation(great.Along), 0.3f, 3f, 0.5f, Fx.Blood, 3f, "torn_ring");
				game.fx.Glint(great.tip, 1.6f, Fx.Pale, 5f, 0.32f);
				game.PlaySound("boom", 0.7f, 0.6f);
				game.PlaySound("heartbeat");
				game.ShakeScreen(0.7f);
				Presses(0.8f);
			}
			game.fx.LightRunsAlong(great, k * 1.25f, 0.8f);
			Lifts(0.5f + 0.5f * k);
		}
	}

	private void SpearWaits(float k)
	{
		if (great == null)
		{
			return;
		}
		if (weighed)
		{
			weighed = false;
			game.fx.Nightfall(0.34f, 0.95f, 0.22f, 0.3f);
			game.PlaySound("breath");
			if (current.clip != "Skyfall")
			{
				game.StepBack(1.4f, 0.62f, 0.5f);
			}
		}
		great.heat = 1.7f + 1.1f * k * k;
		game.fx.LightRunsAlong(great, k * 2f % 1f, 1.2f + k);
		game.fx.PointBurns(great, k);
		Lifts(1f + k);
		if (k > 0.2f && k < 0.92f && !Aiming)
		{
			game.ShakeScreen(0.1f + 0.3f * k);
		}
	}

	private void Presses(float power)
	{
		Vector3 vector = game.GroundBelow(Position + Vector3.up * 0.3f);
		if (!(current.clip == "Skyfall"))
		{
			game.fx.Ring(vector + Vector3.up * 0.05f, Fx.Floor, 0.3f, 3.4f * power, 0.5f, Fx.Blood, 2.4f, "torn_ring");
			for (int i = 0; i < 6; i++)
			{
				game.fx.Dust(vector, Quaternion.AngleAxis((float)i * 60f, Vector3.up) * facing, 3, 1.1f * power);
			}
		}
	}

	private void Lifts(float power)
	{
		if (current.clip != "Skyfall")
		{
			game.fx.Pebbles(game.GroundBelow(Position + Vector3.up * 0.3f), power);
		}
	}

	private void DropTheMoon()
	{
		if (moon != null)
		{
			moon.gone = true;
			moon = null;
		}
		if (great != null)
		{
			great.gone = true;
			great = null;
		}
		foreach (Javelin javelin in javelins)
		{
			foreach (object item in javelin.carried)
			{
				game.LetGo(item, Vector3.zero);
			}
			if (javelin.spear != null)
			{
				javelin.spear.gone = true;
			}
			if (javelin.comet != null)
			{
				javelin.comet.gone = true;
			}
		}
		javelins.Clear();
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
		VampireClaw();
		ChargeAttacks();
		RendingDash();
		BloodTetherSlam();
		CharismaGuard();
		HeartbreakWave();
		VampiresBite();
		ConvergingArrows();
		NightlessCastle();
		ScarletWings();
		Ultimates();
		SpeedingDemon();
		Carriers();
	}

	private void Carriers()
	{
		CarriedBy("RemiliaCombo1", "WandCombo1", 1.07f);
		CarriedBy("RemiliaCombo2", "WandCombo2", 1.2f);
		CarriedBy("RemiliaCombo3", "combo_04_2", 1.17f);
		CarriedBy("RemiliaCombo4", "combo_02_4", 1.37f);
		CarriedBy("RemiliaCombo5", "attack_02", 2.53f);
		CarriedBy("RemiliaCharge1", "attack_02", 2.53f);
		CarriedBy("RemiliaCharge2", "atk_2", 2.67f);
		CarriedBy("RemiliaRetreatShot", "atk_2", 2.67f);
		CarriedBy("RemiliaRetreat", "SuperNova", 2.67f);
		CarriedBy("RemiliaBarrage1", "atk_2", 2.67f);
		string[] array = new string[10] { "RemiliaCharge3", "RemiliaDash", "RemiliaJump", "RemiliaGrap", "RemiliaBarrage2", "RemiliaSpecial", "RemiliaRampage", "RemiliaUltimate", "RemiliaUltimatePiercing", "RemiliaUltimateSkyfall" };
		foreach (string title in array)
		{
			CarriedBy(title, "atk_5", 4.67f);
		}
	}

	private void CarriedBy(string title, string animation, float length)
	{
		moves[title].gameAnimation = animation;
		moves[title].gameAnimationLength = length;
	}

	private Move Add(string title, string clip, float from, float to, Trick kind, float act, float open)
	{
		Dictionary<string, Move> dictionary = moves;
		Move move = new Move
		{
			title = title,
			clip = clip,
			from = from,
			to = to,
			kind = kind,
			activeUntil = act,
			cancelFrom = open
		};
		Move result = move;
		dictionary[title] = move;
		return result;
	}

	// ---- Basic attack: Vampire Claw ----
	private void VampireClaw()
	{
		Move move = Add("RemiliaCombo1", "Combo", 0f, 0.41f, Trick.Combo, 0.36f, 0.42f);
		move.hits.Add(new Hit(0.275f, With.RightClaw, 1.15f, 1.15f, 0.95f, Trick.Combo)
		{
			sound = "claw1"
		});
		move = Add("RemiliaCombo2", "Combo", 0.4f, 0.77f, Trick.Combo, 0.34f, 0.4f);
		move.hits.Add(new Hit(0.64f, With.LeftClaw, 1.15f, 1.15f, 0.95f, Trick.Combo)
		{
			sound = "claw2"
		});
		move = Add("RemiliaCombo3", "Combo", 0.76f, 1.41f, Trick.Combo, 0.6f, 0.66f);
		move.cues.Add(new Cue(1f, ReachOut));
		move.hits.Add(new Hit(1.1f, With.Nothing, 0.8f, 1.25f, 2.6f, Trick.Combo, 0f)
		{
			sound = "reach"
		});
		move.hits.Add(new Hit(1.25f, With.Nothing, 1f, 1.9f, 1.9f, Trick.Combo, 0f, 1.2f)
		{
			sound = "haul",
			shake = 0.35f
		}.Drag(1.2f));
		move = Add("RemiliaCombo4", "Combo", 1.42f, 2.25f, Trick.Combo, 0.78f, 0.84f);
		for (int i = 0; i < 8; i++)
		{
			bool left = i % 2 == 1;
			float num = 1.548f + (float)i * 0.088f;
			Hit hit = new Hit(num, left ? With.LeftClaw : With.RightClaw, 0.33f, 1.2f, 1f, Trick.Combo, 0.42f, 0.85f)
			{
				sound = ((i % 2 == 0) ? "claw1" : "claw2"),
				drawnBefore = 0.05f,
				drawnAfter = 0.018f,
				lasts = 0.19f,
				width = 0.05f,
				echoes = 1,
				clean = true
			};
			hit.blow.quiet = i % 3 != 0;
			move.hits.Add(hit);
			move.cues.Add(new Cue(num - 0.035f, () =>
			{
				game.GhostArm(left, 0.8f, 0.17f);
			}));
			move.cues.Add(new Cue(num - 0.015f, () =>
			{
				game.GhostArm(left, 1.1f, 0.15f);
			}));
		}
		move = Add("RemiliaCombo5", "Combo", 2.26f, 4.05f, Trick.Combo, 1.14f, 1.2f);
		move.rest = 0.9f;
		move.cues.Add(new Cue(2.6f, () =>
		{
			game.fx.Gust(Position + Vector3.up * 1.25f - facing * 0.3f, Vector3.up, 1f);
		}));
		move.hits.Add(new Hit(2.765f, With.BothClaws, 2.2f, 1.9f, 1.2f, Trick.Combo, 0.8f, 1.5f)
		{
			sound = "crash",
			shake = 1f,
			drawnBefore = 0.085f,
			drawnAfter = 0.055f,
			lasts = 0.3f,
			width = 0.075f
		});
		move.cues.Add(new Cue(2.8f, () =>
		{
			game.fx.Crash(game.GroundBelow(Position), facing, 3.4f);
		}));
	}

	// ---- Retreat shot: Heartbreak Wave ----
	private void HeartbreakWave()
	{
		Move move = Add("RemiliaRetreatShot", "Heart", 0f, 2.55f, Trick.Combo, 1.1f, 1.02f);
		move.rest = 0.7f;
		move.cues.Add(new Cue(0.12f, () =>
		{
			game.fx.Gust(Position + Vector3.up * 0.5f, facing, 1.3f);
		}));
		move.cues.Add(new Cue(0.8f, () =>
		{
			game.StepBack(2.6f, 0.85f);
		}));
		move.cues.Add(new Cue(0.46f, () =>
		{
			token = game.fx.Show(new Fx.Token
			{
				at = HeartAt(),
				way = facing
			});
			game.PlaySound("heart");
		}));
		move.cues.Add(new Cue(0.66f, HeartBeats));
		move.cues.Add(new Cue(0.872f, SendHeart));
	}

	private Vector3 HeartAt()
	{
		return (Grip(left: true) + Grip(left: false)) * 0.5f + facing * (0.045f * rig.scale) - Vector3.up * (0.024f * rig.scale);
	}

	private void HeartBeats()
	{
		game.fx.HeartBeat(HeartAt(), facing);
		game.PlaySound("heartbeat");
	}

	private void SendHeart()
	{
		Vector3 vector = HeartAt();
		Vector3 normalized = facing;
		if (game.FindTarget(out var centre, out var _, out var _) && Vector3.Dot((centre - vector).normalized, facing) > 0.5f)
		{
			normalized = (centre - vector).normalized;
			normalized.y = Mathf.Clamp(normalized.y, -0.35f, 0.6f);
			normalized = normalized.normalized;
		}
		SendHearts(vector, normalized, paid, 0f);
	}

	private void SendHearts(Vector3 at, Vector3 way, int paid, float stuns)
	{
		SendOneHeart(at, way, paid, 1f, stuns);
		if (Has("SecondHeartbeat"))
		{
			Schedule(0.165f, () =>
			{
				game.PlaySound("heartbeat");
			});
			Schedule(0.3f, () =>
			{
				SendOneHeart(at, way, paid, 1.12f, 0f);
			});
		}
	}

	private void SendOneHeart(Vector3 at, Vector3 way, int paid, float pitch, float stuns)
	{
		game.fx.HeartIsSent(at, way, game.GroundBelow(at));
		Blow blow = new Blow
		{
			kind = Trick.Combo,
			paid = paid,
			damage = 2f,
			stagger = 1.8f,
			hitStop = 0.05f,
			hitStopSpeed = 0.05f,
			effectSize = 1.3f,
			silent = true
		};
		if (stuns <= 0f)
		{
			blow.shove = (object _) => 4.2f;
		}
		hearts.Add(new Heart
		{
			stuns = stuns,
			from = at,
			far = 9f,
			blow = blow,
			wave = game.fx.Send(new Fx.HeartWave
			{
				at = at,
				way = way,
				size = 0.2f
			})
		});
		game.PlaySound("heart_wave", 1f, pitch);
		game.ShakeScreen(0.8f);
	}

	private void UpdateHearts(float dt)
	{
		for (int num = hearts.Count - 1; num >= 0; num--)
		{
			Heart heart = hearts[num];
			Vector3 at = heart.wave.at;
			heart.age += dt;
			float num2 = Mathf.Clamp01(heart.age / 0.54f);
			float num3 = Mathf.Clamp01((heart.age - 0.54f) / 0.13f);
			float num4 = 1f - Mathf.Pow(1f - num2, 1.2f);
			heart.wave.at = heart.from + heart.wave.way * (heart.far * num4) + Vector3.down * (0.55f * num4);
			heart.wave.size = Mathf.Lerp(0.14f, 2.9f, num4) * (1f + 0.18f * num3);
			heart.wave.wake = Mathf.Min(1.2f + 2.4f * num4, heart.far * num4) * (1f - 0.6f * num3);
			heart.wave.alpha = 1f - num3;
			if (num2 < 1f)
			{
				game.fx.HeartWind(heart.wave, 1f - 0.5f * num2);
				game.fx.HeartCuts(heart.wave, game.GroundBelow(heart.wave.at).y);
				if (UnityEngine.Random.value < dt * 40f)
				{
					game.fx.Dust(game.GroundBelow(heart.wave.at), heart.wave.way, 2);
				}
				Break(heart, at);
			}
			if (num3 >= 1f)
			{
				heart.wave.gone = true;
				hearts.RemoveAt(num);
			}
		}
	}

	private void Break(Heart h, Vector3 was)
	{
		Vector3 vector = h.wave.at - was;
		int num = Mathf.Max(1, Mathf.CeilToInt(vector.magnitude / 0.8f));
		for (int i = 1; i <= num; i++)
		{
			struckBefore.Clear();
			struckBefore.UnionWith(h.struck);
			if (game.Strike(was + vector * ((float)i / (float)num), Mathf.Max(0.8f, h.wave.size * 0.9f), h.blow, h.struck) == 0)
			{
				continue;
			}
			foreach (object item in h.struck)
			{
				if (!struckBefore.Contains(item) && game.CentreOf(item, out var centre))
				{
					if (h.stuns > 0f)
					{
						game.Stun(item, h.stuns);
						game.fx.Ring(centre, game.fx.Facing(centre), 0.9f, 0.5f, 0.3f, Fx.Pale, 3f, "torn_ring");
					}
					game.fx.Burst(centre, 1.1f, Fx.Blood, 2.8f, 0.18f);
					game.fx.Glint(centre, 0.8f, Fx.Pale, 4.2f, 0.18f);
					game.fx.Spill(centre, h.wave.way * 3f + Vector3.up * 1.5f, 14, 1.6f);
					game.PlaySound("heart_hits");
				}
			}
		}
	}

	private void UpdateToken()
	{
		if (token == null)
		{
			return;
		}
		if (current == null || !(current.clip == "Heart") || !(time < 0.872f))
		{
			token.gone = true;
			token = null;
			return;
		}
		float num = Mathf.Max(0f, 1f - Mathf.Abs(time - 0.68f) / 0.06f);
		token.at = HeartAt();
		token.way = facing;
		token.size = rig.scale * (0.04f + 0.012f * num) * Fx.Snap((time - 0.46f) / 0.1f);
		token.heat = 1f + num + 1.6f * Fx.In((time - 0.74f) / 0.12f);
		if (time > 0.72f)
		{
			game.fx.Gather(token.at, (time - 0.72f) / 0.15f, time);
		}
	}

	// ---- Charged barrage 1 ----
	private void ConvergingArrows()
	{
		Move move = Add("RemiliaBarrage1", "Arrows", 0f, 2.05f, Trick.Holding, 1.16f, 1.1f);
		move.rest = 0.7f;
		move.cues.Add(new Cue(0.1f, () =>
		{
			game.StepBack(2.4f, 1.35f, 0.5f);
		}));
		move.cues.Add(new Cue(0.22f, CallArrows));
		move.cues.Add(new Cue(0.905f, () =>
		{
			DrawTheFlag(0.8f, 0.955f, 0.3f);
		}));
		move.cues.Add(new Cue(0.905f, () =>
		{
			game.fx.Gust(Grip(left: false), Vector3.down, 1.2f);
			game.PlaySound("flag");
			game.ShakeScreen(0.3f);
			if (volley != null)
			{
				volley.loosed = 0f;
			}
		}));
	}

	private void DrawTheFlag(float from, float to, float life)
	{
		Vector3[] array = new Vector3[10];
		Vector3[] array2 = new Vector3[10];
		for (int i = 0; i < 10; i++)
		{
			float t = Mathf.Lerp(from, to, (float)i / 9f);
			Vector3 vector = PointAt(t, "rightUpperArm", out var _);
			Vector3 vector2 = GripAt(t, left: false) - vector;
			array[i] = vector + vector2 * 0.55f;
			array2[i] = vector + vector2 * 1.75f;
		}
		game.fx.Swing(array, array2, life, null);
	}

	private void CallArrows()
	{
		Vector3 centre = Position + facing * 6f + Vector3.up;
		object obj = target;
		if (obj == null || !game.CentreOf(obj, out centre))
		{
			obj = null;
		}
		Blow blow = Mine(new Blow
		{
			kind = Trick.Holding,
			barrage = true,
			damage = 0.42f,
			stagger = 0.5f,
			hitStop = 0f,
			effectSize = 0.7f,
			quiet = true
		});
		int num = 48 + 6 * Mathf.RoundToInt(Worth("ArrowStorm"));
		volley = new Volley
		{
			who = obj,
			heart = centre,
			blow = blow,
			count = num,
			way = new Vector3[num],
			far = new float[num]
		};
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 29 % num;
			float num3 = Mathf.Lerp(1f, -0.12f, ((float)num2 + 0.5f) / (float)num);
			float num4 = Mathf.Sqrt(1f - num3 * num3);
			float f = (float)num2 * 2.39996f;
			volley.way[i] = new Vector3(Mathf.Cos(f) * num4, num3, Mathf.Sin(f) * num4);
			volley.far[i] = 5.4f * ((num2 % 3 == 0) ? 1.14f : ((num2 % 3 == 1) ? 1f : 0.88f));
		}
		game.fx.ArrowSigns(centre, game.GroundBelow(centre), 5.4f, 0.95f);
		Vector3 vector = Grip(left: false);
		game.fx.Glint(vector, 0.6f, Fx.Pale, 4.2f, 0.2f);
		game.fx.Burst(vector, 0.45f, Fx.Blood, 2.6f, 0.18f);
		game.PlaySound("arrows_called");
	}

	private void UpdateVolley(float dt)
	{
		Volley volley = this.volley;
		if (volley == null)
		{
			return;
		}
		volley.age += dt;
		if (volley.loosed < 0f && (current == null || current.clip != "Arrows"))
		{
			volley.fade -= dt * 5f;
			if (volley.fade <= 0f)
			{
				this.volley = null;
				return;
			}
		}
		if (volley.who != null && game.CentreOf(volley.who, out var centre))
		{
			volley.heart = centre;
		}
		if (volley.loosed >= 0f)
		{
			volley.loosed += dt;
		}
		for (int i = volley.landed; i < volley.count; i++)
		{
			float num = volley.age - (float)i * 0.0095f * 48f / (float)volley.count;
			if (num <= 0f)
			{
				continue;
			}
			float num2 = Fx.Snap(num / 0.15f);
			float num3 = volley.far[i] + (1f - num2) * 2.2f + 0.05f * Mathf.Sin(volley.age * 23f + (float)i * 1.7f);
			float heat = 1f + Mathf.Max(0f, 1f - num * 6f);
			float num4 = ((volley.loosed < 0f) ? (-1f) : (volley.loosed - (float)(i / 6) * 0.034f));
			if (num4 > 0f)
			{
				float num5 = Mathf.Sin(MathF.PI * Mathf.Clamp01(num4 / 0.055f)) * 0.45f;
				float num6 = Mathf.Clamp01((num4 - 0.033f) / 0.125f);
				num3 = Mathf.Lerp(num3 + num5, 0.1f, num6 * num6);
				heat = 1.5f;
				if (num6 > 0.05f)
				{
					Vector3 head = volley.heart + volley.way[i] * (num3 + 0.9f);
					game.fx.rays.Add(head, -volley.way[i], Mathf.Min(3.4f, volley.far[i] * num6 * 1.3f), 0.03f, Fx.Blood, 0.95f);
				}
			}
			game.fx.Arrow(volley.heart + volley.way[i] * num3, -volley.way[i], 1.35f * (0.4f + 0.6f * num2), Mathf.Clamp01(num * 14f) * volley.fade, heat);
		}
		while (volley.loosed >= 0f && volley.landed < volley.count && volley.loosed >= (float)(volley.landed / 6) * 0.034f + 0.033f + 0.125f)
		{
			ArrowsLand(volley);
		}
	}

	private void ArrowsLand(Volley v)
	{
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = -v.way[v.landed + i];
			if (i % 3 == 0)
			{
				game.fx.ThrustTrail(v.heart - vector * 2.6f, v.heart + vector * 1.3f, 0.1f, 0.16f);
			}
			game.fx.Embers(v.heart, 3, 7f, (i % 2 == 0) ? Fx.Pale : Fx.Blood, 0.28f);
		}
		v.blow.cutDirection = v.way[v.landed];
		game.Strike(v.heart, 1.35f, v.blow, new HashSet<object>());
		v.landed += 6;
		game.PlaySound("arrow", 0.8f, UnityEngine.Random.Range(0.94f, 1.08f));
		game.ShakeScreen(0.22f);
		if (v.landed >= v.count)
		{
			game.fx.ArrowsMeet(v.heart, game.GroundBelow(v.heart), 1.15f);
			Blow blow = new Blow
			{
				kind = Trick.Holding,
				barrage = true,
				paid = v.blow.paid,
				damage = 2f,
				stagger = 2f,
				hitStop = 0.05f,
				hitStopSpeed = 0.05f,
				effectSize = 1.5f,
				silent = true
			};
			game.Strike(v.heart, 2.4f, blow, new HashSet<object>());
			game.PlaySound("arrows_meet");
			game.ShakeScreen(1.1f);
			volley = null;
		}
	}

	// ---- Charged barrage 2 ----
	private void NightlessCastle()
	{
		Move move = Add("RemiliaBarrage2", "Castle", 0f, 4.05f, Trick.Holding, 3.3f, 3.2f);
		move.airborne = true;
		move.rest = 0.9f;
		move.safeFrom = 0.0001f;
		move.safeTo = move.to;
		move.cues.Add(new Cue(0.05f, () =>
		{
			game.fx.Nightfall(0.5f, 3.11f, 0.3f, 0.6f);
			game.fx.Bats(Position + Vector3.up * 0.8f, 14, 4.5f, Vector3.up * 1.5f, 0.8f);
			game.PlaySound("bats");
		}));
		move.cues.Add(new Cue(0.238f, StandsAboveThem));
		move.cues.Add(new Cue(0.9f, () =>
		{
			game.fx.CrossIsNear(HeartOfTheCross(), Across(), 17f * swell, 13f * swell, 0.19f);
		}));
		move.cues.Add(new Cue(1.05f, () =>
		{
			Vector3 centre = HeartOfTheCross();
			Vector3 ground = game.GroundBelow(Position);
			cross = game.fx.Raise(new Fx.Cross
			{
				centre = centre,
				across = Across(),
				down = centre.y - ground.y + 0.1f,
				up = 10.5f * swell,
				arm = 12.5f * swell,
				size = swell
			});
			game.fx.CastleRises(centre, ground, Across(), 5.2f * swell, 1.51f);
			game.PlaySound("castle");
		}));
		move.cues.Add(new Cue(2.56f, () =>
		{
			if (cross != null)
			{
				game.fx.CastleFalls(cross, game.GroundBelow(Position), 5.2f * swell);
			}
		}));
		move.cues.Add(new Cue(2.795f, ComesHome));
		move.hits.Add(CastleHit(1.06f, 2.6f, 2.2f, 1.8f));
		int num = 11;
		for (int num2 = 1; num2 <= num; num2++)
		{
			Hit hit = CastleHit(1.05f + (float)num2 * 0.125f, 0.62f, 0.6f, 0.3f);
			hit.blow.quiet = num2 % 3 != 0;
			hit.sound = ((num2 % 3 == 0) ? "castle_beat" : null);
			move.hits.Add(hit);
			if (num2 % 3 == 0)
			{
				move.cues.Add(new Cue(hit.time, () =>
				{
					game.fx.CastleBeat(HeartOfTheCross(), game.GroundBelow(Position), 5.2f * swell);
				}));
			}
		}
		Hit hit2 = CastleHit(2.57f, 2.2f, 2f, 1.2f).Push(3f, outwards: true);
		hit2.sound = "castle_out";
		move.hits.Add(hit2);
	}

	private static Hit CastleHit(float at, float damage, float stagger, float shake)
	{
		return new Hit(at, With.Nothing, damage, 4.7f, 0f, Trick.Holding, 0f, 1.2f)
		{
			shake = shake,
			blow = 
			{
				hitStop = 0f,
				stagger = stagger,
				melee = false,
				barrage = true,
				ultimate = true
			}
		};
	}

	private void StandsAboveThem()
	{
		Vector3 position = Position;
		Vector3 vector = Position + facing * game.RoomTowards(Position, facing, 5f);
		if (target != null && game.CentreOf(target, out var centre))
		{
			Vector3 vector2 = position - centre;
			vector2.y = 0f;
			vector = game.GroundBelow(centre) + ((vector2.sqrMagnitude > 0.01f) ? vector2.normalized : (-facing)) * Mathf.Max(0f, game.RadiusOf(target) - 0.3f);
		}
		game.LeaveImage();
		Vector3 vector3 = game.fx.cameraPosition - vector;
		vector3.y = 0f;
		if (vector3.sqrMagnitude > 0.25f)
		{
			facing = vector3.normalized;
		}
		game.Teleport(vector, facing);
		Vector3 vector4 = BodyAt(0.28800002f);
		game.fx.Bats(vector4, 16, 5f, Vector3.zero, 0.8f);
		game.fx.Ring(vector4, game.fx.Facing(vector4), 0.3f, 1.7f, 0.3f, Fx.Blood, 2.6f, "torn_ring");
		game.fx.Seal(game.GroundBelow(vector) + Vector3.up * 0.05f, Fx.Floor, 5.2f * swell * 0.9f, 0.91199994f, 1.7f, 0f, 200f);
		game.StepBack(26f, 2.5570002f, 1.7f);
		game.PlaySound("blur", 1f, 0.8f);
	}

	private void ComesHome()
	{
		Vector3 vector = BodyAt(time - 0.02f);
		if (target != null && game.CentreOf(target, out var centre))
		{
			Vector3 vector2 = Flat(game.fx.cameraPosition - centre);
			vector2 = ((vector2.sqrMagnitude > 0.25f) ? vector2.normalized : facing);
			facing = -vector2;
			game.Teleport(game.PlaceToStand(game.GroundBelow(centre) + vector2 * (game.RadiusOf(target) + 1.5f)), facing);
		}
		Vector3 vector3 = Position + Vector3.up * 0.8f;
		game.LeaveImage();
		game.fx.Bats(vector, 16, 5f, Vector3.down * 9f, 0.8f, 0.2f);
		for (int i = 1; i < 7; i++)
		{
			game.fx.Bats(Vector3.Lerp(vector, vector3, (float)i / 7f), 3, 2.5f, Vector3.down * 8f, 0.6f, 0.16f);
		}
		game.fx.Bats(vector3, 14, 5f, Vector3.up * 1.2f, 0.8f);
		game.fx.Ring(game.GroundBelow(Position) + Vector3.up * 0.05f, Fx.Floor, 0.2f, 2.4f, 0.34f, Fx.Blood, 2.6f, "torn_ring");
		game.PlaySound("bats");
	}

	private Vector3 HeartOfTheCross()
	{
		return BodyAt(Mathf.Clamp(time, 1.05f, 2.56f)) + Vector3.up * 0.12f - facing * 0.9f;
	}

	private Vector3 Across()
	{
		return Vector3.Cross(Vector3.up, facing);
	}

	private void UpdateCastle(float dt)
	{
		bool flag = current != null && current.clip == "Castle";
		if (flag && time > 0.31800002f && time < 1.05f)
		{
			float num = (time - 0.238f) / 0.8119999f;
			game.fx.DrawIn(BodyAt(time), num * num, time);
		}
		if (cross == null)
		{
			return;
		}
		if (!flag || time > 2.56f)
		{
			cross.alpha -= dt * 5.5f;
			cross.broad = Mathf.Max(0.05f, cross.broad - dt * 6f);
			if (cross.alpha <= 0f)
			{
				cross.gone = true;
				cross = null;
			}
		}
		else
		{
			float num2 = time - 1.05f;
			cross.centre = HeartOfTheCross();
			cross.open = Fx.Out(num2 / 0.15f);
			cross.broad = 1f + 0.7f * Mathf.Exp((0f - num2) * 11f) + 0.05f * Mathf.Sin(time * 50f);
			cross.heat = 1f + 0.9f * Mathf.Exp((0f - num2) * 9f);
			game.fx.CastleBurns(cross, game.GroundBelow(Position), 5.2f * swell);
		}
	}

	private void DropTheNight()
	{
		foreach (Heart heart in hearts)
		{
			heart.wave.gone = true;
		}
		hearts.Clear();
		volley = null;
		if (cross != null)
		{
			cross.gone = true;
			cross = null;
		}
		if (token != null)
		{
			token.gone = true;
			token = null;
		}
	}

	public bool IsPrey(object who)
	{
		return prey.Exists((Prey p) => p.who == who);
	}

	// ---- E: Scarlet Wings ----
	private void ScarletWings()
	{
		Move move = Add("RemiliaSpecial", "Wings", 0f, 2.75f, Trick.Special, 1.95f, 1.8f);
		move.rest = 0.9f;
		move.cues.Add(new Cue(0.14f, () =>
		{
			game.fx.Say("say_hey", HeadTop, 0.66f, 0.66f, shakes: false);
			game.PlaySound("voice_hey_mister");
		}));
		move.cues.Add(new Cue(0.1f, () =>
		{
			game.StepBack(-0.9f, 1.16f);
		}));
		move.cues.Add(new Cue(0.62f, () =>
		{
			game.fx.Nightfall(0.62f, 0.86f, 0.34f, 0.2f);
		}));
		move.cues.Add(new Cue(0.74f, () =>
		{
			game.fx.Say("say_die", HeadTop, 0.76f, 0.64f, shakes: true);
			game.PlaySound("voice_wanna_die");
		}));
		move.cues.Add(new Cue(0.97f, () =>
		{
			EyesFlash(0.09f, 0.14f);
		}));
		move.cues.Add(new Cue(1.12f, () =>
		{
			game.PlaySound("gather");
		}));
		move.cues.Add(new Cue(1.255f, () =>
		{
			game.StepBack(3.4f, 1.1f, 0.5f);
		}));
		move.cues.Add(new Cue(1.3f, OpenTheWings));
		Hit hit = new Hit(1.31f, With.Nothing, 2.4f, 7f, 0f, Trick.Special, 0f, 1.6f)
		{
			sound = "wings",
			shake = 1.8f
		};
		hit.Push(4.5f, outwards: true);
		hit.blow.stagger = 2f;
		hit.blow.silent = true;
		move.hits.Add(hit);
	}

	private Vector3 HeadTop()
	{
		Transform transform = rig.bone[rig.pack.IndexOf("head")];
		if (!transform)
		{
			return Position + Vector3.up * 1.5f;
		}
		return transform.position + Vector3.up * (0.2f * rig.scale);
	}

	private void OpenTheWings()
	{
		Vector3 root = BodyAt(1.3f);
		WearWings();
		game.fx.WingsBurst(root, game.GroundBelow(Position), facing, 7f);
		ChoosePrey();
	}

	private void ChoosePrey()
	{
		around.Clear();
		game.FindAll(Position + Vector3.up, 7.5f, around);
		around.Sort((object a, object b) => Distance(a).CompareTo(Distance(b)));
		int num = 0;
		foreach (object item in around)
		{
			if (num >= 3)
			{
				break;
			}
			Choose(item, 0.05f + 0.09f * (float)num);
			num++;
		}
	}

	private float Distance(object who)
	{
		if (who == game.TargetKey)
		{
			return -1f;
		}
		if (!game.CentreOf(who, out var centre))
		{
			return 999f;
		}
		return (centre - Position).magnitude;
	}

	public void Choose(object who, float wait = 0f)
	{
		Schedule(wait, () =>
		{
			if (game.CentreOf(who, out var centre))
			{
				Prey prey = this.prey.Find((Prey q) => q.who == who);
				if (prey == null)
				{
					if (this.prey.Count >= 3)
					{
						int num = 0;
						for (int num2 = 1; num2 < this.prey.Count; num2++)
						{
							num = ((this.prey[num2].left < this.prey[num].left) ? num2 : num);
						}
						LetPreyGo(num);
					}
					prey = new Prey
					{
						who = who,
						mark = game.fx.Brand(new Fx.Mark
						{
							over = OverHead(who, centre),
							ground = game.GroundBelow(centre)
						})
					};
					this.prey.Add(prey);
				}
				prey.left = 10f;
				prey.mark.jump = 1f;
				game.MakeVulnerable(who, 0.25f, 10f);
				game.fx.Branded(prey.mark.over, centre);
				game.PlaySound("prey");
				if (wings == null)
				{
					WearWings();
				}
			}
		});
	}

	private Vector3 OverHead(object who, Vector3 centre)
	{
		return centre + Vector3.up * (0.62f + 1.35f * game.RadiusOf(who));
	}

	private void LetPreyGo(int i)
	{
		game.fx.Unbranded(prey[i].mark.over);
		prey[i].mark.gone = true;
		prey.RemoveAt(i);
	}

	private void WearWings()
	{
		if (wings != null)
		{
			wingsFade = 0f;
			wingsAge = 0f;
			return;
		}
		wingsAge = (wingsFade = 0f);
		wings = new Fx.GreatWings
		{
			alpha = 0f
		};
		PlaceWings(0f);
		game.fx.Spread(wings);
	}

	private void UpdatePrey(float dt)
	{
		for (int num = this.prey.Count - 1; num >= 0; num--)
		{
			Prey prey = this.prey[num];
			prey.left -= dt;
			bool flag = game.CentreOf(prey.who, out var centre);
			if (prey.left <= 0f || !flag)
			{
				Vector3 ground = prey.mark.ground;
				LetPreyGo(num);
				if (!flag && IsDemon && Has("UnendingHunt"))
				{
					PassesOn(ground);
				}
			}
			else
			{
				prey.mark.over = OverHead(prey.who, centre);
				prey.mark.ground = game.GroundBelow(centre);
				prey.mark.left = prey.left / 10f;
				prey.mark.jump = Mathf.MoveTowards(prey.mark.jump, 0f, dt * 4f);
			}
		}
	}

	private void PassesOn(Vector3 from)
	{
		around.Clear();
		game.FindAll(from + Vector3.up, 14f, around);
		object obj = null;
		Vector3 vector = Vector3.zero;
		float num = float.MaxValue;
		foreach (object item in around)
		{
			if (!IsPrey(item) && game.CentreOf(item, out var centre) && (centre - from).magnitude < num)
			{
				num = (centre - from).magnitude;
				obj = item;
				vector = centre;
			}
		}
		if (obj != null)
		{
			game.fx.Blitz(from + Vector3.up, vector, 0.3f, 0.34f);
			game.fx.Bats(from + Vector3.up, 6, 4f, (vector - from).normalized * 6f, 0.7f, 0.1f);
			Choose(obj);
		}
	}

	public bool IsLonePrey(object who)
	{
		if (prey.Count == 1)
		{
			return prey[0].who == who;
		}
		return false;
	}

	private void UpdateWings(float dt)
	{
		if (wings == null)
		{
			return;
		}
		wingsAge += dt;
		bool flag = current != null && current.clip == "Wings" && time < 1.9f;
		if (prey.Count == 0 && !flag && !IsDemon)
		{
			wingsFade += dt * 2.2f;
			if (wingsFade >= 1f)
			{
				wings.gone = true;
				wings = null;
				return;
			}
		}
		else
		{
			wingsFade = Mathf.Max(0f, wingsFade - dt * 4f);
		}
		PlaceWings(dt);
		game.fx.WingsShed(wings);
	}

	private void PlaceWings(float dt)
	{
		Transform transform = (rig.bone[rig.pack.IndexOf("upperChest")] ? rig.bone[rig.pack.IndexOf("upperChest")] : rig.bone[rig.pack.IndexOf("chest")]);
		Vector3 vector = (transform ? transform.position : (Position + Vector3.up));
		beat += dt;
		float t = Fx.Out(wingsAge / 0.1f);
		float t2 = Fx.Smooth((wingsAge - 0.42f) / 0.7f);
		float num = Mathf.Sin(beat * 2.4f);
		wings.root = vector - facing * (0.05f * rig.scale);
		wings.forward = facing;
		wings.span = rig.scale * Mathf.Lerp(0.4f, Mathf.Lerp(4.2f, IsDemon ? 1.75f : 1.45f, t2), t);
		wings.open = Mathf.Lerp(0f, Mathf.Lerp(1.12f, 0.88f + 0.12f * num, t2), t);
		wings.lift = Mathf.Lerp(-10f, Mathf.Lerp(24f, 26f + 8f * num, t2), t);
		wings.alpha = Mathf.Clamp01(wingsAge / 0.03f) * (1f - Fx.Smooth(wingsFade)) * Mathf.Lerp(1f, IsDemon ? 0.92f : 0.62f, t2);
		wings.heat = Mathf.Lerp(1.9f, 1f, Fx.Smooth(wingsAge / 0.35f));
	}

	public float RunningSpeed(Vector3 way)
	{
		way.y = 0f;
		float num = 0f;
		foreach (Prey item in this.prey)
		{
			if (way.sqrMagnitude > 0.01f && game.CentreOf(item.who, out var centre))
			{
				Vector3 vector = Flat(centre - Position);
				num = Mathf.Max(num, Mathf.InverseLerp(0.35f, 0.85f, Vector3.Dot(way.normalized, vector.normalized)));
			}
		}
		return 1f + 0.6f * num;
	}

	public void RunsThrough(Vector3 velocity, float dt)
	{
		velocity.y = 0f;
		if (prey.Count == 0 || velocity.magnitude < 1f)
		{
			return;
		}
		Vector3 normalized = velocity.normalized;
		float num = RunningSpeed(normalized) - 1f;
		if (num > 0.05f)
		{
			game.fx.HuntingWind(Position + Vector3.up * 0.9f, normalized, num / 0.6f);
		}
		around.Clear();
		game.FindAll(Position + Vector3.up + normalized * 0.5f, 1.1f, around);
		foreach (object item in around)
		{
			if (!IsPrey(item) && (!runOver.TryGetValue(item, out var value) || !(Time.time < value)) && game.CentreOf(item, out var centre))
			{
				runOver[item] = Time.time + 1f;
				Vector3 vector = Vector3.Cross(Vector3.up, normalized) * ((Vector3.Dot(centre - Position, Vector3.Cross(Vector3.up, normalized)) < 0f) ? (-1f) : 1f);
				Blow blow = new Blow
				{
					kind = Trick.Special,
					unpaid = true,
					damage = 0.6f,
					stagger = 1f,
					effectSize = 0.8f,
					cutDirection = vector,
					epicentre = Position - vector * 0.5f,
					outwards = true
				};
				blow.shove = (object _) => 2.6f;
				game.ApplyBlow(item, centre, blow);
				game.fx.AirRing(centre, vector, 0.8f, 0f);
				game.PlaySound("shoulder");
				game.ShakeScreen(0.3f);
			}
		}
	}

	private bool FirstPrey(out object who, out Vector3 centre)
	{
		who = null;
		centre = Vector3.zero;
		float num = float.MaxValue;
		foreach (Prey item in this.prey)
		{
			if (game.CentreOf(item.who, out var centre2))
			{
				float num2 = ((item.who == game.TargetKey) ? (-1f) : (centre2 - Position).magnitude);
				if (num2 < num)
				{
					num = num2;
					who = item.who;
					centre = centre2;
				}
			}
		}
		return who != null;
	}

	private void DropThePrey()
	{
		foreach (Prey item in prey)
		{
			item.mark.gone = true;
		}
		prey.Clear();
		runOver.Clear();
		if (wings != null)
		{
			wings.gone = true;
			wings = null;
		}
	}

	private float FaceOf(string part)
	{
		if (current == null)
		{
			return 0f;
		}
		float num = time;
		switch (current.clip)
		{
		case "Wings":
		{
			bool flag2 = (num > 0.16f && num < 0.56f) || (num > 0.76f && num < 1.16f);
			bool flag3 = num < 0.6f;
			switch (part)
			{
			case "joy":
				if (!flag3 || !(num > 0.08f))
				{
					return 0f;
				}
				return 1f;
			case "a":
				if (!(flag2 & flag3))
				{
					if (!(num > 1.28f) || !(num < 1.9f))
					{
						return 0f;
					}
					return 0.55f;
				}
				return 0.55f * Mathf.Abs(Mathf.Sin(num * 19f));
			case "i":
				if (!flag3)
				{
					if (!(num < 1.28f))
					{
						if (!(num < 2.2f))
						{
							return 0f;
						}
						return 0.8f;
					}
					return 1.45f + (flag2 ? (0.35f * Mathf.Sin(num * 21f)) : 0f);
				}
				return 0f;
			case "angry":
				if (!flag3)
				{
					if (!(num < 2.2f))
					{
						return 0f;
					}
					return 0.45f;
				}
				return 0f;
			case "wide":
				if (!flag3)
				{
					if (!(num < 1.9f))
					{
						return 0f;
					}
					return 0.9f;
				}
				return 0f;
			}
			break;
		}
		case "Moon":
		case "Skyfall":
		{
			bool flag4 = ((!(current.clip == "Moon")) ? (num > 0.98f && num < 1.45f) : (num > 1.1f && num < 1.6f));
			switch (part)
			{
			case "angry":
				if (!(num > 0.3f) || !(num < 2f))
				{
					return 0f;
				}
				return 0.8f;
			case "a":
				if (!flag4)
				{
					return 0f;
				}
				return 0.9f;
			case "i":
				if (flag4 || !(num > 0.3f) || !(num < 2.3f))
				{
					return 0f;
				}
				return 1f;
			}
			break;
		}
		case "Demon":
		{
			bool flag = num > 2.3f && num < 2.95f;
			switch (part)
			{
			case "blink":
				if (!(num > 0.12f) || !(num < 0.4f))
				{
					return 0f;
				}
				return 1f;
			case "wide":
				if (!(num > 0.44f) || !(num < 2.2f))
				{
					return 0f;
				}
				return 0.9f;
			case "angry":
				if (!(num > 0.44f) || !(num < 2.2f))
				{
					return 0f;
				}
				return 0.45f;
			case "i":
				if (!(num > 0.44f) || !(num < 2.2f))
				{
					if (!flag)
					{
						return 0f;
					}
					return 0.5f;
				}
				return 1.45f;
			case "a":
				if (!(num > 0.46f) || !(num < 0.68f))
				{
					return 0f;
				}
				return 0.5f;
			case "fun":
				if (!flag)
				{
					return 0f;
				}
				return 0.8f;
			}
			break;
		}
		case "Heart":
			if (!(part == "joy") || !(num > 0.45f) || !(num < 0.84f))
			{
				if (!(part == "angry") || !(num > 0.84f) || !(num < 1.4f))
				{
					if (!(part == "i") || !(num > 0.84f) || !(num < 1.6f))
					{
						return 0f;
					}
					return 0.9f;
				}
				return 0.6f;
			}
			return 1f;
		case "Bite":
			if (!(part == "a") || ((!(num > 0.62f) || !(num < 0.8f)) && (!(num > 1.6f) || !(num < 1.95f))))
			{
				if (!(part == "fun") || !(num > 0.8f) || !(num < 1.72f))
				{
					if (!(part == "angry") || !(num > 1.95f) || !(num < 2.5f))
					{
						return 0f;
					}
					return 0.8f;
				}
				return 1f;
			}
			return 0.8f;
		case "Guard":
			if (!(part == "sorrow"))
			{
				if (!(part == "joy") || !(num > 0.15f) || !(num < 1.6f))
				{
					if (!(part == "u"))
					{
						return 0f;
					}
					return 0.5f;
				}
				return 1f;
			}
			return 0.8f;
		case "Castle":
			if (!(part == "blink") || !(num > 0.2f) || !(num < 1f))
			{
				if (!(part == "angry") || !(num > 1f) || !(num < 2.6f))
				{
					if (!(part == "a") || !(num > 1.02f) || !(num < 1.9f))
					{
						return 0f;
					}
					return 0.8f;
				}
				return 0.7f;
			}
			return 1f;
		case "Arrows":
			if (!(part == "i") || !(num > 0.2f) || !(num < 1.5f))
			{
				if (!(part == "angry") || !(num > 0.75f) || !(num < 1.4f))
				{
					return 0f;
				}
				return 0.6f;
			}
			return 0.9f;
		default:
			if (!(part == "angry"))
			{
				if (!(part == "a") || current.hits.Count <= 0 || !(Mathf.Abs(num - current.hits[0].time) < 0.16f))
				{
					return 0f;
				}
				return 0.7f;
			}
			return 0.7f;
		}
		return 0f;
	}

	private void UpdateFace(float dt)
	{
		string[] array = faceParts;
		foreach (string text in array)
		{
			faceIs.TryGetValue(text, out var value);
			float num = Mathf.Lerp(value, FaceOf(text), 1f - Mathf.Exp(-22f * dt));
			if (Mathf.Abs(num - value) > 0.0005f || num > 0.001f)
			{
				faceIs[text] = num;
				game.Face(text, num);
			}
		}
	}

	private float Worth(string talent)
	{
		if (!titles.TryGetValue(talent, out var value))
		{
			value = (titles[talent] = "Remilia" + talent);
		}
		return game.TalentValue(value);
	}

	private bool Has(string talent)
	{
		return Worth(talent) > 0f;
	}

	public static bool CostsBlood(Move m)
	{
		if (!m.title.StartsWith("RemiliaCombo") && m.kind != Trick.Dash && m.title != "RemiliaCharge")
		{
			return m.title != "RemiliaRampage";
		}
		return false;
	}

	private bool Pays(Move m)
	{
		if (!CostsBlood(m))
		{
			if (m.kind == Trick.Dash && dashDrinks)
			{
				return HasDashChoice;
			}
			return false;
		}
		return true;
	}

	private void PrepareTalents(Move m)
	{
		swell = 1f;
		boost = 0f;
		answered = false;
		slamFed = 0f;
		bool flag = m.title == "RemiliaCharge3" && Time.time < freeUntil;
		freeUntil = -1f;
		paid = 0;
		if (m.title == "RemiliaRampage")
		{
			paid = 1;
			blood.SpendAll();
		}
		else if (!flag && Pays(m))
		{
			paid = blood.SpendUpTo((!HasWheel) ? 1 : Mathf.Clamp(wager, 1, 5));
			wager = 1;
			if (paid > 0)
			{
				bloodDoes?.Invoke("spent");
			}
			if (paid > 1)
			{
				ShowThePrice();
			}
		}
		switch (m.title)
		{
		case "RemiliaCharge3":
		case "RemiliaJump":
			swell = 1f + Worth("WiderSlam");
			break;
		case "RemiliaUltimateSkyfall":
			boost = Worth("GrowingGungnir");
			swell = 1f + 0.6f * boost;
			break;
		case "RemiliaBarrage2":
			if (Has("GrandCastle") && game.SpendEnergy(40f))
			{
				swell = 1.35f;
				boost = Worth("GrandCastle");
				bloodDoes?.Invoke("grand castle");
			}
			break;
		}
	}

	private void ShowThePrice()
	{
		Vector3 vector = Position + Vector3.up * (0.95f * rig.scale);
		Flare(0.8f + 0.35f * (float)paid);
		game.fx.Spill(vector, Vector3.up * (1.5f + 0.7f * (float)paid), 10 * paid, 1f + 0.25f * (float)paid);
		for (int i = 0; i < paid; i++)
		{
			game.fx.Ring(vector, game.fx.Facing(vector), 0.25f, 1.2f + 0.5f * (float)i, 0.26f + 0.05f * (float)i, (i % 2 == 0) ? Fx.Blood : Fx.Pale, 3f, "torn_ring");
		}
		game.PlaySound("blood_full", 0.6f + 0.08f * (float)paid, 0.8f + 0.08f * (float)paid);
		game.ShakeScreen(0.2f * (float)paid);
	}

	private Blow Mine(Blow blow)
	{
		blow.paid = paid;
		blow.extra = boost;
		blow.gungnir = current != null && (current.clip == "Impale" || current.clip == "Slam");
		return blow;
	}

	private void RememberImpaled(object who)
	{
		if (Has("ImpaleAndSlam"))
		{
			impaled[who] = Time.time + 5f;
		}
	}

	private bool WasImpaled(object who)
	{
		if (impaled.TryGetValue(who, out var value))
		{
			return Time.time < value;
		}
		return false;
	}

	private void SlamDrinksBlood()
	{
		float num = Worth("ImpaleAndSlam");
		if (num <= 0f)
		{
			return;
		}
		around.Clear();
		game.FindAll(diveStrikes + Vector3.up, 5.2f * swell, around);
		if (around.Exists(WasImpaled))
		{
			slamFed = num * (float)blood.SpendUpTo(2);
			if (slamFed > 0f)
			{
				bloodDoes?.Invoke("slam");
			}
		}
	}

	private float MoreForTheImpaled(object who)
	{
		if (slamFed <= 0f || !WasImpaled(who))
		{
			return 0f;
		}
		impaled.Remove(who);
		if (game.CentreOf(who, out var centre))
		{
			game.fx.RedExplosion(centre, 1.4f, game.GroundBelow(centre));
		}
		return slamFed;
	}

	public void Blocked(Vector3 from)
	{
		if (current != null && !(current.clip != "Guard") && !answered && Has("CounteringCharisma"))
		{
			answered = true;
			blood.Add(1f);
			Vector3 at = Position + Vector3.up * (0.75f * rig.scale);
			Vector3 way = Flat(from - Position);
			way = ((way.sqrMagnitude > 0.04f) ? way.normalized : facing);
			game.fx.Ring(at, game.fx.Facing(at), 0.5f, 1.6f, 0.26f, Fx.Blood, 3f, "torn_ring");
			game.fx.Glint(at, 0.9f, Fx.Pale, 4.6f, 0.2f);
			bloodDoes?.Invoke("guarded");
			Schedule(0.06f, () =>
			{
				SendHearts(at + way * 0.3f, way, 0, 2f);
			});
		}
	}

	private void MoonGives()
	{
		float num = Worth("RedMoonsGift");
		if (num > 0f)
		{
			blood.Add(num * 5f);
			bloodDoes?.Invoke("gift");
		}
	}

	public float DamageRate(object who, Blow blow)
	{
		float num = blood.DamageRate(blow.paid) * (1f + blow.extra + ((blow.more != null) ? blow.more(who) : 0f));
		if (IsLonePrey(who))
		{
			num *= 1f + Worth("LonePrey");
		}
		return num;
	}

	public bool AlwaysCritical(object who, Blow blow)
	{
		if ((blow.kind == Trick.Skill || blow.gungnir) && IsPrey(who))
		{
			return Has("UnerringGungnir");
		}
		return false;
	}

	private void Bleeds(object who)
	{
		if (Has("BleedingClaws"))
		{
			Wound wound = wounds.Find((Wound o) => o.who == who);
			if (wound == null)
			{
				List<Wound> list = wounds;
				Wound wound2 = new Wound
				{
					who = who,
					next = 0.5f
				};
				wound = wound2;
				list.Add(wound2);
			}
			wound.left = 3f;
		}
	}

	private void UpdateWounds(float dt)
	{
		for (int num = wounds.Count - 1; num >= 0; num--)
		{
			Wound wound = wounds[num];
			wound.left -= dt;
			wound.next -= dt;
			if (wound.left <= 0f || !game.CentreOf(wound.who, out var centre))
			{
				wounds.RemoveAt(num);
			}
			else if (!(wound.next > 0f))
			{
				wound.next += 0.5f;
				game.Bleed(wound.who, Worth("BleedingClaws") * 0.5f);
				game.fx.Spill(centre, Vector3.down * 1.5f, 4, 0.8f);
			}
		}
	}

	private void UpdateTalents(float dt)
	{
		blood.Tick(dt, Aiming || (current != null && (paid > 0 || current.kind == Trick.Skill || current.title == "RemiliaRampage" || current.title == "RemiliaCharge")), Worth("BloodReserve") / 0.15f * 1f);
		UpdateDrawn();
		UpdateEncore();
		UpdateWounds(dt);
	}

	private void ForgetTalents()
	{
		wounds.Clear();
		impaled.Clear();
		encoreUntil = -1f;
		LetTheDrawnGo();
	}

	private float EndOf(Move m)
	{
		if (m.kind != Trick.Combo || !(m.title != "RemiliaCombo5") || goesOn == null || !goesOn())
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
		facing = game.player.forward;
		DefineMoves();
	}

	public bool Begin(string title)
	{
		PayWhatIsOwed();
		if (!moves.TryGetValue(title, out var value))
		{
			return false;
		}
		Move move = current;
		float num = time;
		current = value;
		clip = pack[value.clip];
		time = (travelTime = value.from);
		ended = false;
		done.Clear();
		foreach (HashSet<object> value2 in alreadyHit.Values)
		{
			value2.Clear();
		}
		bool flag = move != null && move.clip == value.clip && Mathf.Abs(num - value.from) < 0.16f;
		if (flag)
		{
			time = (travelTime = Mathf.Min(num, value.from + 0.08f));
		}
		headroom = ((clip.Highest > 2.2f) ? Mathf.Max(2.4f, game.Headroom(Position + Vector3.up) - 0.2f * rig.scale) : 999f);
		rig.ceiling = (AimsInTheAir(value) ? Mathf.Min(headroom, 15f) : headroom);
		float num2 = ((value.joins > 0f) ? value.joins : Mathf.Clamp(((value.hits.Count > 0) ? (value.hits[0].time - value.from) : 0.3f) * 0.7f, 0.1f, 0.2f));
		overlay.Play(clip, time, flag ? 0.1f : num2);
		Aim(value);
		target = game.TargetKey;
		ForgetWhatShePlanned();
		ForgetAim();
		if (value.clip == "Slam" && Time.time < freeUntil)
		{
			AimBeforehand(encoreAt);
		}
		PrepareTalents(value);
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
				reachScale = Mathf.Clamp((num - num3) / (num2 * rig.scale), 0.04f, m.through ? 2.4f : 1.5f);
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
			current = null;
			ReturnToIdle(fade, rest);
		}
	}

	public void ReturnToIdle(float fade, float rest = 1f)
	{
		if (standing != null && standing())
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
		if (current == null)
		{
			overlay.lean = Quaternion.identity;
			if (overlay.clip != null)
			{
				overlay.time += dt * playbackSpeed;
			}
			return;
		}
		Move move = current;
		float num = dt * playbackSpeed * Pace;
		if (WaitsForAim(dt * playbackSpeed, num))
		{
			UpdateDive(dt);
			return;
		}
		PassPauses(dt);
		time = Mathf.Min(EndOf(move), time + num);
		if (move.holdTo > 0f && holding && time >= move.holdTo)
		{
			time = (travelTime = time - move.holdTo + move.holdFrom);
		}
		TurnBackTheClock();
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
			if (time >= hit.time - hit.drawnBefore && done.Add(j))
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
			}
			int key = ((hit.part > 0) ? (1000 + hit.part) : j);
			if (!alreadyHit.TryGetValue(key, out var value))
			{
				value = (alreadyHit[key] = new HashSet<object>());
			}
			LandHit(hit, value);
		}
		UpdateDive(dt);
		overlay.time = time;
		if (time >= EndOf(move) && !ended)
		{
			ended = true;
			End(0.32f);
			onFinished?.Invoke();
		}
	}

	private void PassPauses(float dt)
	{
		Pause pause = null;
		foreach (Pause pause2 in current.pauses)
		{
			if (time >= pause2.from && time < pause2.to)
			{
				pause = pause2;
			}
		}
		if (pause != paused)
		{
			paused = pause;
			pausedFor = 0f;
		}
		if (pause != null)
		{
			pausedFor += dt * playbackSpeed;
			pause.during?.Invoke(Mathf.Clamp01(pausedFor / pause.seconds));
		}
	}

	private void LandHit(Hit h, HashSet<object> struck)
	{
		struckBefore.Clear();
		struckBefore.UnionWith(struck);
		h.blow.color = current.color;
		Mine(h.blow);
		Vector3 centre = Position + FacingRotation * h.offset;
		if (game.Strike(centre, h.radius * swell, h.blow, struck) == 0)
		{
			return;
		}
		bool flag = current.title == "RemiliaCombo4";
		if (h.struck == null && !flag)
		{
			return;
		}
		foreach (object item in struck)
		{
			if (!struckBefore.Contains(item))
			{
				if (flag)
				{
					Bleeds(item);
				}
				h.struck?.Invoke(item);
			}
		}
	}

	public Vector3 Travel(float dt, out bool falling)
	{
		falling = false;
		if (current == null || dt <= 0f)
		{
			return Vector3.zero;
		}
		if (Hunts(dt, out var step))
		{
			exact = true;
			return step / dt;
		}
		exact = false;
		float num = Mathf.Min(travelTime + dt * playbackSpeed * Pace, Mathf.Max(time, travelTime), current.to);
		if (Dives(num))
		{
			exact = true;
			return DiveStep(num) / dt;
		}
		Vector3 vector = (clip.TravelAt(num) - clip.TravelAt(travelTime)) * rig.scale;
		travelTime = num;
		Vector3 centre;
		float radius;
		Vector3 feet;
		if (current.reach > 0f && travelTime <= current.reachedAt)
		{
			vector *= reachScale;
		}
		else if (vector.z > 0f && !current.through && game.FindTarget(out centre, out radius, out feet))
		{
			Vector3 vector2 = feet - Position;
			vector2.y = 0f;
			float num2 = vector2.magnitude - radius;
			if (num2 < 1f && Vector3.Dot(vector2.normalized, facing) > 0.3f)
			{
				vector.z *= Mathf.Clamp01((num2 - 0.5f) / 0.5f);
			}
		}
		return FacingRotation * vector / dt + Hauled(dt);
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
		UpdateTalents(dt);
		UpdateGiantClaw(dt);
		UpdateCharge(dt);
		UpdateFlights(dt);
		UpdateHearts(dt);
		UpdateVolley(dt);
		UpdatePrey(dt);
		UpdateJavelins(dt);
		UpdateRampage(dt);
	}

	public void FollowHands(float dt)
	{
		dt *= game.fx.Stillness;
		UpdateSpear(dt);
		UpdateTether(dt);
		UpdateCaptive();
		UpdateGuard();
		UpdateToken();
		UpdateBite(dt);
		UpdateCastle(dt);
		UpdateGreatSpear(dt);
		UpdateMoon(dt);
		UpdateSlide();
		UpdateWings(dt);
		UpdateFace(dt);
		UpdateAura(dt);
		bool num = current != null && (current.clip == "Slam" || current.clip == "Tether" || current.clip == "Castle" || current.clip == "Skyfall");
		Transform transform = rig.bone[0];
		float num2 = ((num && (bool)transform) ? (transform.position.y - Position.y) : 0f);
		if (current != null && current.clip == "Slam" && time > 1.05f && time < 1.262f)
		{
			num2 = Mathf.Max(num2, rig.HipHeight(clip, time - 0.003f));
		}
		if (current != null && current.clip == "Castle")
		{
			raised = Mathf.Lerp(raised, num2 * 0.7f, 1f - Mathf.Exp(-7f * dt));
			num2 = Mathf.Max(raised, Mathf.Min(num2, 1f));
		}
		else
		{
			raised = Mathf.Max(1f, num2);
		}
		game.Rise(Mathf.Max(0f, num2 - 1f));
		UpdateAiming(dt);
		if (current != null && current.clip == "Slam" && ((time > 0.24f && time < 0.36f) || (time > 1.05f && time < 1.262f)))
		{
			game.fx.AirRush(BodyAt(time), (time < 0.5f) ? Vector3.up : (-diveWay), (time < 0.5f) ? 1f : (1.6f * Mathf.Clamp01((time - 1.05f) / 0.05f)));
		}
		if (current != null && current.clip == "Gale" && time > 0.42f && time < 1.25f)
		{
			game.fx.AfterWind(Position + Vector3.up * 1.1f, facing, 10f, 3.1f, 1f - (time - 0.42f) / 0.83f);
		}
	}

	public void ClearAll()
	{
		scheduled.Clear();
		giant = null;
		ForgetTalents();
		ForgetAim();
		DropEverything();
	}
}
