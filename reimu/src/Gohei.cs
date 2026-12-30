// Gohei.cs (Reimu): Her gohei: showing, placing and swinging it.
using System;
using UnityEngine;

namespace ReimuHakurei;

public class Gohei
{
	private const int Sides = 8;

	private const int Links = 6;

	private const float Top = 0.5f;

	private const float End = -0.13f;

	private const float LinkLength = 0.062f;

	private const float HalfWidth = 0.041f;

	private readonly GameObject go;

	private readonly Mesh mesh;

	private readonly Vector3[] v;

	private readonly Vector3[] normals;

	private readonly Color[] col;

	private readonly Vector3[,] at = new Vector3[2, 6];

	private readonly Vector3[,] before = new Vector3[2, 6];

	private static readonly float[] rings = new float[4] { -0.13f, -0.11799999f, 0.45f, 0.5f };

	private Vector3 grip;

	private Vector3 dir = Vector3.up;

	private Vector3 side = Vector3.right;

	private bool settled;

	private float age = 9f;

	private float scale = 1f;

	public bool Shown { get; private set; }

	public Vector3 Head => grip + dir * (0.5f * scale);

	public Vector3 Grip => grip;

	public Gohei(Transform parent, Material material, int layer)
	{
		int num = rings.Length * 8;
		int num2 = num + 80 + 8;
		v = new Vector3[num2];
		normals = new Vector3[num2];
		col = new Color[num2];
		Vector2[] array = new Vector2[num2];
		int[] array2 = new int[(rings.Length - 1) * 8 * 6 + 120 + 12];
		int num3 = 0;
		for (int i = 0; i < rings.Length; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				array[i * 8 + j] = new Vector2(0.02f + 0.44f * ((float)j / 7f), 0.02f + 0.96f * (rings[i] - -0.13f) / 0.63f);
				if (i != rings.Length - 1)
				{
					int num4 = (j + 1) % 8;
					int num5 = i * 8;
					int num6 = num5 + 8;
					array2[num3++] = num5 + j;
					array2[num3++] = num6 + j;
					array2[num3++] = num5 + num4;
					array2[num3++] = num5 + num4;
					array2[num3++] = num6 + j;
					array2[num3++] = num6 + num4;
				}
			}
		}
		for (int k = 0; k < 11; k++)
		{
			int num7 = num + k * 8;
			for (int l = 0; l < 2; l++)
			{
				array[num7 + l * 4] = new Vector2(0.53f, 0.05f);
				array[num7 + l * 4 + 1] = new Vector2(0.97f, 0.05f);
				array[num7 + l * 4 + 2] = new Vector2(0.53f, 0.95f);
				array[num7 + l * 4 + 3] = new Vector2(0.97f, 0.95f);
			}
			int[] array3 = new int[12]
			{
				0, 1, 2, 1, 3, 2, 4, 6, 5, 5,
				6, 7
			};
			foreach (int num8 in array3)
			{
				array2[num3++] = num7 + num8;
			}
		}
		mesh = new Mesh
		{
			name = "reimu gohei"
		};
		mesh.MarkDynamic();
		mesh.vertices = v;
		mesh.normals = normals;
		mesh.uv = array;
		mesh.colors = col;
		mesh.triangles = array2;
		go = new GameObject("reimu gohei");
		go.transform.SetParent(parent, worldPositionStays: false);
		go.layer = layer;
		go.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = material;
		meshRenderer.sortingOrder = 1;
		go.SetActive(value: false);
	}

	public void Show(bool shown)
	{
		if (shown != Shown)
		{
			Shown = shown;
			go.SetActive(shown);
			if (shown)
			{
				settled = false;
				age = 0f;
			}
		}
	}

	public void HideWith(int layer, bool there)
	{
		if (go.layer != layer)
		{
			go.layer = layer;
		}
		if (go.activeSelf != (Shown & there))
		{
			go.SetActive(Shown & there);
			settled = false;
		}
	}

	public void Place(Vector3 grip, Vector3 dir, Vector3 side, float scale)
	{
		this.grip = grip;
		this.dir = dir.normalized;
		this.side = Vector3.ProjectOnPlane(side, dir).normalized;
		this.scale = scale;
	}

	public void Update(float dt)
	{
		if (Shown)
		{
			age += dt;
			Swing(dt);
			Build();
		}
	}

	private void Swing(float dt)
	{
		for (int i = 0; i < 2; i++)
		{
			float num = ((i == 0) ? 1f : (-1f));
			Vector3 vector = grip + dir * (0.465f * scale) + side * (num * 0.016f * scale);
			if (!settled || (at[i, 0] - vector).sqrMagnitude > 4f)
			{
				for (int j = 0; j < 6; j++)
				{
					at[i, j] = (before[i, j] = vector + (Vector3.down + side * (num * 0.5f)).normalized * ((float)j * 0.062f * scale));
				}
				continue;
			}
			at[i, 0] = vector;
			float num2 = Mathf.Min(dt, 0.033f);
			for (int k = 1; k < 6; k++)
			{
				Vector3 vector2 = at[i, k];
				Vector3 vector3 = (vector2 - before[i, k]) * 0.9f;
				before[i, k] = vector2;
				at[i, k] = vector2 + vector3 + (Vector3.down * 5.5f + side * (num * 1.4f)) * (num2 * num2);
			}
			for (int l = 0; l < 5; l++)
			{
				at[i, 0] = vector;
				for (int m = 1; m < 6; m++)
				{
					Vector3 vector4 = at[i, m] - at[i, m - 1];
					float num3 = vector4.magnitude;
					float num4 = 0.062f * scale;
					if (num3 < 1E-05f)
					{
						vector4 = Vector3.down;
						num3 = 1f;
					}
					Vector3 vector5 = vector4 * ((num3 - num4) / num3);
					if (m == 1)
					{
						at[i, m] -= vector5;
						continue;
					}
					at[i, m - 1] += vector5 * 0.5f;
					at[i, m] -= vector5 * 0.5f;
				}
				for (int n = 1; n < 6; n++)
				{
					Vector3 vector6 = at[i, n] - grip;
					float num5 = Vector3.Dot(vector6, dir);
					Vector3 vector7 = vector6 - dir * num5;
					float magnitude = vector7.magnitude;
					if (num5 < 0.5f * scale && magnitude < 0.02f * scale)
					{
						at[i, n] = grip + dir * num5 + ((magnitude > 0.0001f) ? (vector7 / magnitude) : (side * num)) * (0.02f * scale);
					}
				}
			}
		}
		settled = true;
	}

	private static float Shade(Vector3 n)
	{
		return 0.8f + 0.2f * Mathf.Clamp01(0.5f + 0.7f * Vector3.Dot(n, new Vector3(-0.35f, 0.8f, -0.45f)));
	}

	private void Build()
	{
		float num = Fx.Snap(age / 0.12f);
		Vector3 vector = Vector3.Cross(side, dir);
		for (int i = 0; i < rings.Length; i++)
		{
			float num2 = ((i == 0) ? 0.0075f : 0.0105f) * scale;
			for (int j = 0; j < 8; j++)
			{
				float f = (float)j * MathF.PI * 2f / 8f;
				Vector3 vector2 = side * Mathf.Cos(f) + vector * Mathf.Sin(f);
				int num3 = i * 8 + j;
				v[num3] = grip + dir * (rings[i] * scale * num) + vector2 * num2;
				normals[num3] = vector2;
				float num4 = Shade(vector2);
				col[num3] = new Color(num4, num4, num4, 1f);
			}
		}
		int num5 = rings.Length * 8;
		for (int k = 0; k < 2; k++)
		{
			float num6 = ((k == 0) ? 1f : (-1f));
			for (int l = 0; l < 5; l++)
			{
				Vector3 vector3 = at[k, l];
				Vector3 vector4 = at[k, l + 1];
				Vector3 normalized = (vector4 - vector3).normalized;
				Vector3 vector5 = Vector3.ProjectOnPlane(side, normalized);
				vector5 = ((vector5.sqrMagnitude > 0.01f) ? vector5.normalized : Vector3.ProjectOnPlane(vector, normalized).normalized);
				float num7 = ((l % 2 == 0) ? 0.5f : (-0.5f)) * 0.041f * scale * num6;
				Sheet(num5, vector3 + vector5 * num7, vector4 + vector5 * num7 + normalized * (0.012f * scale), vector5 * (0.041f * scale * num));
				num5 += 8;
			}
		}
		Vector3 vector6 = grip + dir * (0.488f * scale);
		Sheet(num5, vector6 + dir * (0.022f * scale), vector6 - dir * (0.055f * scale), side * (0.03f * scale * num));
		mesh.vertices = v;
		mesh.normals = normals;
		mesh.colors = col;
		mesh.bounds = new Bounds(grip + dir * (0.2f * scale), Vector3.one * 2f);
	}

	private void Sheet(int b, Vector3 from, Vector3 to, Vector3 half)
	{
		Vector3 normalized = Vector3.Cross(half, to - from).normalized;
		for (int i = 0; i < 2; i++)
		{
			Vector3 vector = normalized * ((i == 0) ? 0.0015f : (-0.0015f));
			Vector3 vector2 = ((i == 0) ? normalized : (-normalized));
			int num = b + i * 4;
			v[num] = to - half + vector;
			v[num + 1] = to + half + vector;
			v[num + 2] = from - half + vector;
			v[num + 3] = from + half + vector;
			float num2 = Shade(vector2);
			for (int j = 0; j < 4; j++)
			{
				normals[num + j] = vector2;
				col[num + j] = new Color(num2, num2, num2, 1f);
			}
		}
	}

	public void Destroy()
	{
		if ((bool)go)
		{
			UnityEngine.Object.Destroy(go);
		}
	}
}
