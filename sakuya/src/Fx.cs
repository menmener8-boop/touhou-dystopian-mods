// Fx.cs (Sakuya): Draws her visual effects.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SakuyaIzayoi;

public class Fx
{
	public class Piece
	{
		public GameObject go;

		public Transform tr;

		public MeshFilter mf;

		public MeshRenderer mr;

		public Mesh own;

		public float age;

		public float life;

		public Action<Piece, float> step;

		public Transform follow;

		public Vector3 offset;

		public float a;

		public float b;

		public float c;

		public Quaternion rot;

		public Vector3 pos;

		public bool face;

		public Vector3[] v;

		public Vector2[] uv;

		public Color[] col;

		public Vector3[] src0;

		public Vector3[] src1;

		public bool dead;
	}

	public class Clock
	{
		public Vector3 pos;

		public Quaternion rot;

		public float radius;

		public float age;

		public float life;

		public float fadeIn = 0.12f;

		public float fadeOut = 0.3f;

		public float alpha = 1f;

		public float strength = 1.6f;

		public float speed = 1f;

		public float hour;

		public float minute;

		public bool hands;

		public bool dead;

		public bool still;

		public Color color;

		public Transform follow;

		public Vector3 offset;

		public Piece[] parts;

		public Action<Clock> tick;
	}

	public class Field
	{
		private struct P
		{
			public Vector3 p;

			public Vector3 v;

			public float age;

			public float life;

			public float size;

			public float st;

			public float g;

			public float drag;

			public float roll;

			public float spin;

			public Color c;
		}

		private const int Max = 420;

		private readonly P[] a = new P[420];

		public int n;

		private readonly Vector3[] v = new Vector3[1680];

		private readonly Vector2[] uv = new Vector2[1680];

		private readonly Color[] col = new Color[1680];

		private readonly Mesh m;

		private readonly MeshRenderer mr;

		private readonly Fx fx;

		private readonly bool streak;

		private int shown;

		public bool frozen;

		public Field(Fx f, string tex)
		{
			fx = f;
			streak = tex == "line";
			GameObject gameObject = new GameObject("sakuya " + tex + " field");
			gameObject.transform.SetParent(f.holder, worldPositionStays: false);
			m = new Mesh();
			m.MarkDynamic();
			int[] array = new int[2520];
			int i = 0;
			int num = 0;
			for (; i < 420; i++)
			{
				int num2 = i * 4;
				uv[num2] = new Vector2(0f, 0f);
				uv[num2 + 1] = new Vector2(1f, 0f);
				uv[num2 + 2] = new Vector2(0f, 1f);
				uv[num2 + 3] = new Vector2(1f, 1f);
				array[num++] = num2;
				array[num++] = num2 + 2;
				array[num++] = num2 + 1;
				array[num++] = num2 + 1;
				array[num++] = num2 + 2;
				array[num++] = num2 + 3;
			}
			m.vertices = v;
			m.uv = uv;
			m.colors = col;
			m.triangles = array;
			m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
			gameObject.AddComponent<MeshFilter>().sharedMesh = m;
			mr = gameObject.AddComponent<MeshRenderer>();
			mr.sharedMaterial = f.MaterialFor(tex);
			mr.shadowCastingMode = ShadowCastingMode.Off;
			mr.receiveShadows = false;
			mr.sortingOrder = 8;
			f.Paint(mr, Color.white, 6f, 1f);
		}

		public void Add(Vector3 p, Vector3 vel, float life, float size, Color c, float strength, float gravity, float drag)
		{
			if (n < 420)
			{
				a[n++] = new P
				{
					p = p,
					v = vel,
					life = life,
					size = size,
					c = c,
					st = strength / 6f,
					g = gravity,
					drag = drag,
					roll = UnityEngine.Random.Range(0f, 360f),
					spin = UnityEngine.Random.Range(-500f, 500f)
				};
			}
		}

		public void Update(float dt)
		{
			Vector3 vector = fx.cameraRotation * Vector3.right;
			Vector3 vector2 = fx.cameraRotation * Vector3.up;
			for (int i = 0; i < n; i++)
			{
				ref P reference = ref a[i];
				reference.age += dt;
				if (reference.age >= reference.life)
				{
					a[i--] = a[--n];
					continue;
				}
				if (!frozen)
				{
					reference.v *= Mathf.Exp((0f - reference.drag) * dt);
					reference.v.y -= reference.g * dt;
					reference.p += reference.v * dt;
					reference.roll += reference.spin * dt;
				}
				float num = reference.age / reference.life;
				float num2 = Mathf.Clamp01(num / 0.08f) * (1f - num * num);
				Color color = new Color(reference.c.r * reference.st, reference.c.g * reference.st, reference.c.b * reference.st, num2);
				int num3 = i * 4;
				Vector3 vector3;
				Vector3 vector4;
				if (streak)
				{
					Vector3 normalized = (reference.p - fx.cameraPosition).normalized;
					float magnitude = reference.v.magnitude;
					vector3 = ((magnitude > 0.01f) ? (reference.v / magnitude) : vector);
					vector4 = Vector3.Cross(normalized, vector3).normalized * reference.size;
					vector3 *= reference.size + magnitude * 0.028f;
				}
				else
				{
					float num4 = Mathf.Sin(reference.roll * (MathF.PI / 180f));
					float num5 = Mathf.Cos(reference.roll * (MathF.PI / 180f));
					vector3 = (vector * num5 + vector2 * num4) * reference.size;
					vector4 = (vector2 * num5 - vector * num4) * reference.size;
					if (fx.shards == this)
					{
						vector4 *= 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(reference.roll * 0.043f));
					}
				}
				v[num3] = reference.p - vector3 - vector4;
				v[num3 + 1] = reference.p + vector3 - vector4;
				v[num3 + 2] = reference.p - vector3 + vector4;
				v[num3 + 3] = reference.p + vector3 + vector4;
				col[num3] = (col[num3 + 1] = (col[num3 + 2] = (col[num3 + 3] = color)));
			}
			if (n != 0 || shown != 0)
			{
				for (int j = n * 4; j < shown * 4; j++)
				{
					v[j] = Vector3.zero;
				}
				shown = n;
				m.vertices = v;
				m.colors = col;
			}
		}
	}

	public static readonly Color Ice;

	public static readonly Color Silver;

	public static readonly Color Deep;

	public static readonly Color Red;

	public static readonly Color Gold;

	public static readonly Color Ink;

	public static readonly Color Frost;

	private readonly Transform holder;

	private readonly Func<string, Texture2D> load;

	private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private readonly List<Piece> activePieces = new List<Piece>();

	private readonly Stack<Piece> quads = new Stack<Piece>();

	private readonly Stack<Piece> strips = new Stack<Piece>();

	private readonly Mesh quad;

	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	private static readonly int Tint;

	public Vector3 cameraPosition;

	public Quaternion cameraRotation = Quaternion.identity;

	private static readonly int[] stripTri;

	private const int StripSegments = 44;

	private readonly List<Piece> held = new List<Piece>();

	public static readonly Quaternion Floor;

	public readonly Field sparks;

	public readonly Field motes;

	public readonly Field shards;

	public int ActiveCount => activePieces.Count;

	static Fx()
	{
		Ice = new Color(0.38f, 0.66f, 1f);
		Silver = new Color(0.86f, 0.94f, 1f);
		Deep = new Color(0.16f, 0.26f, 1f);
		Red = new Color(1f, 0.09f, 0.17f);
		Gold = new Color(1f, 0.74f, 0.34f);
		Ink = new Color(0.012f, 0.02f, 0.07f);
		Frost = new Color(0.62f, 0.74f, 0.95f);
		Tint = Shader.PropertyToID("_TintColor");
		Floor = Quaternion.Euler(90f, 0f, 0f);
		stripTri = new int[258];
		int i = 0;
		int num = 0;
		for (; i < 43; i++)
		{
			int num2 = i * 2;
			stripTri[num++] = num2;
			stripTri[num++] = num2 + 1;
			stripTri[num++] = num2 + 2;
			stripTri[num++] = num2 + 2;
			stripTri[num++] = num2 + 1;
			stripTri[num++] = num2 + 3;
		}
	}

	public Fx(Transform parent, Func<string, Texture2D> loader)
	{
		holder = parent;
		load = loader;
		quad = new Mesh
		{
			name = "sakuya quad"
		};
		quad.vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		quad.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		quad.colors = new Color[4]
		{
			Color.white,
			Color.white,
			Color.white,
			Color.white
		};
		quad.triangles = new int[6] { 0, 2, 1, 1, 2, 3 };
		quad.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
		sparks = new Field(this, "line");
		motes = new Field(this, "glow");
		shards = new Field(this, "shard");
	}

	public Material MaterialFor(string tex, bool add = true)
	{
		string text = tex + (add ? "+" : "=");
		if (materials.TryGetValue(text, out var value))
		{
			return value;
		}
		Shader shader = Shader.Find(add ? "Legacy Shaders/Particles/Additive" : "Legacy Shaders/Particles/Alpha Blended");
		if (!shader)
		{
			shader = Shader.Find(add ? "Mobile/Particles/Additive" : "Sprites/Default");
		}
		value = new Material(shader)
		{
			mainTexture = load(tex),
			name = "sakuya " + text
		};
		value.renderQueue = (add ? 3100 : 3050);
		value.SetFloat("_InvFade", 3f);
		return materials[text] = value;
	}

	public void Paint(Renderer r, Color c, float strength, float alpha)
	{
		propertyBlock.Clear();
		propertyBlock.SetColor(Tint, new Color(c.r * strength * 0.5f, c.g * strength * 0.5f, c.b * strength * 0.5f, Mathf.Clamp01(alpha) * 0.5f));
		r.SetPropertyBlock(propertyBlock);
	}

	private Piece Make(bool strip)
	{
		GameObject gameObject = new GameObject(strip ? "sakuya strip" : "sakuya quad");
		gameObject.transform.SetParent(holder, worldPositionStays: false);
		Piece piece = new Piece
		{
			go = gameObject,
			tr = gameObject.transform,
			mf = gameObject.AddComponent<MeshFilter>(),
			mr = gameObject.AddComponent<MeshRenderer>()
		};
		piece.mr.shadowCastingMode = ShadowCastingMode.Off;
		piece.mr.receiveShadows = false;
		if (strip)
		{
			piece.own = new Mesh();
			piece.own.MarkDynamic();
			piece.v = new Vector3[88];
			piece.uv = new Vector2[88];
			piece.col = new Color[88];
			piece.src0 = new Vector3[44];
			piece.src1 = new Vector3[44];
			piece.own.vertices = piece.v;
			piece.own.uv = piece.uv;
			piece.own.colors = piece.col;
			piece.own.triangles = stripTri;
			piece.mf.sharedMesh = piece.own;
		}
		else
		{
			piece.mf.sharedMesh = quad;
		}
		return piece;
	}

	private Piece Take(bool strip, string tex, bool add, float life, int order)
	{
		Stack<Piece> stack = (strip ? strips : quads);
		Piece piece = ((stack.Count > 0) ? stack.Pop() : Make(strip));
		piece.go.SetActive(value: true);
		piece.age = 0f;
		piece.life = life;
		piece.follow = null;
		piece.face = false;
		piece.step = null;
		piece.dead = false;
		piece.a = (piece.b = (piece.c = 0f));
		piece.mr.sharedMaterial = MaterialFor(tex, add);
		piece.mr.sortingOrder = order;
		activePieces.Add(piece);
		return piece;
	}

	public Piece Quad(string tex, Vector3 pos, Quaternion rot, float size, float life, Action<Piece, float> step, bool add = true, int order = 5)
	{
		Piece piece = Take(strip: false, tex, add, life, order);
		piece.pos = pos;
		piece.rot = rot;
		piece.tr.position = pos;
		piece.tr.rotation = rot;
		piece.tr.localScale = Vector3.one * size;
		piece.step = step;
		step?.Invoke(piece, 0f);
		return piece;
	}

	public void Update(float dt)
	{
		for (int num = activePieces.Count - 1; num >= 0; num--)
		{
			Piece piece = activePieces[num];
			piece.age += dt;
			float num2 = ((piece.life > 0f) ? (piece.age / piece.life) : 0f);
			if (piece.dead || (piece.life > 0f && num2 >= 1f) || !piece.go)
			{
				activePieces[num] = activePieces[activePieces.Count - 1];
				activePieces.RemoveAt(activePieces.Count - 1);
				if ((bool)piece.go)
				{
					piece.go.SetActive(value: false);
					(piece.own ? strips : quads).Push(piece);
				}
			}
			else
			{
				if ((bool)piece.follow)
				{
					piece.tr.position = (piece.pos = piece.follow.position + piece.offset);
				}
				if (piece.face)
				{
					piece.tr.rotation = Quaternion.LookRotation(piece.tr.position - cameraPosition, cameraRotation * Vector3.up) * Quaternion.AngleAxis(piece.c, Vector3.forward);
				}
				piece.step?.Invoke(piece, num2);
			}
		}
		sparks.Update(dt);
		motes.Update(dt);
		shards.Update(dt);
	}

	public void EndHeld()
	{
		foreach (Piece item in held)
		{
			item.dead = true;
		}
		held.Clear();
	}

	public void Clear()
	{
		foreach (Piece activePiece in activePieces)
		{
			activePiece.dead = true;
		}
		sparks.n = (motes.n = (shards.n = 0));
	}

	public static float Out(float x)
	{
		x = 1f - Mathf.Clamp01(x);
		return 1f - x * x * x;
	}

	public static float Smooth(float x)
	{
		x = Mathf.Clamp01(x);
		return x * x * (3f - 2f * x);
	}

	public static float Pulse(float k, float rise)
	{
		if (!(k < rise))
		{
			return 1f - Smooth((k - rise) / (1f - rise));
		}
		return k / rise;
	}

	public static float Step(float x)
	{
		float num = Mathf.Floor(x);
		float num2 = Mathf.Clamp01((x - num) * 5f);
		return num + 1f - (1f - num2) * Mathf.Cos(num2 * 9f) * (1f - num2);
	}

	public void Glint(Vector3 pos, float size, Color c, float strength = 3f, float life = 0.22f, float spin = 40f)
	{
		float roll = UnityEngine.Random.Range(-12f, 12f);
		Quad("glint", pos, cameraRotation, size, life, (Piece p, float k) =>
		{
			p.c = roll + spin * k;
			p.tr.localScale = Vector3.one * size * (0.35f + 0.65f * Out(k * 3f));
			Paint(p.mr, c, strength, Pulse(k, 0.12f));
		}, add: true, 9).face = true;
	}

	public void Glow(Vector3 pos, float size, Color c, float strength, float life)
	{
		Quad("glow", pos, cameraRotation, size, life, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * size * (0.6f + 0.4f * Out(k * 2f));
			Paint(p.mr, c, strength, Pulse(k, 0.08f));
		}, add: true, 4).face = true;
	}

	public void Ring(Vector3 pos, Quaternion rot, float r0, float r1, float life, Color c, float strength)
	{
		Quad("ring", pos, rot, r0, life, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * Mathf.Lerp(r0, r1, Out(k));
			Paint(p.mr, c, strength, (1f - k) * (1f - k));
		}, add: true, 6);
	}

	public Piece Cut(Vector3 pos, Vector3 along, float len, float width, float life, Color c, float strength, float hold = 0f)
	{
		Piece piece = Quad("line", pos, cameraRotation, 1f, life, null, add: true, 8);
		piece.step = (Piece p, float k) =>
		{
			Vector3 vector = Vector3.Cross((p.pos - cameraPosition).normalized, along);
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = cameraRotation * Vector3.up;
			}
			p.tr.rotation = Quaternion.LookRotation(Vector3.Cross(along, vector), vector);
			float num = Out(p.age / 0.07f);
			float num2 = ((p.life > 0f) ? (1f - Smooth((k - hold) / Mathf.Max(0.01f, 1f - hold))) : (0.75f + 0.25f * Mathf.Sin(p.age * 7f + p.pos.x * 9f)));
			p.tr.localScale = new Vector3(len * num, width * (0.3f + 0.7f * num2), 1f);
			Paint(p.mr, c, strength, num2);
		};
		if (life <= 0f)
		{
			held.Add(piece);
		}
		piece.step(piece, 0f);
		return piece;
	}

	public void Slash(Vector3[] inner, Vector3[] outer, Color c, float life, float strength, Transform carry = null)
	{
		Layer("slashdark", add: false, inner, outer, 1f, Ink, 1f, 0.85f, life * 1.15f, 2, carry);
		Layer("slash", add: true, inner, outer, 1f, c, strength, 1f, life, 6, carry);
		Layer("line", add: true, inner, outer, 0.085f, Silver, strength * 2.6f, 1f, life * 0.8f, 7, carry);
		int num = outer.Length;
		Glint(outer[num - 1], 0.22f + 0.1f * strength, Silver, 3.6f, 0.16f);
		for (int i = 0; i < 5; i++)
		{
			int num2 = UnityEngine.Random.Range(num / 3, num - 1);
			Vector3 normalized = (outer[num2 + 1] - outer[num2]).normalized;
			motes.Add(outer[num2], normalized * UnityEngine.Random.Range(1f, 3f), UnityEngine.Random.Range(0.2f, 0.45f), UnityEngine.Random.Range(0.014f, 0.03f), Silver, 5f, 1f, 3f);
		}
	}

	public void Sweep(Vector3[] inner, Vector3[] outer, float life, Transform carry)
	{
		Layer("slashdark", add: false, inner, outer, 1f, Ink, 1f, 0.45f, life, 2, carry);
		Layer("slash", add: true, inner, outer, 1f, Frost, 2.1f, 0.9f, life, 6, carry);
		Layer("line", add: true, inner, outer, 0.16f, Silver, 2f, 0.7f, life * 0.8f, 7, carry);
	}

	public void Thud(Vector3 pos, Vector3 dir, float power)
	{
		Quaternion rot = Quaternion.LookRotation((dir.sqrMagnitude > 0.001f) ? dir : (cameraRotation * Vector3.forward));
		Glint(pos, 0.9f * power, Silver, 5f, 0.2f, 70f);
		Glow(pos, 0.5f * power, Frost, 1.1f, 0.22f);
		Ring(pos, cameraRotation, 0.08f, 0.95f * power, 0.26f, Silver, 2.6f);
		Ring(pos + dir * 0.1f, rot, 0.1f, 1.25f * power, 0.34f, Frost, 1.8f);
		Ring(pos + dir * 0.3f, rot, 0.05f, 0.8f * power, 0.38f, Ice, 1.4f);
		for (int i = 0; i < 9; i++)
		{
			Vector3 vel = (dir * UnityEngine.Random.Range(1f, 4.5f) + UnityEngine.Random.onUnitSphere * 3f) * power;
			motes.Add(pos, vel, UnityEngine.Random.Range(0.25f, 0.5f), UnityEngine.Random.Range(0.03f, 0.06f), Frost, 1.6f, 1f, 5f);
		}
		for (int j = 0; j < 8; j++)
		{
			sparks.Add(pos, (dir * 2f + UnityEngine.Random.onUnitSphere * 5f) * power, UnityEngine.Random.Range(0.14f, 0.3f), 0.02f, Silver, 5f, 5f, 3f);
		}
	}

	private static Vector3 Curve(Vector3[] p, int i, float u)
	{
		Vector3 vector = p[i];
		Vector3 vector2 = p[i + 1];
		Vector3 vector3 = ((i > 0) ? p[i - 1] : (vector * 2f - vector2));
		Vector3 vector4 = ((i + 2 < p.Length) ? p[i + 2] : (vector2 * 2f - vector));
		float num = u * u;
		float num2 = num * u;
		return (vector * 2f + (vector2 - vector3) * u + (vector3 * 2f - vector * 5f + vector2 * 4f - vector4) * num + (vector * 3f - vector3 - vector2 * 3f + vector4) * num2) * 0.5f;
	}

	private void Layer(string tex, bool add, Vector3[] inner, Vector3[] outer, float width, Color c, float strength, float alpha, float life, int order, Transform carry)
	{
		Piece piece = Take(strip: true, tex, add, life, order);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		piece.tr.localScale = Vector3.one;
		int num = inner.Length;
		Vector3 mid = Vector3.zero;
		bool core = width < 0.5f;
		Vector3 origin = (carry ? carry.position : Vector3.zero);
		float num2 = UnityEngine.Random.Range(0f, 6f);
		for (int i = 0; i < 44; i++)
		{
			float num3 = (float)i / 43f;
			float num4 = num3 * (float)(num - 1);
			int num5 = Mathf.Min((int)num4, num - 2);
			float u = num4 - (float)num5;
			Vector3 vector = Curve(outer, num5, u);
			Vector3 b = Curve(inner, num5, u);
			float num6 = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(MathF.PI * Mathf.Pow(num3, 1.9f))), 0.9f) * (core ? 1f : (0.74f + 0.1f * Mathf.Sin(num3 * 11f + num2)));
			piece.src0[i] = vector;
			piece.src1[i] = Vector3.Lerp(vector, b, width * num6);
			if (core)
			{
				piece.src0[i] = Vector3.LerpUnclamped(vector, b, (0f - width) * 0.5f * num6);
			}
			mid += vector / 44f;
			float x = (core ? Mathf.Lerp(0.1f, 0.9f, num3) : (num3 * 0.9f + 0.05f));
			piece.uv[i * 2] = new Vector2(x, core ? 1f : 0.985f);
			piece.uv[i * 2 + 1] = new Vector2(x, core ? 0f : Mathf.Max(0.02f, 0.985f - num6));
		}
		piece.own.uv = piece.uv;
		piece.step = (Piece p, float k) =>
		{
			Vector3 vector2 = (carry ? ((carry.position - origin) * 0.35f) : Vector3.zero);
			float num7 = p.age / 0.055f;
			float num8 = Mathf.Clamp01((p.age - 0.04f) / (p.life - 0.04f));
			num8 = num8 * num8 * (3f - 2f * num8) * 1.15f;
			for (int j = 0; j < 44; j++)
			{
				float num9 = (float)j / 43f;
				float a = Mathf.Clamp01((num7 - num9) * 5f + 0.2f) * Mathf.Clamp01((num9 - num8 * 0.9f + 0.1f) * 5f) * (1f - k * k) * (0.35f + 0.65f * Mathf.Clamp01(num9 * 1.7f));
				float num10 = Mathf.Clamp01(1.15f - (num9 - 0.62f) * (num9 - 0.62f) * 5f) * (1f - 0.7f * k);
				Color color = (add ? new Color(0.3f + 0.7f * num10, 0.42f + 0.58f * num10, 1f, a) : new Color(1f, 1f, 1f, a));
				Vector3 vector3 = (p.src0[j] - p.src1[j]) * (0.1f * Out(k * 1.6f));
				p.v[j * 2] = p.src0[j] + vector3 + vector2;
				p.v[j * 2 + 1] = p.src1[j] + vector3 * 0.4f + vector2;
				p.col[j * 2] = color;
				if (!core)
				{
					color.a *= 0.12f;
				}
				p.col[j * 2 + 1] = color;
			}
			p.own.vertices = p.v;
			p.own.colors = p.col;
			p.own.bounds = new Bounds(mid + vector2, Vector3.one * 8f);
			Paint(p.mr, c, strength, alpha);
		};
		piece.step(piece, 0f);
	}

	public void Cross(Vector3 pos, Quaternion facing, float size, Color c, int strokes, float clock = 1f)
	{
		if (clock > 0f)
		{
			Clock clock2 = Dial(pos + facing * Vector3.forward * 0.25f, facing, size * 0.52f * clock, 0.42f, c, full: true);
			clock2.fadeIn = 0.07f;
			clock2.fadeOut = 0.3f;
			clock2.strength = 2.1f;
			clock2.speed = 5f;
			clock2.hour = 300f;
			clock2.minute = 60f;
		}
		for (int i = 0; i < strokes; i++)
		{
			float z;
			if (strokes != 2)
			{
				z = (float)i * 180f / (float)strokes + 14f;
			}
			else
			{
				z = ((i == 0) ? 38f : (-38f));
			}
			Vector3 vector = facing * (Quaternion.Euler(0f, 0f, z) * Vector3.right);
			Piece q = Quad("line", pos, cameraRotation, 1f, 0.34f, null, add: false, 7);
			Stroke(q, vector, size * 2.5f, 0.26f, Ink, 1f, 0.85f);
			Cut(pos, vector, size * 1.25f, 0.13f, 0.32f, c, 3.4f, 0.25f);
			Cut(pos, vector, size * 1.4f, 0.042f, 0.3f, Silver, 9f, 0.35f);
			for (int j = -1; j <= 1; j += 2)
			{
				Glint(pos + vector * size * 0.85f * j, 0.34f, Silver, 4f);
			}
		}
		Glint(pos, size * 0.7f, Silver, 4f, 0.26f);
	}

	private void Stroke(Piece q, Vector3 along, float len, float width, Color c, float strength, float alpha)
	{
		q.step = (Piece p, float k) =>
		{
			Vector3 vector = Vector3.Cross((p.pos - cameraPosition).normalized, along);
			p.tr.rotation = Quaternion.LookRotation(Vector3.Cross(along, vector), vector);
			float num = Out(p.age / 0.07f);
			p.tr.localScale = new Vector3(len * 0.5f * num, width * (1f - 0.6f * k), 1f);
			Paint(p.mr, c, strength, alpha * (1f - k * k));
		};
		q.step(q, 0f);
	}

	public void Thrust(Vector3 tip, Vector3 dir, float len, Color c)
	{
		Quaternion rot = Quaternion.LookRotation(dir);
		Cut(tip - dir * len * 0.15f, dir, len * 0.62f, 0.11f, 0.2f, c, 3.2f);
		Cut(tip, dir, len * 0.45f, 0.035f, 0.16f, Silver, 7f);
		Ring(tip - dir * 0.15f, rot, 0.05f, 0.3f, 0.2f, c, 2f);
		Ring(tip + dir * 0.18f, rot, 0.03f, 0.17f, 0.24f, Silver, 2f);
	}

	public void Impact(Vector3 pos, Vector3 along, float power, Color c)
	{
		if (power < 0.5f)
		{
			Cut(pos, along, 0.55f, 0.035f, 0.16f, c, 4f);
			for (int i = 0; i < 4; i++)
			{
				sparks.Add(pos, along.normalized * 2f + UnityEngine.Random.onUnitSphere * 4f, UnityEngine.Random.Range(0.16f, 0.4f), 0.016f, (i % 2 == 0) ? Silver : c, 4f, 7f, 2.2f);
			}
			return;
		}
		Glint(pos, 0.55f * power, Silver, 4.5f, 0.2f);
		Glow(pos, 0.5f * power, c, 1.3f, 0.22f);
		Cut(pos, along, 0.95f * power, 0.05f, 0.2f, Silver, 6f);
		int num = (int)(7f * power);
		for (int j = 0; j < num; j++)
		{
			Vector3 vel = (along.normalized * UnityEngine.Random.Range(1.5f, 5.5f) + UnityEngine.Random.onUnitSphere * 2.6f) * Mathf.Sqrt(power);
			sparks.Add(pos, vel, UnityEngine.Random.Range(0.16f, 0.4f), 0.018f, (j % 3 == 0) ? Silver : c, 5f, 7f, 2.2f);
		}
	}

	public void Burst(Vector3 pos, int n, float speed, Color c, float life, float size = 0.02f, float strength = 5f, float gravity = 4f)
	{
		for (int i = 0; i < n; i++)
		{
			sparks.Add(pos, UnityEngine.Random.onUnitSphere * speed * UnityEngine.Random.Range(0.35f, 1f), life * UnityEngine.Random.Range(0.5f, 1.1f), size, (i % 4 == 0) ? Silver : c, strength, gravity, 2f);
		}
	}

	public void Shatter(Vector3 centre, int n, float radius, float speed, Color c)
	{
		for (int i = 0; i < n; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y) * 0.8f;
			shards.Add(centre + onUnitSphere * radius * UnityEngine.Random.Range(0.5f, 1f), onUnitSphere * speed * UnityEngine.Random.Range(0.4f, 1f) + Vector3.up * 1.2f, UnityEngine.Random.Range(0.6f, 1.25f), UnityEngine.Random.Range(0.05f, 0.22f), (i % 5 == 0) ? Silver : c, 2f, 6f, 1.6f);
		}
	}

	public Clock Dial(Vector3 pos, Quaternion rot, float radius, float life, Color c, bool full)
	{
		Clock k = new Clock
		{
			pos = pos,
			rot = rot,
			radius = radius,
			life = life,
			color = c,
			hands = full
		};
		Action<Piece, float> step = null;
		float life2 = 0f;
		k.parts = ((!full) ? new Piece[2]
		{
			Quad("dial", pos, rot, 0f, life2, step, add: true, 3),
			Quad("star", pos, rot, 0f, life2, step, add: true, 3)
		} : new Piece[6]
		{
			Quad("dial", pos, rot, 0f, life2, step, add: true, 3),
			Quad("star", pos, rot, 0f, life2, step, add: true, 3),
			Quad("gear", pos, rot, 0f, life2, step, add: true, 3),
			Quad("hand_h", pos, rot, 0f, life2, step, add: true, 4),
			Quad("hand_m", pos, rot, 0f, life2, step, add: true, 4),
			Quad("glow", pos, rot, 0f, life2, step, add: true, 1)
		});
		k.parts[0].step = (Piece p, float _) =>
		{
			Drive(k);
		};
		Drive(k);
		return k;
	}

	private void Drive(Clock k)
	{
		k.age = k.parts[0].age;
		k.tick?.Invoke(k);
		if ((bool)k.follow)
		{
			k.pos = k.follow.position + k.offset;
		}
		float num = ((k.life > 0f) ? Mathf.Clamp01((k.life - k.age) / k.fadeOut) : 1f);
		float num2 = Out(k.age / k.fadeIn);
		float num3 = k.alpha * num2 * num * num;
		if ((k.life > 0f && k.age >= k.life) || k.dead)
		{
			Piece[] parts = k.parts;
			for (int i = 0; i < parts.Length; i++)
			{
				parts[i].dead = true;
			}
			return;
		}
		float num4 = k.radius * (0.55f + 0.45f * num2) * (1f + 0.12f * (1f - num));
		float num5 = k.age * k.speed;
		Set(k.parts[0], k, num4, (0f - num5) * 8f + (1f - num2) * 70f, 0f, k.color, k.strength, num3);
		Set(k.parts[1], k, num4 * 0.62f, num5 * 24f - (1f - num2) * 120f, 0.012f, k.color, k.strength * 0.9f, num3 * 0.9f);
		if (k.hands)
		{
			Set(k.parts[2], k, num4 * 0.3f, (0f - num5) * 40f, 0.02f, Gold, k.strength * 0.55f, num3 * 0.7f);
			Set(k.parts[3], k, num4 * 0.98f, 0f - k.hour, 0.03f, Silver, 0.55f + k.strength * 0.3f, num3);
			Set(k.parts[4], k, num4 * 1.02f, 0f - k.minute, 0.04f, Silver, 0.55f + k.strength * 0.3f, num3);
			Set(k.parts[5], k, num4 * 1.25f, 0f, -0.01f, k.color, 0.28f * k.strength, num3 * 0.6f);
		}
	}

	private void Set(Piece p, Clock k, float s, float deg, float lift, Color c, float st, float a)
	{
		p.tr.position = k.pos - k.rot * Vector3.forward * lift;
		p.tr.rotation = k.rot * Quaternion.AngleAxis(deg, Vector3.forward);
		p.tr.localScale = Vector3.one * s;
		Paint(p.mr, c, st, a);
	}
}
