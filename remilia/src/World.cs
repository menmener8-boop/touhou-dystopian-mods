// World.cs (Remilia): The list of things a move may ask of the game (GameWorld does them).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

public abstract class World
{
	public Transform player;

	public Fx fx;

	public Rig rig;

	public Action<object, bool> hurt;

	public abstract object TargetKey { get; }

	public virtual bool LockedOn => false;

	public virtual float FullHealth => 100f;

	public virtual float StageRadius => 15f;

	public abstract bool FindTarget(out Vector3 centre, out float radius, out Vector3 feet);

	public virtual bool AimPoint(bool toStand, out Vector3 at, out object who)
	{
		who = null;
		Vector3 centre;
		float radius;
		return FindTarget(out centre, out radius, out at);
	}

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

	public virtual void StepBack(float distance, float seconds, float raise = 0f)
	{
	}

	public virtual void Rise(float metres)
	{
	}

	public virtual Vector3 PlaceToStand(Vector3 at)
	{
		return GroundBelow(at + Vector3.up);
	}

	public virtual void BeginAim(Vector3 her, Vector3 first)
	{
	}

	public virtual void LookOverHer(Vector3 her, float much, bool turns)
	{
	}

	public abstract float TalentValue(string name);

	public abstract void AfterImage(float seconds, float every);

	public virtual void GhostArm(bool left, float strength, float seconds)
	{
	}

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

	public virtual void MakeVulnerable(object target, float share, float seconds)
	{
	}

	public virtual void Heal(float share, object from)
	{
	}

	public virtual void Bleed(object target, float damage)
	{
	}

	public virtual bool SpendEnergy(float energy)
	{
		return false;
	}

	public virtual float Headroom(Vector3 from)
	{
		return 99f;
	}

	public virtual bool Seize(object target)
	{
		return false;
	}

	public virtual void Carry(object target, Vector3 centre, float lean)
	{
	}

	public virtual void LetGo(object target, Vector3 velocity)
	{
	}

	public virtual bool SpotBehind(object target, float distance, out Vector3 spot)
	{
		spot = Vector3.zero;
		return false;
	}

	public virtual void Face(string what, float weight)
	{
	}

	public virtual void Teleport(Vector3 to, Vector3 facing)
	{
	}

	public virtual void Stun(object target, float seconds)
	{
	}

	public virtual void HoldTheView(bool on)
	{
	}

	public virtual void KeepLookingThere()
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

	public virtual void PlayGameSound(string name)
	{
	}

	public virtual float RoomTowards(Vector3 from, Vector3 direction, float wanted)
	{
		return wanted;
	}
}
