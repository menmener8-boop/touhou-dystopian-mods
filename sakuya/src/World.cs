// World.cs (Sakuya): The list of things a move may ask of the game (GameWorld does them).
using System.Collections.Generic;
using UnityEngine;

namespace SakuyaIzayoi;

public abstract class World
{
	public Transform player;

	public Fx fx;

	public Rig rig;

	public Knives knives;

	public bool timeStopped;

	public bool flowsFreely;

	public bool timeSlowed;

	public float worldSpeed = 1f;

	public Haste haste = Haste.None;

	public abstract object TargetKey { get; }

	public abstract bool FindTarget(out Vector3 centre, out float radius, out Vector3 feet);

	public abstract bool CentreOf(object target, out Vector3 centre);

	public abstract int Strike(Vector3 centre, float radius, Blow blow, HashSet<object> seen);

	public abstract bool Sweep(Vector3 from, Vector3 to, float radius, HashSet<object> except, out object target, out Vector3 at, out bool wall);

	public abstract void ApplyBlow(object target, Vector3 at, Blow blow);

	public abstract object FindAnother(object except, Vector3 near, float within);

	public abstract Vector3 GroundBelow(Vector3 point);

	public abstract void PlaySound(string name, float volume = 1f, float pitch = 1f);

	public abstract void ShakeScreen(float power);

	public abstract void ScreenEffect(string what);

	public abstract void Hide(bool hidden);

	public abstract void Teleport(Vector3 position, Quaternion rotation);

	public abstract float TalentValue(string name);

	public abstract void PauseEnemies(float seconds);

	public abstract void StopTime(float seconds, float share, bool free);

	public virtual void SlowTime(float seconds, float speed, Haste hers)
	{
	}

	public virtual float Deal(object target, Vector3 at, Blow blow)
	{
		ApplyBlow(target, at, blow);
		return blow.damage * blow.multiplier;
	}

	public virtual void DealExactly(object target, Vector3 at, Blow blow, float amount)
	{
		ApplyBlow(target, at, blow);
	}

	public virtual void FindAll(Vector3 near, float within, List<object> into)
	{
		if (TargetKey != null)
		{
			into.Add(TargetKey);
		}
	}

	public virtual float HealthOf(object target)
	{
		return 1f;
	}

	public abstract void AfterImage(float seconds, float every);

	public abstract void GiveEnergy(float energy);

	public virtual void RegainHealth()
	{
	}

	public virtual Transform PlaceForKnife(object target, Vector3 from, out Vector3 at)
	{
		CentreOf(target, out at);
		at += Horizontally(from - at) * 0.15f;
		return target as Transform;
	}

	protected static Vector3 Horizontally(Vector3 v)
	{
		v.y = 0f;
		return v.normalized;
	}

	public virtual float RoomTowards(Vector3 from, Vector3 direction, float wanted)
	{
		return wanted;
	}

	public virtual Vector3 FreeSpotNear(Vector3 feet, Vector3 direction, float distance)
	{
		return GroundBelow(feet + direction * distance + Vector3.up);
	}
}
