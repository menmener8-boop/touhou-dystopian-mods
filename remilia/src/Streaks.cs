// Streaks.cs (Remilia): Light streak effects.
using UnityEngine;
using UnityEngine.Rendering;

namespace RemiliaScarlet;

public class Streaks
{
	private readonly int max;

	private readonly Vector3[] v;

	private readonly Color[] col;

	private readonly Mesh m;

	private readonly Fx fx;

	private int n;

	private int shown;

	public Streaks(Fx fx, Transform parent, string picture = "streak", bool add = true, int order = 7, float strength = 4.5f, int max = 760)
	{
		this.fx = fx;
		this.max = max;
		v = new Vector3[max * 4];
		col = new Color[max * 4];
		GameObject gameObject = new GameObject("remilia streaks");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		m = new Mesh();
		m.MarkDynamic();
		m.vertices = v;
		m.uv = Fx.QuadCorners(max);
		m.colors = col;
		m.triangles = Fx.QuadTriangles(max);
		m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
		gameObject.AddComponent<MeshFilter>().sharedMesh = m;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = fx.MaterialFor(picture, add);
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		meshRenderer.sortingOrder = order;
		fx.Paint(meshRenderer, Color.white, strength, 1f);
	}

	public void Begin()
	{
		n = 0;
	}

	public void Add(Vector3 head, Vector3 dir, float len, float wide, Color c, float a)
	{
		if (n < max)
		{
			int num = n++ * 4;
			Vector3 vector = Vector3.Cross((head - fx.cameraPosition).normalized, dir);
			vector = ((vector.sqrMagnitude > 1E-05f) ? vector.normalized : Vector3.up) * wide;
			Vector3 vector2 = head - dir * len;
			c.a = Mathf.Clamp01(a);
			v[num] = vector2 - vector;
			v[num + 1] = head - vector;
			v[num + 2] = vector2 + vector;
			v[num + 3] = head + vector;
			col[num] = (col[num + 1] = (col[num + 2] = (col[num + 3] = c)));
		}
	}

	public void End()
	{
		if (n != 0 || shown != 0)
		{
			for (int i = n * 4; i < shown * 4; i++)
			{
				v[i] = Vector3.zero;
			}
			shown = n;
			m.vertices = v;
			m.colors = col;
		}
	}

	public void Clear()
	{
		n = 0;
		End();
	}
}
