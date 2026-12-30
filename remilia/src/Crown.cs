// Crown.cs (Remilia): Ring-shaped pictures used by her effects.
using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace RemiliaScarlet;

public class Crown
{
	public struct Ring(float root, float leansFrom, float leansTo, float length, int ahead, float turn)
	{
		public float root = root;

		public float leansFrom = leansFrom;

		public float leansTo = leansTo;

		public float length = length;

		public int ahead = ahead;

		public float turn = turn;
	}

	private const int Pictures = 4;

	private const int Rounds = 2;

	private const int Sides = 36;

	private const int Steps = 7;

	private const float InFront = 0.09f;

	private readonly Ring[] rings;

	private readonly Vector2[] profile;

	private readonly Vector3[] v;

	private readonly Vector2[] uv;

	private readonly Color[] col;

	private readonly Mesh m;

	private readonly MeshRenderer r;

	private bool told;

	public Crown(Fx fx, Transform parent, string picture, bool add, int order, float strength, params Ring[] rings)
	{
		this.rings = rings;
		int num = 296;
		v = new Vector3[rings.Length * num];
		uv = new Vector2[v.Length];
		col = new Color[v.Length];
		profile = new Vector2[rings.Length * 8];
		for (int i = 0; i < rings.Length; i++)
		{
			Vector2 vector = new Vector2(rings[i].root, 0f);
			for (int j = 0; j <= 7; j++)
			{
				profile[i * 8 + j] = vector;
				float f = Mathf.Lerp(rings[i].leansFrom, rings[i].leansTo, ((float)j + 0.5f) / 7f) * (MathF.PI / 180f);
				float num2 = rings[i].length / 7f;
				vector = new Vector2(vector.x + Mathf.Sin(f) * num2, vector.y + Mathf.Cos(f) * num2);
			}
		}
		int[] array = new int[rings.Length * 36 * 7 * 6];
		int num3 = 0;
		for (int k = 0; k < 18; k++)
		{
			for (int l = 0; l < rings.Length; l++)
			{
				int num4 = ((k < 9) ? (rings.Length - 1 - l) : l);
				for (int m = 0; m < 2; m++)
				{
					int num5 = ((m == 0) ? k : (35 - k));
					for (int n = 0; n < 7; n++)
					{
						int num6 = num4 * num + num5 * 8 + n;
						int num7 = num6 + 7 + 1;
						array[num3++] = num6;
						array[num3++] = num6 + 1;
						array[num3++] = num7;
						array[num3++] = num7;
						array[num3++] = num6 + 1;
						array[num3++] = num7 + 1;
					}
				}
			}
		}
		GameObject gameObject = new GameObject("remilia aura");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		this.m = new Mesh();
		this.m.MarkDynamic();
		this.m.vertices = v;
		this.m.uv = uv;
		this.m.colors = col;
		this.m.triangles = array;
		this.m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
		gameObject.AddComponent<MeshFilter>().sharedMesh = this.m;
		r = gameObject.AddComponent<MeshRenderer>();
		r.sharedMaterial = fx.MaterialFor(picture, add);
		r.shadowCastingMode = ShadowCastingMode.Off;
		r.receiveShadows = false;
		r.sortingOrder = order;
		fx.Paint(r, Color.white, strength, 1f);
		r.enabled = false;
	}

	public void Show(Vector3 foot, Vector3 away, float height, float breadth, Vector3 blown, int picture, Color c, float solid)
	{
		told = true;
		float num = Mathf.Atan2(away.x, away.z);
		int num2 = 0;
		for (int i = 0; i < rings.Length; i++)
		{
			Ring ring = rings[i];
			int num3 = ((picture + ring.ahead) % 4 + 4) % 4;
			float num4 = ring.turn + (float)((picture + ring.ahead) / 4) * 0.381966f;
			num4 -= Mathf.Floor(num4);
			for (int j = 0; j <= 36; j++)
			{
				float num5 = (float)j / 36f;
				float num6 = num + num5 * MathF.PI * 2f;
				Vector3 vector = new Vector3(Mathf.Sin(num6), 0f, Mathf.Cos(num6));
				float num7 = 0.5f + 0.5f * Mathf.Cos(num5 * MathF.PI * 2f);
				c.a = Mathf.Clamp01(solid * Mathf.Lerp(0.09f, 1f, Fx.Smooth(num7 * 1.6f - 0.15f)));
				float x = num6 / (MathF.PI * 2f) * 2f + num4;
				int num8 = 0;
				while (num8 <= 7)
				{
					Vector2 vector2 = profile[i * 8 + num8];
					v[num2] = foot + vector * (vector2.x * height * breadth) + new Vector3(0f, vector2.y * height, 0f) + blown * (vector2.y * vector2.y);
					uv[num2] = new Vector2(x, ((float)(3 - num3) + Mathf.Lerp(0.004f, 0.996f, (float)num8 / 7f)) / 4f);
					col[num2] = c;
					num8++;
					num2++;
				}
			}
		}
	}

	public void End()
	{
		if (r.enabled != told)
		{
			r.enabled = told;
		}
		if (told)
		{
			m.vertices = v;
			m.uv = uv;
			m.colors = col;
		}
		told = false;
	}

	public void Clear()
	{
		told = false;
		End();
	}
}
