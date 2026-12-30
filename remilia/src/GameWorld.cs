// GameWorld.cs (Remilia): What moves do to the game: hits, damage and enemy effects.
using System;
using System.Collections.Generic;
using System.Reflection;
using com.mobilin.games;
using DG.Tweening;
using Invector;
using Invector.vCamera;
using Invector.vCharacterController;
using Michsky.UI.Beam;
using UnityEngine;
using UnityEngine.Events;

namespace RemiliaScarlet;

public class GameWorld : World
{
	private class Mark
	{
		public Transform target;

		public float share;

		public float until;

		public Action remove;
	}

	private class Held
	{
		public AIUnitMgr unit;

		public Transform transform;

		public Animator animator;

		public bool animated;

		public Rigidbody body;

		public bool pinned;

		public readonly List<Behaviour> switchedOff = new List<Behaviour>();

		public float middle;

		public float until;

		public float yaw;
	}

	private class Shoved
	{
		public AIUnitMgr unit;

		public Rigidbody body;

		public Vector3 from;

		public Vector3 last;

		public float metres;

		public float until;
	}

	private const float SeesAsFarAs = 60f;

	private static readonly Func<bool, bool> askLocked = AskLocked;

	private static readonly Func<float, Vector2> askTurned = AskTurned;

	private const float ViewIsHeldAtMost = 9f;

	private bool viewIsHeld;

	private static FieldInfo turnOfTheirs;

	private static readonly Func<Collider, bool> isBreakable = IsBreakable;

	private int blowNumber = 7000;

	private string damageTitle;

	private float stunFor;

	private static readonly Func<object, bool> isImmune = IsImmune;

	private static readonly Func<object, bool> isArmoured = IsArmoured;

	private static readonly Blow wound = new Blow
	{
		id = "wound",
		kind = Trick.Combo,
		stagger = -1f,
		energy = 0f,
		unpaid = true,
		silent = true
	};

	private readonly List<Mark> marked = new List<Mark>();

	private static readonly Func<bool, float> askBarrageBonus = AskBarrageBonus;

	public Blow landing;

	private Blow shoving;

	private static readonly Action<vDamage> markCritical = MarkCritical;

	private static readonly Func<vDamage, bool> wasDeflected = WasDeflected;

	private const float HeldAtMost = 7f;

	private const float TooBroad = 1.25f;

	private readonly List<Held> held = new List<Held>();

	private const float Lift = 1.5f;

	private const float Flight = 0.07f;

	private const float Braking = 10f;

	private readonly List<Shoved> shoved = new List<Shoved>();

	private const float SlackInMetres = 0.25f;

	private const float LongestStep = 1.5f;

	private const int LinesInTheLog = 60;

	private int shovesLogged;

	public Director director;

	public Ghosts ghosts;

	public CutOuts cutOuts;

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

	private AIUnitMgr insisted;

	private float insistedUntil;

	private static readonly float[] turnsRoundTheBack = new float[7] { 0f, 25f, -25f, 50f, -50f, 80f, -80f };

	private static readonly Func<Vector3, bool> isInsideArena = IsInsideArena;

	private static readonly Func<Transform, Vector3?> askCentre = AskCentre;

	private static readonly Func<Vector3, Vector3?> askGround = AskGround;

	public Action<string> speaks;

	public readonly OwnCamera camera;

	public Action<string, float> showFace;

	private static readonly Func<bool, float> askStage = AskStage;

	public override bool LockedOn => Guard.Ask("lock-on", askLocked, about: true, otherwise: false);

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

	public float Energy => Guard.Ask("energy from hits", EnergyNow, about: true, 0f);

	public override float StageRadius => Mathf.Clamp(Guard.Ask("game measurements", askStage, about: true, 15f), 10f, 24f);

	public override float FullHealth => Guard.Ask("healing", AskFullHealth, about: true, 100f);

	[Extra("lock-on")]
	private static bool AskLocked(bool _)
	{
		if ((bool)GlobalVar.cameraLockOnMgr && GlobalVar.cameraLockOnMgr.isPlayerLockOn && (bool)mvTargetManager.Instance && (bool)mvTargetManager.Instance.CurrentTarget)
		{
			return IsAlive(mvTargetManager.Instance.CurrentTarget.unitMgr);
		}
		return false;
	}

	[Extra("aiming from the sky")]
	private static Vector2 AskTurned(float dt)
	{
		mvShooterMeleeInput tp = GlobalVar.tp;
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (!tp || !myInputMgr || myInputMgr.look == null || !tp.tpCamera || tp.tpCamera.currentState == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = myInputMgr.look.ReadValue<Vector2>();
		vector *= (((bool)ControllerManager.instance && ControllerManager.instance.gamepadEnabled) ? (dt * 60f) : 0.05f);
		float camSensitivity = tp.tpCamera.camSensitivity;
		return new Vector2(vector.x * tp.tpCamera.currentState.xMouseSensitivity * (tp.invertCameraInputHorizontal ? (0f - camSensitivity) : camSensitivity), vector.y * tp.tpCamera.currentState.yMouseSensitivity * (tp.invertCameraInputVertical ? camSensitivity : (0f - camSensitivity)));
	}

	public override bool AimPoint(bool toStand, out Vector3 at, out object who)
	{
		who = null;
		Vector3 aimWay = camera.AimWay;
		Vector3 vector = camera.AimFrom + aimWay * 3f;
		bool flag = Physics.Raycast(vector, aimWay, out var hitInfo, 120f, wallMask, QueryTriggerInteraction.Ignore);
		float num = (flag ? hitInfo.distance : 60f);
		at = vector + aimWay * (flag ? Mathf.Max(0f, num - 0.1f) : num);
		int num2 = Physics.SphereCastNonAlloc(vector, 0.35f, aimWay, rayBuffer, num, enemyMask, QueryTriggerInteraction.Collide);
		float num3 = num;
		for (int i = 0; i < num2; i++)
		{
			AIUnitMgr componentInParent = rayBuffer[i].collider.GetComponentInParent<AIUnitMgr>();
			if (IsAlive(componentInParent) && rayBuffer[i].distance < num3)
			{
				num3 = rayBuffer[i].distance;
				who = componentInParent.transform;
			}
		}
		if (who != null)
		{
			at = GroundBelow(((Transform)who).position + Vector3.up * 0.5f);
		}
		else if (toStand || !flag || hitInfo.normal.y > 0.5f)
		{
			at = ((toStand || !flag) ? WhereSheCouldStand(at) : GroundBelow(at + Vector3.up * 0.5f));
		}
		return true;
	}

	public override void HoldTheView(bool on)
	{
		if (on != viewIsHeld)
		{
			viewIsHeld = on;
			Guard.Run("the camera after the sky", HoldLockOn, on);
		}
	}

	[Extra("the camera after the sky")]
	private static void HoldLockOn(bool on)
	{
		CameraLockOnMgr cameraLockOnMgr = GlobalVar.cameraLockOnMgr;
		if ((bool)cameraLockOnMgr)
		{
			if (on)
			{
				cameraLockOnMgr.StopLockOn(9f);
			}
			else
			{
				cameraLockOnMgr.OpenLockOn();
			}
		}
	}

	public override void KeepLookingThere()
	{
		Guard.Run("the camera after the sky", TurnTheirs, camera.AimYaw);
	}

	[Extra("the camera after the sky")]
	private static void TurnTheirs(float yaw)
	{
		if (turnOfTheirs == null)
		{
			turnOfTheirs = typeof(vThirdPersonCamera).GetField("_mouseX", BindingFlags.Instance | BindingFlags.NonPublic);
		}
		if ((bool)GlobalVar.tp && (bool)GlobalVar.tp.tpCamera && turnOfTheirs != null)
		{
			turnOfTheirs.SetValue(GlobalVar.tp.tpCamera, Mathf.DeltaAngle(0f, yaw));
		}
	}

	public override Vector3 PlaceToStand(Vector3 at)
	{
		return WhereSheCouldStand(at);
	}

	private Vector3 WhereSheCouldStand(Vector3 at)
	{
		Vector3 position = player.position;
		for (int i = 0; i < 8; i++)
		{
			if (Physics.Raycast(Vector3.Lerp(at, position, (float)i / 8f) + Vector3.up * 1.2f, Vector3.down, out var hitInfo, 14f, wallMask, QueryTriggerInteraction.Ignore) && hitInfo.normal.y > 0.6f && Guard.Ask("arena edges", isInsideArena, hitInfo.point, otherwise: true))
			{
				return hitInfo.point;
			}
		}
		return position;
	}

	public override float Headroom(Vector3 from)
	{
		if (!Physics.SphereCast(from, 0.3f, Vector3.up, out var hitInfo, 60f, wallMask, QueryTriggerInteraction.Ignore))
		{
			return 99f;
		}
		return hitInfo.distance + (from.y - player.position.y);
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
		if ((bool)transform)
		{
			Vector3 cut = ((blow.cutDirection.sqrMagnitude > 0.001f) ? blow.cutDirection.normalized : player.right);
			DealDamage(transform, at, blow, blow.damage, late: false);
			ShowBlow(at, blow, cut);
		}
	}

	private void ShowBlow(Vector3 at, Blow blow, Vector3 cut)
	{
		if (!blow.silent)
		{
			if (blow.blunt)
			{
				fx.Impact(at, (at - player.position - Vector3.up * 0.6f).normalized, 0.75f + 0.25f * blow.effectSize, blow.color);
				PlaySound("hit");
			}
			else
			{
				fx.Impact(at, cut, blow.quiet ? 0.35f : blow.effectSize, blow.color);
				PlaySound("hit", blow.quiet ? 0.45f : 1f, UnityEngine.Random.Range(0.95f, 1.06f));
			}
		}
	}

	public override bool CanBeHurt(object target)
	{
		return !Guard.Ask("armour of enemies", isImmune, target, otherwise: false);
	}

	public override void Stun(object target, float seconds)
	{
		if (IsAlive(UnitOf(target)))
		{
			stunFor = seconds;
			Guard.Run("stunning", HoldThem, UnitOf(target));
		}
	}

	[Extra("stunning")]
	private void HoldThem(AIUnitMgr unit)
	{
		if (unit.CanFreeze() && unit.controlAICombat.freezeEndTime < Time.time + stunFor)
		{
			unit.controlAICombat.Freeze(stunFor);
		}
	}

	public override bool CanBePushed(object target)
	{
		return !Guard.Ask("armour of enemies", isArmoured, target, otherwise: false);
	}

	[Extra("armour of enemies")]
	private static bool IsImmune(object target)
	{
		AIUnitMgr aIUnitMgr = UnitOf(target);
		if ((bool)aIUnitMgr)
		{
			return aIUnitMgr.GetSuperArmorType() == SuperArmorType.Immune;
		}
		return false;
	}

	[Extra("armour of enemies")]
	private static bool IsArmoured(object target)
	{
		AIUnitMgr aIUnitMgr = UnitOf(target);
		if ((bool)aIUnitMgr)
		{
			return aIUnitMgr.GetSuperArmorType() != SuperArmorType.None;
		}
		return false;
	}

	public override void Bleed(object target, float damage)
	{
		Transform transform = target as Transform;
		if ((bool)transform && (bool)UnitOf(target))
		{
			Land(Weigh(transform, CentreOf(transform) + UnityEngine.Random.insideUnitSphere * 0.2f, wound, damage, out var _), wound, late: true);
		}
	}

	public override void WearShield(object target, float damage)
	{
		Transform transform = target as Transform;
		if ((bool)transform && (bool)UnitOf(target))
		{
			Guard.Run("wearing down shields", SpendShield, Weigh(transform, CentreOf(transform), wound, damage, out var _));
		}
	}

	[Extra("wearing down shields")]
	private static void SpendShield(vDamage blow)
	{
		blow.receiver.GetComponent<AIUnitMgr>().SpendSuperArmor(blow);
	}

	public override void MakeVulnerable(object target, float share, float seconds)
	{
		Transform body = target as Transform;
		if (!body)
		{
			return;
		}
		Mark mark = marked.Find((Mark m) => m.target == body);
		if (mark == null)
		{
			mark = new Mark
			{
				target = body
			};
			if (!Guard.Run("weakness of her prey", Listen, mark))
			{
				return;
			}
			marked.Add(mark);
		}
		mark.share = share;
		mark.until = Time.time + seconds;
	}

	[Extra("weakness of her prey")]
	private static void Listen(Mark mark)
	{
		AIUnitMgr component = mark.target.GetComponent<AIUnitMgr>();
		if (!component)
		{
			return;
		}
		UnityAction<vDamage> raise = (vDamage damage) =>
		{
			if (Time.time < mark.until)
			{
				damage.damageValue *= 1f + mark.share;
			}
		};
		UnityEvent<vDamage> blows = component.controlAICombat.onStartReceiveDamage;
		blows.AddListener(raise);
		mark.remove = () =>
		{
			blows.RemoveListener(raise);
		};
	}

	private void ForgetMarks()
	{
		for (int num = marked.Count - 1; num >= 0; num--)
		{
			if (!marked[num].target || Time.time >= marked[num].until)
			{
				Forget(num);
			}
		}
	}

	private void ClearMarks()
	{
		for (int num = marked.Count - 1; num >= 0; num--)
		{
			Forget(num);
		}
	}

	private void Forget(int i)
	{
		Action remove = marked[i].remove;
		marked.RemoveAt(i);
		if (remove != null)
		{
			Guard.Undo("weakness of her prey", remove);
		}
	}

	// ---- Hands the damage to the game ----
	private void DealDamage(Transform target, Vector3 at, Blow blow, float multiplier, bool late)
	{
		if ((bool)target && !(multiplier <= 0f))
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
		if (!critical && director != null && director.AlwaysCritical(target, blow))
		{
			critical = true;
			Guard.Run("critical hits", markCritical, vDamage2);
		}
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
		if (blow.critical > 0f)
		{
			Guard.Run("critical hits", FindWeakSpot, new KeyValuePair<vDamage, float>(damage, blow.critical));
		}
		if (director != null && blow != wound)
		{
			damage.damageValue *= director.DamageRate(target, blow);
		}
		if (blow.barrage)
		{
			damage.damageValue *= Guard.Ask("barrage bonuses on charged barrages", askBarrageBonus, blow.ultimate, 1f);
		}
		return damage;
	}

	[Extra("barrage bonuses on charged barrages")]
	private static float AskBarrageBonus(bool ultimate)
	{
		float dmgRate = GlobalVar.globalEffect.GetDmgRate(ReleaseTrickType.Holding);
		float num = GlobalVar.tp.cc.effectMgr.GetEffectFloatValue("ServantDmgRate") + (ultimate ? GlobalVar.tp.cc.effectMgr.GetEffectFloatValue("CustomDmgRate") : 0f);
		if (!(dmgRate > 0.01f))
		{
			return 1f;
		}
		return 1f + num / dmgRate;
	}

	private void Land(vDamage damage, Blow blow, bool late)
	{
		if ((blow.energy <= 0f || blow.unpaid) | late)
		{
			damage.energyValue = 0f;
		}
		else if (blow.kind == Trick.Servant)
		{
			damage.energyValue = blow.energy;
		}
		if (late)
		{
			damage.hitStuck = 0f;
		}
		damageTitle = "Remilia " + (blow.id ?? blow.kind.ToString());
		landing = blow;
		Guard.Run("damage details", SetDetails, damage);
		shoving = ((blow.shove != null) ? blow : null);
		Guard.Run("knock-back", AimKnockBack, damage);
		float num = (blow.unpaid ? Guard.Ask("energy from hits", EnergyNow, about: true, -1f) : (-1f));
		if (!Guard.Ask("breakable things", Break, damage, otherwise: false))
		{
			FrameCost.InTheGame.Start();
			damage.receiver.gameObject.ApplyDamage(damage);
			FrameCost.InTheGame.Stop();
			if (!Guard.Ask("damage details", wasDeflected, damage, otherwise: false) && CanBeHurt(damage.receiver))
			{
				hurt?.Invoke(damage.receiver, late || blow.kind == Trick.Servant);
			}
		}
		landing = null;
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

	[Extra("knock-back")]
	private void AimKnockBack(vDamage damage)
	{
		AIUnitMgr aIUnitMgr = ((shoving != null) ? UnitOf(damage.receiver) : null);
		Rigidbody rigidbody = (aIUnitMgr ? aIUnitMgr.GetComponent<Rigidbody>() : null);
		if ((bool)rigidbody)
		{
			float num = shoving.shove(damage.receiver);
			Vector3 vector = WayOff(shoving, damage.receiver);
			if (num < 0f)
			{
				Vector3 vector2 = damage.receiver.position - player.position;
				vector2.y = 0f;
				num = Mathf.Min(0f - num, vector2.magnitude - 1.1f - Radius(aIUnitMgr));
				vector = -vector;
			}
			if (!(num <= 0.05f))
			{
				Vector3 vector3 = SpeedFor(num);
				damage.knockBackForce = (vector * vector3.z + Vector3.up * vector3.y) * rigidbody.mass;
				Watch(aIUnitMgr, rigidbody, num);
			}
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

	[Extra("critical hits")]
	private static void FindWeakSpot(KeyValuePair<vDamage, float> blow)
	{
		blow.Key.critRate = Mathf.Clamp01(blow.Key.critRate + blow.Value);
	}

	[Extra("damage details")]
	private static bool WasDeflected(vDamage damage)
	{
		return damage.isInvalid;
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

	public override bool Seize(object target)
	{
		AIUnitMgr unit = UnitOf(target);
		if (!IsAlive(unit) || held.Exists((Held h) => h.unit == unit))
		{
			return false;
		}
		return Guard.Ask("holding enemies", Take, unit, otherwise: false);
	}

	[Extra("holding enemies")]
	private bool Take(AIUnitMgr unit)
	{
		if (unit.isElite || Radius(unit) > 1.25f)
		{
			return false;
		}
		Held held = new Held
		{
			unit = unit,
			transform = unit.transform,
			animator = unit.controlAICombat.animator,
			body = unit.controlAICombat._rigidbody,
			middle = Mathf.Clamp(CentreOf(unit.transform).y - unit.transform.position.y, 0.3f, 2.5f),
			until = Time.time + 7f,
			yaw = unit.transform.eulerAngles.y
		};
		this.held.Add(held);
		DOTween.Kill(held.transform);
		held.animated = (bool)held.animator && held.animator.enabled;
		if (held.animated)
		{
			unit.PlayAnim("KnockBack");
			held.animator.Update(0.14f);
			held.animator.enabled = false;
		}
		if ((bool)held.body)
		{
			held.pinned = held.body.isKinematic;
			if (!held.pinned)
			{
				held.body.velocity = Vector3.zero;
			}
			held.body.isKinematic = true;
		}
		SwitchOff(held, unit.trickMgr);
		SwitchOff(held, unit.moveMgr);
		SwitchOff(held, unit.controlAICombat);
		SwitchOff(held, unit);
		return true;
	}

	private static void SwitchOff(Held h, Behaviour behaviour)
	{
		if ((bool)behaviour && behaviour.enabled)
		{
			behaviour.enabled = false;
			h.switchedOff.Add(behaviour);
		}
	}

	public override void Carry(object target, Vector3 centre, float lean)
	{
		Held held = this.held.Find((Held o) => o.transform == target);
		if (held != null && (bool)held.transform)
		{
			Vector3 vector = -player.forward;
			held.yaw = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			Quaternion quaternion = Quaternion.AngleAxis(0f - lean, player.right) * Quaternion.Euler(0f, held.yaw, 0f);
			held.transform.SetPositionAndRotation(centre - quaternion * Vector3.up * held.middle, quaternion);
		}
	}

	public override void LetGo(object target, Vector3 velocity)
	{
		int num = held.FindIndex((Held o) => o.transform == target);
		if (num >= 0)
		{
			PutDown(num, velocity);
		}
	}

	private void PutDown(int i, Vector3 velocity)
	{
		Held h = held[i];
		held.RemoveAt(i);
		Guard.Undo("holding enemies", () =>
		{
			GiveBack(h, velocity);
		});
	}

	[Extra("holding enemies")]
	private void GiveBack(Held h, Vector3 velocity)
	{
		if (!h.unit)
		{
			return;
		}
		Vector3 vector = h.transform.position + h.transform.up * h.middle;
		Vector3 vector2 = GroundBelow(vector + Vector3.up * 0.4f);
		if (!Guard.Ask("arena edges", isInsideArena, vector2, otherwise: true))
		{
			vector2 = GroundBelow(player.position + player.forward * 1.2f + Vector3.up);
			vector = vector2 + Vector3.up * h.middle;
		}
		Vector3 position = vector - Vector3.up * h.middle;
		position.y = Mathf.Max(position.y, vector2.y + 0.04f);
		h.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, h.yaw, 0f));
		if ((bool)h.animator)
		{
			h.animator.enabled = h.animated;
		}
		if ((bool)h.body)
		{
			h.body.isKinematic = h.pinned;
			if (!h.pinned)
			{
				h.body.velocity = velocity;
			}
		}
		foreach (Behaviour item in h.switchedOff)
		{
			if ((bool)item)
			{
				item.enabled = true;
			}
		}
	}

	private void UpdateHeld()
	{
		for (int num = held.Count - 1; num >= 0; num--)
		{
			if (!IsAlive(held[num].unit) || Time.time > held[num].until)
			{
				PutDown(num, Vector3.zero);
			}
		}
	}

	private void LetEverybodyGo()
	{
		for (int num = held.Count - 1; num >= 0; num--)
		{
			PutDown(num, Vector3.zero);
		}
	}

	public static Vector3 SpeedFor(float metres)
	{
		float z = 10f * (Mathf.Sqrt(0.0049f + 2f * metres / 10f) - 0.07f);
		return new Vector3(0f, 1.5f, z);
	}

	private Vector3 WayOff(Blow blow, Transform who)
	{
		if (!blow.outwards)
		{
			return player.forward;
		}
		Vector3[] array = new Vector3[2]
		{
			blow.epicentre ?? player.position,
			player.position
		};
		foreach (Vector3 vector in array)
		{
			Vector3 vector2 = who.position - vector;
			vector2.y = 0f;
			if (vector2.magnitude > 0.6f)
			{
				return vector2.normalized;
			}
		}
		return player.forward;
	}

	private void Watch(AIUnitMgr unit, Rigidbody body, float metres)
	{
		shoved.RemoveAll((Shoved s) => s.unit == unit);
		shoved.Add(new Shoved
		{
			unit = unit,
			body = body,
			from = unit.transform.position,
			last = unit.transform.position,
			metres = metres,
			until = Time.time + 0.6f + 0.22f * metres
		});
	}

	private void UpdateShoved()
	{
		for (int num = this.shoved.Count - 1; num >= 0; num--)
		{
			Shoved shoved = this.shoved[num];
			if (!shoved.unit || !shoved.body)
			{
				this.shoved.RemoveAt(num);
			}
			else
			{
				Vector3 position = shoved.unit.transform.position;
				Vector3 vector = position - shoved.last;
				vector.y = 0f;
				shoved.last = position;
				if (vector.magnitude > 1.5f)
				{
					this.shoved.RemoveAt(num);
				}
				else
				{
					Vector3 vector2 = position - shoved.from;
					vector2.y = 0f;
					bool flag = vector2.magnitude > shoved.metres + 0.25f;
					if (flag || !(Time.time < shoved.until))
					{
						this.shoved.RemoveAt(num);
						if (flag)
						{
							Guard.Run("knock-back", Halt, shoved);
						}
						if (shovesLogged++ < 60)
						{
							ModBehaviour.Log("shoved " + shoved.unit.name + " (weight " + shoved.body.mass.ToString("F0") + ") " + vector2.magnitude.ToString("F1") + " of " + shoved.metres.ToString("F1") + " m");
						}
					}
				}
			}
		}
	}

	[Extra("knock-back")]
	private static void Halt(Shoved s)
	{
		vCharacter controlAICombat = s.unit.controlAICombat;
		if ((object)controlAICombat != null)
		{
			controlAICombat.knockBackHorVelocity = Vector3.zero;
		}
		Vector3 velocity = s.body.velocity;
		s.body.velocity = new Vector3(0f, velocity.y, 0f);
	}

	public GameWorld(mvShooterMeleeInput input, Audio audio)
	{
		this.input = input;
		this.audio = audio;
		player = input.transform;
		enemyMask = LayerMask.GetMask("Enemy");
		hitMask = LayerMask.GetMask("Enemy", "Interaction");
		wallMask = LayerMask.GetMask(GameNames.WallLayers);
		camera = new OwnCamera(player, wallMask);
		source = new GameObject("remilia strike");
		UnityEngine.Object.DontDestroyOnLoad(source);
	}

	public void Dispose()
	{
		Reset();
		ghosts?.Dispose();
		ghosts = null;
		cutOuts?.Dispose();
		cutOuts = null;
		UnityEngine.Object.Destroy(source);
	}

	public override void Insist(object key, float seconds)
	{
		insisted = UnitOf(key);
		insistedUntil = Time.time + seconds;
		targetFrame = -1;
	}

	private AIUnitMgr CurrentTarget()
	{
		if (Time.time < insistedUntil && IsAlive(insisted))
		{
			return insisted;
		}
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

	private static bool IsAlive(AIUnitMgr unit)
	{
		if ((bool)unit && unit.gameObject.activeInHierarchy && (bool)unit.controlAICombat && !unit.controlAICombat.isDead)
		{
			return unit.isInited;
		}
		return false;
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
		bool flag = (bool)transform && transform.gameObject.activeInHierarchy && (!transform.TryGetComponent<AIUnitMgr>(out var component) || !component.controlAICombat || !component.controlAICombat.isDead);
		centre = (flag ? CentreOf(transform) : Vector3.zero);
		return flag;
	}

	public override float RoomTowards(Vector3 from, Vector3 direction, float wanted)
	{
		if (!Physics.Raycast(from, direction, out var hitInfo, wanted + 0.2f, wallMask, QueryTriggerInteraction.Ignore))
		{
			return wanted;
		}
		return Mathf.Max(1f, hitInfo.distance - 0.2f);
	}

	public override bool SpotBehind(object key, float distance, out Vector3 spot)
	{
		spot = Vector3.zero;
		Transform transform = key as Transform;
		if (!transform)
		{
			return false;
		}
		Vector3 vector = -transform.forward;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.01f)
		{
			vector = transform.position - player.position;
			vector.y = 0f;
		}
		Vector3 vector2 = CentreOf(transform);
		Vector3 vector3 = new Vector3(vector2.x, transform.position.y + 1.1f, vector2.z);
		vector = vector.normalized;
		float[] array = turnsRoundTheBack;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector4 = Quaternion.AngleAxis(array[i], Vector3.up) * vector;
			if (!Physics.SphereCast(vector3, 0.25f, vector4, out var _, distance, wallMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(vector3 + vector4 * distance, Vector3.down, out var hitInfo2, 3f, wallMask, QueryTriggerInteraction.Ignore) && Guard.Ask("arena edges", isInsideArena, hitInfo2.point, otherwise: true))
			{
				spot = hitInfo2.point + Vector3.up * 0.03f;
				return true;
			}
		}
		return false;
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

	public override void Teleport(Vector3 to, Vector3 facing)
	{
		Quaternion rotation = Quaternion.LookRotation(facing);
		player.SetPositionAndRotation(to, rotation);
		Rigidbody rigidbody = input.cc._rigidbody;
		if ((bool)rigidbody)
		{
			rigidbody.position = to;
			rigidbody.rotation = rotation;
			if (!rigidbody.isKinematic)
			{
				rigidbody.velocity = Vector3.zero;
			}
		}
	}

	public override float RadiusOf(object key)
	{
		AIUnitMgr aIUnitMgr = UnitOf(key);
		if (!aIUnitMgr || !aIUnitMgr.controlAICombat)
		{
			return 0.5f;
		}
		return Radius(aIUnitMgr);
	}

	private static AIUnitMgr UnitOf(object key)
	{
		Transform transform = key as Transform;
		if (!transform)
		{
			return null;
		}
		return transform.GetComponent<AIUnitMgr>();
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
		if (name.StartsWith("voice_"))
		{
			speaks?.Invoke(name);
		}
		else
		{
			audio.Play(name, player.position + Vector3.up, volume, pitch);
		}
	}

	public override void ShakeScreen(float power)
	{
		Guard.Run("screen effects", ScreenEffects.Shake, power);
		if (power >= 1.6f)
		{
			Guard.Run("screen effects", ScreenEffects.Burst, Mathf.Min(2.2f, power * 0.6f));
		}
	}

	public override void ScreenEffect(string what)
	{
		Guard.Run("screen effects", ScreenEffects.Burst, 1f);
	}

	public override void StepBack(float distance, float seconds, float raise = 0f)
	{
		camera.StepBack(distance, seconds, raise);
	}

	public override void Rise(float metres)
	{
		camera.rise = metres;
	}

	public override void BeginAim(Vector3 her, Vector3 first)
	{
		camera.BeginAim(her, first);
	}

	public override void LookOverHer(Vector3 her, float much, bool turns)
	{
		Vector2 turned = (turns ? Guard.Ask("aiming from the sky", askTurned, Time.deltaTime, Vector2.zero) : Vector2.zero);
		camera.LookOver(her, much, turned);
	}

	public override void Face(string what, float weight)
	{
		showFace?.Invoke(what, weight);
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

	public override void LeaveImage()
	{
		ghosts?.Stamp();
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

	public override bool SpendEnergy(float energy)
	{
		if (Energy >= energy)
		{
			return Guard.Run("energy from hits", TakeEnergy, energy);
		}
		return false;
	}

	[Extra("energy from hits")]
	private void TakeEnergy(float energy)
	{
		input.cc.playerAttributeMgr.UpdateEnergy(0f - energy, failEffect: false);
	}

	public override void GainEnergy(object from, float strings)
	{
		if ((bool)UnitOf(from))
		{
			Guard.Run("energy from hits", PayEnergy, strings);
		}
	}

	[Extra("energy from hits")]
	private void PayEnergy(float strings)
	{
		input.cc.playerAttributeMgr.UpdateEnergy(input.cc.playerAttributeMgr.GetEnergyRecovery() * strings, failEffect: false);
	}

	public override void PlayGameSound(string name)
	{
		Guard.Run("sounds of the game", PlayTheirs, name);
	}

	[Extra("sounds of the game")]
	private void PlayTheirs(string name)
	{
		myUtils.instance.PlaySound(name, player.position);
	}

	[Extra("game measurements")]
	private static float AskStage(bool _)
	{
		if (!GlobalVar.curChallengePoint || !(GlobalVar.curChallengePoint.challengeAreaRadius > 1f))
		{
			return 15f;
		}
		return GlobalVar.curChallengePoint.challengeAreaRadius;
	}

	public void Tick(float dt)
	{
		ForgetMarks();
		UpdateShoved();
		UpdateHeld();
	}

	[Extra("healing")]
	private float AskFullHealth(bool _)
	{
		return Mathf.Max(1f, input.cc.maxHealth);
	}

	public override void Heal(float share, object from)
	{
		bool flag = input.cc.currentHealth < FullHealth;
		if (!(share <= 0f) && !input.cc.isDead && Guard.Run("healing", HealShare, share) && flag)
		{
			Vector3 vector = ((director != null && (bool)rig.bone[0]) ? (rig.bone[0].position + Vector3.up * 0.25f) : (player.position + Vector3.up));
			int num = ((share < 0.008f) ? 2 : 7);
			for (int i = 0; i < num; i++)
			{
				Vector3 vector2 = ((from is Transform transform && (bool)transform) ? (CentreOf(transform) + UnityEngine.Random.insideUnitSphere * 0.3f) : (vector + UnityEngine.Random.onUnitSphere * 1.1f));
				Vector3 vector3 = vector - vector2;
				float num2 = UnityEngine.Random.Range(0.26f, 0.42f);
				fx.motes.Add(vector2, vector3 / num2, num2, UnityEngine.Random.Range(0.018f, 0.034f), (i % 3 == 0) ? Fx.Pale : Fx.Blood, 4.6f, 0f, 0f);
			}
		}
	}

	[Extra("healing")]
	private void HealShare(float share)
	{
		input.cc.playerAttributeMgr.UpdateHealth((float)input.cc.maxHealth * share);
	}

	public void Reset()
	{
		HoldTheView(on: false);
		LetEverybodyGo();
		ClearMarks();
	}
}
