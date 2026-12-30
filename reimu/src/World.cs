// World.cs (Reimu): The list of things a move may ask of the game (GameWorld does them).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

public abstract class World
{
	public Transform player;

	public Fx fx;

	public Rig rig;

	public Amulets amulets;

	public Action<object, bool> hurt;

	public float dealt;

	public float suffered;

	public bool storing;

	public abstract object TargetKey { get; }

	public virtual float BarrageSpeed => 1f;

	public virtual float FullHealth => 100f;

	public virtual float StageRadius => 15f;

	public abstract bool FindTarget(out Vector3 centre, out float radius, out Vector3 feet);

	public abstract bool CentreOf(object target, out Vector3 centre);

	public abstract float RadiusOf(object target);

	public abstract int Strike(Vector3 centre, float radius, Blow blow, HashSet<object> seen);

	public abstract bool Sweep(Vector3 from, Vector3 to, float radius, HashSet<object> except, out object target, out Vector3 at, out bool wall);

	public abstract void ApplyBlow(object target, Vector3 at, Blow blow);

	public abstract object FindAnother(object except, Vector3 near, float within);

	public abstract void FindAll(Vector3 near, float within, List<object> into);

	public abstract Vector3 GroundBelow(Vector3 point);

	public abstract void PlaySound(string name, float volume = 1f, float pitch = 1f);

	public abstract void ShakeScreen(float power);

	public abstract void ScreenEffect(string what);

	public virtual void StepBack(float distance, float seconds)
	{
	}

	public virtual void Smile(float seconds)
	{
	}

	public abstract float TalentValue(string name);

	public abstract void AfterImage(float seconds, float every);

	public virtual bool CanBeHurt(object target)
	{
		return true;
	}

	public virtual bool CanBePushed(object target)
	{
		return true;
	}

	public virtual void WearShield(object target, float damage)
	{
	}

	public virtual void Burn(object target, float damage, float onShields)
	{
	}

	public virtual void MakeVulnerable(object target, float share, float seconds)
	{
	}

	public virtual void Heal(float share, object from)
	{
	}

	public virtual void SharpenIntuition(float worth)
	{
	}

	public virtual void Quicken(float worth)
	{
	}

	public virtual void StopQuickening()
	{
	}

	public virtual bool SpotBehind(object target, float distance, out Vector3 spot)
	{
		spot = Vector3.zero;
		return false;
	}

	public virtual void Teleport(Vector3 to, Vector3 facing)
	{
	}

	public virtual void Insist(object target, float seconds)
	{
	}

	public virtual void LeaveImage()
	{
	}

	public virtual void GainEnergy(object from, float strings)
	{
	}

	public virtual void HoldGreatOrb(bool held)
	{
	}

	public virtual bool BurstGreatOrb(Vector3 ground, float radius)
	{
		return false;
	}

	public virtual void PlayGameSound(string name)
	{
	}

	public virtual Transform GreatOrbBody(out float size)
	{
		size = 1f;
		return null;
	}

	public virtual float RoomTowards(Vector3 from, Vector3 direction, float wanted)
	{
		return wanted;
	}
}
