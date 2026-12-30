// Director.cs (Sakuya): THE MOVES: what each attack and skill does, and when it hits.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SakuyaIzayoi;

public class Director
{
	private struct SecondCut
	{
		public float left;

		public Hit first;

		public Vector3 firstDirection;

		public object[] targets;

		public bool mayThrow;
	}

	private class Lodged
	{
		public object target;

		public readonly List<Knife> knives = new List<Knife>();

		public Vector3 from;

		public float age;

		public int wrenches;

		public int count;

		public bool unpaid;
	}

	private class Unfinished
	{
		public Move move;

		public Hit hit;

		public float left;

		public Vector3 facing;

		public HashSet<object> stabbed;
	}

	private class Echo
	{
		public Move move;

		public Clip clip;

		public float time;

		public float ends;

		public Vector3 facing;

		public HashSet<int> done;

		public Dictionary<int, HashSet<object>> alreadyHit;

		public HashSet<object> stabbed;
	}

	private class LightKnife
	{
		public Knife knife;

		public Vector3 position;

		public object last;

		public object waitsFor;

		public readonly Dictionary<object, int> struck = new Dictionary<object, int>();

		public float left = 4f;

		public float age;

		public float next;

		public float stored;

		public int bounces;

		public bool unpaid;

		public object chosen;

		public float hangs;
	}

	private struct Scheduled
	{
		public float at;

		public Action run;
	}

	private const float SecondCutShare = 0.75f;

	private const float SecondCutAfter = 0.13f;

	private readonly List<SecondCut> secondCuts = new List<SecondCut>();

	private const float AnswersAfter = 0.05f;

	private const float AnswersEvery = 0.07f;

	private const int Answers = 4;

	private const float AnswerShare = 0.6f;

	private const int SpentMark = 400;

	private const float WrenchDamage = 0.225f;

	private const float TearDamage = 0.65f;

	private static readonly float[] wrenchAt = new float[3] { 0.16f, 0.4f, 0.64f };

	private const float TearOutAt = 0.95f;

	private readonly HashSet<object> stabbed = new HashSet<object>();

	private readonly List<Lodged> lodged = new List<Lodged>();

	private readonly List<Unfinished> unfinished = new List<Unfinished>();

	private readonly List<Echo> echoes = new List<Echo>();

	private bool isEcho;

	public const string Lightspeed = "SakuyaLightspeed";

	private const float ThrownAt = 0.465f;

	private const int ThrownMark = 401;

	private const float Leaps = 16f;

	private const float FirstLeap = 28f;

	private const float LightDamage = 0.4f;

	private const float BounceEvery = 0.15f;

	private const float ReturnsEvery = 0.5f;

	private const float LightSeconds = 4f;

	private const float LoneSeconds = 3f;

	private const float HangsFor = 0.34f;

	private readonly List<LightKnife> flying = new List<LightKnife>();

	private readonly List<object> around = new List<object>();

	public const float ParryAt = 0.64f;

	public const float RetreatOpen = 1.12f;

	public const float VolleyOpen = 1.14f;

	public const float GuardFrom = 1.18f;

	public const float GuardBegins = 0.56f;

	public const string Vanishing = "SakuyaVanishingEverything";

	private Vector3 lastSpot;

	private int spotSide = 1;

	private int streakShots;

	private float lastShot = -9f;

	private int starsThrown;

	private readonly List<Knife> trailed = new List<Knife>();

	private Vector3 trailFrom;

	private Vector3 trailDir;

	public const string Volley = "SakuyaVolley";

	public const string Stance = "SakuyaGuard";

	private const int WreathKnives = 12;

	private readonly List<Knife> wreath = new List<Knife>();

	private const int LunaKnives = 15;

	private const int SecondLunaKnives = 25;

	private const int MoreKnives = 12;

	private const float RingFollows = 13f;

	private Vector3 ringCentre;

	private object ringTarget;

	private readonly List<Knife> ringKnives = new List<Knife>();

	private const float RingReleasedAt = 0.84f;

	private bool ringWaits;

	private bool ringFollows;

	private Fx.Clock ringClock;

	public const float StopShare = 0.8f;

	public const float TrueShare = 1f;

	public const float HalfShare = 0.5f;

	public const float StopSeconds = 3f;

	public const float TrueSeconds = 6f;

	public const float SlowSpeed = 0.4f;

	public const float HalfSlowSpeed = 0.65f;

	private static readonly Haste fast = new Haste
	{
		steps = 1.8f,
		attacks = 1.4f,
		charging = 2f,
		barrage = 2f
	};

	private static readonly Haste halfFast = new Haste
	{
		steps = 1.4f,
		attacks = 1f,
		charging = 1f,
		barrage = 1f
	};

	public bool slowsInstead;

	public Fx.Clock worldClock;

	public Fx.Clock sky;

	private readonly List<Scheduled> scheduled = new List<Scheduled>();

	public readonly World game;

	public readonly Pack pack;

	public readonly Rig rig;

	public readonly Overlay overlay;

	public readonly Dictionary<string, Move> moves = new Dictionary<string, Move>();

	public Move current;

	public float time;

	public float travelTime;

	public float playbackSpeed = 1f;

	private float tail;

	private float endTime;

	private float reachScale = 1f;

	private bool ended;

	private string follows;

	private HashSet<int> done = new HashSet<int>();

	private Dictionary<int, HashSet<object>> alreadyHit = new Dictionary<int, HashSet<object>>();

	private readonly HashSet<object> struckBefore = new HashSet<object>();

	private readonly List<object> newlyStruck = new List<object>();

	public Vector3 facing;

	public Vector3 heading;

	public bool grounded = true;

	private float airTime;

	private const float LandHold = 0.7f;

	public Vector3 beganAt;

	public object target;

	public bool backTurned;

	public bool freeOfCharge;

	public bool Armed;

	public Action onFinished;

	public Func<bool> nextIsComing;

	private const float WaitsForNext = 0.1f;

	public Action<Move> onBegin;

	public int seed;

	private Clip clip;

	public Func<bool> standing;

	private const float SettleSeconds = 0.82f;

	private Vector3 lastTravel;

	private float travelledAt = -9f;

	private Vector3 carried;

	private readonly Vector3[] innerRight = new Vector3[22];

	private readonly Vector3[] outerRight = new Vector3[22];

	private readonly Vector3[] innerLeft = new Vector3[22];

	private readonly Vector3[] outerLeft = new Vector3[22];

	private Quaternion FacingRotation => Quaternion.LookRotation(facing);

	private Vector3 Position => game.player.position;

	public float ParryWindow => 1.1f + game.TalentValue("SakuyaPerfectMaid");

	public bool CanParry => game.TalentValue("SakuyaVanishingEverything") > 0f;

	public bool Parrying
	{
		get
		{
			if (current != null && (current.title == "SakuyaRetreat" || current.title == "SakuyaGuard") && time >= 0.62f && time <= 0.64f + ParryWindow)
			{
				return CanParry;
			}
			return false;
		}
	}

	public bool HasBothHalves => game.TalentValue("SakuyaHalfTime") > 0f;

	public Ultimate Chosen
	{
		get
		{
			if (!(game.TalentValue("SakuyaTrueStop") > 0f))
			{
				if (!(game.TalentValue("SakuyaSlowWorld") > 0f))
				{
					if (!HasBothHalves)
					{
						return Ultimate.Stop;
					}
					if (!slowsInstead)
					{
						return Ultimate.HalfStop;
					}
					return Ultimate.HalfSlow;
				}
				return Ultimate.Slow;
			}
			return Ultimate.TrueStop;
		}
	}

	public int Holds
	{
		get
		{
			if (current == null)
			{
				return 3;
			}
			return current.holds;
		}
	}

	private float EndNow
	{
		get
		{
			if (current == null || current.kind != Trick.Combo || !(current.title != "SakuyaCombo6") || nextIsComing == null || !nextIsComing())
			{
				return endTime;
			}
			return endTime + 0.1f;
		}
	}

	public float BodyLift
	{
		get
		{
			if (current == null || !current.airborne || grounded)
			{
				return 0f;
			}
			float num = pack["Idle_Loop"].HipsAt(0f).y * rig.scale;
			Quaternion w;
			return Mathf.Clamp(rig.BonePose(clip, time, "hips", out w).y - num, 0f, 1.2f);
		}
	}

	public float EyesClosed
	{
		get
		{
			if (current == null || !(current.title == "SakuyaLunaClock2"))
			{
				return 0f;
			}
			return Fx.Smooth(time / 0.08f) * (1f - Fx.Smooth((time - 0.78f) / 0.1f));
		}
	}

	// ---- What a landed hit can set off ----
	private void AfterHit(Move move, Hit h, List<object> struck, bool first)
	{
		bool flag = first && (move.kind == Trick.Dash || move.title.StartsWith("SakuyaCombo"));
		if (flag)
		{
			MayThrowKnives();
		}
		if (first && move.kind == Trick.Holding)
		{
			AfterCharge(move, struck);
		}
		if (game.TalentValue("SakuyaCheckMaid") > 0f)
		{
			secondCuts.Add(new SecondCut
			{
				left = 0.13f,
				first = h,
				firstDirection = Quaternion.Inverse(FacingRotation) * h.blow.cutDirection,
				targets = struck.ToArray(),
				mayThrow = flag
			});
		}
	}

	// ---- What follows a charge attack ----
	private void AfterCharge(Move move, List<object> struck)
	{
		if (struck.Count == 0 || !done.Add(400))
		{
			return;
		}
		if (move.title == "SakuyaCharge1")
		{
			object at = struck[0];
			Vector3 aim = Position + facing * 6f + Vector3.up;
			for (int i = 0; i < 4; i++)
			{
				Schedule(0.05f + 0.07f * (float)i, () =>
				{
					if (game.CentreOf(at, out var centre))
					{
						aim = centre;
					}
					CircleShot(aim, 0.6f);
				});
			}
		}
		else
		{
			ShareDaggers(struck, (move.title == "SakuyaCharge2") ? 3 : 5);
		}
	}

	private void ShareDaggers(List<object> struck, int count)
	{
		List<object> list = new List<object>(struck);
		list.RemoveAll((object one) => !game.CentreOf(one, out var _));
		list.Sort((object a, object b) => Distance(a).CompareTo(Distance(b)));
		for (int num = 0; num < list.Count && num < count; num++)
		{
			LeaveDaggers(list[num], facing, count / list.Count + ((num < count % list.Count) ? 1 : 0));
		}
	}

	private float Distance(object to)
	{
		if (!game.CentreOf(to, out var centre))
		{
			return float.MaxValue;
		}
		return (centre - Position).sqrMagnitude;
	}

	private void MayThrowKnives()
	{
		float num = game.TalentValue("SakuyaIndiscriminate");
		if (num > 0f && UnityEngine.Random.value < num)
		{
			DancingStar();
			game.PlaySound("glint", 0.5f, 1.2f);
		}
	}

	public void UpdateAfterHits(float dt)
	{
		UpdateEchoes(dt);
		for (int num = secondCuts.Count - 1; num >= 0; num--)
		{
			SecondCut secondCut = secondCuts[num];
			secondCut.left -= dt;
			if (secondCut.left > 0f)
			{
				secondCuts[num] = secondCut;
			}
			else
			{
				secondCuts.RemoveAt(num);
				Strike(secondCut);
			}
		}
		for (int num2 = this.unfinished.Count - 1; num2 >= 0; num2--)
		{
			Unfinished unfinished = this.unfinished[num2];
			unfinished.left -= dt;
			if (unfinished.left <= 0f)
			{
				this.unfinished.RemoveAt(num2);
				Finish(unfinished);
			}
		}
		if (!game.timeStopped)
		{
			UpdateLodged(dt);
			UpdateLightspeed(dt);
		}
		UpdateRing(dt);
	}

	// ---- Lands one hit ----
	private void Strike(SecondCut cut)
	{
		Vector3 firstDirection = cut.firstDirection;
		firstDirection.z = 0f;
		firstDirection = ((firstDirection.magnitude > 0.2f) ? firstDirection.normalized : new Vector3((seed % 2 == 0) ? 0.8f : (-0.8f), 0.6f, 0f));
		Vector3 vector = new Vector3(0f - firstDirection.y, firstDirection.x, 0f);
		if (vector.y > 0f)
		{
			vector = -vector;
		}
		Blow blow = cut.first.blow.Copy();
		blow.damage *= 0.75f;
		blow.stagger *= 0.75f;
		blow.energy = 0f;
		blow.push = 0f;
		blow.hitStop *= 0.5f;
		blow.blunt = false;
		blow.bleed = false;
		blow.color = Fx.Gold;
		bool flag = false;
		object[] targets = cut.targets;
		foreach (object obj in targets)
		{
			if (game.CentreOf(obj, out var centre))
			{
				Vector3 vector2 = centre - Position;
				vector2.y = 0f;
				Quaternion quaternion = Quaternion.LookRotation((vector2.sqrMagnitude > 0.01f) ? vector2 : facing);
				blow.cutDirection = quaternion * vector;
				if (!flag)
				{
					flag = true;
					float num = Mathf.Clamp(0.7f + cut.first.extraLength * 0.55f, 1.15f, 2.1f);
					Vector3 vector3 = Vector3.Cross(Vector3.forward, vector);
					vector3 *= ((vector3.x + vector3.y > 0f) ? 0.8f : (-0.8f));
					Vector3 middle = centre - quaternion * (vector3 * num * 0.55f) - quaternion * Vector3.forward * 0.35f;
					DrawArc(middle, quaternion, vector, vector3 + Vector3.forward * 0.35f, num, Fx.Gold, 0.32f, 2.4f);
				}
				game.fx.Cut(centre, blow.cutDirection, 2.6f, 0.07f, 0.28f, Fx.Gold, 5f);
				game.fx.Glint(centre, 0.9f, Fx.Gold, 4f, 0.2f);
				game.ApplyBlow(obj, centre - quaternion * Vector3.forward * 0.2f + UnityEngine.Random.insideUnitSphere * 0.12f, blow);
			}
		}
		if (flag)
		{
			game.PlaySound("swish2", 0.6f, 1.35f);
			game.RegainHealth();
			if (cut.mayThrow)
			{
				MayThrowKnives();
			}
		}
	}

	private void LeaveUnfinished()
	{
		if (current == null || LeaveToEcho())
		{
			return;
		}
		if (trailed.Count > 0)
		{
			ReleaseTrail();
		}
		if (wreath.Count > 0)
		{
			ReleaseWreath();
		}
		if (ringWaits)
		{
			Schedule(Mathf.Max(0f, 0.84f - time), LunaClockRelease);
			ringWaits = false;
		}
		if (current.title == "SakuyaLightspeed" && time > 0.365f && done.Add(401))
		{
			ThrowLightspeed();
		}
		if (current.goesOnFrom <= 0f || time < current.goesOnFrom)
		{
			return;
		}
		HashSet<object> hashSet = new HashSet<object>(stabbed);
		stabbed.Clear();
		int count = unfinished.Count;
		for (int i = 0; i < current.hits.Count; i++)
		{
			if (!done.Contains(200 + i))
			{
				unfinished.Add(new Unfinished
				{
					move = current,
					hit = current.hits[i],
					left = Mathf.Max(0f, current.hits[i].time - time),
					facing = facing,
					stabbed = hashSet
				});
			}
		}
		if (unfinished.Count == count && hashSet.Count > 0)
		{
			unfinished.Add(new Unfinished
			{
				move = current,
				left = 0.04f,
				facing = facing,
				stabbed = hashSet
			});
		}
	}

	private void Finish(Unfinished one)
	{
		Hit hit = one.hit;
		if (hit != null)
		{
			Quaternion quaternion = Quaternion.LookRotation(one.facing);
			Vector3 tip = Position + quaternion * new Vector3((hit.hands == 2) ? (-0.16f) : 0.16f, 1.12f, 0.55f);
			game.PlaySound(hit.sound, 0.9f, UnityEngine.Random.Range(0.95f, 1.06f));
			game.fx.Thrust(tip, one.facing, 1.9f * hit.power, one.move.color);
			hit.blow.color = one.move.color;
			HashSet<object> hashSet = new HashSet<object>();
			if (game.Strike(Position + quaternion * hit.offset, hit.radius, hit.blow, hashSet) > 0)
			{
				game.RegainHealth();
				one.stabbed.UnionWith(hashSet);
				AfterHit(one.move, hit, new List<object>(hashSet), first: true);
			}
		}
		if (!unfinished.Exists((Unfinished other) => other.stabbed == one.stabbed))
		{
			LeaveDaggers(one.stabbed, one.facing);
		}
	}

	private void LeaveOwnDaggers()
	{
		if (stabbed.Count > 0)
		{
			LeaveDaggers(stabbed, facing);
			Armed = false;
			stabbed.Clear();
		}
	}

	private void LeaveDaggers(HashSet<object> targets, Vector3 way)
	{
		foreach (object target in targets)
		{
			LeaveDaggers(target, way, 2);
		}
	}

	private void LeaveDaggers(object target, Vector3 way, int count)
	{
		if (count <= 0 || !game.CentreOf(target, out var _))
		{
			return;
		}
		if (game.timeStopped)
		{
			Lodged lodged = this.lodged.Find((Lodged l) => l.target == target && l.unpaid);
			if (lodged != null && lodged.count >= count)
			{
				return;
			}
			if (lodged != null)
			{
				this.lodged.Remove(lodged);
				ThrowOut(lodged);
			}
		}
		Transform transform = game.PlaceForKnife(target, Position, out var at);
		if (!transform)
		{
			return;
		}
		Quaternion quaternion = Quaternion.LookRotation(way);
		Lodged lodged2 = new Lodged
		{
			target = target,
			from = way,
			count = count,
			unpaid = (game.timeStopped || game.timeSlowed)
		};
		for (int num = 0; num < count; num++)
		{
			float num2 = ((count == 1) ? 0f : ((float)num / ((float)count - 1f) * 2f - 1f));
			float y = ((count <= 2) ? (0.06f + num2 * 0.05f) : (0.02f + 0.13f * (float)(num % 2) + 0.04f * (1f - num2 * num2)));
			float num3 = ((count <= 2) ? 0.075f : 0.15f);
			Vector3 at2 = at + quaternion * new Vector3(num2 * num3, y, 0f);
			Vector3 dir = quaternion * new Vector3((0f - num2) * 0.28f, -0.1f - num2 * 0.06f, 1f);
			Knife knife = game.knives.Lodge(transform, at2, dir, Fx.Red);
			if (knife != null)
			{
				lodged2.knives.Add(knife);
				game.fx.Glint(knife.position, 0.4f, Fx.Silver, 3f, 0.18f);
			}
		}
		this.lodged.Add(lodged2);
	}

	private void ThrowOut(Lodged one)
	{
		foreach (Knife knife in one.knives)
		{
			game.knives.TearOut(knife, Vector3.up * 2.5f - one.from * 5.5f + UnityEngine.Random.insideUnitSphere * 1.5f);
		}
	}

	private void UpdateLodged(float dt)
	{
		for (int num = this.lodged.Count - 1; num >= 0; num--)
		{
			Lodged lodged = this.lodged[num];
			lodged.age += dt;
			bool flag = game.CentreOf(lodged.target, out var centre);
			if (!flag || lodged.age >= 0.95f)
			{
				this.lodged.RemoveAt(num);
				if (flag)
				{
					TearOut(lodged, centre);
				}
				ThrowOut(lodged);
			}
			else if (lodged.wrenches < wrenchAt.Length && lodged.age >= wrenchAt[lodged.wrenches])
			{
				Wrench(lodged, centre);
			}
		}
	}

	// ---- Daggers in an enemy twist ----
	private void Wrench(Lodged one, Vector3 centre)
	{
		one.wrenches++;
		float num = ((one.wrenches % 2 == 0) ? 1f : (-1f));
		foreach (Knife knife in one.knives)
		{
			game.knives.Wrench(knife, num * 34f);
			centre = knife.position;
			num = 0f - num;
		}
		game.fx.Burst(centre, 9, 4.5f, Fx.Red, 0.4f);
		game.ApplyBlow(one.target, centre, new Blow
		{
			id = "wrench",
			unpaid = one.unpaid,
			kind = Trick.Dash,
			damage = 0.225f * (float)one.count,
			multiplier = 1f + game.TalentValue("SakuyaRedSoul") * (float)one.wrenches,
			effectSize = 0.8f,
			color = Fx.Red,
			cutDirection = Vector3.Cross(one.from, Vector3.up) + Vector3.up * num * 0.7f
		});
	}

	// ---- Daggers tear free ----
	private void TearOut(Lodged one, Vector3 centre)
	{
		Quaternion quaternion = Quaternion.LookRotation(one.from);
		game.fx.Cross(centre, quaternion, 1.15f, Fx.Red, 2);
		game.fx.Burst(centre, 20, 7f, Fx.Red, 0.5f);
		game.PlaySound("swish3", 0.8f, 1.1f);
		game.ApplyBlow(one.target, centre - one.from * 0.2f, new Blow
		{
			id = "tear",
			unpaid = one.unpaid,
			kind = Trick.Dash,
			damage = 0.65f * (float)one.count,
			effectSize = 1.35f,
			color = Fx.Red,
			cutDirection = quaternion * new Vector3(0.8f, 0.6f, 0f)
		});
	}

	private static float LastMoment(Move m)
	{
		float num = 0f;
		foreach (Hit hit in m.hits)
		{
			num = Mathf.Max(num, hit.time + 0.06f);
		}
		foreach (Cue cue in m.cues)
		{
			num = Mathf.Max(num, cue.time);
		}
		return num;
	}

	private bool LeaveToEcho()
	{
		float num = LastMoment(current);
		if (!game.flowsFreely || (time >= num && follows == null))
		{
			return false;
		}
		bool flag = follows != null && follows == current.next;
		echoes.Add(new Echo
		{
			move = current,
			clip = clip,
			time = time,
			ends = (flag ? endTime : num),
			facing = facing,
			done = done,
			alreadyHit = alreadyHit,
			stabbed = new HashSet<object>(stabbed)
		});
		done = new HashSet<int>();
		alreadyHit = new Dictionary<int, HashSet<object>>();
		stabbed.Clear();
		game.AfterImage(0.08f, 0.07f);
		return true;
	}

	private void UpdateEchoes(float dt)
	{
		for (int num = echoes.Count - 1; num >= 0; num--)
		{
			Echo echo = echoes[num];
			if (!Step(echo, dt * playbackSpeed))
			{
				echoes.RemoveAt(num);
				if (echo.move.next != null && moves.TryGetValue(echo.move.next, out var value))
				{
					echoes.Add(new Echo
					{
						move = value,
						clip = pack[value.clip],
						time = value.from,
						ends = LastMoment(value),
						facing = echo.facing,
						done = new HashSet<int>(),
						alreadyHit = new Dictionary<int, HashSet<object>>(),
						stabbed = new HashSet<object>()
					});
				}
			}
		}
	}

	private bool Step(Echo echo, float step)
	{
		Move move = current;
		Clip clip = this.clip;
		float num = time;
		Vector3 vector = facing;
		HashSet<int> hashSet = done;
		Dictionary<int, HashSet<object>> dictionary = alreadyHit;
		HashSet<object> other = new HashSet<object>(stabbed);
		bool armed = Armed;
		current = echo.move;
		this.clip = echo.clip;
		time = (echo.time = Mathf.Min(echo.ends, echo.time + step));
		facing = echo.facing;
		done = echo.done;
		alreadyHit = echo.alreadyHit;
		stabbed.Clear();
		stabbed.UnionWith(echo.stabbed);
		isEcho = true;
		try
		{
			PlayMoments(echo.move, step);
			echo.stabbed.Clear();
			echo.stabbed.UnionWith(stabbed);
		}
		finally
		{
			isEcho = false;
			current = move;
			this.clip = clip;
			time = num;
			facing = vector;
			done = hashSet;
			alreadyHit = dictionary;
			stabbed.Clear();
			stabbed.UnionWith(other);
			Armed = armed;
		}
		return echo.time < echo.ends;
	}

	private void GatherLightspeed()
	{
		Vector3 vector = Position + FacingRotation * new Vector3(0.38f, 1.55f, -0.25f);
		game.PlaySound("charge", 0.6f, 1.35f);
		for (int i = 0; i < 16; i++)
		{
			Vector3 vector2 = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0.6f, 1.2f);
			game.fx.motes.Add(vector + vector2, -vector2 * 3.2f, 0.3f, 0.026f, (i % 3 == 0) ? Fx.Silver : Fx.Ice, 5f, 0f, 0f);
		}
		Schedule(0.2f, () =>
		{
			game.fx.Glint(HandPoint(left: false), 0.8f, Fx.Silver, 5f);
		});
	}

	private void ThrowLightspeed()
	{
		Vector3 vector = Position + facing * 0.75f + Vector3.up * 1.3f;
		LightKnife lightKnife = new LightKnife
		{
			position = vector,
			unpaid = (freeOfCharge || game.timeStopped || game.timeSlowed)
		};
		freeOfCharge = false;
		flying.Add(lightKnife);
		game.PlaySound("sonic");
		game.ShakeScreen(1f);
		Quaternion facingRotation = FacingRotation;
		game.fx.Ring(vector + facing * 0.25f, facingRotation, 0.1f, 1.5f, 0.28f, Fx.Silver, 3.4f);
		game.fx.Ring(vector + facing * 0.8f, facingRotation, 0.1f, 1f, 0.34f, Fx.Ice, 2.8f);
		game.fx.Ring(vector + facing * 1.5f, facingRotation, 0.05f, 0.6f, 0.4f, Fx.Silver, 2.4f);
		game.fx.Glint(vector, 1.4f, Fx.Silver, 6f, 0.2f);
		object obj = game.TargetKey;
		if (obj == null || !game.CentreOf(obj, out var centre) || (centre - vector).magnitude > 28f)
		{
			obj = Nearest(vector, 28f, null);
		}
		if (obj == null)
		{
			Streak(vector, vector + facing * 24f, Fx.Ice);
			flying.Remove(lightKnife);
			return;
		}
		lightKnife.knife = game.knives.Spawn(vector, facing, 99f, 0f, Fx.Silver, null, null);
		if (lightKnife.knife != null)
		{
			lightKnife.knife.age = 1f;
			lightKnife.knife.size = 1.25f;
		}
		if (game.timeStopped)
		{
			lightKnife.waitsFor = obj;
			lightKnife.position += facing * 1.1f;
			Place(lightKnife, facing);
			game.PlaySound("halt", 0.8f);
		}
		else
		{
			Leap(lightKnife, obj);
			lightKnife.next = WhenNext(lightKnife);
		}
	}

	private float WhenNext(LightKnife one)
	{
		if (Nearest(one.position, 16f, one) == null && !(game.TalentValue("SakuyaLoneRicochet") > 0f))
		{
			return 0.5f;
		}
		return 0.15f;
	}

	private object Nearest(Vector3 to, float within, LightKnife passing)
	{
		around.Clear();
		game.FindAll(to, within, around);
		object result = null;
		float num = float.MaxValue;
		foreach (object item in around)
		{
			if (game.CentreOf(item, out var centre) && (passing == null || item != passing.last))
			{
				int value = 0;
				passing?.struck.TryGetValue(item, out value);
				float num2 = (centre - to).magnitude + (float)value * 100f;
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void Leap(LightKnife one, object to)
	{
		if (game.CentreOf(to, out var centre))
		{
			Vector3 vector = centre - one.position;
			Vector3 vector2 = ((vector.sqrMagnitude > 0.01f) ? vector.normalized : facing);
			Vector3 vector3 = centre - vector2 * 0.3f + Vector3.up * UnityEngine.Random.Range(-0.25f, 0.3f);
			bool flag = one.bounces % 4 == 3;
			Vector3 position = one.position;
			Color color;
			if (flag)
			{
				color = Fx.Red;
			}
			else
			{
				color = ((one.bounces % 2 == 0) ? Fx.Ice : Fx.Silver);
			}
			Streak(position, vector3, color);
			one.position = vector3;
			one.last = to;
			one.struck.TryGetValue(to, out var value);
			one.struck[to] = value + 1;
			one.bounces++;
			Blow blow = new Blow
			{
				id = "light",
				kind = Trick.Special,
				damage = 0.4f,
				stagger = 0.4f,
				energy = 0.15f,
				unpaid = one.unpaid,
				color = (flag ? Fx.Red : Fx.Ice),
				cutDirection = Vector3.Cross(vector2, UnityEngine.Random.onUnitSphere),
				quiet = (one.bounces > 1)
			};
			one.stored += game.Deal(to, vector3, blow);
			game.RegainHealth();
			game.fx.Ring(vector3, Quaternion.LookRotation(vector2), 0.08f, 0.75f, 0.2f, Fx.Silver, 2.6f);
			game.PlaySound("ping", 0.55f, 0.92f + Mathf.Min(0.5f, (float)one.bounces * 0.02f) + UnityEngine.Random.Range(-0.03f, 0.03f));
			Place(one, vector2);
		}
	}

	private void Place(LightKnife one, Vector3 along)
	{
		if (one.knife != null)
		{
			one.knife.position = one.position;
			one.knife.direction = along;
		}
	}

	private void Streak(Vector3 from, Vector3 to, Color color)
	{
		Vector3 vector = to - from;
		float magnitude = vector.magnitude;
		if (!(magnitude < 0.05f))
		{
			Vector3 pos = from + vector * 0.5f;
			game.fx.Cut(pos, vector, magnitude * 1.04f, 0.11f, 0.32f, color, 6f, 0.04f);
			game.fx.Cut(pos, vector, magnitude, 0.022f, 0.4f, Fx.Silver, 7f, 0.08f);
			for (int i = 0; i < 5; i++)
			{
				Vector3 p = Vector3.Lerp(from, to, UnityEngine.Random.value);
				game.fx.motes.Add(p, UnityEngine.Random.onUnitSphere * 0.9f, 0.34f, 0.022f, color, 4f, 0f, 1f);
			}
		}
	}

	private void UpdateLightspeed(float dt)
	{
		for (int num = flying.Count - 1; num >= 0; num--)
		{
			LightKnife lightKnife = flying[num];
			lightKnife.age += dt;
			if (lightKnife.chosen != null)
			{
				if (Falls(lightKnife, dt))
				{
					flying.RemoveAt(num);
				}
			}
			else
			{
				lightKnife.left -= dt;
				if (lightKnife.left <= 0f)
				{
					Choose(lightKnife);
					if (lightKnife.chosen == null)
					{
						LetGo(lightKnife);
						flying.RemoveAt(num);
					}
				}
				else
				{
					lightKnife.next -= dt;
					if (lightKnife.next <= 0f)
					{
						Bounce(lightKnife);
					}
				}
			}
		}
	}

	private void Bounce(LightKnife one)
	{
		if (one.waitsFor != null)
		{
			object waitsFor = one.waitsFor;
			one.waitsFor = null;
			if (game.CentreOf(waitsFor, out var _))
			{
				game.PlaySound("sonic", 0.8f);
				Leap(one, waitsFor);
				one.next = WhenNext(one);
				return;
			}
		}
		object obj = Nearest(one.position, 16f, one);
		if (obj != null)
		{
			one.next = 0.15f;
			Leap(one, obj);
			return;
		}
		if (one.last == null || !game.CentreOf(one.last, out var centre2))
		{
			one.next = 0.15f;
			return;
		}
		bool flag = game.TalentValue("SakuyaLoneRicochet") > 0f;
		one.next = (flag ? 0.15f : 0.5f);
		if (flag)
		{
			one.left = Mathf.Min(one.left, 3f - one.age);
		}
		Vector3 vector = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), Vector3.up) * Vector3.forward;
		vector.y = UnityEngine.Random.Range(0.05f, 0.55f);
		Vector3 vector2 = centre2 + vector.normalized * game.RoomTowards(centre2, vector.normalized, UnityEngine.Random.Range(3f, 4.6f));
		Streak(one.position, vector2, Fx.Ice);
		Fx.Clock clock = game.fx.Dial(vector2, Quaternion.LookRotation(vector2 - centre2), 0.42f, 0.26f, Fx.Silver, full: false);
		clock.fadeIn = 0.02f;
		clock.fadeOut = 0.16f;
		clock.speed = 12f;
		clock.strength = 2.4f;
		one.position = vector2;
		Leap(one, one.last);
	}

	private void Choose(LightKnife one)
	{
		around.Clear();
		game.FindAll(one.position, 28f, around);
		float num = 0f;
		foreach (object item in around)
		{
			float num2 = game.HealthOf(item);
			if (num2 > num && game.CentreOf(item, out var _))
			{
				num = num2;
				one.chosen = item;
			}
		}
		if (one.chosen == null || !game.CentreOf(one.chosen, out var centre2))
		{
			one.chosen = null;
			return;
		}
		Vector3 vector = centre2 + Vector3.up * 3.6f;
		Streak(one.position, vector, Fx.Silver);
		one.position = vector;
		Place(one, Vector3.down);
		game.PlaySound("halt", 0.9f, 0.9f);
		Fx.Clock clock = game.fx.Dial(vector + Vector3.up * 0.15f, Fx.Floor, 1.15f, 0.54f, Fx.Gold, full: true);
		clock.fadeIn = 0.08f;
		clock.speed = 0f;
		clock.strength = 2f;
		game.fx.Glint(vector, 1.5f, Fx.Gold, 5f, 0.34f);
		for (int i = 0; i < 14; i++)
		{
			Vector3 vector2 = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0.8f, 1.6f);
			game.fx.motes.Add(vector + vector2, -vector2 * 3f, 0.32f, 0.03f, Fx.Gold, 5f, 0f, 0f);
		}
	}

	private bool Falls(LightKnife one, float dt)
	{
		if (!game.CentreOf(one.chosen, out var centre))
		{
			one.chosen = null;
			Choose(one);
			if (one.chosen == null)
			{
				LetGo(one);
				return true;
			}
			return false;
		}
		one.hangs += dt;
		one.position = Vector3.Lerp(one.position, centre + Vector3.up * 3.6f, 1f - Mathf.Exp((0f - dt) * 14f));
		Place(one, Vector3.down);
		if (one.hangs < 0.34f)
		{
			return false;
		}
		Vector3 vector = centre + Vector3.up * 0.15f;
		Streak(one.position + Vector3.up * 2f, vector, Fx.Gold);
		game.PlaySound("sonic", 0.9f, 0.82f);
		game.PlaySound("cleave", 0.8f, 0.85f);
		game.ShakeScreen(1.1f);
		game.fx.Cross(vector, game.fx.cameraRotation, 1.7f, Fx.Gold, 3);
		game.fx.Ring(game.GroundBelow(vector) + Vector3.up * 0.06f, Fx.Floor, 0.3f, 3.8f, 0.4f, Fx.Gold, 2.6f);
		game.fx.Burst(vector, 30, 10f, Fx.Gold, 0.5f);
		game.DealExactly(one.chosen, vector, new Blow
		{
			id = "light end",
			kind = Trick.Special,
			energy = 0f,
			stagger = 1.5f,
			unpaid = true,
			effectSize = 1.6f,
			color = Fx.Gold,
			cutDirection = Vector3.down
		}, one.stored);
		if (one.knife != null)
		{
			one.knife.position = vector;
			game.knives.TearOut(one.knife, Vector3.up * 3f + UnityEngine.Random.insideUnitSphere * 2f);
		}
		return true;
	}

	private void LetGo(LightKnife one)
	{
		if (one.knife != null)
		{
			game.knives.TearOut(one.knife, Vector3.up * 2f);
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
		BasicAttack();
		DashAttack();
		JumpAttack();
		ChargeAttacks();
		Grapple();
		RetreatShot();
		PowerfulRetreatShot();
		LunaClock();
		SecondLunaClock();
		LightspeedRicochet();
		TheWorld();
	}

	// ---- Basic attack strings ----
	private void BasicAttack()
	{
		Add("SakuyaCombo1", "Combo", "WandCombo1", 1.07f, 0f, 0.34f, Trick.Combo, 0.3f, 0.55f).hits.Add(new Hit(0.18f, 1, "cut", 1.02f, 1.9f, 1.15f, Trick.Combo, 0.75f)
		{
			sound = "swish1"
		});
		Add("SakuyaCombo2", "Combo", "WandCombo2", 1.2f, 0.32f, 0.62f, Trick.Combo, 0.27f, 0.52f).hits.Add(new Hit(0.46f, 2, "cut", 1.02f, 1.9f, 1.15f, Trick.Combo, 0.75f)
		{
			sound = "swish2"
		});
		Add("SakuyaCombo3", "Combo", "combo_04_2", 1.17f, 0.6f, 0.86f, Trick.Combo, 0.24f, 0.5f).hits.Add(new Hit(0.73f, 3, "cut", 1.44f, 2.1f, 1.15f, Trick.Combo, 0.95f, 1.2f)
		{
			sound = "swish3"
		});
		Move move = Add("SakuyaCombo4", "Combo", "combo_02_4", 1.37f, 0.85f, 1.18f, Trick.Combo, 0.32f, 0.55f);
		move.hits.Add(new Hit(0.96f, 1, "stab", 0.9f, 1.8f, 1.5f, Trick.Combo)
		{
			sound = "swish2"
		});
		move.hits.Add(new Hit(1.14f, 2, "stab", 0.9f, 1.8f, 1.5f, Trick.Combo)
		{
			sound = "swish1"
		});
		Move move2 = Add("SakuyaCombo5", "Combo", "stinger_01", 1.5f, 1.22f, 1.88f, Trick.Combo, 0.65f, 0.86f);
		move2.hits.Add(new Hit(1.5f, 1, "cut", 1.14f, 2.3f, 0.8f, Trick.Combo, 1.05f, 1.15f)
		{
			sound = "swish3"
		});
		move2.hits.Add(new Hit(1.79f, 3, "cut", 1.14f, 2.4f, 0.8f, Trick.Combo, 1.2f, 1.25f)
		{
			sound = "swish1"
		});
		Move move3 = Add("SakuyaCombo6", "Combo", "ThrowToEarth", 1.5f, 1.89f, 2.866f, Trick.Combo, 0.68f, 0.92f);
		move3.hits.Add(new Hit(2.24f, 3, "cut", 2.2f, 2.5f, 1.35f, Trick.Combo, 1.5f, 1.7f)
		{
			sound = "cleave",
			shake = 1f
		}.Push(3f));
		move3.cues.Add(new Cue(2.24f, (Director d) =>
		{
			Vector3 vector = Position + facing * 1.5f + Vector3.up * 1.15f;
			if (game.FindTarget(out var centre, out var _, out var _) && (centre - vector).magnitude < 1.6f)
			{
				vector = centre - facing * 0.35f;
			}
			game.fx.Cross(vector, FacingRotation, 1.55f, Fx.Ice, 2);
			game.fx.Burst(vector, 22, 8f, Fx.Ice, 0.45f);
			DancingStar();
		}));
	}

	// ---- Dash attack ----
	private void DashAttack()
	{
		Move move = Add("SakuyaDash", "Dash_Stab", "attack_02", 2.53f, 0f, 0.983f, Trick.Dash, 0.3f, 0.44f);
		move.keepsSpeed = true;
		move.goesOnFrom = 0.12f;
		move.reach = 4.01f;
		move.reachedAt = 0.36f;
		move.hits.Add(new Hit(0.17f, 1, "stab", 0.7f, 1.7f, 1.35f, Trick.Dash, 0.8f, 1.25f)
		{
			sound = "swish2",
			leavesKnife = true
		}.With((Hit h) =>
		{
			h.blow.hitStop = 0.015f;
		}));
		move.hits.Add(new Hit(0.28f, 2, "stab", 0.7f, 1.7f, 1.35f, Trick.Dash, 0.8f, 1.25f)
		{
			sound = "swish2",
			leavesKnife = true
		});
		move.cues.Add(new Cue(0.355f, (Director d) =>
		{
			LeaveOwnDaggers();
		}));
		move.cues.Add(new Cue(0.01f, (Director d) =>
		{
			game.AfterImage(0.24f, 0.04f);
			game.PlaySound("vanish", 0.35f, 1.5f);
			for (int i = 0; i < 5; i++)
			{
				Vector3 pos = Position + FacingRotation * new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(0.4f, 1.5f), -0.3f);
				game.fx.Cut(pos, facing, UnityEngine.Random.Range(1.6f, 3.2f), 0.025f, 0.3f, Fx.Ice, 2.4f);
			}
		}));
	}

	// ---- Jump attack ----
	private void JumpAttack()
	{
		Move move = Add("SakuyaAir", "Jump_Spin", "atk_5", 4.67f, 0f, 1.483f, Trick.Air, 3.2f, 3.4f);
		move.airborne = true;
		move.reach = 1.99f;
		move.reachedAt = 0.72f;
		move.hits.Add(new Hit(0.155f, 2, "kick", 0.35f, 2f, 0.7f, Trick.Air, 0.8f, 1.1f)
		{
			sound = "kickair"
		}.With(Kicked));
		move.hits.Add(new Hit(0.26f, 3, "cut", 0.65f, 2.2f, 0.7f, Trick.Air, 1.05f, 1.1f)
		{
			sound = "swish1"
		});
		move.hits.Add(new Hit(0.385f, 1, "kick", 0.45f, 2.1f, 0.7f, Trick.Air, 0.8f, 1.35f)
		{
			sound = "kickair",
			shake = 0.3f
		}.With(Kicked));
		move.hits.Add(new Hit(0.45f, 3, "cut", 0.65f, 2.2f, 0.7f, Trick.Air, 1.05f, 1.1f)
		{
			sound = "swish2"
		});
		move.hits.Add(new Hit(0.6f, 3, "cut", 1f, 2.4f, 0.8f, Trick.Air, 1.3f, 1.4f)
		{
			sound = "swish3"
		}.Push(1f));
		move.cues.Add(new Cue(0.74f, (Director d) =>
		{
			Vector3 vector = game.GroundBelow(Position) + Vector3.up * 0.04f;
			game.fx.Ring(vector, Fx.Floor, 0.2f, 1.9f, 0.35f, Fx.Ice, 1.8f);
			game.fx.Burst(vector, 10, 4f, Fx.Ice, 0.35f);
			for (int i = 0; i < 14; i++)
			{
				float f = (float)i / 14f * 6.283f;
				game.fx.motes.Add(vector, new Vector3(Mathf.Cos(f) * 3.6f, 0.5f, Mathf.Sin(f) * 3.6f), 0.42f, 0.05f, Fx.Frost, 1.3f, 0.4f, 4f);
			}
			game.PlaySound("land", 0.3f);
			game.ShakeScreen(0.35f);
		}));
	}

	// ---- Charge attacks ----
	private void ChargeAttacks()
	{
		Move move = Add("SakuyaCharge1", "Charge_1", "stinger_01", 1.5f, 0f, 0.933f, Trick.Holding, 0.52f, 0.72f);
		move.reach = 2.66f;
		move.reachedAt = 0.3f;
		move.hits.Add(new Hit(0.25f, 3, "arc", 2.8f, 4f, 2.3f, Trick.Holding, 2.82f, 1.7f)
		{
			sound = "cleave",
			shake = 0.7f
		}.Push(1f));
		move.cues.Add(new Cue(0.02f, (Director d) =>
		{
			game.AfterImage(0.2f, 0.05f);
		}));
		move = Add("SakuyaCharge2", "Charge_2", "RollForwardFencing", 1.67f, 0f, 1.183f, Trick.Holding, 0.66f, 0.93f);
		move.reach = 3.77f;
		move.reachedAt = 0.44f;
		move.color = Fx.Deep;
		move.hits.Add(new Hit(0.39f, 3, "arc", 4.6f, 4.76f, 2.8f, Trick.Holding, 3.72f, 2.1f)
		{
			sound = "cleave",
			shake = 1f
		}.Push(1.5f));
		move.cues.Add(new Cue(0.05f, (Director d) =>
		{
			game.AfterImage(0.36f, 0.045f);
			game.PlaySound("vanish", 0.4f, 1.4f);
		}));
		move.cues.Add(new Cue(0.39f, (Director d) =>
		{
			Vector3 pos = Position + facing * 2.2f + Vector3.up * 1.2f;
			Fx.Clock clock = game.fx.Dial(pos, FacingRotation, 2.12f, 0.45f, Fx.Deep, full: true);
			clock.fadeIn = 0.06f;
			clock.strength = 2.4f;
			clock.speed = 6f;
			clock.hour = 300f;
			clock.minute = 60f;
			game.fx.Ring(pos, FacingRotation * Quaternion.Euler(75f, 0f, 0f), 0.3f, 5.1f, 0.38f, Fx.Ice, 2.4f);
			game.fx.Burst(pos, 22, 9f, Fx.Ice, 0.45f);
		}));
		move = Add("SakuyaCharge3", "Charge_3", "atk_4_End", 2f, 0f, 1.45f, Trick.Holding, 0.92f, 1.13f);
		move.reach = 3.09f;
		move.reachedAt = 0.3f;
		move.color = Fx.Red;
		move.tags = new string[1] { "IgnoreCollision" };
		move.hits.Add(new Hit(0.28f, 3, "arc", 2.9f, 4.76f, 2.3f, Trick.Holding, 3.55f, 1.9f)
		{
			sound = "cleave",
			shake = 0.8f
		});
		move.hits.Add(new Hit(0.39f, 3, "arc", 2.9f, 4.76f, 1.7f, Trick.Holding, 3.55f, 2.1f)
		{
			sound = "swish3",
			shake = 0.8f
		}.Push(1f));
		move.cues.Add(new Cue(0.02f, (Director d) =>
		{
			game.AfterImage(0.5f, 0.04f);
			game.PlaySound("vanish", 0.5f, 1.3f);
			trailed.Clear();
			trailFrom = Position;
			trailDir = facing;
		}));
		for (int num = 0; num < 15; num++)
		{
			int n = num;
			move.cues.Add(new Cue(0.13f + (float)num * 0.029f, (Director d) =>
			{
				TrailKnife(n);
			}));
		}
		move.cues.Add(new Cue(0.68f, (Director d) =>
		{
			ReleaseTrail();
		}));
	}

	// ---- Grab ----
	private void Grapple()
	{
		Move move = Add("SakuyaGrap", "Grapple", "atk_2", 2.67f, 0f, 2.133f, Trick.Grap, 1.5f, 1.8f);
		move.reach = 3.59f;
		move.reachedAt = 1.45f;
		int num = 1;
		float[] array = new float[6] { 0.63f, 0.73f, 0.825f, 0.925f, 1.025f, 1.13f };
		for (int i = 0; i < 6; i++)
		{
			move.hits.Add(new Hit(array[i], num, "arc", 1.33f, 2.3f, 1f, Trick.Grap, 1.05f, 1.05f + (float)i * 0.05f)
			{
				sound = ((i % 2 == 0) ? "swish1" : "swish2")
			}.With((Hit h) =>
			{
				h.blow.hitStop = 0.03f;
				h.blow.bleed = true;
			}));
			num = 3 - num;
		}
		move.hits.Add(new Hit(1.385f, 3, "arc", 5.02f, 2.7f, 0.9f, Trick.Grap, 1.7f, 2f)
		{
			sound = "cleave",
			shake = 1.1f
		}.Push(1f));
		move.cues.Add(new Cue(1.385f, (Director d) =>
		{
			if (game.FindTarget(out var centre, out var _, out var _))
			{
				game.fx.Cross(centre, FacingRotation, 1.9f, Fx.Red, 2);
				game.fx.Burst(centre, 26, 9f, Fx.Red, 0.5f);
			}
		}));
		move.cues.Add(new Cue(0.46f, (Director d) =>
		{
			game.AfterImage(0.75f, 0.06f);
			game.ScreenEffect("focus");
		}));
		for (int num2 = 0; num2 < 6; num2++)
		{
			int n = num2;
			move.cues.Add(new Cue(array[num2] + 0.02f, (Director d) =>
			{
				if (game.FindTarget(out var centre, out var _, out var _))
				{
					game.fx.Cut(centre, FacingRotation * Quaternion.Euler(0f, 0f, -70f + (float)n * 47f) * Vector3.right, 3.3f, 0.07f, 0.34f, (n % 2 == 0) ? Fx.Ice : Fx.Silver, 5f, 0.35f);
				}
			}));
		}
	}

	// ---- Retreat shot ----
	private void RetreatShot()
	{
		Move move = Add("SakuyaRetreat", "Retreat_Parry", "atk_5", 4.67f, 0f, 2.55f, Trick.Combo, 1.12f, 1.82f);
		move.cues.Add(new Cue(0.05f, (Director d) =>
		{
			game.AfterImage(0.3f, 0.05f);
			game.PlaySound("vanish", 0.3f, 1.7f);
		}));
		move.cues.Add(new Cue(0.3f, (Director d) =>
		{
			Fan(5, 0.75f, 11f);
		}));
		move.endWithoutParry = 0.64f;
		move.cues.Add(new Cue(0.64f, (Director d) =>
		{
			ShowStance();
		}));
		Move move2 = Add("SakuyaParry", "Parry_Counter", "combo_04_2", 1.17f, 0f, 0.7f, Trick.Combo, 0.42f, 0.56f);
		move2.hits.Add(new Hit(0.24f, 2, "cut", 1.3f, 2f, 1.1f, Trick.Combo, 0.9f, 1.3f)
		{
			sound = "swish3"
		});
		move2.color = Fx.Gold;
	}

	// ---- Powerful retreat shot ----
	private void PowerfulRetreatShot()
	{
		Move move = Add("SakuyaVolley", "Retreat_Volley", "atk_5", 4.67f, 0f, 1.866f, Trick.Combo, 1.14f, 1.36f);
		move.parriesWith = "SakuyaGuard";
		move.parriesFrom = 1.18f;
		move.cues.Add(new Cue(0.05f, (Director d) =>
		{
			game.AfterImage(0.34f, 0.05f);
			game.PlaySound("vanish", 0.35f, 1.6f);
		}));
		move.cues.Add(new Cue(0.58f, (Director d) =>
		{
			Fx.Clock clock = game.fx.Dial(Position + Vector3.up * 1.18f - facing * 0.2f, FacingRotation, 1.2f, 0.55f, Fx.Ice, full: true);
			clock.speed = 5f;
			clock.strength = 1.7f;
			clock.fadeIn = 0.12f;
			clock.fadeOut = 0.16f;
			game.PlaySound("rune", 0.6f, 1.05f);
		}));
		for (int num = 0; num < 12; num++)
		{
			int n = num;
			move.cues.Add(new Cue(0.6f + (float)(num / 2) * 0.048f, (Director d) =>
			{
				WreathKnife(n);
			}));
		}
		move.cues.Add(new Cue(1f, (Director d) =>
		{
			ReleaseWreath();
		}));
		move = Add("SakuyaGuard", "Retreat_Parry", "atk_5", 4.67f, 0.56f, 2.55f, Trick.Combo, 1.12f, 1.82f);
		move.endWithoutParry = 0.64f;
		move.cues.Add(new Cue(0.64f, (Director d) =>
		{
			ShowStance();
		}));
	}

	// ---- E: Luna Clock ----
	private void LunaClock()
	{
		Move move = Add("SakuyaLunaClock", "E_Snap", "SuperNova", 2.67f, 0f, 1.62f, Trick.Special, 1f, 1.12f);
		move.armed = false;
		move.tags = new string[1] { "HideWeapon" };
		move.cues.Add(new Cue(0.02f, (Director d) =>
		{
			LunaClockAim();
		}));
		move.cues.Add(new Cue(0.1f, (Director d) =>
		{
			LunaClockPlaceKnives(15, follows: true);
		}));
		move.cues.Add(new Cue(0.84f, (Director d) =>
		{
			game.PlaySound("snap");
			Vector3 pos = HandPoint(left: false);
			game.fx.Glint(pos, 0.75f, Fx.Silver, 4.5f, 0.2f);
			game.fx.Ring(pos, game.fx.cameraRotation, 0.05f, 0.6f, 0.22f, Fx.Silver, 2.4f);
			LunaClockRelease();
		}));
	}

	// ---- E: Luna Clock V2 ----
	private void SecondLunaClock()
	{
		Move move = Add("SakuyaLunaVanish", "E_Vanish", "SuperNova", 2.67f, 0f, 0.166f, Trick.Special, 1.55f, 1.72f);
		move.armed = false;
		move.next = "SakuyaLunaClock2";
		move.tags = new string[1] { "HideWeapon" };
		move.cues.Add(new Cue(0f, (Director d) =>
		{
			game.PlaySound("rune", 0.7f);
			Fx.Clock clock = game.fx.Dial(game.GroundBelow(Position) + Vector3.up * 0.05f, Fx.Floor * Quaternion.identity, 0.95f, 0.55f, Fx.Ice, full: false);
			clock.speed = 9f;
			clock.strength = 2.2f;
		}));
		move = Add("SakuyaLunaClock2", "E_Release", "SuperNova", 2.67f, 0f, 2.15f, Trick.Special, 1.38f, 1.55f);
		move.armed = false;
		move.startsInstantly = true;
		move.tags = new string[1] { "HideWeapon" };
		move.cues.Add(new Cue(0f, (Director d) =>
		{
			LunaClockVanish();
		}));
		move.cues.Add(new Cue(0.05f, (Director d) =>
		{
			if (!isEcho)
			{
				game.Hide(hidden: false);
				Vector3 vector = Position + Vector3.up;
				game.fx.Glint(vector, 1.2f, Fx.Silver, 4f, 0.26f);
				game.fx.Shatter(vector, 12, 0.5f, 2.4f, Fx.Ice);
			}
		}));
		move.cues.Add(new Cue(0.12f, (Director d) =>
		{
			LunaClockPlaceKnives(25, follows: false);
		}));
		move.cues.Add(new Cue(0.8f, (Director d) =>
		{
			game.PlaySound("tick", 1f, 0.8f);
		}));
		move.cues.Add(new Cue(0.84f, (Director d) =>
		{
			LunaClockRelease();
		}));
	}

	// ---- E: Lightspeed Ricochet ----
	private void LightspeedRicochet()
	{
		Move move = Add("SakuyaLightspeed", "E_Throw", "SuperNova", 2.67f, 0f, 1.62f, Trick.Special, 0.84f, 1f);
		move.holds = 1;
		move.cues.Add(new Cue(0.1f, (Director d) =>
		{
			GatherLightspeed();
		}));
		move.cues.Add(new Cue(0.465f, (Director d) =>
		{
			if (done.Add(401))
			{
				ThrowLightspeed();
			}
			Armed = false;
		}));
	}

	// ---- T: time stop and slow ----
	private void TheWorld()
	{
		Move move = Add("SakuyaTheWorld", "T_Time_Stop", "SuperNova", 2.67f, 0f, 1.55f, Trick.Skill, 1.15f, 1.36f);
		move.armed = false;
		move.tags = new string[1] { "HideWeapon" };
		move.cues.Add(new Cue(0f, (Director d) =>
		{
			bool flag = Chosen == Ultimate.Slow || Chosen == Ultimate.HalfSlow;
			game.PlaySound(flag ? "slowdown" : "timestop");
			TheWorldDrawClock();
			game.ScreenEffect("gather");
		}));
		move.cues.Add(new Cue(0.6f, (Director d) =>
		{
			TheWorldBegins();
		}));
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

	private static Color Shade(int i)
	{
		if (i % 4 != 3)
		{
			if (i % 2 != 0)
			{
				return Fx.Deep;
			}
			return Fx.Ice;
		}
		return Fx.Red;
	}

	private static void Kicked(Hit h)
	{
		h.blow.blunt = true;
		h.blow.stagger = 1.4f;
		h.blow.hitStop = 0.06f;
		h.blow.color = Fx.Frost;
	}

	public Vector3 CirclePosition(Vector3 dir, int forceSide)
	{
		Quaternion.LookRotation(dir);
		Vector3 vector = dir;
		vector.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation((vector.sqrMagnitude > 0.001f) ? vector : facing);
		Vector3 vector2 = Position + quaternion * new Vector3(1f, 1.5f, 0.3f);
		for (int i = 0; i < 60; i++)
		{
			int num = ((forceSide != 0) ? forceSide : ((!(UnityEngine.Random.value < 0.5f)) ? 1 : (-1)));
			Vector3 vector3 = new Vector3((float)num * UnityEngine.Random.Range(0.8f, 1.5f), UnityEngine.Random.Range(0.75f, 2f), UnityEngine.Random.Range(0f, 0.6f));
			Vector3 vector4 = Position + quaternion * vector3;
			Vector3 vector5 = vector4 - Position;
			vector5.y = 0f;
			Vector3 vector6 = new Vector3(dir.x, 0f, dir.z);
			float b = (0f - Vector3.Dot(vector5, vector6)) / Mathf.Max(0.001f, vector6.sqrMagnitude);
			if (!((vector5 + vector6 * Mathf.Max(0f, b)).magnitude < 0.55f) && !((vector4 - lastSpot).magnitude < 0.6f))
			{
				vector2 = vector4;
				break;
			}
		}
		spotSide = ((Vector3.Dot(vector2 - Position, quaternion * Vector3.right) > 0f) ? 1 : (-1));
		lastSpot = vector2;
		return vector2;
	}

	public void CircleShot(Vector3 aim, float share = 1f)
	{
		if (Time.time - lastShot > 1.6f)
		{
			streakShots = 0;
		}
		lastShot = Time.time;
		Vector3 normalized = (aim - Position - Vector3.up * 1.3f).normalized;
		Vector3 vector = CirclePosition(normalized, 0);
		FireFrom(vector, aim, share);
		if (game.TalentValue("SakuyaKillingDoll") > 0f)
		{
			FireFrom(CirclePosition((aim - vector).normalized, -spotSide), aim, 0.55f * share);
		}
	}

	private void FireFrom(Vector3 p, Vector3 aim, float share)
	{
		Vector3 normalized = (aim - p).normalized;
		Quaternion rot = Quaternion.LookRotation(normalized);
		Color c = ((seed++ % 5 == 4) ? Fx.Red : Fx.Ice);
		Fx.Clock clock = game.fx.Dial(p, rot, 0.46f, 0.42f, c, full: false);
		clock.fadeIn = 0.1f;
		clock.fadeOut = 0.24f;
		clock.speed = 7f;
		clock.strength = 2.3f;
		game.PlaySound("rune", 0.28f, UnityEngine.Random.Range(1.1f, 1.35f));
		float num = 1f + (float)Mathf.Min(5, streakShots) * game.TalentValue("SakuyaMisdirection");
		Blow b = new Blow
		{
			id = "circle",
			kind = Trick.Servant,
			damage = 1.35f * share * num,
			stagger = -1f,
			color = c
		};
		Knife knife = game.knives.Spawn(p + normalized * 0.06f, normalized, 0.085f, 30f, c, b, game.TargetKey);
		if (knife == null)
		{
			return;
		}
		knife.ricochet = game.TalentValue("SakuyaRicochet") > 0f;
		Vector3 m = p + normalized * 0.1f;
		bool shown = false;
		knife.onHit = (Knife x, object o) =>
		{
			streakShots++;
			float num2 = game.TalentValue("SakuyaRetrievable");
			if (num2 > 0f && !b.unpaid)
			{
				game.GiveEnergy(num2);
			}
		};
		Fx.Piece piece = game.fx.Quad("ring", m, rot, 0.1f, 0.3f, null, add: true, 6);
		piece.step = (Fx.Piece x, float u) =>
		{
			if (!shown && x.age > 0.085f)
			{
				shown = true;
				game.fx.Glint(m, 0.34f, Fx.Silver, 3.4f, 0.16f);
			}
			float num2 = Mathf.Clamp01((x.age - 0.085f) / 0.2f);
			x.tr.localScale = Vector3.one * Mathf.Lerp(0.05f, 0.42f, Fx.Out(num2));
			game.fx.Paint(x.mr, c, 2.2f, (x.age < 0.085f) ? 0f : (1f - num2));
		};
		piece.step(piece, 0f);
	}

	private void Fan(int n, float dmg, float spread)
	{
		Vector3 centre = Position + facing * 8f + Vector3.up;
		object targetKey = game.TargetKey;
		if (targetKey != null)
		{
			game.CentreOf(targetKey, out centre);
		}
		Vector3 vector = CirclePosition((centre - Position - Vector3.up * 1.3f).normalized, 0);
		Vector3 normalized = (centre - vector).normalized;
		Quaternion quaternion = Quaternion.LookRotation(normalized);
		Fx.Clock clock = game.fx.Dial(vector, quaternion, 0.62f, 0.5f, Fx.Ice, full: false);
		clock.speed = 9f;
		clock.strength = 2.6f;
		clock.fadeIn = 0.08f;
		game.fx.Glint(vector, 0.8f, Fx.Silver, 4f, 0.24f);
		game.PlaySound("rune", 0.5f, 1.1f);
		game.PlaySound("volley", 0.35f, 1.3f);
		for (int i = 0; i < n; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(((float)i - (float)(n - 1) * 0.5f) * spread / (float)Mathf.Max(1, n - 1) * 2f, quaternion * Vector3.up) * normalized;
			Knife knife = game.knives.Spawn(vector + quaternion * new Vector3(((float)i - (float)(n - 1) * 0.5f) * 0.09f, 0f, 0f), dir, 0.05f + 0.012f * (float)i, 30f, Shade(i), new Blow
			{
				id = "fan",
				kind = Trick.Servant,
				damage = dmg,
				stagger = 1f,
				color = Fx.Ice
			}, (i == n / 2) ? targetKey : null);
			if (knife != null)
			{
				knife.silent = true;
			}
		}
	}

	private void DancingStar()
	{
		float num = (float)(starsThrown++ % 4) * 15f;
		float num2 = 0.95f + 0.22f * (float)(starsThrown % 3);
		Vector3 centre = Position + facing * 5f + Vector3.up;
		object targetKey = game.TargetKey;
		if (targetKey != null)
		{
			game.CentreOf(targetKey, out centre);
		}
		for (int i = 0; i < 6; i++)
		{
			float z = ((float)i + 0.5f) / 6f * 360f + num;
			Vector3 vector = Position + facing * 0.5f + Vector3.up * 1.35f + FacingRotation * (Quaternion.Euler(0f, 0f, z) * Vector3.right * num2);
			game.knives.Spawn(vector, centre - vector, 0.18f + 0.05f * (float)i, 28f, Shade(i), new Blow
			{
				id = "star",
				kind = Trick.Combo,
				damage = 0.6f,
				stagger = 0.5f,
				color = Fx.Ice
			}, targetKey);
			game.fx.Glint(vector, 0.4f, Fx.Silver, 3f, 0.2f);
		}
	}

	private void ReleaseTrail()
	{
		game.PlaySound("volley", 0.7f, 1.1f);
		Vector3 centre = trailFrom + trailDir * 3.2f + Vector3.up;
		object targetKey = game.TargetKey;
		if (targetKey != null)
		{
			game.CentreOf(targetKey, out centre);
		}
		for (int i = 0; i < trailed.Count; i++)
		{
			Knife knife = trailed[i];
			knife.direction = (centre - knife.position).normalized;
			knife.homingTarget = targetKey;
			knife.launchAt = knife.age + (float)i * 0.012f;
			knife.silent = true;
		}
		trailed.Clear();
	}

	private void TrailKnife(int i)
	{
		Quaternion quaternion = Quaternion.LookRotation(trailDir);
		float num = ((i % 2 == 0) ? 1f : (-1f));
		Vector3 pos = Position - trailDir * 0.25f + quaternion * new Vector3(num * (0.28f + 0.12f * (float)(i % 3)), 0.55f + 0.22f * (float)(i % 5), 0f);
		Knife knife = game.knives.Spawn(pos, trailDir, 99f, 30f, (i % 3 == 0) ? Fx.Red : Fx.Ice, new Blow
		{
			id = "trail",
			kind = Trick.Holding,
			damage = 0.4f,
			stagger = 0.3f,
			energy = 0.3f,
			color = Fx.Red
		}, null);
		if (knife != null)
		{
			trailed.Add(knife);
			game.fx.Glint(pos, 0.36f, Fx.Silver, 3f, 0.2f);
		}
	}

	private void WreathKnife(int i)
	{
		int num = i / 2;
		float num2 = ((i % 2 == 0) ? 1f : (-1f));
		float f = (-28f + (float)num * 21f) * (MathF.PI / 180f);
		float num3 = ((num % 2 == 0) ? 1.05f : 1.38f);
		Vector3 pos = Position + Vector3.up * 1.18f - facing * 0.12f + FacingRotation * new Vector3(num2 * Mathf.Cos(f) * num3, Mathf.Sin(f) * num3 * 0.92f, 0f);
		Knife knife = game.knives.Spawn(pos, facing, 99f, 32f, Shade(i), new Blow
		{
			id = "volley",
			kind = Trick.Servant,
			damage = 0.75f,
			stagger = 0.6f,
			energy = 0.5f,
			color = Fx.Ice
		}, null);
		if (knife != null)
		{
			knife.silent = true;
			wreath.Add(knife);
			game.fx.Glint(pos, 0.46f, Fx.Silver, 3.4f, 0.2f);
			game.PlaySound("glint", 0.22f, 1f + (float)num * 0.06f);
		}
	}

	private void ReleaseWreath()
	{
		Vector3 centre = Position + facing * 9f + Vector3.up;
		object targetKey = game.TargetKey;
		if (targetKey != null)
		{
			game.CentreOf(targetKey, out centre);
		}
		for (int i = 0; i < wreath.Count; i++)
		{
			Knife knife = wreath[i];
			knife.direction = (centre - knife.position).normalized;
			knife.homingTarget = targetKey;
			knife.launchAt = knife.age + (float)i * 0.014f;
		}
		wreath.Clear();
		game.PlaySound("volley", 0.9f, 1.05f);
		game.ShakeScreen(0.45f);
		game.fx.Ring(Position + Vector3.up * 1.15f, FacingRotation, 0.5f, 2.6f, 0.3f, Fx.Silver, 2.4f);
	}

	private void ShowStance()
	{
		if (CanParry)
		{
			float parryWindow = ParryWindow;
			Vector3 pos = Position + facing * 0.55f + Vector3.up * 1.15f;
			game.PlaySound("rune", 0.5f, 1.35f);
			game.fx.Glint(HandPoint(left: false), 0.5f, Fx.Silver, 4f, 0.3f);
			game.fx.Glint(HandPoint(left: true), 0.5f, Fx.Silver, 4f, 0.3f);
			Fx.Clock clock = game.fx.Dial(pos, FacingRotation, 0.62f, parryWindow, Fx.Gold, full: false);
			clock.alpha = 0.8f;
			clock.strength = 1.3f;
			clock.speed = 3f;
			clock.fadeIn = 0.07f;
			clock.fadeOut = 0.12f;
		}
	}

	private void LunaClockAim()
	{
		ringTarget = game.TargetKey;
		if (!game.FindTarget(out ringCentre, out var _, out var feet) || (feet - Position).magnitude > 26f)
		{
			ringTarget = null;
			ringCentre = Position + facing * 4.2f + Vector3.up;
		}
		game.PlaySound("rune", 0.7f);
		Fx.Clock clock = game.fx.Dial(game.GroundBelow(Position) + Vector3.up * 0.05f, Fx.Floor * Quaternion.identity, 0.95f, 0.95f, Fx.Ice, full: false);
		clock.speed = 6f;
		clock.strength = 1.9f;
		clock.fadeOut = 0.25f;
	}

	private void LunaClockVanish()
	{
		if (isEcho)
		{
			LunaClockAim();
			return;
		}
		Vector3 vector = Position + Vector3.up;
		game.PlaySound("vanish", 0.9f);
		game.fx.Glint(vector, 1.5f, Fx.Silver, 5f, 0.28f);
		game.fx.Shatter(vector, 16, 0.45f, 2.6f, Fx.Ice);
		game.fx.Ring(vector, game.fx.cameraRotation, 0.2f, 1.3f, 0.3f, Fx.Ice, 2f);
		game.Hide(hidden: true);
		ringTarget = game.TargetKey;
		if (game.FindTarget(out var centre, out var radius, out var feet) && (feet - Position).magnitude < 26f)
		{
			Vector3 vector2 = feet - Position;
			vector2.y = 0f;
			vector2 = ((vector2.sqrMagnitude > 0.01f) ? vector2.normalized : facing);
			Vector3 vector3 = game.FreeSpotNear(feet, vector2, radius + 1.75f);
			Vector3 vector4 = feet - vector3;
			vector4.y = 0f;
			facing = ((vector4.sqrMagnitude > 0.01f) ? (-vector4.normalized) : vector2);
			target = ringTarget;
			backTurned = true;
			ringCentre = centre;
			game.Teleport(vector3, Quaternion.LookRotation(facing));
			beganAt = vector3;
			for (int i = 0; i < 6; i++)
			{
				game.fx.Cut(Vector3.Lerp(vector, vector3 + Vector3.up, 0.5f) + UnityEngine.Random.insideUnitSphere * 0.35f, vector3 + Vector3.up - vector, (vector3 + Vector3.up - vector).magnitude * 0.55f, 0.02f, 0.22f, Fx.Ice, 2.6f);
			}
		}
		else
		{
			ringTarget = (target = null);
			ringCentre = Position + facing * 4.2f + Vector3.up;
			facing = -facing;
			backTurned = true;
			game.Teleport(Position, Quaternion.LookRotation(facing));
		}
		game.PauseEnemies(0.88f);
	}

	private void LunaClockPlaceKnives(int n, bool follows)
	{
		if (ringWaits)
		{
			LunaClockRelease();
		}
		ringWaits = true;
		ringFollows = follows;
		ringKnives.Clear();
		if (game.TalentValue("SakuyaLunaClockPlus") > 0f)
		{
			n += 12;
		}
		Vector3 pos = game.GroundBelow(ringCentre + Vector3.up * 0.2f) + Vector3.up * 0.06f;
		Fx.Clock clock = (ringClock = game.fx.Dial(pos, Fx.Floor, 3.5f, 1.15f, Fx.Ice, full: true));
		clock.strength = 1.9f;
		clock.speed = 0.4f;
		clock.hour = 320f;
		float tick = -1f;
		clock.tick = (Fx.Clock c) =>
		{
			float num9 = ((c.age < 0.7f) ? (c.age / 0.058f) : 12f);
			c.minute = Fx.Step(num9) * 30f;
			c.hour = 320f + num9 * 2.5f;
			float num10 = Mathf.Floor(num9);
			if (num10 != tick && c.age < 0.7f)
			{
				tick = num10;
				game.PlaySound((num10 % 2f == 0f) ? "tick" : "tock", 0.3f, 1.25f);
			}
		};
		Vector3 vector = Position - ringCentre;
		vector.y = 0f;
		bool flag = vector.magnitude < 4.2f;
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float num2 = (flag ? 34f : 0f);
		float num3 = (flag ? 292f : 360f);
		float[] array = new float[3] { -0.42f, 0.16f, 0.82f };
		float[] array2 = new float[3] { 2.9f, 3.15f, 2.8f };
		for (int num4 = 0; num4 < n; num4++)
		{
			int num5 = num4 % 3;
			int num6 = (n - num5 + 2) / 3;
			float num7 = ((float)(num4 / 3) + 0.5f + (float)(num5 - 1) * 0.33f) / (float)num6;
			float num8 = num + num2 + num7 * num3;
			Vector3 vector2 = ringCentre + Vector3.up * array[num5];
			Vector3 vector3 = new Vector3(Mathf.Sin(num8 * (MathF.PI / 180f)), 0f, Mathf.Cos(num8 * (MathF.PI / 180f)));
			float distance = game.RoomTowards(vector2, vector3, array2[num5]);
			Vector3 p = vector2 + vector3 * distance;
			float s = 0.012f + Mathf.Clamp01(num7) * 0.5f;
			int id = num4;
			Vector3 centreThen = ringCentre;
			Blow b = new Blow
			{
				id = "luna",
				kind = Trick.Special,
				damage = 0.625f,
				stagger = 0.4f,
				energy = (freeOfCharge ? 0f : 0.25f),
				unpaid = game.timeStopped,
				color = Shade(num4),
				quiet = (num4 % 3 != 0)
			};
			Schedule(s, () =>
			{
				p += ringCentre - centreThen;
				Knife knife = game.knives.Spawn(p, ringCentre - p, 99f, 26f, Shade(id), b, ringTarget);
				if (knife != null)
				{
					knife.pierces = true;
					knife.reach = distance + 2.6f;
					knife.silent = true;
					ringKnives.Add(knife);
					game.fx.Glint(p, 0.3f, Fx.Silver, 2.6f, 0.15f);
					if (id % 3 == 0)
					{
						game.PlaySound("glint", 0.13f, 1f + (float)id * 0.012f);
					}
				}
			});
		}
	}

	private void UpdateRing(float dt)
	{
		if (!ringWaits || !ringFollows || ringTarget == null || !game.CentreOf(ringTarget, out var centre))
		{
			return;
		}
		Vector3 vector = Vector3.ClampMagnitude(centre - ringCentre, 13f * dt);
		ringCentre += vector;
		foreach (Knife ringKnife in ringKnives)
		{
			ringKnife.position += vector;
		}
		if (ringClock != null)
		{
			ringClock.pos += new Vector3(vector.x, 0f, vector.z);
		}
	}

	private void LunaClockRelease()
	{
		if (!ringWaits && ringKnives.Count == 0)
		{
			return;
		}
		ringWaits = false;
		ringClock = null;
		game.PlaySound("volley");
		game.ShakeScreen(game.timeStopped ? 0.3f : 0.8f);
		game.fx.Ring(ringCentre, game.fx.cameraRotation, 0.3f, 3.6f, 0.3f, Fx.Silver, 2.6f);
		if (ringTarget != null && game.CentreOf(ringTarget, out var centre))
		{
			ringCentre = centre;
		}
		for (int i = 0; i < ringKnives.Count; i++)
		{
			Knife knife = ringKnives[i];
			knife.direction = (ringCentre - knife.position).normalized;
			knife.launchAt = knife.age + (float)(i % 8) * 0.006f;
		}
		ringKnives.Clear();
		freeOfCharge = false;
		if (game.timeStopped)
		{
			return;
		}
		Vector3 at = ringCentre;
		Schedule(0.11f, () =>
		{
			game.fx.Glint(at, 1.7f, Fx.Silver, 4f, 0.26f);
			game.fx.Glow(at, 1.5f, Fx.Deep, 1.1f, 0.3f);
			game.fx.Burst(at, 34, 9f, Fx.Ice, 0.5f);
			game.fx.Shatter(at, 22, 0.6f, 4f, Fx.Ice);
			for (int j = 0; j < 6; j++)
			{
				game.fx.Cut(at, Quaternion.AngleAxis((float)j * 30f + 10f, game.fx.cameraRotation * Vector3.forward) * (game.fx.cameraRotation * Vector3.right), 3.6f, 0.05f, 0.26f, (j % 2 == 0) ? Fx.Ice : Fx.Silver, 4f);
			}
		});
	}

	private void TheWorldBegins()
	{
		float num = game.TalentValue("SakuyaStopwatch");
		switch (Chosen)
		{
		case Ultimate.TrueStop:
			game.StopTime(6f + num, 1f, free: true);
			break;
		case Ultimate.HalfStop:
			game.StopTime(3f + num, 0.5f, free: false);
			break;
		case Ultimate.Slow:
			game.SlowTime(6f + num, 0.4f, fast);
			break;
		case Ultimate.HalfSlow:
			game.SlowTime(3f + num, 0.65f, halfFast);
			break;
		default:
			game.StopTime(3f + num, 0.8f, free: false);
			break;
		}
		TheWorldFreeze();
	}

	private void TheWorldDrawClock()
	{
		Vector3 pos = game.GroundBelow(Position + Vector3.up * 0.3f) + Vector3.up * 0.07f;
		if (worldClock != null)
		{
			worldClock.dead = true;
		}
		worldClock = game.fx.Dial(pos, Fx.Floor, 4.2f, 0f, Fx.Ice, full: true);
		worldClock.fadeIn = 0.5f;
		worldClock.strength = 1.7f;
		worldClock.speed = 0.3f;
		worldClock.fadeOut = 0.6f;
		worldClock.tick = (Fx.Clock c) =>
		{
			if (c.age < 0.6f)
			{
				float num2 = 1f - c.age / 0.6f;
				c.minute = (0f - num2) * num2 * 1500f;
				c.hour = (0f - num2) * num2 * 125f;
			}
			else
			{
				c.strength = Mathf.Lerp(1.7f, 0.7f, (c.age - 0.7f) / 0.6f);
			}
		};
		for (int num = 0; num < 26; num++)
		{
			Vector3 vector = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(1.4f, 2.6f);
			vector.y = Mathf.Abs(vector.y);
			Vector3 p = Position + Vector3.up * 0.8f + vector;
			game.fx.motes.Add(p, -vector * 2.2f, 0.55f, 0.03f, Fx.Ice, 5f, 0f, 0f);
		}
	}

	private void TheWorldFreeze()
	{
		Vector3 vector = Position + Vector3.up * 1.1f;
		game.fx.Glint(vector + facing * 0.3f, 3.2f, Fx.Silver, 7f, 0.4f);
		for (int i = 0; i < 3; i++)
		{
			game.fx.Ring(vector, i switch
			{
				1 => Fx.Floor, 
				0 => game.fx.cameraRotation, 
				_ => FacingRotation, 
			}, 0.4f, 9f + (float)i * 5f, 0.7f + (float)i * 0.12f, (i == 1) ? Fx.Silver : Fx.Ice, 2.2f);
		}
		game.fx.Ring(game.GroundBelow(Position) + Vector3.up * 0.08f, Fx.Floor, 0.5f, 22f, 1f, Fx.Ice, 2f);
		Vector3 vel = (game.timeSlowed ? (Vector3.down * 0.12f) : Vector3.zero);
		for (int j = 0; j < 70; j++)
		{
			Vector3 p = Position + new Vector3(UnityEngine.Random.Range(-9f, 9f), UnityEngine.Random.Range(0.2f, 4.5f), UnityEngine.Random.Range(-9f, 9f));
			game.fx.motes.Add(p, vel, UnityEngine.Random.Range(4f, 6.5f), UnityEngine.Random.Range(0.012f, 0.034f), (j % 6 == 0) ? Fx.Silver : Fx.Ice, 3.2f, 0f, 0f);
		}
		game.ShakeScreen(1f);
	}

	public void TheWorldResume()
	{
		game.PlaySound("resume");
		Vector3 vector = Position + Vector3.up;
		if (worldClock != null)
		{
			Fx.Clock clock = worldClock;
			float from = clock.age;
			worldClock = null;
			clock.life = clock.age + 0.75f;
			clock.fadeOut = 0.5f;
			clock.tick = (Fx.Clock q) =>
			{
				float num = q.age - from;
				q.minute = num * num * 2600f;
				q.hour = num * num * 220f;
			};
		}
		game.fx.Shatter(vector + Vector3.up * 0.4f, 56, 3.4f, 5.5f, Fx.Ice);
		game.fx.Shatter(game.fx.cameraPosition + game.fx.cameraRotation * Vector3.forward * 3f, 26, 1.8f, 2.6f, Fx.Silver);
		game.fx.Ring(game.GroundBelow(Position) + Vector3.up * 0.08f, Fx.Floor, 16f, 0.6f, 0.35f, Fx.Silver, 2f);
		game.fx.Ring(vector, game.fx.cameraRotation, 0.5f, 10f, 0.55f, Fx.Ice, 2f);
		game.ShakeScreen(0.9f);
	}

	public void Schedule(float s, Action a)
	{
		scheduled.Add(new Scheduled
		{
			at = Time.time + s,
			run = a
		});
	}

	public void RunScheduled()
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

	public void ClearAll()
	{
		scheduled.Clear();
		secondCuts.Clear();
		lodged.Clear();
		stabbed.Clear();
		unfinished.Clear();
		ringWaits = false;
		ringKnives.Clear();
		trailed.Clear();
		wreath.Clear();
		echoes.Clear();
		flying.Clear();
		ringClock = null;
		if (worldClock != null)
		{
			worldClock.dead = true;
			worldClock = null;
		}
	}

	public Director(World world, Pack p, Rig r)
	{
		game = world;
		pack = p;
		rig = r;
		overlay = new Overlay(r);
		facing = game.player.forward;
		DefineMoves();
	}

	public bool Begin(string title)
	{
		if (!moves.TryGetValue(title, out var value))
		{
			return false;
		}
		LeaveUnfinished();
		Move move = current;
		float num = time;
		current = value;
		clip = pack[value.clip];
		time = (travelTime = value.from);
		ended = false;
		tail = 0f;
		ref float reference = ref endTime;
		float num2;
		if (value.endWithoutParry <= 0f)
		{
			num2 = value.to;
		}
		else
		{
			num2 = (CanParry ? (0.64f + ParryWindow + 0.08f) : value.endWithoutParry);
		}
		reference = num2;
		follows = value.next;
		if (value.parriesWith != null && CanParry)
		{
			follows = value.parriesWith;
			endTime = value.parriesFrom;
		}
		carried = ((game.flowsFreely && Time.time - travelledAt < 0.05f) ? Vector3.ClampMagnitude(lastTravel, 9f) : Vector3.zero);
		airTime = 0f;
		done.Clear();
		foreach (HashSet<object> value2 in alreadyHit.Values)
		{
			value2.Clear();
		}
		beganAt = game.player.position;
		seed++;
		bool flag = move != null && move.clip == value.clip && Mathf.Abs(num - value.from) < 0.14f;
		if (flag)
		{
			time = (travelTime = Mathf.Min(num, value.from + 0.06f));
		}
		Overlay overlay = this.overlay;
		Clip c = clip;
		float at = time;
		float blend;
		if (value.startsInstantly)
		{
			blend = 0f;
		}
		else
		{
			blend = (flag ? 0.1f : Mathf.Clamp(((value.hits.Count > 0) ? (value.hits[0].time - value.from) : 0.3f) * 0.8f, 0.1f, 0.2f));
		}
		overlay.Play(c, at, blend);
		reachScale = 1f;
		facing = ((heading.sqrMagnitude > 0.01f) ? heading : game.player.forward);
		heading = Vector3.zero;
		if (game.FindTarget(out var centre, out var radius, out var _))
		{
			Vector3 vector = centre - game.player.position;
			vector.y = 0f;
			float num3 = vector.magnitude;
			if (value.kind == Trick.Grap && !game.timeStopped && !game.timeSlowed)
			{
				num3 = Mathf.Min(num3, 2f);
			}
			if (num3 < 14f && vector.magnitude > 0.05f)
			{
				facing = vector.normalized;
			}
			if (value.reach > 0f && num3 < 14f)
			{
				reachScale = Mathf.Clamp((num3 - Mathf.Max(0f, radius - 0.35f)) / (value.reach * rig.scale), 0.12f, 1.45f);
			}
		}
		if (value.title != "SakuyaLunaClock2")
		{
			target = game.TargetKey;
			backTurned = false;
		}
		Armed = value.armed;
		stabbed.Clear();
		onBegin?.Invoke(value);
		return true;
	}

	public void End(float fade = 0.26f)
	{
		if (current != null)
		{
			LeaveUnfinished();
			current = null;
			Armed = false;
			ReturnToIdle(fade);
			game.Hide(hidden: false);
		}
	}

	public void ReturnToIdle(float fade)
	{
		if (standing != null && standing())
		{
			overlay.Settle(0.82f);
		}
		else
		{
			overlay.Stop(fade);
		}
	}

	public void Update(float dt)
	{
		if (current != null)
		{
			Move move = current;
			float num = dt * playbackSpeed;
			if (move.airborne && !grounded && time >= 0.68f)
			{
				time = 0.7f;
				airTime += dt;
				if (airTime > 2.5f)
				{
					grounded = true;
				}
			}
			else if (time < EndNow)
			{
				time = Mathf.Min(EndNow, time + num);
			}
			else
			{
				tail += num;
			}
			if (PlayMoments(move, num))
			{
				overlay.time = time;
				if (time >= endTime && follows != null)
				{
					Begin(follows);
				}
				else if (time >= EndNow && !ended)
				{
					ended = true;
					Finish();
				}
			}
		}
		else if (overlay.clip != null)
		{
			overlay.time += dt * playbackSpeed;
		}
	}

	private bool PlayMoments(Move m, float step)
	{
		for (int i = 0; i < m.cues.Count; i++)
		{
			if (time >= m.cues[i].time && done.Add(100 + i))
			{
				m.cues[i].run(this);
				if (current != m)
				{
					return false;
				}
			}
		}
		for (int j = 0; j < m.hits.Count; j++)
		{
			Hit hit = m.hits[j];
			if (time >= hit.time - 0.075f && done.Add(j))
			{
				DrawBlade(hit);
			}
			if (!(time >= hit.time - 0.02f) || !(time <= hit.time + 0.06f + step))
			{
				continue;
			}
			if (!alreadyHit.TryGetValue(j, out var value))
			{
				value = (alreadyHit[j] = new HashSet<object>());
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
			LandHit(j, hit, value);
		}
		return true;
	}

	private void Finish()
	{
		_ = current;
		End(0.32f);
		onFinished?.Invoke();
	}

	private void LandHit(int number, Hit h, HashSet<object> struck)
	{
		Vector3 centre = game.player.position + Quaternion.LookRotation(facing) * h.offset;
		if (!h.blow.blunt)
		{
			h.blow.color = current.color;
		}
		struckBefore.Clear();
		struckBefore.UnionWith(struck);
		if (game.Strike(centre, h.radius, h.blow, struck) == 0)
		{
			return;
		}
		game.RegainHealth();
		newlyStruck.Clear();
		foreach (object item in struck)
		{
			if (!struckBefore.Contains(item))
			{
				newlyStruck.Add(item);
			}
		}
		if (h.leavesKnife)
		{
			stabbed.UnionWith(newlyStruck);
		}
		AfterHit(current, h, newlyStruck, done.Add(300 + number));
	}

	public Vector3 Travel(float dt, out bool falling)
	{
		falling = false;
		Vector3 zero = Vector3.zero;
		if (current == null || dt <= 0f)
		{
			return zero;
		}
		float num = (current.keepsSpeed ? 0.04f : 0f);
		float num2 = Mathf.Min(travelTime + dt * playbackSpeed, Mathf.Max(time + num, travelTime));
		if (num2 > current.to)
		{
			num2 = current.to;
		}
		Vector3 vector = (clip.TravelAt(num2) - clip.TravelAt(travelTime)) * rig.scale;
		travelTime = num2;
		if (current.reach > 0f && travelTime <= current.reachedAt)
		{
			vector *= reachScale;
		}
		if (current.reach <= 0f && vector.z > -0.001f && game.FindTarget(out var _, out var radius, out var feet))
		{
			Vector3 vector2 = feet - game.player.position;
			vector2.y = 0f;
			float num3 = vector2.magnitude - radius;
			if (num3 < 1f && Vector3.Dot(vector2.normalized, facing) > 0.3f)
			{
				vector.z *= Mathf.Clamp01((num3 - 0.55f) / 0.45f);
			}
			if (num3 < 2.5f)
			{
				vector.x *= 0.3f;
			}
		}
		zero = Quaternion.LookRotation(facing) * vector / dt + carried;
		carried *= Mathf.Exp(-14f * dt);
		lastTravel = new Vector3(zero.x, 0f, zero.z);
		travelledAt = Time.time;
		if (current.airborne && !grounded)
		{
			falling = true;
			float y;
			if (time < 0.3f)
			{
				y = Mathf.Lerp(3.2f, 0f, time / 0.3f);
			}
			else
			{
				y = ((time < 0.5f) ? (-1.5f) : (-17f));
			}
			zero.y = y;
		}
		return zero;
	}

	private void DrawBlade(Hit h)
	{
		if (h.drawnAs == "none")
		{
			return;
		}
		if (h.drawnAs == "kick")
		{
			DrawKick(h);
			return;
		}
		float a = h.time - 0.125f;
		float b = h.time + 0.07f;
		Vector3 vector = clip.TravelAt(time) * rig.scale;
		Quaternion quaternion = Quaternion.LookRotation(facing);
		Vector3 position = game.player.position;
		if (h.drawnAs == "arc")
		{
			bool flag = h.hands == 2;
			rig.BladePose(clip, h.time - 0.03f, flag, out var grip, out var dir);
			rig.BladePose(clip, h.time + 0.03f, flag, out var grip2, out var dir2);
			Vector3 vector2 = grip2 + dir2 * 0.5f - grip - dir * 0.5f;
			vector2.z = 0f;
			if (vector2.sqrMagnitude < 0.0001f)
			{
				vector2 = new Vector3(flag ? 1f : (-1f), -0.4f, 0f);
			}
			vector2 = vector2.normalized;
			if (Mathf.Abs(vector2.y) < 0.5f)
			{
				vector2 = new Vector3((vector2.x < 0f) ? (-0.86f) : 0.86f, (vector2.y > 0f) ? 0.5f : (-0.5f), 0f);
			}
			float num = 0.7f + h.extraLength;
			float num2 = Mathf.Max(0f, num - 2.6f);
			Vector3 vector3 = new Vector3(0f, 1.12f * rig.scale - num2 * 0.42f, 0.15f + num2 * 0.5f) + clip.TravelAt(h.time) * rig.scale - vector;
			if (num2 > 0f)
			{
				vector2.y = Mathf.Clamp(vector2.y, -1.4f / num, 1.4f / num);
				vector2.x = Mathf.Sqrt(1f - vector2.y * vector2.y) * ((vector2.x < 0f) ? (-1f) : 1f);
			}
			Vector3 ahead = Vector3.forward * 1.08f + Vector3.up * 0.26f;
			DrawArc(position + quaternion * vector3, quaternion, vector2, ahead, num, current.color, 0.24f + 0.06f * h.power, 1.5f + 0.5f * h.power);
			h.blow.cutDirection = quaternion * vector2;
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if ((h.hands & (i + 1)) == 0)
			{
				continue;
			}
			bool flag2 = i == 1;
			Vector3[] array = (flag2 ? innerLeft : innerRight);
			Vector3[] array2 = (flag2 ? outerLeft : outerRight);
			int num3 = array.Length;
			if (h.drawnAs == "stab")
			{
				rig.BladePose(clip, h.time, flag2, out var grip3, out var dir3);
				Vector3 vector4 = clip.TravelAt(h.time) * rig.scale - vector;
				Vector3 normalized = Vector3.Lerp(dir3, Vector3.forward, 0.65f).normalized;
				game.fx.Thrust(position + quaternion * (grip3 + vector4 + normalized * 0.42f), quaternion * normalized, 1.9f * h.power, current.color);
				continue;
			}
			for (int j = 0; j < num3; j++)
			{
				float t = Mathf.Lerp(a, b, (float)j / ((float)num3 - 1f));
				rig.BladePose(clip, t, flag2, out var grip4, out var dir4);
				Vector3 vector5 = clip.TravelAt(t) * rig.scale - vector;
				Vector3 vector6 = grip4 - new Vector3(0f, 1.15f, 0f);
				vector6.y *= 0.5f;
				Vector3 normalized2 = (dir4 * 0.75f + vector6.normalized * 0.55f).normalized;
				array[j] = grip4 + vector5 + normalized2 * 0.02f;
				array2[j] = grip4 + vector5 + normalized2 * (0.3f + h.extraLength);
			}
			for (int k = 0; k < 3; k++)
			{
				Vector3 vector7 = array2[0];
				Vector3 vector8 = array[0];
				for (int l = 1; l < num3 - 1; l++)
				{
					Vector3 vector9 = array2[l];
					Vector3 vector10 = array[l];
					array2[l] = (vector7 + vector9 * 2f + array2[l + 1]) * 0.25f;
					array[l] = (vector8 + vector10 * 2f + array[l + 1]) * 0.25f;
					vector7 = vector9;
					vector8 = vector10;
				}
			}
			int m = 0;
			int num4 = num3 - 1;
			float num5 = 0f;
			for (int n = 1; n < num3; n++)
			{
				num5 = Mathf.Max(num5, (array2[n] - array2[n - 1]).magnitude);
			}
			for (; m < num3 / 2 && (array2[m + 1] - array2[m]).magnitude < num5 * 0.3f; m++)
			{
			}
			while (num4 > num3 / 2 && (array2[num4] - array2[num4 - 1]).magnitude < num5 * 0.22f)
			{
				num4--;
			}
			int num6 = num4 - m + 1;
			Vector3[] array3 = new Vector3[num6];
			Vector3[] array4 = new Vector3[num6];
			for (int num7 = 0; num7 < num6; num7++)
			{
				array3[num7] = position + quaternion * array[m + num7];
				array4[num7] = position + quaternion * array2[m + num7];
			}
			h.blow.cutDirection = array4[num6 - 1] - array4[0];
			game.fx.Slash(array3, array4, current.color, 0.2f + 0.07f * h.power, 1.5f + 0.5f * h.power, game.player);
		}
	}

	private void DrawArc(Vector3 middle, Quaternion q, Vector3 across, Vector3 ahead, float reach, Color color, float life, float strength)
	{
		Vector3[] array = new Vector3[22];
		Vector3[] array2 = new Vector3[22];
		for (int i = 0; i < 22; i++)
		{
			float f = Mathf.Lerp(-112f, 104f, (float)i / 21f) * (MathF.PI / 180f);
			Vector3 vector = across * Mathf.Sin(f) + ahead * Mathf.Cos(f);
			array[i] = middle + q * (vector * reach * 0.42f);
			array2[i] = middle + q * (vector * reach);
		}
		game.fx.Slash(array, array2, color, life, strength, game.player);
	}

	private void DrawKick(Hit h)
	{
		bool flag = h.hands == 2;
		string name = (flag ? "leftToes" : "rightToes");
		string name2 = (flag ? "leftUpperLeg" : "rightUpperLeg");
		Quaternion quaternion = Quaternion.LookRotation(facing);
		Vector3 position = game.player.position;
		Vector3 vector = clip.TravelAt(time) * rig.scale;
		int num = 16;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			float t = Mathf.Lerp(h.time - 0.1f, h.time + 0.055f, (float)i / ((float)num - 1f));
			Vector3 vector2 = rig.BonePose(clip, t, name, out var w);
			Vector3 vector3 = rig.BonePose(clip, t, name2, out w);
			Vector3 vector4 = clip.TravelAt(t) * rig.scale - vector;
			Vector3 normalized = (vector2 - vector3).normalized;
			array[i] = position + quaternion * (vector2 + vector4 - normalized * 0.48f);
			array2[i] = position + quaternion * (vector2 + vector4 + normalized * 0.3f);
		}
		h.blow.cutDirection = array2[num - 1] - array2[num - 5];
		game.fx.Sweep(array, array2, 0.24f, game.player);
		for (int j = 4; j < num; j += 3)
		{
			game.fx.motes.Add(array2[j], (array2[j] - array2[j - 1]).normalized * 2.2f, 0.32f, 0.026f, Fx.Silver, 3f, 1.5f, 3f);
		}
	}

	public Vector3 HandPoint(bool left)
	{
		rig.BladePose(clip, time, left, out var grip, out var _);
		return game.player.position + Quaternion.LookRotation(facing) * grip;
	}
}
