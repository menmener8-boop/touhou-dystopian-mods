// Papers.cs (Reimu): Draws the paper amulets.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReimuHakurei;

public class Papers
{
	private const int Max = 430;

	private const int Points = 6;

	private readonly Fx fx;

	private readonly List<Paper> live = new List<Paper>();

	private readonly Stack<Paper> pool = new Stack<Paper>();

	private readonly Vector3[] v = new Vector3[2580];

	private readonly Vector2[] uv = new Vector2[2580];

	private readonly Color[] col = new Color[2580];

	private readonly Vector3[] hv = new Vector3[1720];

	private readonly Color[] hc = new Color[1720];

	private readonly Mesh paper;

	private readonly Mesh light;

	private int shown;

	private int nextWord;

	public int Count => live.Count;

	public Papers(Fx fx, Transform parent)
	{
		this.fx = fx;
		int[] array = new int[5160];
		int i = 0;
		int num = 0;
		for (; i < 430; i++)
		{
			int num2 = i * 6;
			int num3 = 0;
			while (num3 < 2)
			{
				array[num++] = num2;
				array[num++] = num2 + 2;
				array[num++] = num2 + 1;
				array[num++] = num2 + 1;
				array[num++] = num2 + 2;
				array[num++] = num2 + 3;
				num3++;
				num2 += 2;
			}
		}
		paper = Show("amulet", add: false, 6, v, uv, col, array, parent, 1f);
		light = Show("halo", add: true, 5, hv, Fx.QuadCorners(430), hc, Fx.QuadTriangles(430), parent, 5f);
	}

	private Mesh Show(string picture, bool add, int order, Vector3[] v, Vector2[] uv, Color[] col, int[] t, Transform parent, float strength)
	{
		GameObject gameObject = new GameObject("reimu " + picture + "s");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		Mesh mesh = new Mesh();
		mesh.MarkDynamic();
		mesh.vertices = v;
		mesh.uv = uv;
		mesh.colors = col;
		mesh.triangles = t;
		mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = fx.MaterialFor(picture, add);
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		meshRenderer.sortingOrder = order;
		fx.Paint(meshRenderer, Color.white, strength, 1f);
		return mesh;
	}

	public Paper Take(Vector3 position)
	{
		Paper paper = ((pool.Count > 0) ? pool.Pop() : new Paper());
		paper.position = position;
		paper.along = Vector3.up;
		paper.face = Vector3.forward;
		paper.size = 0.17f;
		paper.bend = 0f;
		paper.alpha = 1f;
		paper.heat = 0f;
		paper.halo = Fx.Vermilion;
		paper.haloStrength = 1.4f;
		paper.word = nextWord++ & 3;
		paper.free = false;
		if (live.Count < 430)
		{
			live.Add(paper);
		}
		return paper;
	}

	public void Clear()
	{
		foreach (Paper item in live)
		{
			item.free = true;
		}
	}

	public void Update(float dt)
	{
		for (int num = live.Count - 1; num >= 0; num--)
		{
			if (live[num].free)
			{
				pool.Push(live[num]);
				live[num] = live[live.Count - 1];
				live.RemoveAt(live.Count - 1);
			}
		}
		int count = live.Count;
		if (count != 0 || shown != 0)
		{
			for (int i = 0; i < count; i++)
			{
				Lay(live[i], i);
			}
			for (int j = count * 6; j < shown * 6; j++)
			{
				v[j] = Vector3.zero;
			}
			for (int k = count * 4; k < shown * 4; k++)
			{
				hv[k] = Vector3.zero;
			}
			shown = count;
			paper.vertices = v;
			paper.uv = uv;
			paper.colors = col;
			light.vertices = hv;
			light.colors = hc;
		}
	}

	private void Lay(Paper p, int i)
	{
		Vector3 normalized = p.along.normalized;
		Vector3 vector = Vector3.Cross(normalized, p.face);
		vector = ((vector.sqrMagnitude > 1E-06f) ? vector.normalized : Vector3.Cross(normalized, fx.cameraRotation * Vector3.forward).normalized);
		Vector3 vector2 = Vector3.Cross(vector, normalized);
		Vector3 normalized2 = (p.position - fx.cameraPosition).normalized;
		bool flag = Vector3.Dot(vector2, normalized2) > 0f;
		float num = 0.84f + 0.16f * Mathf.Abs(Vector3.Dot(vector2, normalized2));
		Color color = new Color(num, num * Mathf.Lerp(1f, 0.52f, p.heat), num * Mathf.Lerp(1f, 0.46f, p.heat), p.alpha);
		Vector3 vector3 = vector * (p.size * 0.5f);
		float num2 = (float)(p.word & 3) * 0.25f + 0.001f;
		float num3 = num2 + 0.248f;
		if (flag)
		{
			float num4 = num2;
			num2 = num3;
			num3 = num4;
		}
		for (int j = 0; j < 3; j++)
		{
			int num5 = i * 6 + j * 2;
			Vector3 vector4 = p.position + normalized * (p.size * ((float)j - 1f)) - vector2 * ((j == 1) ? 0f : (p.bend * p.size));
			v[num5] = vector4 + vector3;
			v[num5 + 1] = vector4 - vector3;
			uv[num5] = new Vector2(num2, (float)j * 0.5f);
			uv[num5 + 1] = new Vector2(num3, (float)j * 0.5f);
			col[num5] = (col[num5 + 1] = color);
		}
		Vector3 vector5 = Vector3.Cross(normalized2, normalized);
		vector5 = ((vector5.sqrMagnitude > 0.02f) ? vector5.normalized : vector);
		float num6 = Mathf.Max(0.42f, Mathf.Abs(Vector3.Dot(vector5, vector)));
		Vector3 vector6 = vector5 * (p.size * 0.5f * 1.62f * num6);
		Vector3 vector7 = normalized * (p.size * 1.32f);
		int num7 = i * 4;
		hv[num7] = p.position - vector6 - vector7;
		hv[num7 + 1] = p.position + vector6 - vector7;
		hv[num7 + 2] = p.position - vector6 + vector7;
		hv[num7 + 3] = p.position + vector6 + vector7;
		float num8 = p.haloStrength * 0.2f;
		hc[num7] = (hc[num7 + 1] = (hc[num7 + 2] = (hc[num7 + 3] = new Color(p.halo.r * num8, p.halo.g * num8, p.halo.b * num8, p.alpha))));
	}
}
