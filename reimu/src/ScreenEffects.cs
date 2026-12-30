// ScreenEffects.cs (Reimu): Screen shake and ripples.
using UnityEngine;

namespace ReimuHakurei;

[Extra("screen effects")]
internal static class ScreenEffects
{
	public static void Shake(float power)
	{
		if (!GlobalVar.ignoreCameraShake)
		{
			myUtils instance = myUtils.instance;
			CameraShakeType cst;
			if (power < 0.5f)
			{
				cst = CameraShakeType.S;
			}
			else
			{
				cst = ((power < 0.95f) ? CameraShakeType.M : CameraShakeType.L);
			}
			instance.ShakeCamera(cst);
		}
		myUtils.instance.ControllerShake(power, power, 0.12f);
	}

	public static void StepBack(Vector2 far)
	{
		myUtils.instance.LockCameraDistance(far.x, far.y, 0.6f, 0.9f);
		myUtils.instance.EdgeBlack();
	}

	public static void Play(string what)
	{
		myUtils instance = myUtils.instance;
		if (what == null)
		{
			return;
		}
		switch (what.Length)
		{
		case 5:
			switch (what[0])
			{
			case 'f':
				if (what == "focus")
				{
					instance.LockCameraDistance(2.6f);
					instance.EdgeBlack();
				}
				break;
			case 'b':
				if (what == "burst")
				{
					instance.RadialBlur(0.16f, 0.3f);
				}
				break;
			}
			break;
		case 6:
			if (what == "gather")
			{
				instance.LockCameraDistance(3.4f, 0.8f, 0.3f, 0.4f);
				instance.EdgeBlack();
			}
			break;
		case 7:
			if (what == "look up")
			{
				instance.LockCameraDistance(11.5f, 3.6f, 0.6f, 0.8f);
				instance.EdgeBlack();
			}
			break;
		case 10:
			if (what == "great hold")
			{
				instance.LockCameraDistance(15f, 4.4f, 0.8f, 0.8f);
			}
			break;
		case 11:
			if (what == "great throw")
			{
				instance.LockCameraDistance(13.5f, 1.5f, 0.3f, 0.8f);
			}
			break;
		case 4:
			if (what == "push")
			{
				instance.RadialBlur(0.18f, 0.35f);
				instance.ColorSplit(0.3f, 0.35f);
			}
			break;
		case 3:
			if (what == "sun")
			{
				instance.RadialBlur(0.34f, 0.7f);
				instance.ColorSplit(0.6f, 0.6f);
			}
			break;
		case 8:
		case 9:
			break;
		}
	}
}
