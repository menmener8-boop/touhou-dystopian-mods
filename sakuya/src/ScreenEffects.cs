// ScreenEffects.cs (Sakuya): Screen shake and ripples.
namespace SakuyaIzayoi;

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

	public static void Play(string what)
	{
		myUtils instance = myUtils.instance;
		switch (what)
		{
		case "focus":
			instance.LockCameraDistance(2.6f);
			instance.EdgeBlack();
			break;
		case "gather":
			instance.LockCameraDistance(2.8f, 0.5f, 0.3f, 0.4f);
			instance.RadialBlur(0.22f, 0.6f);
			instance.ColorSplit(0.35f, 0.6f);
			break;
		case "time stops":
			instance.Ripples(0.6f, 0.25f, 0.35f);
			instance.ColorSplit(0.6f, 0.5f);
			break;
		}
	}

	public static void StopWaves()
	{
		if (myUtils.instance != null)
		{
			myUtils.instance.Ripples(0f, 0.2f);
		}
	}
}
