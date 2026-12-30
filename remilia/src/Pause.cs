// Pause.cs (Remilia): A short slow-down inside a move.
using System;
using UnityEngine;

namespace RemiliaScarlet;

public class Pause
{
	public float from;

	public float to;

	public float seconds;

	public Action<float> during;

	public float PaceAt(float time)
	{
		if (time < from || time >= to)
		{
			return 1f;
		}
		float num = (to - from) / seconds;
		float num2 = Mathf.Min(time - from, to - time) / (to - from);
		return Mathf.Lerp(Mathf.Min(1f, num * 1.9f), num * 0.82f, Mathf.Clamp01(num2 / 0.16f));
	}
}
