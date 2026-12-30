// HeldEnemy.cs (Sakuya): Freezes one enemy and releases it again.
using System.Collections.Generic;
using DG.Tweening;
using Invector.vCharacterController.AI;
using UnityEngine;
using UniVRM10;

namespace SakuyaIzayoi;

[Extra("enemies held in stopped time")]
public class HeldEnemy
{
	private AIUnitMgr unit;

	private Transform transform;

	private Vector3 position;

	private Quaternion rotation;

	private Vector3 velocity;

	private Animator animator;

	private bool animated;

	private Rigidbody body;

	private bool pinnedAfter;

	private bool wasActive;

	private readonly List<Behaviour> switchedOff = new List<Behaviour>();

	private Vrm10Instance cloth;

	private Vrm10Instance.UpdateTypes clothUpdate;

	public bool IsAlive => GameWorld.IsAlive(unit);

	public static HeldEnemy Prepare(AIUnitMgr unit)
	{
		vControlAICombat controlAICombat = unit.controlAICombat;
		return new HeldEnemy
		{
			unit = unit,
			transform = unit.transform,
			position = unit.transform.position,
			rotation = unit.transform.rotation,
			animator = controlAICombat.animator,
			animated = ((bool)controlAICombat.animator && controlAICombat.animator.enabled),
			body = controlAICombat._rigidbody,
			pinnedAfter = ((bool)controlAICombat._rigidbody && controlAICombat._rigidbody.isKinematic),
			velocity = (controlAICombat._rigidbody ? controlAICombat._rigidbody.velocity : Vector3.zero),
			wasActive = ((bool)unit.moveMgr && unit.moveMgr.isActive),
			cloth = unit.GetComponentInChildren<Vrm10Instance>()
		};
	}

	public void Hold()
	{
		if ((bool)cloth)
		{
			clothUpdate = cloth.UpdateType;
			cloth.UpdateType = Vrm10Instance.UpdateTypes.None;
		}
		if ((bool)animator)
		{
			animator.enabled = false;
		}
		if ((bool)body)
		{
			if (!pinnedAfter)
			{
				body.velocity = Vector3.zero;
			}
			body.isKinematic = true;
		}
		SwitchOff(unit.trickMgr);
		SwitchOff(unit.moveMgr);
		SwitchOff(unit.controlAICombat);
		SwitchOff(unit);
		PauseTweens();
	}

	private void SwitchOff(Behaviour behaviour)
	{
		if ((bool)behaviour && behaviour.enabled)
		{
			behaviour.enabled = false;
			switchedOff.Add(behaviour);
		}
	}

	public void PauseTweens()
	{
		if ((bool)transform)
		{
			DOTween.Pause(transform);
		}
	}

	public void KeepInPlace()
	{
		if ((bool)transform)
		{
			WatchBossScene();
			Pin(transform, position, rotation);
		}
	}

	public static void Pin(Transform transform, Vector3 position, Quaternion rotation)
	{
		if ((transform.position - position).sqrMagnitude > 1E-06f || transform.rotation != rotation)
		{
			transform.SetPositionAndRotation(position, rotation);
		}
	}

	private void WatchBossScene()
	{
		bool flag = (bool)body && !body.isKinematic;
		bool active = (bool)unit && (bool)unit.moveMgr && unit.moveMgr.isActive;
		if (FollowSceneOrders(ref pinnedAfter, ref wasActive, flag, active))
		{
			velocity = Vector3.zero;
		}
		if (flag)
		{
			body.velocity = Vector3.zero;
			body.isKinematic = true;
		}
		if ((transform.position - position).sqrMagnitude > 1f)
		{
			position = transform.position;
		}
		if (Quaternion.Angle(transform.rotation, rotation) > 20f)
		{
			rotation = transform.rotation;
		}
	}

	public static bool FollowSceneOrders(ref bool pinnedAfter, ref bool wasActive, bool loosened, bool active)
	{
		bool result = false;
		if (loosened)
		{
			pinnedAfter = false;
			result = true;
		}
		if (active != wasActive)
		{
			wasActive = active;
			pinnedAfter = !active;
			result = true;
		}
		return result;
	}

	public void Release()
	{
		if (!unit)
		{
			return;
		}
		WatchBossScene();
		if ((bool)animator)
		{
			animator.enabled = animated;
		}
		if ((bool)cloth)
		{
			cloth.UpdateType = clothUpdate;
		}
		if ((bool)body)
		{
			body.isKinematic = pinnedAfter;
			if (!pinnedAfter)
			{
				body.velocity = velocity;
			}
		}
		foreach (Behaviour item in switchedOff)
		{
			if ((bool)item)
			{
				item.enabled = true;
			}
		}
		switchedOff.Clear();
		DOTween.Play(transform);
	}
}
