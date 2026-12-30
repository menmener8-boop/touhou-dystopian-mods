// GameWorld.cs (Sakuya): What moves do to the game: hits, damage and enemy effects.
using System;
using System.Collections.Generic;
using System.Linq;
using com.mobilin.games;
using Invector;
using Invector.vCharacterController;
using UnityEngine;

namespace SakuyaIzayoi;

public class GameWorld : World
{
	private struct StoredBlow
	{
		public Transform target;

		public Vector3 offset;

		public Blow blow;

		public float damage;

		public bool critical;
	}

	private class Bleeding
	{
		public Transform target;

		public int left;

		public float next;

		public float damage;
	}

	private static readonly Func<Collider, bool> isBreakable = IsBreakable;

	private const int MarksPerStop = 22;

	private const int BleedTimes = 8;

	private const float BleedEvery = 0.5f;

	private readonly List<StoredBlow> storedBlows = new List<StoredBlow>();

	private readonly List<Bleeding> bleeds = new List<Bleeding>();

	private int marks;

	private float lastMark;

	private float lastQuietHit;

	private int blowNumber = 7000;

	private string damageTitle;

	private const float Lift = 1.5f;

	private const float Flight = 0.07f;

	private const float Braking = 10f;

	private float pushing;

	private const int LandingsPerEnemy = 24;

	private const int HeavyBlowsShown = 8;

	public Action resumed;

	public float stopLeft;

	private bool pausing;

	private float pauseEnd;

	private int frames;

	private float longestFrame;

	private float began;

	private float storedShare = 0.8f;

	public float slowLeft;

	public Director director;

	public Ghosts ghosts;

	private readonly mvShooterMeleeInput input;

	private readonly Audio audio;

	private readonly int hitMask;

	private readonly int enemyMask;

	private readonly int wallMask;

	private readonly GameObject source;

	private readonly Collider[] nearBuffer = new Collider[48];

	private readonly RaycastHit[] rayBuffer = new RaycastHit[24];

	private int targetFrame = -1;

	private AIUnitMgr target;

	private static readonly Action nothing = () =>
	{
	};

	private Action beginStillWorld = nothing;

	private Action updateStillWorld = nothing;

	private Action holdInPlace = nothing;

	private Action releaseStillWorld = nothing;

	private Func<bool> askHolding = () => false;

	private Action prepareGreyWorld = nothing;

	private Action tintGreyWorld = nothing;

	private Action updateGreyWorld = nothing;

	private Action clearGreyWorld = nothing;

	private Action<float> flashGreyWorld = (float _) =>
	{
	};

	private Func<KeyValuePair<Transform, float>, float> pauseOne = (KeyValuePair<Transform, float> _) => 0f;

	private Action<bool> updatePaused = (bool _) =>
	{
	};

	private Action keepPaused = nothing;

	private Action releasePaused = nothing;

	private Fx.Clock pauseDial;

	private Action<float> beginSlowWorld = (float _) =>
	{
	};

	private Action updateSlowWorld = nothing;

	private Action holdBack = nothing;

	private Action releaseSlowWorld = nothing;

	private Action updateRewind = nothing;

	private Func<bool, bool> regain = (bool _) => false;

	private Action<float> healShare = (float _) =>
	{
	};

	private float lateDelta;

	private static readonly Func<Transform, Vector3?> askCentre = AskCentre;

	private static readonly Func<Vector3, Vector3?> askGround = AskGround;

	public Action<Quaternion> turned;

	private float InSlowedTime
	{
		get
		{
			if (!timeSlowed)
			{
				return 1f;
			}
			return 1f + TalentValue("SakuyaDeflation");
		}
	}

	public float StopTotal { get; private set; } = 1f;

	public float SlowTotal { get; private set; } = 1f;

	private bool isHolding => askHolding();

	public override object TargetKey
	{
		get
		{
			AIUnitMgr aIUnitMgr = CurrentTarget();
			if (!aIUnitMgr)
			{
				return null;
			}
			return aIUnitMgr.transform;
		}
	}

	private static Transform DamageableRoot(Collider c, out bool thing)
	{
		thing = false;
		vCharacter componentInParent = c.GetComponentInParent<vCharacter>();
		if ((bool)componentInParent)
		{
			if (!componentInParent.isDead)
			{
				return componentInParent.transform;
			}
			return null;
		}
		thing = Guard.Ask("breakable things", isBreakable, c, otherwise: false);
		if (!thing)
		{
			return null;
		}
		return c.transform;
	}

	[Extra("breakable things")]
	private static bool IsBreakable(Collider collider)
	{
		return collider.GetComponent<HitableObject>();
	}

	// ---- Hit everyone in reach ----
	public override int Strike(Vector3 centre, float radius, Blow b, HashSet<object> seen)
	{
		int num = Physics.OverlapSphereNonAlloc(centre, radius, nearBuffer, hitMask, QueryTriggerInteraction.Collide);
		int num2 = 0;
		Collider[] array = new Collider[num];
		Array.Copy(nearBuffer, array, num);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (!collider || collider.transform.IsChildOf(player))
			{
				continue;
			}
			Transform transform = DamageableRoot(collider, out var _);
			if ((bool)transform && seen.Add(transform))
			{
				Vector3 vector = player.position + Vector3.up * Mathf.Clamp(centre.y - player.position.y, 0.6f, 1.6f);
				Vector3 center = collider.bounds.center;
				Vector3 vector2 = ((collider is MeshCollider { convex: false }) ? center : collider.ClosestPoint(vector));
				if ((vector2 - vector).sqrMagnitude < 0.01f)
				{
					vector2 = Vector3.Lerp(vector, center, 0.5f);
				}
				vector2 = Vector3.Lerp(vector2, new Vector3(center.x, vector2.y, center.z), 0.25f);
				vector2.y += UnityEngine.Random.Range(-0.15f, 0.15f);
				ApplyBlow(transform, vector2, b);
				num2++;
			}
		}
		return num2;
	}

	public override bool Sweep(Vector3 from, Vector3 to, float radius, HashSet<object> except, out object t, out Vector3 at, out bool wall)
	{
		t = null;
		at = to;
		wall = false;
		int num = Physics.OverlapSphereNonAlloc(from, radius, nearBuffer, hitMask, QueryTriggerInteraction.Collide);
		bool thing;
		for (int i = 0; i < num; i++)
		{
			if (!nearBuffer[i].transform.IsChildOf(player))
			{
				Transform transform = DamageableRoot(nearBuffer[i], out thing);
				if ((bool)transform && (except == null || !except.Contains(transform)))
				{
					t = transform;
					at = from;
					return true;
				}
			}
		}
		Vector3 direction = to - from;
		float magnitude = direction.magnitude;
		if (magnitude < 0.0001f)
		{
			return false;
		}
		direction /= magnitude;
		num = Physics.SphereCastNonAlloc(from, radius, direction, rayBuffer, magnitude, hitMask, QueryTriggerInteraction.Collide);
		float num2 = magnitude + 1f;
		for (int j = 0; j < num; j++)
		{
			if (!(rayBuffer[j].distance >= num2) && (bool)rayBuffer[j].collider && !rayBuffer[j].collider.transform.IsChildOf(player))
			{
				Transform transform2 = DamageableRoot(rayBuffer[j].collider, out thing);
				if ((bool)transform2 && (except == null || !except.Contains(transform2)))
				{
					num2 = rayBuffer[j].distance;
					t = transform2;
					at = ((rayBuffer[j].distance <= 0f) ? from : rayBuffer[j].point);
				}
			}
		}
		if (Physics.Raycast(from, direction, out var hitInfo, Mathf.Min(num2, magnitude), wallMask, QueryTriggerInteraction.Ignore))
		{
			t = null;
			at = hitInfo.point;
			wall = true;
			return true;
		}
		return t != null;
	}

	public override void ApplyBlow(object key, Vector3 at, Blow blow)
	{
		Transform transform = key as Transform;
		if (!transform)
		{
			return;
		}
		Vector3 cut = ((blow.cutDirection.sqrMagnitude > 0.001f) ? blow.cutDirection.normalized : player.right);
		if (timeStopped)
		{
			Store(transform, at, blow, cut);
			return;
		}
		if (pausing)
		{
			EndPause();
		}
		if (timeSlowed && !blow.unpaid)
		{
			blow = blow.Copy();
			blow.unpaid = true;
		}
		DealDamage(transform, at, blow, blow.damage * blow.multiplier * InSlowedTime, late: false);
		ShowBlow(at, blow, cut);
		if (blow.bleed)
		{
			LetBleed(transform);
		}
	}

	public override float HealthOf(object key)
	{
		AIUnitMgr aIUnitMgr = ((key is Transform transform && (bool)transform) ? transform.GetComponentInParent<AIUnitMgr>() : null);
		if (!IsAlive(aIUnitMgr))
		{
			return 0f;
		}
		return aIUnitMgr.controlAICombat.currentHealth;
	}

	public override float Deal(object key, Vector3 at, Blow blow)
	{
		Transform transform = key as Transform;
		if (!transform)
		{
			return 0f;
		}
		float num = HealthOf(key);
		vDamage vDamage2 = Weigh(transform, at, blow, blow.damage * blow.multiplier * InSlowedTime, out var _);
		float damageValue = vDamage2.damageValue;
		Land(vDamage2, blow, late: false);
		ShowBlow(at, blow, (blow.cutDirection.sqrMagnitude > 0.001f) ? blow.cutDirection.normalized : player.right);
		float num2 = HealthOf(key);
		if (!(num2 > 0f))
		{
			return damageValue;
		}
		return Mathf.Max(0f, num - num2);
	}

	public override void DealExactly(object key, Vector3 at, Blow blow, float amount)
	{
		Transform transform = key as Transform;
		if ((bool)transform && !(amount <= 0f))
		{
			vDamage vDamage2 = Compose(transform, at, blow, 1f);
			vDamage2.damageValue = amount;
			Land(vDamage2, blow, late: true);
			ShowBlow(at, blow, (blow.cutDirection.sqrMagnitude > 0.001f) ? blow.cutDirection.normalized : player.right);
		}
	}

	public override void FindAll(Vector3 near, float within, List<object> into)
	{
		int num = Physics.OverlapSphereNonAlloc(near, within, nearBuffer, enemyMask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			AIUnitMgr componentInParent = nearBuffer[i].GetComponentInParent<AIUnitMgr>();
			if (IsAlive(componentInParent) && !into.Contains(componentInParent.transform))
			{
				into.Add(componentInParent.transform);
			}
		}
	}

	private void LetBleed(Transform target)
	{
		float num = TalentValue("SakuyaLudoBile");
		if (num > 0f && (bool)target.GetComponent<AIUnitMgr>())
		{
			bleeds.RemoveAll((Bleeding b) => b.target == target);
			bleeds.Add(new Bleeding
			{
				target = target,
				left = 8,
				next = Time.time + 0.5f,
				damage = num
			});
		}
	}

	private void Store(Transform target, Vector3 at, Blow blow, Vector3 cut)
	{
		vDamage vDamage2 = Weigh(target, at, blow, blow.damage * blow.multiplier, out var critical);
		Blow blow2 = blow.Copy();
		blow2.unpaid = true;
		storedBlows.Add(new StoredBlow
		{
			target = target,
			offset = at - target.position,
			blow = blow2,
			damage = vDamage2.damageValue * storedShare,
			critical = critical
		});
		if (++marks <= 22)
		{
			Quaternion quaternion = Quaternion.AngleAxis(UnityEngine.Random.Range(-25f, 25f), fx.cameraRotation * Vector3.forward);
			fx.Cut(at + UnityEngine.Random.insideUnitSphere * 0.14f, quaternion * cut, blow.quiet ? 0.7f : 1.5f, 0.045f, 0f, blow.color, 3f);
		}
		if (Time.time - lastMark > 0.05f)
		{
			lastMark = Time.time;
			PlaySound("hit", blow.quiet ? 0.3f : 0.5f);
		}
	}

	private void ShowBlow(Vector3 at, Blow blow, Vector3 cut)
	{
		if (blow.blunt)
		{
			fx.Thud(at, (at - player.position - Vector3.up * 0.6f).normalized, 0.75f + 0.25f * blow.effectSize);
			PlaySound("hit");
			return;
		}
		fx.Impact(at, cut, blow.quiet ? 0.35f : blow.effectSize, blow.color);
		if (!blow.quiet)
		{
			PlaySound("hit");
		}
		else if (Time.time - lastQuietHit > 0.05f)
		{
			lastQuietHit = Time.time;
			PlaySound("hit", 0.6f);
		}
	}

	private void UpdateBleeding()
	{
		for (int num = bleeds.Count - 1; num >= 0; num--)
		{
			Bleeding bleeding = bleeds[num];
			if (!bleeding.target || !bleeding.target.gameObject.activeInHierarchy || bleeding.left <= 0)
			{
				bleeds.RemoveAt(num);
			}
			else if (!timeStopped && !(Time.time < bleeding.next))
			{
				bleeding.next = Time.time + 0.5f;
				bleeding.left--;
				Vector3 vector = CentreOf(bleeding.target) + UnityEngine.Random.insideUnitSphere * 0.2f;
				Blow blow = new Blow
				{
					id = "bleed",
					kind = Trick.Grap,
					stagger = -1f,
					energy = 0f
				};
				DealDamage(bleeding.target, vector, blow, bleeding.damage, late: true);
				for (int i = 0; i < 6; i++)
				{
					fx.sparks.Add(vector, UnityEngine.Random.onUnitSphere * 1.6f + Vector3.up, 0.5f, 0.022f, Fx.Red, 3f, 8f, 1f);
				}
			}
		}
	}

	// ---- Hands the damage to the game ----
	private void DealDamage(Transform target, Vector3 at, Blow blow, float multiplier, bool late)
	{
		if ((bool)target && multiplier > 0f)
		{
			Land(Weigh(target, at, blow, multiplier, out var _), blow, late);
		}
	}

	// ---- Works out what a stored blow is worth ----
	private vDamage Weigh(Transform target, Vector3 at, Blow blow, float multiplier, out bool critical)
	{
		vDamage vDamage2 = Compose(target, at, blow, multiplier);
		vDamage2.damageValue *= UnityEngine.Random.Range(0.8f, 1.2f);
		critical = Guard.Ask("critical hits", IsCritical, vDamage2, otherwise: false);
		if (critical)
		{
			vDamage2.damageValue *= 2f;
		}
		return vDamage2;
	}

	private vDamage Compose(Transform target, Vector3 at, Blow blow, float multiplier)
	{
		DamageMultiplier damageMultiplier = new DamageMultiplier
		{
			damageMultiplier = multiplier,
			staggerMultiplier = blow.stagger,
			energyMultiplier = blow.energy,
			hitStuck = blow.hitStop,
			stuckSpeed = blow.hitStopSpeed,
			rangeStuck = (blow.kind == Trick.Servant),
			damageType = "None"
		};
		vDamage damage = input.cc.playerAttributeMgr.GetDamage(ToGameType(blow.kind), damageMultiplier);
		damage.sender = player;
		damage.receiver = target;
		damage.hitPosition = at;
		return damage;
	}

	private void Land(vDamage damage, Blow blow, bool late)
	{
		if ((blow.energy <= 0f || blow.unpaid) | late)
		{
			damage.energyValue = 0f;
		}
		if (late)
		{
			damage.hitStuck = 0f;
		}
		damageTitle = "Sakuya " + blow.id;
		Guard.Run("damage details", SetDetails, damage);
		pushing = blow.push;
		Guard.Run("knock-back", AimKnockBack, damage);
		float num = (blow.unpaid ? Guard.Ask("energy from hits", EnergyNow, about: true, -1f) : (-1f));
		if (!Guard.Ask("breakable things", Break, damage, otherwise: false))
		{
			damage.receiver.gameObject.ApplyDamage(damage);
		}
		if (num >= 0f)
		{
			Guard.Run("energy from hits", TakeBackEnergy, num);
		}
	}

	[Extra("damage details")]
	private void SetDetails(vDamage damage)
	{
		source.transform.position = damage.hitPosition;
		damage.sourceObject = source;
		damage.title = damageTitle;
		damage.hitDirection = (damage.hitPosition - player.position).normalized;
		damage.instanceId = blowNumber++;
	}

	[Extra("breakable things")]
	private bool Break(vDamage damage)
	{
		HitableObject component = damage.receiver.GetComponent<HitableObject>();
		if (!component)
		{
			return false;
		}
		component.OnHit(damage, damage.hitPosition, player);
		return true;
	}

	public static Vector3 SpeedFor(float metres)
	{
		return new Vector3(0f, 1.5f, 10f * (Mathf.Sqrt(0.0049f + 2f * metres / 10f) - 0.07f));
	}

	[Extra("knock-back")]
	private void AimKnockBack(vDamage damage)
	{
		Rigidbody rigidbody = ((pushing > 0f && (bool)damage.receiver.GetComponent<AIUnitMgr>()) ? damage.receiver.GetComponent<Rigidbody>() : null);
		if ((bool)rigidbody)
		{
			Vector3 vector = SpeedFor(pushing);
			damage.knockBackForce = (Horizontal(damage.receiver.position - player.position).normalized * vector.z + Vector3.up * vector.y) * rigidbody.mass;
		}
	}

	[Extra("critical hits")]
	private bool IsCritical(vDamage damage)
	{
		damage.isCrit = input.cc.effectMgr.IsCrit(damage);
		return damage.isCrit;
	}

	[Extra("critical hits")]
	private static void MarkCritical(vDamage damage)
	{
		damage.isCrit = true;
	}

	private static ReleaseTrickType ToGameType(Trick trick)
	{
		return trick switch
		{
			Trick.Holding => ReleaseTrickType.Holding, 
			Trick.Dash => ReleaseTrickType.Dash, 
			Trick.Air => ReleaseTrickType.Air, 
			Trick.Skill => ReleaseTrickType.Skill, 
			Trick.Special => ReleaseTrickType.Special, 
			Trick.Servant => ReleaseTrickType.Servant, 
			Trick.Grap => ReleaseTrickType.Grap, 
			_ => ReleaseTrickType.Combo, 
		};
	}

	public override void PauseEnemies(float seconds)
	{
		if (!timeStopped)
		{
			pausing = true;
			pauseEnd = Time.time + seconds;
			Guard.Run("enemies held in stopped time", beginStillWorld);
			Guard.Run("grey world", tintGreyWorld);
		}
	}

	private void EndPause()
	{
		pausing = false;
		if (!timeStopped)
		{
			Release();
		}
	}

	private void Release()
	{
		Guard.Undo("enemies held in stopped time", releaseStillWorld);
	}

	// ---- Time stop begins ----
	public override void StopTime(float seconds, float share, bool free)
	{
		pausing = false;
		timeStopped = true;
		storedShare = share;
		flowsFreely = free && !Guard.IsResting("every button at once in true stopped time");
		float num = (StopTotal = seconds);
		stopLeft = num;
		storedBlows.Clear();
		marks = 0;
		frames = 0;
		longestFrame = 0f;
		began = Time.unscaledTime;
		Guard.Run("enemies held in stopped time", beginStillWorld);
		Guard.Run("grey world", flashGreyWorld, 1f);
		Protect(fully: true, seconds + 0.3f, "SakuyaWorld");
		ScreenEffect("time stops");
	}

	// ---- Time stop ends ----
	public void EndStop()
	{
		if (timeStopped)
		{
			timeStopped = (flowsFreely = false);
			stopLeft = 0f;
			Release();
			StopScreenWaves();
			fx.EndHeld();
			Guard.Run("grey world", flashGreyWorld, 0.6f);
			director?.TheWorldResume();
			resumed?.Invoke();
			Protect(fully: true, 0.5f, "SakuyaWorld");
			ModBehaviour.Log("time stood still for " + frames + " frames, " + ((float)frames / Mathf.Max(0.01f, Time.unscaledTime - began)).ToString("0") + " fps, longest frame " + (longestFrame * 1000f).ToString("0") + " ms, " + storedBlows.Count + " blows kept");
			LandStoredBlows();
			HealAfterStop();
		}
	}

	// ---- Slowed time begins ----
	public override void SlowTime(float seconds, float speed, Haste hers)
	{
		if (Guard.IsResting("slowed time"))
		{
			StopTime(seconds, 0.5f, free: false);
			return;
		}
		EndPause();
		timeSlowed = true;
		worldSpeed = speed;
		haste = hers;
		float num = (SlowTotal = seconds);
		slowLeft = num;
		Guard.Run("slowed time", beginSlowWorld, speed);
		Guard.Run("grey world", flashGreyWorld, 0.35f);
		ScreenEffect("time stops");
	}

	// ---- Slowed time ends ----
	public void EndSlow()
	{
		if (timeSlowed)
		{
			timeSlowed = false;
			worldSpeed = 1f;
			haste = Haste.None;
			slowLeft = 0f;
			Guard.Undo("slowed time", releaseSlowWorld);
			StopScreenWaves();
			Guard.Run("grey world", flashGreyWorld, 0.35f);
			director?.TheWorldResume();
			resumed?.Invoke();
			HealAfterStop();
			ModBehaviour.Log("time runs as usual again");
		}
	}

	// ---- Damage held during stopped time lands ----
	private void LandStoredBlows()
	{
		float num = 1f + TalentValue("SakuyaDeflation");
		List<StoredBlow> list = (from storedBlow in storedBlows
			group storedBlow by storedBlow.target).SelectMany((IGrouping<Transform, StoredBlow> g) => PutTogether(g.ToList())).ToList();
		float num2 = ((list.Count > 0) ? Mathf.Min(0.075f, 0.8f / (float)list.Count) : 0f);
		int num3 = Mathf.Max(1, list.Count / 8);
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			StoredBlow blow = list[num4];
			bool last = num4 == list.Count - 1;
			bool shown = last || num4 % num3 == 0;
			blow.damage *= num;
			director?.Schedule(0.12f + (float)num4 * num2, () =>
			{
				LandStoredBlow(blow, shown, last);
			});
		}
		storedBlows.Clear();
	}

	private static IEnumerable<StoredBlow> PutTogether(List<StoredBlow> small)
	{
		int count = Mathf.Min(24, small.Count);
		for (int i = 0; i < count; i++)
		{
			int num = i * small.Count / count;
			int num2 = (i + 1) * small.Count / count;
			StoredBlow storedBlow = small[num];
			storedBlow.damage = 0f;
			for (int j = num; j < num2; j++)
			{
				storedBlow.damage += small[j].damage;
				storedBlow.critical |= small[j].critical;
				bool bleed = storedBlow.blow.bleed || small[j].blow.bleed;
				if (!small[j].blow.quiet)
				{
					storedBlow.blow = small[j].blow;
				}
				storedBlow.blow.bleed = bleed;
			}
			yield return storedBlow;
		}
	}

	private void LandStoredBlow(StoredBlow stored, bool shown, bool last)
	{
		if ((bool)stored.target && stored.target.gameObject.activeInHierarchy)
		{
			Vector3 vector = stored.target.position + stored.offset;
			Vector3 cutDirection = stored.blow.cutDirection;
			vDamage vDamage2 = Compose(stored.target, vector, stored.blow, Mathf.Max(0.01f, stored.blow.damage));
			vDamage2.damageValue = stored.damage;
			if (stored.critical)
			{
				Guard.Run("critical hits", MarkCritical, vDamage2);
			}
			Land(vDamage2, stored.blow, late: true);
			if (stored.blow.bleed)
			{
				LetBleed(stored.target);
			}
			if (shown)
			{
				fx.Impact(vector, (cutDirection.sqrMagnitude > 0.001f) ? cutDirection : player.right, 1.15f, Fx.Red);
				PlaySound("hit");
			}
			if (last)
			{
				Quaternion facing = Quaternion.LookRotation(Horizontal(stored.target.position - player.position));
				fx.Cross(CentreOf(stored.target), facing, 2.1f, Fx.Red, 3);
				PlaySound("cleave", 0.6f);
				ShakeScreen(1f);
			}
		}
	}

	public GameWorld(mvShooterMeleeInput input, Audio audio)
	{
		this.input = input;
		this.audio = audio;
		player = input.transform;
		enemyMask = LayerMask.GetMask("Enemy");
		hitMask = LayerMask.GetMask("Enemy", "Interaction");
		wallMask = LayerMask.GetMask(GameNames.WallLayers);
		source = new GameObject("sakuya strike");
		UnityEngine.Object.DontDestroyOnLoad(source);
		Guard.Run("enemies held in stopped time", MakeStillWorld);
		Guard.Run("slowed time", MakeSlowWorld);
		Guard.Run("grey world", MakeGreyWorld);
		Guard.Run("pausing a parried enemy", MakePausedEnemies);
		Guard.Run("healing", MakeRewind);
	}

	public void Dispose()
	{
		Reset();
		knives?.Clear();
		ghosts?.Dispose();
		ghosts = null;
		UnityEngine.Object.Destroy(source);
	}

	[Extra("enemies held in stopped time")]
	private void MakeStillWorld()
	{
		Action begin = nothing;
		Action pauseNew = nothing;
		Action release = nothing;
		Guard.Run("boss countdowns in stopped time", MakeClocks);
		StillWorld still = new StillWorld(player, source.scene, enemyMask, begin, pauseNew, release);
		beginStillWorld = still.Begin;
		updateStillWorld = still.Update;
		holdInPlace = still.HoldInPlace;
		releaseStillWorld = still.Release;
		askHolding = () => still.IsHolding;
		[Extra("boss countdowns in stopped time")]
		void MakeClocks()
		{
			BossClocks bossClocks = new BossClocks();
			begin = bossClocks.Begin;
			pauseNew = bossClocks.PauseNew;
			release = bossClocks.Release;
		}
	}

	[Extra("slowed time")]
	private void MakeSlowWorld()
	{
		SlowWorld slowWorld = new SlowWorld(player, source.scene, enemyMask);
		beginSlowWorld = slowWorld.Begin;
		updateSlowWorld = slowWorld.Update;
		holdBack = slowWorld.HoldBack;
		releaseSlowWorld = slowWorld.Release;
	}

	[Extra("grey world")]
	private void MakeGreyWorld()
	{
		GreyWorld grey = new GreyWorld();
		prepareGreyWorld = grey.Prepare;
		tintGreyWorld = grey.Tint;
		flashGreyWorld = grey.Flash;
		clearGreyWorld = grey.Clear;
		updateGreyWorld = () =>
		{
			grey.Update(lateDelta, timeStopped ? 1f : (pausing ? 0.45f : (timeSlowed ? 0.55f : 0f)));
		};
	}

	[Extra("pausing a parried enemy")]
	private void MakePausedEnemies()
	{
		PausedEnemies paused = new PausedEnemies();
		pauseOne = (KeyValuePair<Transform, float> who) => paused.Pause(who.Key, who.Value, OnPauseOver);
		updatePaused = paused.Update;
		keepPaused = paused.KeepInPlace;
		releasePaused = paused.ReleaseAll;
	}

	[Extra("healing")]
	private void MakeRewind()
	{
		Rewind rewind = new Rewind(this, input.cc);
		updateRewind = rewind.Update;
		regain = (bool _) => rewind.Regain();
		healShare = rewind.HealShare;
	}

	public void PrepareGreyWorld()
	{
		Guard.Run("grey world", prepareGreyWorld);
	}

	public void PauseOne(Transform enemy, float seconds)
	{
		seconds = Guard.Ask("pausing a parried enemy", pauseOne, new KeyValuePair<Transform, float>(enemy, seconds), 0f);
		if (!(seconds <= 0f))
		{
			Vector3 pos = GroundBelow(CentreOf(enemy)) + Vector3.up * 0.06f;
			if (pauseDial != null)
			{
				pauseDial.dead = true;
			}
			pauseDial = fx.Dial(pos, Fx.Floor, 1.9f, 0f, Fx.Gold, full: true);
			pauseDial.fadeIn = 0.12f;
			pauseDial.strength = 1.5f;
			pauseDial.speed = 0f;
			pauseDial.hour = 300f;
			pauseDial.minute = 0f;
			Vector3 vector = CentreOf(enemy);
			fx.Ring(vector, fx.cameraRotation, 2.2f, 0.5f, 0.3f, Fx.Gold, 2.4f);
			fx.Glint(vector, 1.3f, Fx.Silver, 4f, 0.25f);
			for (int i = 0; i < 18; i++)
			{
				fx.motes.Add(vector + UnityEngine.Random.insideUnitSphere * 1.1f, Vector3.zero, seconds, 0.024f, Fx.Gold, 3f, 0f, 0f);
			}
			PlaySound("halt");
			PlaySound("tick", 0.8f, 0.8f);
		}
	}

	private void OnPauseOver()
	{
		if (pauseDial != null)
		{
			pauseDial.life = pauseDial.age + 0.35f;
			pauseDial.speed = 14f;
			fx.Shatter(pauseDial.pos + Vector3.up, 14, 0.6f, 2.6f, Fx.Gold);
			pauseDial = null;
			PlaySound("tock", 0.8f);
		}
	}

	public void LetGoOfPaused()
	{
		if (!isHolding)
		{
			Guard.Undo("pausing a parried enemy", releasePaused);
		}
	}

	public override void RegainHealth()
	{
		if (Guard.Ask("healing", regain, about: true, otherwise: false))
		{
			Fx.Clock clock = fx.Dial(player.position, fx.cameraRotation, 0.34f, 0.45f, Fx.Silver, full: false);
			clock.follow = player;
			clock.offset = Vector3.up * 1.15f - fx.cameraRotation * Vector3.forward * 0.3f;
			clock.speed = -16f;
			clock.strength = 1.5f;
			for (int i = 0; i < 5; i++)
			{
				Vector3 vector = UnityEngine.Random.onUnitSphere * 0.8f;
				fx.motes.Add(player.position + Vector3.up * 1.1f + vector, -vector * 2.4f, 0.32f, 0.026f, Fx.Silver, 4f, 0f, 0f);
			}
		}
	}

	private void HealAfterStop()
	{
		float num = TalentValue("SakuyaUnwoundHour");
		if (!(num <= 0f) && Guard.Run("healing", healShare, num))
		{
			Fx.Clock clock = fx.Dial(player.position, Fx.Floor, 1.5f, 1.1f, Fx.Gold, full: true);
			clock.follow = player;
			clock.offset = Vector3.up * 0.06f;
			clock.strength = 1.9f;
			clock.speed = -5f;
			clock.tick = (Fx.Clock clock2) =>
			{
				clock2.minute = (0f - clock2.age) * 720f;
				clock2.hour = (0f - clock2.age) * 60f;
			};
			for (int num2 = 0; num2 < 26; num2++)
			{
				float f = (float)num2 / 26f * MathF.PI * 2f;
				Vector3 vector = new Vector3(Mathf.Cos(f) * 1.3f, UnityEngine.Random.Range(0f, 0.5f), Mathf.Sin(f) * 1.3f);
				fx.motes.Add(player.position + vector, new Vector3(0f - vector.x, 1.8f, 0f - vector.z), 0.75f, 0.03f, Fx.Gold, 4f, 0f, 0f);
			}
		}
	}

	internal static bool IsAlive(AIUnitMgr unit)
	{
		if ((bool)unit && unit.gameObject.activeInHierarchy && (bool)unit.controlAICombat && !unit.controlAICombat.isDead)
		{
			return unit.isInited;
		}
		return false;
	}

	private AIUnitMgr CurrentTarget()
	{
		if (targetFrame != Time.frameCount)
		{
			targetFrame = Time.frameCount;
			Transform transform = Guard.Ask("lock-on", ChosenTarget, 18f, null);
			target = (transform ? transform.GetComponentInParent<AIUnitMgr>() : NearestEnemy(player.position + player.forward * 3f, 7f, player.position, null));
		}
		return target;
	}

	[Extra("lock-on")]
	private Transform ChosenTarget(float within)
	{
		mvTargetManager instance = mvTargetManager.Instance;
		if ((bool)instance && (bool)instance.CurrentTarget && IsAlive(instance.CurrentTarget.unitMgr))
		{
			return instance.CurrentTarget.unitMgr.transform;
		}
		Transform attackTarget = input.cc.playerStateMgr.GetAttackTarget();
		AIUnitMgr aIUnitMgr = (attackTarget ? attackTarget.GetComponentInParent<AIUnitMgr>() : null);
		if (!IsAlive(aIUnitMgr) || !((aIUnitMgr.transform.position - player.position).magnitude < within))
		{
			return null;
		}
		return aIUnitMgr.transform;
	}

	private AIUnitMgr NearestEnemy(Vector3 centre, float radius, Vector3 to, object except)
	{
		AIUnitMgr result = null;
		float num = float.MaxValue;
		int num2 = Physics.OverlapSphereNonAlloc(centre, radius, nearBuffer, enemyMask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num2; i++)
		{
			AIUnitMgr componentInParent = nearBuffer[i].GetComponentInParent<AIUnitMgr>();
			if (IsAlive(componentInParent) && componentInParent.transform != except)
			{
				float magnitude = (componentInParent.transform.position - to).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					result = componentInParent;
				}
			}
		}
		return result;
	}

	private static float Radius(AIUnitMgr unit)
	{
		CapsuleCollider capsuleCollider = unit.controlAICombat._capsuleCollider;
		if (!capsuleCollider)
		{
			return 0.5f;
		}
		return Mathf.Clamp(capsuleCollider.radius * Mathf.Abs(unit.transform.lossyScale.x), 0.25f, 4f);
	}

	public override bool FindTarget(out Vector3 centre, out float radius, out Vector3 feet)
	{
		AIUnitMgr aIUnitMgr = CurrentTarget();
		centre = (feet = Vector3.zero);
		radius = 0f;
		if (!aIUnitMgr)
		{
			return false;
		}
		centre = CentreOf(aIUnitMgr.transform);
		feet = new Vector3(centre.x, aIUnitMgr.transform.position.y, centre.z);
		radius = Radius(aIUnitMgr);
		return true;
	}

	public override bool CentreOf(object key, out Vector3 centre)
	{
		Transform transform = key as Transform;
		bool flag = (bool)transform && transform.gameObject.activeInHierarchy;
		centre = (flag ? CentreOf(transform) : Vector3.zero);
		return flag;
	}

	public override Transform PlaceForKnife(object target, Vector3 from, out Vector3 at)
	{
		at = Vector3.zero;
		Transform transform = target as Transform;
		if (!transform)
		{
			return null;
		}
		Vector3 vector = CentreOf(transform);
		Vector3 position = new Vector3(from.x, vector.y + 0.12f, from.z);
		at = new Vector3(vector.x, position.y, vector.z);
		Collider componentInChildren = transform.GetComponentInChildren<Collider>();
		if ((bool)componentInChildren && componentInChildren.enabled && !(componentInChildren is MeshCollider))
		{
			at = Vector3.Lerp(at, componentInChildren.ClosestPoint(position), 0.5f);
		}
		Animator componentInChildren2 = transform.GetComponentInChildren<Animator>();
		Transform transform2 = null;
		if ((bool)componentInChildren2 && componentInChildren2.isHuman)
		{
			transform2 = Nearest(at, componentInChildren2.GetBoneTransform(HumanBodyBones.Hips), componentInChildren2.GetBoneTransform(HumanBodyBones.Spine), componentInChildren2.GetBoneTransform(HumanBodyBones.Chest), componentInChildren2.GetBoneTransform(HumanBodyBones.UpperChest));
		}
		SkinnedMeshRenderer skinnedMeshRenderer = (transform2 ? null : transform.GetComponentInChildren<SkinnedMeshRenderer>());
		Transform transform3;
		if (!transform2)
		{
			if (!skinnedMeshRenderer || skinnedMeshRenderer.bones.Length == 0)
			{
				return transform;
			}
			transform3 = Nearest(at, skinnedMeshRenderer.bones);
			if ((object)transform3 == null)
			{
				return transform;
			}
		}
		else
		{
			transform3 = transform2;
		}
		return transform3;
	}

	private static Transform Nearest(Vector3 to, params Transform[] places)
	{
		Transform transform = null;
		foreach (Transform transform2 in places)
		{
			if ((bool)transform2 && (!transform || (transform2.position - to).sqrMagnitude < (transform.position - to).sqrMagnitude))
			{
				transform = transform2;
			}
		}
		return transform;
	}

	public override float RoomTowards(Vector3 from, Vector3 direction, float wanted)
	{
		if (!Physics.Raycast(from, direction, out var hitInfo, wanted + 0.2f, wallMask, QueryTriggerInteraction.Ignore))
		{
			return wanted;
		}
		return Mathf.Max(1f, hitInfo.distance - 0.2f);
	}

	public override object FindAnother(object except, Vector3 near, float within)
	{
		AIUnitMgr aIUnitMgr = NearestEnemy(near, within, near, except);
		if (!aIUnitMgr)
		{
			return null;
		}
		return aIUnitMgr.transform;
	}

	private static Vector3 CentreOf(Transform body)
	{
		Vector3? vector = Guard.Ask("game measurements", askCentre, body, null);
		if (vector.HasValue)
		{
			return vector.Value;
		}
		Collider componentInChildren = body.GetComponentInChildren<Collider>();
		if (!componentInChildren)
		{
			return body.position + Vector3.up;
		}
		return componentInChildren.bounds.center;
	}

	public override Vector3 GroundBelow(Vector3 point)
	{
		Vector3? vector = Guard.Ask("game measurements", askGround, point, null);
		if (vector.HasValue)
		{
			return vector.Value;
		}
		if (!Physics.Raycast(point, Vector3.down, out var hitInfo, 50f, wallMask, QueryTriggerInteraction.Ignore))
		{
			return point;
		}
		return hitInfo.point;
	}

	[Extra("game measurements")]
	private static Vector3? AskCentre(Transform body)
	{
		return myUtils.instance.GetColliderCenter(body);
	}

	[Extra("game measurements")]
	private static Vector3? AskGround(Vector3 point)
	{
		return myUtils.instance.GetGroundPos(point);
	}

	public override void PlaySound(string name, float volume = 1f, float pitch = 1f)
	{
		audio.Play(name, player.position + Vector3.up, volume, pitch);
	}

	public override void ShakeScreen(float power)
	{
		Guard.Run("screen effects", ScreenEffects.Shake, power);
	}

	public override void ScreenEffect(string what)
	{
		Guard.Run("screen effects", ScreenEffects.Play, what);
	}

	public void StopScreenWaves()
	{
		Guard.Run("screen effects", ScreenEffects.StopWaves);
	}

	public override void Hide(bool hidden)
	{
		if (hidden)
		{
			Guard.Run("vanishing", Vanish);
		}
		else
		{
			Guard.Undo("vanishing", Reappear);
		}
	}

	[Extra("vanishing")]
	private void Vanish()
	{
		input.cc.showHideMgr.Hide(doRefresh: true);
	}

	[Extra("vanishing")]
	private void Reappear()
	{
		input.cc.showHideMgr.Show();
	}

	public override void Teleport(Vector3 position, Quaternion rotation)
	{
		turned?.Invoke(rotation);
		player.position = position;
		player.rotation = rotation;
		Rigidbody rigidbody = input.cc._rigidbody;
		if ((bool)rigidbody)
		{
			rigidbody.position = position;
			rigidbody.rotation = rotation;
			if (!rigidbody.isKinematic)
			{
				rigidbody.velocity = Vector3.zero;
			}
		}
	}

	public override Vector3 FreeSpotNear(Vector3 feet, Vector3 direction, float distance)
	{
		Vector3 vector = feet + Vector3.up * 1.1f;
		float[] array = new float[8] { 0f, 35f, -35f, 75f, -75f, 120f, -120f, 180f };
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector2 = Quaternion.AngleAxis(array[i], Vector3.up) * direction;
			if (!Physics.SphereCast(vector, 0.25f, vector2, out var _, distance, wallMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(vector + vector2 * distance, Vector3.down, out var hitInfo2, 4f, wallMask, QueryTriggerInteraction.Ignore) && Guard.Ask("arena edges", IsInsideArena, hitInfo2.point, otherwise: true))
			{
				return hitInfo2.point + Vector3.up * 0.03f;
			}
		}
		return player.position;
	}

	[Extra("arena edges")]
	private static bool IsInsideArena(Vector3 point)
	{
		ChallengePoint curChallengePoint = GlobalVar.curChallengePoint;
		if ((bool)curChallengePoint && GlobalVar.isInBattle)
		{
			return curChallengePoint.IsInsideAirWall(point);
		}
		return true;
	}

	public void Protect(bool fully, float seconds, string source)
	{
		Guard.Run("armour during moves", () =>
		{
			GiveArmour(fully, seconds, source);
		});
	}

	[Extra("armour during moves")]
	private void GiveArmour(bool fully, float seconds, string source)
	{
		input.cc.playerAttributeMgr.UpdateSuperArmor(fully ? SuperArmorType.Immune : SuperArmorType.KnockBack, seconds, source);
	}

	public override float TalentValue(string name)
	{
		return Guard.Ask("talents", AskTalent, name, 0f);
	}

	[Extra("talents")]
	private float AskTalent(string name)
	{
		TalentMgr talentMgr = input.cc.talentMgr;
		if (!talentMgr || !talentMgr.IsTalentActive(name))
		{
			return 0f;
		}
		return talentMgr.GetTalentValue(name);
	}

	public override void AfterImage(float seconds, float every)
	{
		ghosts?.StartTrail(seconds, every);
	}

	public void LeaveSilver()
	{
		ghosts?.LeaveSilver();
	}

	public override void GiveEnergy(float energy)
	{
		if (!timeStopped && !timeSlowed)
		{
			Guard.Run("energy from hits", AddEnergy, energy);
		}
	}

	[Extra("energy from hits")]
	private void AddEnergy(float energy)
	{
		input.cc.playerAttributeMgr.UpdateEnergy(energy);
	}

	[Extra("energy from hits")]
	private float EnergyNow(bool _)
	{
		return input.cc.playerAttributeMgr.energy;
	}

	[Extra("energy from hits")]
	private void TakeBackEnergy(float before)
	{
		float num = input.cc.playerAttributeMgr.energy - before;
		if (num > 0f)
		{
			input.cc.playerAttributeMgr.UpdateEnergy(0f - num, failEffect: false);
		}
	}

	public void Tick(float dt)
	{
		if (timeStopped)
		{
			frames++;
			longestFrame = Mathf.Max(longestFrame, Time.unscaledDeltaTime);
			stopLeft -= dt;
			if (stopLeft <= 0f || input.cc.isDead)
			{
				EndStop();
			}
		}
		if (timeSlowed)
		{
			slowLeft -= dt;
			if (slowLeft <= 0f || input.cc.isDead)
			{
				EndSlow();
			}
		}
		if (pausing && Time.time >= pauseEnd)
		{
			EndPause();
		}
		Guard.Run("enemies held in stopped time", updateStillWorld);
		if (timeSlowed)
		{
			Guard.Run("slowed time", updateSlowWorld);
		}
		Guard.Run("pausing a parried enemy", updatePaused, isHolding);
		Guard.Run("healing", updateRewind);
		UpdateBleeding();
	}

	public void LateTick(float dt)
	{
		if (timeSlowed)
		{
			Guard.Run("slowed time", holdBack);
		}
		Guard.Run("pausing a parried enemy", keepPaused);
		Guard.Run("enemies held in stopped time", holdInPlace);
		lateDelta = dt;
		Guard.Run("grey world", updateGreyWorld);
	}

	public void Reset()
	{
		if (timeStopped)
		{
			timeStopped = (flowsFreely = false);
		}
		if (timeSlowed)
		{
			timeSlowed = false;
			haste = Haste.None;
			worldSpeed = 1f;
			Guard.Undo("slowed time", releaseSlowWorld);
		}
		pausing = false;
		stopLeft = (slowLeft = 0f);
		storedBlows.Clear();
		bleeds.Clear();
		Release();
		LetGoOfPaused();
		fx.EndHeld();
		Guard.Undo("grey world", clearGreyWorld);
	}

	private Vector3 Horizontal(Vector3 v)
	{
		v.y = 0f;
		if (!(v.sqrMagnitude > 0.01f))
		{
			return player.forward;
		}
		return v;
	}
}
