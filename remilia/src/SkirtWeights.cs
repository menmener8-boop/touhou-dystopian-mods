// SkirtWeights.cs (Remilia): Adjusts how the skirt mesh follows the bones.
using UnityEngine;

namespace RemiliaScarlet;

public static class SkirtWeights
{
	public static int Rework(Vector3[] v, int[] bone, float[] weight, Vector3[][] at, int[][] id, int[] leg)
	{
		int num = 0;
		for (int i = 0; i < v.Length; i++)
		{
			float num2 = 0f;
			float num3 = 0f;
			for (int j = 0; j < 4; j++)
			{
				int num4 = bone[i * 4 + j];
				float num5 = weight[i * 4 + j];
				if (num4 == leg[0] || num4 == leg[1])
				{
					num3 += num5;
				}
				else if (num5 > 0f && IsStrand(id, num4))
				{
					num2 += num5;
				}
			}
			if (num2 <= 0.001f || num2 + num3 < 0.5f)
			{
				continue;
			}
			int num6 = -1;
			int num7 = -1;
			float num8 = 1E+09f;
			float num9 = 1E+09f;
			float num10 = 0f;
			float down = 0f;
			for (int k = 0; k < at.Length; k++)
			{
				float num11 = Nearest(at[k], v[i], out var down2);
				if (num11 < num8)
				{
					num7 = num6;
					num9 = num8;
					down = num10;
					num6 = k;
					num8 = num11;
					num10 = down2;
				}
				else if (num11 < num9)
				{
					num7 = k;
					num9 = num11;
					down = down2;
				}
			}
			float num12 = num9 / Mathf.Max(num8 + num9, 1E-05f);
			Give(bone, weight, i * 4, id[num6], num10, num12);
			Give(bone, weight, i * 4 + 2, id[num7], down, 1f - num12);
			num++;
		}
		return num;
	}

	private static bool IsStrand(int[][] id, int b)
	{
		foreach (int[] array in id)
		{
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == b)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static float Nearest(Vector3[] line, Vector3 p, out float down)
	{
		float num = 1E+09f;
		down = 0f;
		for (int i = 0; i < line.Length - 1; i++)
		{
			Vector3 vector = line[i + 1] - line[i];
			float num2 = Vector3.Dot(p - line[i], vector) / Mathf.Max(vector.sqrMagnitude, 1E-08f);
			num2 = ((i == line.Length - 2) ? Mathf.Max(0f, num2) : Mathf.Clamp01(num2));
			float magnitude = (p - line[i] - vector * num2).magnitude;
			if (magnitude < num)
			{
				num = magnitude;
				down = (float)i + num2;
			}
		}
		return num;
	}

	private static void Give(int[] bone, float[] weight, int k, int[] line, float down, float share)
	{
		float num = Mathf.Clamp(down - 0.5f, 0f, (float)line.Length - 2f);
		int num2 = Mathf.Min((int)num, line.Length - 3);
		float num3 = Mathf.Clamp01(num - (float)num2);
		bone[k] = line[num2];
		bone[k + 1] = line[num2 + 1];
		weight[k] = share * (1f - num3);
		weight[k + 1] = share * num3;
	}
}
