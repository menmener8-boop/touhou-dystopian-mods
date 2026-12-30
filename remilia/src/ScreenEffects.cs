// ScreenEffects.cs (Remilia): Screen shake and ripples.
namespace RemiliaScarlet;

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

	public static void Burst(float power)
	{
		myUtils.instance.RadialBlur(0.14f * power, 0.3f);
		myUtils.instance.ColorSplit(0.3f * power, 0.35f);
	}
}
