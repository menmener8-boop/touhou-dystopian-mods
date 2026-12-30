// ComboClicks.cs (Remilia): Keeps basic attack clicks from being lost between strings.
using System.Reflection;
using com.mobilin.games;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RemiliaScarlet;

[Extra("clicks of the basic attack")]
internal class ComboClicks
{
	public const float Waits = 1f;

	public const float GoesOnFor = 1f;

	private const float LongestClick = 0.5f;

	private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly FieldInfo queuedKind = typeof(WeaponMgr).GetField("nextReleaseTrickType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo queuedIndex = typeof(WeaponMgr).GetField("nextReleaseTrickIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo buffer = typeof(TrickMgr).GetField("comboBufferTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly mvShooterMeleeInput input;

	private float bufferWas = 0.5f;

	private float pressedAt = -9f;

	private float clickedAt = -9f;

	private int clickedIn = -1;

	private int takenIn = -1;

	private bool waits;

	private bool queued;

	private float startedAt;

	private bool passed = true;

	private int startedLevel = -1;

	private bool patient;

	public bool NextIsComing
	{
		get
		{
			if (!queued)
			{
				return waits;
			}
			return true;
		}
	}

	public ComboClicks(mvShooterMeleeInput input)
	{
		this.input = input;
		input.cc.playerEventMgr.onReleaseTrickInput.AddListener(OnTaken);
		input.cc.playerEventMgr.onTrickStart.AddListener(OnStart);
	}

	private void OnTaken(ReleaseTrickType kind)
	{
		waits = false;
		takenIn = Time.frameCount;
		queued = kind == ReleaseTrickType.Combo && (bool)input.trickMgr.curTrick;
	}

	private void OnStart(myTrick trick)
	{
		queued = (passed = false);
		startedAt = Time.time;
		startedLevel = input.weaponMgr.curComboLevel;
	}

	public void Update(bool inString, bool free)
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (!myInputMgr || myInputMgr.attack == null)
		{
			return;
		}
		float time = Time.time;
		LongerPatience();
		if (input.cc.isInReaction || (!inString && !free) || DoesSomethingElse(myInputMgr))
		{
			waits = (queued = false);
			return;
		}
		TakeWhatWasPassedOver(time);
		if (myInputMgr.attack.WasPressedThisFrame())
		{
			pressedAt = time;
		}
		if ((myInputMgr.attack.WasReleasedThisFrame() && time - pressedAt < 0.5f && takenIn != Time.frameCount) & inString)
		{
			waits = true;
			clickedAt = time;
			clickedIn = Time.frameCount;
		}
		if (queued && !input.trickMgr.curTrick)
		{
			queued = false;
			waits = true;
			clickedAt = time;
			clickedIn = Time.frameCount;
		}
		if (!waits)
		{
			return;
		}
		if (time - clickedAt > 1f)
		{
			waits = false;
		}
		else if (Time.frameCount != clickedIn && !myInputMgr.attack.IsPressed() && !input.lockMeleeInput && !input.IsAiming && !input.holdingMgr.isInHoldingAnim && input.MeleeAttackConditions() && input.cc.playerStateMgr.InterruptCheck("Attack"))
		{
			if (input.weaponMgr.curComboLevel > startedLevel && startedLevel >= 0)
			{
				input.weaponMgr.curComboLevel = startedLevel;
			}
			input.weaponMgr.ReleaseTrick(ReleaseTrickType.Combo);
		}
	}

	private void TakeWhatWasPassedOver(float now)
	{
		if (passed || !input.trickMgr.curTrick || !input.trickMgr.IsInBackSwing())
		{
			return;
		}
		passed = true;
		if (input.trickMgr.lastFadeOutTime < startedAt)
		{
			input.trickMgr.lastFadeOutTime = now;
		}
		if (!(queuedKind == null) && !(queuedIndex == null))
		{
			ReleaseTrickType releaseTrickType = (ReleaseTrickType)queuedKind.GetValue(input.weaponMgr);
			if (releaseTrickType != ReleaseTrickType.None)
			{
				input.weaponMgr.ReleaseTrickImmediately(releaseTrickType, (int)queuedIndex.GetValue(input.weaponMgr));
			}
		}
	}

	public void StringEnds()
	{
		if (!passed && (bool)input.trickMgr.curTrick)
		{
			passed = true;
			input.trickMgr.lastFadeOutTime = Time.time;
		}
	}

	private static bool DoesSomethingElse(MyInputMgr keys)
	{
		if (!Now(keys.dash) && !Now(keys.jump) && !Now(keys.skill) && !Now(keys.specialAttack) && !Now(keys.aim))
		{
			return Now(keys.grappling);
		}
		return true;
	}

	private static bool Now(InputAction key)
	{
		return key?.WasPressedThisFrame() ?? false;
	}

	private void LongerPatience()
	{
		if (!patient && !(buffer == null))
		{
			patient = true;
			float num = (float)buffer.GetValue(input.trickMgr);
			if (num != 1f)
			{
				bufferWas = num;
				buffer.SetValue(input.trickMgr, 1f);
			}
		}
	}

	public void Restore()
	{
		waits = (queued = false);
		if (patient && buffer != null && (bool)input)
		{
			buffer.SetValue(input.trickMgr, bufferWas);
		}
		patient = false;
	}
}
