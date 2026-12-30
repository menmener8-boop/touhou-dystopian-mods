// Clip.cs (Sakuya): One animation in memory.
using UnityEngine;

namespace SakuyaIzayoi;

public class Clip
{
	public string name;

	public bool loop;

	public int frameCount;

	public Vector2[] travel;

	public Vector3[] hips;

	public Quaternion[] rotations;

	public Quaternion[] stillRotations;

	public float Length => (float)(frameCount - 1) / 60f;

	public void FramesAt(float t, out int i, out int j, out float u)
	{
		float num = t * 60f;
		float num2 = frameCount - 1;
		num = (loop ? Mathf.Repeat(num, num2) : Mathf.Clamp(num, 0f, num2));
		i = Mathf.Min((int)num, frameCount - 1);
		j = Mathf.Min(i + 1, frameCount - 1);
		u = num - (float)i;
	}

	public Vector3 TravelAt(float t)
	{
		FramesAt(t, out var i, out var j, out var u);
		Vector2 vector = Vector2.Lerp(travel[i], travel[j], u);
		return new Vector3(vector.x, 0f, vector.y);
	}

	public Vector3 HipsAt(float t)
	{
		FramesAt(t, out var i, out var j, out var u);
		return Vector3.Lerp(hips[i], hips[j], u);
	}
}
