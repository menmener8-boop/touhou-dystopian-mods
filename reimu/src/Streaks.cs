// Streaks.cs (Reimu): Light streak effects.
using UnityEngine;
using UnityEngine.Rendering;

namespace ReimuHakurei;

public class Streaks
{
	private const int Max = 760;

	private readonly Vector3[] v = new Vector3[3040];

	private readonly Color[] col = new Color[3040];

	private readonly Mesh m;

	private readonly Fx fx;

	private int n;

	private int shown;

	public Streaks(Fx fx, Transform parent)
	{
		this.fx = fx;
		GameObject gameObject = new GameObject("reimu streaks");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		m = new Mesh();
		m.MarkDynamic();
		m.vertices = v;
		m.uv = Fx.QuadCorners(760);
		m.colors = col;
		m.triangles = Fx.QuadTriangles(760);
		m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
		gameObject.AddComponent<MeshFilter>().sharedMesh = m;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = fx.MaterialFor("streak");
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		meshRenderer.sortingOrder = 7;
		fx.Paint(meshRenderer, Color.white, 4.5f, 1f);
	}

	public void Begin()
	{
		n = 0;
	}

	public void Add(Vector3 head, Vector3 dir, float len, float wide, Color c, float a)
	{
		if (n < 760)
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
