// Fx.cs (Reimu): Draws her visual effects.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReimuHakurei;

public class Fx
{
	public class Seal
	{
		public Vector3 pos;

		public Quaternion rot;

		public float radius;

		public float age;

		public float life;

		public float fadeIn = 0.14f;

		public float fadeOut = 0.3f;

		public float strength = 1.6f;

		public float alpha = 1f;

		public float speed = 1f;

		public bool dead;

		public Color color;

		public Color second;

		public Transform follow;

		public Vector3 offset;

		public Piece[] parts;

		public Action<Seal> tick;

		public void End(float seconds)
		{
			if (life <= 0f || life > age + seconds)
			{
				fadeOut = seconds;
				life = age + seconds;
			}
		}
	}

	public class Orb
	{
		public Vector3 pos;

		public float radius;

		public Quaternion turned = Quaternion.identity;

		public Vector3 axis = new Vector3(0.25f, 1f, 0.1f);

		public float spin = 220f;

		public float alpha = 1f;

		public float brightness = 1f;

		public string picture = "orb";

		internal string painted = "orb";

		public Color aura = Vermilion;

		public float auraStrength = 1.5f;

		public bool roped;

		public Transform body;

		public float bodySize = 1f;

		public float age;

		public bool dead;

		public Action<Orb> tick;

		internal Piece ball;

		internal Piece shell;

		internal Piece glow;

		internal Piece ropeBack;

		internal Piece ropeFront;

		internal float asked = -1f;
	}

	public class Border
	{
		public Vector3 pos;

		public Quaternion rot;

		public float size;

		public float age;

		public float life;

		public bool dead;

		public float struck = -9f;

		public Vector3 struckAt;

		public float fade = 0.3f;

		public float alpha = 1f;

		public Action<Border> tick;

		internal Piece[] parts;

		public bool Stands
		{
			get
			{
				if (!dead)
				{
					return age < life - 0.12f;
				}
				return false;
			}
		}
	}

	private struct Beam
	{
		public Vector3 way;

		public float starts;

		public float every;

		public float length;

		public float width;

		public Color color;
	}

	public enum Shape
	{
		Quad,
		Strip,
		Dome,
		Band,
		Sheet,
		Globe
	}

	public class Piece
	{
		public GameObject go;

		public Transform tr;

		public MeshRenderer mr;

		public Shape shape;

		public Mesh own;

		public float age;

		public float life;

		public bool dead;

		public Action<Piece, float> step;

		public Action done;

		public Transform follow;

		public Vector3 offset;

		public Vector3 pos;

		public Quaternion rot;

		public bool ink;

		public bool face;

		public float roll;

		public Vector3[] v;

		public Vector2[] uv;

		public Color[] col;

		public Vector3[] src0;

		public Vector3[] src1;

		public float floor = -9999f;

		public Color shade;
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

		private readonly P[] a;

		public int n;

		private readonly Vector3[] v;

		private readonly Color[] col;

		private readonly Mesh m;

		private readonly Fx fx;

		private readonly bool streak;

		private readonly bool leaf;

		private readonly float full;

		private int shown;

		public Field(Fx f, string picture, bool add, int max)
		{
			fx = f;
			streak = picture == "line";
			leaf = !add;
			full = (add ? 6f : 1f);
			a = new P[max];
			v = new Vector3[max * 4];
			col = new Color[max * 4];
			GameObject gameObject = new GameObject("reimu " + picture + " field");
			gameObject.transform.SetParent(f.holder, worldPositionStays: false);
			m = new Mesh();
			m.MarkDynamic();
			m.vertices = v;
			m.uv = QuadCorners(max);
			m.colors = col;
			m.triangles = QuadTriangles(max);
			m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
			gameObject.AddComponent<MeshFilter>().sharedMesh = m;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = f.MaterialFor(picture, add);
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
			meshRenderer.sortingOrder = (add ? 8 : 5);
			f.Paint(meshRenderer, Color.white, full, 1f);
		}

		public void Add(Vector3 p, Vector3 vel, float life, float size, Color c, float strength, float gravity, float drag)
		{
			if (n < a.Length)
			{
				a[n++] = new P
				{
					p = p,
					v = vel,
					life = life,
					size = size,
					c = c,
					st = strength / full,
					g = gravity,
					drag = drag,
					roll = Range(0f, 360f),
					spin = Range(-500f, 500f) * (leaf ? 0.5f : 1f)
				};
			}
		}

		public void Update(float dt)
		{
			if (n == 0 && shown == 0)
			{
				return;
			}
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
				reference.v *= Mathf.Exp((0f - reference.drag) * dt);
				reference.v.y -= reference.g * dt;
				if (leaf)
				{
					float num = Mathf.Sin(reference.age * 3.1f + reference.spin) * 0.9f;
					reference.p += (vector * num + vector2 * (-0.15f * num * num)) * dt;
				}
				reference.p += reference.v * dt;
				reference.roll += reference.spin * dt;
				float num2 = reference.age / reference.life;
				float num3 = Mathf.Clamp01(num2 / 0.08f) * (leaf ? Mathf.Clamp01((1f - num2) * 4f) : (1f - num2 * num2));
				Color color = new Color(reference.c.r * reference.st, reference.c.g * reference.st, reference.c.b * reference.st, num3);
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
					if (leaf)
					{
						vector3 *= 0.3f + 0.7f * Mathf.Abs(Mathf.Sin(reference.age * 4.3f + reference.spin * 0.7f));
						float num6 = 0.8f + 0.2f * Mathf.Sin(reference.age * 4.3f + reference.spin * 0.7f);
						color.r *= num6;
						color.g *= num6;
						color.b *= num6;
					}
				}
				int num7 = i * 4;
				v[num7] = reference.p - vector3 - vector4;
				v[num7 + 1] = reference.p + vector3 - vector4;
				v[num7 + 2] = reference.p - vector3 + vector4;
				v[num7 + 3] = reference.p + vector3 + vector4;
				col[num7] = (col[num7 + 1] = (col[num7 + 2] = (col[num7 + 3] = color)));
			}
			for (int j = n * 4; j < shown * 4; j++)
			{
				v[j] = Vector3.zero;
			}
			shown = n;
			m.vertices = v;
			m.colors = col;
		}
	}

	private const float WhiteFrame = 0.1f;

	private const float BlackFrame = 0.15f;

	private const float InkRunsOff = 0.17f;

	public const float ImpactLasts = 0.25f;

	private const float InkLasts = 0.42000002f;

	private const int InkOrder = 40;

	private const int CutOutOrder = 46;

	private const float NearlyStill = 0.04f;

	private static readonly Color InkBlack;

	public float cameraOpening = 42f;

	public float cameraShape = 1.7777778f;

	public float cameraNear = 0.2f;

	public Action<Vector3, float> cutOut;

	public Action<Color, Color, Color> showCutOuts;

	public Action putCutOutsAway;

	public Transform her;

	private float impactAge = -1f;

	private Color impactColor;

	private Vector3 impactAt;

	public const float SecondWave = 0.6f;

	private const float SphereBursts = 0.2f;

	private const float SphereStands = 1.05f;

	public const float SphereGone = 1.65f;

	private static readonly Vector3 SkyLight;

	private const float EdgeAt = 0.97f;

	public static readonly Color Vermilion;

	public static readonly Color Crimson;

	public static readonly Color Paper;

	public static readonly Color Gold;

	public static readonly Color Rose;

	public static readonly Color Violet;

	public static readonly Color Sky;

	public static readonly Color Jade;

	public static readonly Color Ink;

	public static readonly Quaternion Floor;

	private readonly Transform holder;

	private readonly Func<string, Texture2D> load;

	private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private readonly List<Piece> active = new List<Piece>();

	private readonly Stack<Piece>[] pools = new Stack<Piece>[6]
	{
		new Stack<Piece>(),
		new Stack<Piece>(),
		new Stack<Piece>(),
		new Stack<Piece>(),
		new Stack<Piece>(),
		new Stack<Piece>()
	};

	private readonly Mesh quad;

	private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

	private readonly int tint = Shader.PropertyToID("_TintColor");

	public Vector3 cameraPosition;

	public Quaternion cameraRotation = Quaternion.identity;

	private const int StripSegments = 44;

	private const int DomeRings = 11;

	private const int DomeSides = 52;

	private const int BandSegments = 56;

	private const int SheetSide = 13;

	private const int GlobeRings = 24;

	private const int GlobeSides = 48;

	private const float Melt = 0.75f;

	public Func<Vector3, float> ground;

	private static readonly int[] stripTriangles;

	private static readonly int[] bandTriangles;

	private static readonly Vector3[] domePoints;

	private static readonly int[] domeTriangles;

	private static readonly Vector3[] sheetPoints;

	private static readonly Vector2[] sheetCorners;

	private static readonly int[] sheetTriangles;

	private static readonly Vector3[] globePoints;

	private static readonly Vector2[] globeCorners;

	private static readonly int[] globeTriangles;

	private readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();

	private static readonly Vector3 LightFrom;

	public readonly Field sparks;

	public readonly Field motes;

	public readonly Field petals;

	public readonly Field scraps;

	public readonly Papers papers;

	public readonly Streaks rays;

	public bool Impacting => impactAge >= 0f;

	public float Stillness
	{
		get
		{
			if (Impacting)
			{
				return Mathf.Lerp(0.04f, 1f, RunOff * RunOff);
			}
			return 1f;
		}
	}

	private float RunOff => Mathf.Clamp01((impactAge - 0.25f) / 0.17f);

	private float InkDepth => Mathf.Max(0.45f, cameraNear * 1.6f);

	private float HalfHeight => InkDepth * Mathf.Tan(cameraOpening * 0.5f * (MathF.PI / 180f));

	public float EdgeWidth => HalfHeight * 0.0085f;

	public Material CutOutMaterial => MaterialFor("white", add: false, behind: false, ink: true);

	public int ActiveCount => active.Count;

	public void ImpactFrame(Vector3 at, float reach, Color color)
	{
		if (Impacting)
		{
			return;
		}
		impactAge = 0f;
		impactAt = at;
		impactColor = color;
		cutOut?.Invoke(at, reach);
		float spin = Range(0f, 360f);
		Quad("white", cameraPosition, cameraRotation, 1f, 0.42000002f, (Piece p, float _) =>
		{
			Lie(p, Vector2.zero, HalfHeight * cameraShape * 1.3f, 0f);
			Paint(p.mr, White(p) ? Color.white : InkBlack, White(p) ? 1.25f : 1f, 1f - Smooth(RunOff * 1.5f));
		}, add: false, 40);
		Piece piece = Take(Shape.Band, "impact_lines", add: false, 0.42000002f, 41);
		piece.step = (Piece p, float _) =>
		{
			Lie(p, OnScreen(at), 1f, White(p) ? spin : (spin + 137f));
			ShapeInk(p, HalfHeight * ((White(p) ? 0.1f : 0.02f) + 1.5f * RunOff), HalfHeight * (4.6f + 2.5f * RunOff));
			Paint(p.mr, White(p) ? InkBlack : Color.white, White(p) ? 1f : 1.25f, 1f - Smooth(RunOff));
		};
		piece.step(piece, 0f);
		for (int num = 0; num < 3; num++)
		{
			int n = num;
			Quad("impact_star", cameraPosition, cameraRotation, 1f, 0.42000002f, (Piece p, float _) =>
			{
				bool flag = White(p);
				float num2 = ((n == 0) ? 1.06f : ((n == 1) ? 0.74f : 0.42f)) * (flag ? 1f : 1.28f) * (1f + 0.7f * (flag ? p.age : (p.age - 0.1f)) + 0.9f * RunOff);
				Lie(p, OnScreen(at), HalfHeight * num2, spin * (float)(n + 1) + (flag ? 0f : 71f));
				bool flag2 = (n == 0) & flag;
				Color c = (flag2 ? InkBlack : ((n + ((!flag) ? 1 : 0) == 2) ? impactColor : Color.white));
				Paint(p.mr, c, flag2 ? 1f : 1.25f, 1f - Smooth(RunOff * 1.15f));
			}, add: false, 42 + n);
		}
	}

	private static bool White(Piece p)
	{
		return p.age < 0.1f;
	}

	private float PassImpact(float dt)
	{
		if (!Impacting)
		{
			return dt;
		}
		impactAge += dt;
		if (impactAge >= 0.42000002f)
		{
			impactAge = -1f;
			putCutOutsAway?.Invoke();
			return dt;
		}
		bool flag = impactAge < 0.1f;
		bool flag2 = (bool)her && (OnScreen(her.position) - OnScreen(impactAt)).magnitude < HalfHeight * 0.85f;
		if (RunOff > 0.12f)
		{
			putCutOutsAway?.Invoke();
		}
		else
		{
			showCutOuts?.Invoke((flag | flag2) ? InkBlack : impactColor, InkBlack, flag ? impactColor : Color.white);
		}
		return dt * Stillness;
	}

	private Vector2 OnScreen(Vector3 at)
	{
		Vector3 vector = Quaternion.Inverse(cameraRotation) * (at - cameraPosition);
		if (vector.z < 0.2f)
		{
			return new Vector2(0f, (0f - HalfHeight) * 0.6f);
		}
		float num = HalfHeight * 0.86f;
		return new Vector2(Mathf.Clamp(vector.x / vector.z * InkDepth, (0f - num) * cameraShape, num * cameraShape), Mathf.Clamp(vector.y / vector.z * InkDepth, 0f - num, num));
	}

	private void Lie(Piece p, Vector2 at, float size, float roll)
	{
		p.tr.position = cameraPosition + cameraRotation * new Vector3(at.x, at.y, InkDepth);
		p.tr.rotation = cameraRotation * Quaternion.AngleAxis(roll, Vector3.forward);
		p.tr.localScale = Vector3.one * size;
	}

	private void ShapeInk(Piece p, float inner, float outer)
	{
		for (int i = 0; i < 56; i++)
		{
			float num = (float)i / 55f;
			Vector3 vector = new Vector3(Mathf.Cos(num * MathF.PI * 2f), Mathf.Sin(num * MathF.PI * 2f), 0f);
			p.v[i * 2] = vector * inner;
			p.v[i * 2 + 1] = vector * outer;
			p.uv[i * 2] = new Vector2(num, 0.01f);
			p.uv[i * 2 + 1] = new Vector2(num, 0.99f);
			p.col[i * 2] = (p.col[i * 2 + 1] = Color.white);
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(Vector3.zero, Vector3.one * (outer * 2f));
	}

	public float FlattenBy(float far)
	{
		return InkDepth * 0.98f / Mathf.Max(far, InkDepth);
	}

	public int CutOutPlace(bool hers, bool edge)
	{
		return 46 + (hers ? 2 : 0) + ((!edge) ? 1 : 0);
	}

	public void Brush(Vector3[] inner, Vector3[] outer, Color c, float life, float strength, Transform carry = null)
	{
		inner = Unfold(inner, outer);
		Layer("brush_ink", add: false, inner, outer, 1f, Ink, 1f, 0.92f, life * 1.25f, 2, carry);
		Layer("brush", add: true, inner, outer, 1f, c, strength, 1f, life, 6, carry);
		Layer("line", add: true, inner, outer, 0.11f, Paper, strength * 1.9f, 1f, life * 0.8f, 7, carry);
		int num = outer.Length;
		for (int i = 0; i < 4; i++)
		{
			int num2 = UnityEngine.Random.Range(num / 3, num - 1);
			Vector3 normalized = (outer[num2 + 1] - outer[num2]).normalized;
			scraps.Add(Vector3.Lerp(inner[num2], outer[num2], 0.8f), normalized * Range(1.5f, 4f) + Vector3.up * 0.8f, Range(0.35f, 0.7f), Range(0.022f, 0.042f), Paper, 1f, 2.5f, 3f);
			motes.Add(outer[num2], normalized * Range(1f, 3f), Range(0.2f, 0.4f), Range(0.016f, 0.03f), Vermilion, 5f, 0f, 3f);
		}
	}

	public void Sweep(Vector3[] inner, Vector3[] outer, float life, Transform carry)
	{
		inner = Unfold(inner, outer);
		Layer("brush_ink", add: false, inner, outer, 1f, Ink, 1f, 0.5f, life, 2, carry);
		Layer("brush", add: true, inner, outer, 1f, Paper, 1.3f, 0.9f, life, 6, carry);
		Layer("line", add: true, inner, outer, 0.14f, Paper, 1.8f, 0.7f, life * 0.8f, 7, carry);
	}

	private Vector3[] Unfold(Vector3[] inner, Vector3[] outer)
	{
		int num = outer.Length;
		Vector3[] array = new Vector3[num];
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			Vector3 rhs = outer[Mathf.Min(num - 1, i + 1)] - outer[Mathf.Max(0, i - 1)];
			array[i] = Vector3.Cross(outer[i] - cameraPosition, rhs).normalized;
			if (i > 0 && Vector3.Dot(array[i], array[i - 1]) < 0f)
			{
				array[i] = -array[i];
			}
			num2 += Vector3.Dot(inner[i] - outer[i], array[i]);
		}
		num2 = ((num2 < 0f) ? (-1f) : 1f);
		Vector3[] array2 = new Vector3[num];
		for (int j = 0; j < num; j++)
		{
			Vector3 lhs = inner[j] - outer[j];
			float magnitude = lhs.magnitude;
			float num3 = Vector3.Dot(lhs, array[j]) * num2;
			if (num3 < magnitude * 0.62f)
			{
				lhs += array[j] * (num2 * (magnitude * 0.62f - num3));
			}
			array2[j] = outer[j] + lhs.normalized * magnitude;
		}
		return array2;
	}

	public void Thud(Vector3 pos, Vector3 dir, float power, Color c)
	{
		dir = ((dir.sqrMagnitude > 0.001f) ? dir.normalized : (cameraRotation * Vector3.forward));
		Quaternion rot = Quaternion.LookRotation(dir);
		pos = InFront(pos, 0.45f);
		Glint(pos, 0.8f * power, Paper, 4.5f, 0.2f, 60f);
		Glow(pos, 0.55f * power, c, 1.2f, 0.24f);
		Ring(pos, cameraRotation, 0.08f, 0.85f * power, 0.28f, c, 2.6f, "brush_ring");
		Ring(pos + dir * 0.12f, rot, 0.1f, 1.2f * power, 0.34f, Paper, 1.7f);
		for (int i = 0; i < 6; i++)
		{
			scraps.Add(pos, (dir * Range(1f, 4f) + UnityEngine.Random.onUnitSphere * 2.6f + Vector3.up) * power, Range(0.4f, 0.8f), Range(0.02f, 0.04f), Paper, 1f, 4f, 3f);
			sparks.Add(pos, (dir * 2f + UnityEngine.Random.onUnitSphere * 5f) * power, Range(0.14f, 0.32f), 0.02f, (i % 2 == 0) ? c : Paper, 5f, 5f, 3f);
		}
	}

	public void Impact(Vector3 pos, Vector3 along, float power, Color c)
	{
		along = along.normalized;
		pos = InFront(pos, 0.5f);
		if (power < 0.5f)
		{
			Glint(pos, 0.26f, c, 3.4f, 0.14f);
			for (int i = 0; i < 3; i++)
			{
				sparks.Add(pos, UnityEngine.Random.onUnitSphere * 3.6f, Range(0.14f, 0.3f), 0.016f, (i == 0) ? Paper : c, 4f, 6f, 2.2f);
			}
			return;
		}
		Glint(pos, 0.5f * power, Paper, 4.5f, 0.2f);
		Glow(pos, 0.5f * power, c, 1.4f, 0.24f);
		Cut(pos, along, 1.25f * power, 0.085f * power, 0.26f, c, 2.6f);
		Cut(pos, along, 1.1f * power, 0.022f, 0.2f, Paper, 3.2f);
		int num = (int)(6f * power);
		for (int j = 0; j < num; j++)
		{
			Vector3 vel = (along * Range(1.5f, 5.5f) + UnityEngine.Random.onUnitSphere * 2.6f) * Mathf.Sqrt(power);
			sparks.Add(pos, vel, Range(0.16f, 0.4f), 0.018f, (j % 3 == 0) ? Paper : c, 5f, 7f, 2.2f);
		}
	}

	public void Burst(Vector3 pos, int n, float speed, Color c, float life, float size = 0.02f, float strength = 5f, float gravity = 4f)
	{
		for (int i = 0; i < n; i++)
		{
			sparks.Add(pos, UnityEngine.Random.onUnitSphere * speed * Range(0.35f, 1f), life * Range(0.5f, 1.1f), size, (i % 4 == 0) ? Paper : c, strength, gravity, 2f);
		}
	}

	public void Petals(Vector3 centre, int n, float radius, float speed, float life = 1.8f)
	{
		for (int i = 0; i < n; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y) * 0.8f;
			petals.Add(centre + onUnitSphere * radius * Range(0.2f, 1f), onUnitSphere * speed * Range(0.3f, 1f) + Vector3.up * 0.5f, life * Range(0.6f, 1.15f), Range(0.028f, 0.055f), Color.white, 1f, 0.75f, 2.2f);
		}
	}

	public void Scraps(Vector3 centre, int n, float speed, float life = 1f)
	{
		for (int i = 0; i < n; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y);
			scraps.Add(centre + onUnitSphere * 0.1f, onUnitSphere * speed * Range(0.4f, 1f), life * Range(0.6f, 1.1f), Range(0.03f, 0.07f), Paper, 1f, 2.2f, 2.4f);
		}
	}

	public Seal Rune(Vector3 pos, Quaternion rot, float radius, float life, Color c, bool full = true)
	{
		Seal s = new Seal
		{
			pos = pos,
			rot = rot,
			radius = radius,
			life = life,
			color = c,
			second = Paper
		};
		s.parts = new Piece[full ? 5 : 2];
		s.parts[0] = Quad("seal_outer", pos, rot, 0f, 0f, null, add: true, 3, radius);
		s.parts[1] = Quad(full ? "seal_inner" : "glow", pos, rot, 0f, 0f, null, add: true, (!full) ? 1 : 3, radius);
		if (full)
		{
			s.parts[2] = Quad("taiji", pos, rot, 0f, 0f, null, add: true, 4, radius * 0.3f);
			s.parts[3] = Quad("glow", pos, rot, 0f, 0f, null, add: true, 1, radius);
			s.parts[4] = Quad("glow", pos, rot, 0f, 0f, null, add: false, 1, radius);
		}
		s.parts[0].step = (Piece p, float _) =>
		{
			Drive(s);
		};
		Drive(s);
		return s;
	}

	private void Drive(Seal s)
	{
		s.age = s.parts[0].age;
		s.tick?.Invoke(s);
		if ((bool)s.follow)
		{
			s.pos = s.follow.position + s.offset;
		}
		if ((s.life > 0f && s.age >= s.life) || s.dead)
		{
			Piece[] parts = s.parts;
			for (int i = 0; i < parts.Length; i++)
			{
				parts[i].dead = true;
			}
			return;
		}
		float num = ((s.life > 0f) ? Mathf.Clamp01((s.life - s.age) / s.fadeOut) : 1f);
		float x = Mathf.Clamp01(s.age / s.fadeIn);
		float num2 = s.alpha * Smooth(x) * num * num;
		float num3 = s.radius * (0.45f + 0.55f * Snap(x)) * (1f + 0.14f * (1f - num));
		float num4 = s.age * s.speed;
		Set(s.parts[0], s, num3, (0f - num4) * 14f + (1f - Out(x)) * 80f, 0f, s.color, s.strength, num2);
		if (s.parts.Length == 2)
		{
			Set(s.parts[1], s, num3 * 1.15f, 0f, -0.01f, s.color, 0.22f * s.strength, num2 * 0.7f);
			return;
		}
		Set(s.parts[1], s, num3 * 0.745f, num4 * 26f - (1f - Out(x)) * 130f, 0.012f, s.color, s.strength * 0.85f, num2 * 0.9f);
		Set(s.parts[2], s, num3 * 0.3f, num4 * 44f, 0.02f, s.second, s.strength * 0.55f, num2);
		Set(s.parts[3], s, num3 * 1.2f, 0f, -0.01f, s.color, 0.26f * s.strength, num2 * 0.65f);
		Set(s.parts[4], s, num3 * 1.25f, 0f, -0.02f, Ink, 1f, num2 * 0.55f);
	}

	private void Set(Piece p, Seal s, float size, float deg, float lift, Color c, float strength, float a)
	{
		p.tr.position = s.pos - s.rot * Vector3.forward * lift;
		p.tr.rotation = s.rot * Quaternion.AngleAxis(deg, Vector3.forward);
		p.tr.localScale = Vector3.one * size;
		Paint(p.mr, c, strength, a);
		MeltIntoGround(p);
	}

	public Orb YinYang(Vector3 pos, float radius, Color aura, bool roped = false)
	{
		Orb o = new Orb
		{
			pos = pos,
			radius = radius,
			aura = aura,
			roped = roped
		};
		o.turned = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up);
		o.glow = Take(Shape.Sheet, "glow", add: true, 0f, -1);
		o.ball = Take(Shape.Dome, "orb", add: false, 0f, 4);
		o.shell = Take(Shape.Dome, "white", add: true, 0f, 6);
		if (roped)
		{
			o.ropeBack = Take(Shape.Band, "rope", add: false, 0f, 3);
			o.ropeFront = Take(Shape.Band, "rope", add: false, 0f, 5);
		}
		o.ball.step = (Piece p, float _) =>
		{
			Drive(o);
		};
		Drive(o);
		return o;
	}

	private void Drive(Orb o)
	{
		float num = o.ball.age - o.age;
		o.age = o.ball.age;
		o.tick?.Invoke(o);
		if (o.dead)
		{
			o.ball.dead = (o.shell.dead = (o.glow.dead = true));
			if (o.roped)
			{
				o.ropeBack.dead = (o.ropeFront.dead = true);
			}
			if ((bool)o.body)
			{
				o.body.gameObject.SetActive(value: false);
			}
			return;
		}
		o.turned = Quaternion.AngleAxis(o.spin * num, o.axis) * o.turned;
		if ((bool)o.body)
		{
			o.body.position = o.pos;
			o.body.rotation = Quaternion.identity;
			o.body.localScale = Vector3.one * (o.radius / o.bodySize);
			Paint(o.ball.mr, Color.white, 1f, 0f);
			Paint(o.shell.mr, Color.white, 1f, 0f);
			Paint(o.glow.mr, Color.white, 1f, 0f);
			return;
		}
		if (o.painted != o.picture)
		{
			o.painted = o.picture;
			o.ball.mr.sharedMaterial = MaterialFor(o.picture, add: false);
		}
		PaintBall(o.ball, o.pos, o.radius, o.turned, o.brightness);
		Paint(o.ball.mr, Color.white, 1f, o.alpha);
		PaintShell(o.shell, o.pos, o.radius * 1.1f, 1.9f, 0.05f);
		float num2 = 1f / (0.55f + 0.6f * (o.aura.r + o.aura.g + o.aura.b));
		Paint(o.shell.mr, o.aura, o.auraStrength * 1.25f * num2, o.alpha);
		if (o.age - o.asked > 0.1f)
		{
			o.asked = o.age;
			o.glow.floor = FloorBelow(o.pos);
		}
		o.glow.tr.position = (o.glow.pos = o.pos);
		o.glow.tr.rotation = Facing(o.pos);
		o.glow.tr.localScale = Vector3.one * (o.radius * (2.35f + 0.1f * Mathf.Sin(o.age * 9f)));
		Paint(o.glow.mr, o.aura, o.auraStrength * 0.95f * num2, o.alpha * 0.8f);
		if (o.roped)
		{
			LayRope(o.ropeBack, o, front: false);
			LayRope(o.ropeFront, o, front: true);
		}
	}

	private void LayRope(Piece p, Orb o, bool front)
	{
		p.tr.position = Vector3.zero;
		p.tr.rotation = Quaternion.identity;
		float angle = 14f + 5f * Mathf.Sin(o.age * 1.1f);
		Quaternion quaternion = Quaternion.AngleAxis(o.age * 38f, Vector3.up) * Quaternion.AngleAxis(angle, Vector3.right);
		Vector3 normalized = (o.pos - cameraPosition).normalized;
		float num = o.radius * 1.16f;
		for (int i = 0; i < 56; i++)
		{
			float num2 = (float)i / 55f;
			float f = num2 * MathF.PI * 2f;
			Vector3 vector = quaternion * new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			bool flag = Vector3.Dot(vector, normalized) < 0.05f;
			float num3 = 0.05f * Mathf.Sin(o.age * 5f + num2 * 25f);
			Vector3 normalized2 = (Vector3.down * (1f - 0.25f * Mathf.Abs(vector.y)) + vector * (0.16f + num3)).normalized;
			Vector3 vector2 = o.pos + vector * num + Vector3.up * (o.radius * 0.1f);
			p.v[i * 2] = vector2;
			p.v[i * 2 + 1] = ((flag == front) ? (vector2 + normalized2 * (o.radius * 0.62f)) : vector2);
			p.uv[i * 2] = new Vector2(num2 * 3f, 1f);
			p.uv[i * 2 + 1] = new Vector2(num2 * 3f, 0f);
			float num4 = (front ? 1f : 0.62f);
			p.col[i * 2] = (p.col[i * 2 + 1] = new Color(num4, num4, num4, 1f));
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(o.pos, Vector3.one * (o.radius * 4f));
		Paint(p.mr, Color.white, 1f, o.alpha);
	}

	public Border Barrier(Vector3 pos, Quaternion rot, float size, float life)
	{
		Border b = new Border
		{
			pos = pos,
			rot = rot,
			size = size,
			life = life
		};
		b.parts = new Piece[5]
		{
			Quad("border_fill", pos, rot, 0f, 0f, null, add: true, 1, size),
			Quad("border_outer", pos, rot, 0f, 0f, null, add: true, 3),
			Quad("border_inner", pos, rot, 0f, 0f, null, add: true, 3),
			Quad("taiji", pos, rot, 0f, 0f, null, add: true, 4),
			Quad("border_fill", pos, rot, 0f, 0f, null, add: true, 1)
		};
		b.parts[0].step = (Piece p, float _) =>
		{
			Drive(b);
		};
		Drive(b);
		return b;
	}

	private void Drive(Border b)
	{
		b.age = b.parts[0].age;
		b.tick?.Invoke(b);
		if (b.dead || b.age >= b.life)
		{
			b.dead = true;
			Piece[] parts = b.parts;
			for (int i = 0; i < parts.Length; i++)
			{
				parts[i].dead = true;
			}
			return;
		}
		float num = Mathf.Clamp01((b.life - b.age) / b.fade) * b.alpha;
		float num2 = Mathf.Clamp01(1f - (b.age - b.struck) / 0.32f);
		float num3 = 1f + 0.06f * Mathf.Sin(b.age * 21f) + 1.5f * num2 * num2;
		float num4 = Smooth(b.age / 0.1f) * num;
		float num5 = Snap(b.age / 0.16f);
		float num6 = Snap((b.age - 0.05f) / 0.2f);
		Place(b.parts[0], b, b.size * num5, 0f, 0.03f, Violet, 0.62f * num3, num4 * 0.75f);
		Place(b.parts[1], b, b.size * (1.06f + 0.02f * num2) * num5, 0f, 0f, Vermilion, 1.75f * num3, num4);
		Place(b.parts[2], b, b.size * 0.735f * num6, 45f + 90f * (1f - Out((b.age - 0.05f) / 0.24f)) + 6f * Mathf.Sin(b.age * 1.4f), 0.05f, Violet, 1.9f * num3, num4);
		Place(b.parts[3], b, b.size * 0.26f * num6, b.age * 40f, 0.06f, Paper, 0.8f * num3, num4 * 0.9f);
		Place(b.parts[4], b, b.size * 0.72f * num6, 45f, 0.06f, Vermilion, 0.45f * num3, num4 * 0.6f);
	}

	private void Place(Piece p, Border b, float size, float deg, float lift, Color c, float strength, float a)
	{
		p.tr.position = b.pos - b.rot * Vector3.forward * lift;
		p.tr.rotation = b.rot * Quaternion.AngleAxis(deg, Vector3.forward);
		p.tr.localScale = Vector3.one * Mathf.Max(0f, size);
		Paint(p.mr, c, strength, a);
	}

	public void Ripple(Border b, Vector3 at)
	{
		b.struck = b.age;
		b.struckAt = at;
		Glint(at, 0.8f, Paper, 5f, 0.24f);
		Ring(at, b.rot, 0.1f, 1.5f, 0.38f, Violet, 2.6f);
		Ring(at, b.rot, 0.05f, 0.9f, 0.3f, Vermilion, 3f, "brush_ring");
		Burst(at, 14, 6f, Vermilion, 0.4f);
		Scraps(at, 3, 3f, 0.7f);
	}

	public void Blast(Vector3 pos, float radius, Color c, float power = 1f)
	{
		float num = Mathf.Sqrt(radius);
		Glint(pos, Mathf.Min(1.7f, radius * 0.85f), Paper, 5f, 0.17f, 25f);
		Glow(pos, radius * 1.35f, c, 1.3f, 0.3f * num);
		Shell(pos, radius * 0.25f, radius, 0.36f * num, c, 2.4f);
		Shell(pos, radius * 0.1f, radius * 0.62f, 0.22f * num, Paper, 1.5f);
		Seal seal = Rune(pos, cameraRotation, radius * 0.8f, 0.42f * num, c);
		seal.fadeIn = 0.1f;
		seal.fadeOut = 0.28f * num;
		seal.speed = 9f;
		seal.strength = 2.3f;
		Ring(pos, cameraRotation, radius * 0.2f, radius * 1.3f, 0.32f * num, Paper, 1.6f);
		Ring(pos, Floor * Quaternion.Euler(12f, 9f, 0f), radius * 0.2f, radius * 1.75f, 0.44f * num, c, 2.4f, "brush_ring");
		int num2 = Mathf.Min(10, (int)(3f + radius * 2.2f));
		for (int i = 0; i < num2; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			Billow(pos + onUnitSphere * radius * 0.2f, onUnitSphere * radius * Range(0.8f, 1.7f) + Vector3.up * 0.5f, radius * Range(0.22f, 0.4f), Range(0.34f, 0.6f) * num, c);
		}
		Burst(pos, (int)(12f + 9f * radius * power), 5f + 3f * radius, c, 0.5f * num, 0.022f + 0.006f * radius);
		Petals(pos, (int)(5f + 5f * radius * power), radius * 0.4f, 2.2f + 1.6f * radius);
		Scraps(pos, (int)(3f + 2f * radius), 2.5f + 1.4f * radius);
	}

	public Piece Shell(Vector3 pos, float r0, float r1, float life, Color c, float strength, int order = 7)
	{
		Piece piece = Take(Shape.Dome, "white", add: true, life, order);
		piece.floor = FloorBelow(pos);
		piece.step = (Piece p, float k) =>
		{
			float num = 1f - Smooth(k * 1.6f);
			PaintShell(p, pos, Mathf.Lerp(r0, r1, Out(k)), Mathf.Lerp(0.35f, 2.8f, Smooth(k * 1.4f)), 0.24f * num);
			Paint(p.mr, c, strength * (0.5f + 0.5f * (1f - k)), (1f - k) * (1f - k * 0.4f));
		};
		piece.step(piece, 0f);
		return piece;
	}

	public void Billow(Vector3 pos, Vector3 v, float size, float life, Color c, float rise = 0.8f, Vector3? around = null)
	{
		float roll = Range(0f, 360f);
		float turn = Range(-60f, 60f);
		int which = UnityEngine.Random.Range(0, 4);
		Piece piece = Take(Shape.Strip, "billow", add: false, life, 3);
		float floor = FloorBelow(pos);
		piece.step = (Piece p, float k) =>
		{
			Vector3 vector = pos + v * (life * 0.42f * Out(k)) + Vector3.up * (rise * k * k * life);
			float num = size * (0.45f + 0.75f * Out(k * 1.2f));
			vector.y = Mathf.Max(vector.y, floor + num * 0.72f);
			float f = (roll + turn * k) * (MathF.PI / 180f);
			Vector3 vector2 = cameraRotation * Vector3.right;
			Vector3 vector3 = cameraRotation * Vector3.up;
			float num2 = Smooth(((vector - cameraPosition).magnitude - num * 0.9f - 0.5f) / 2.2f);
			if (around.HasValue)
			{
				Vector3 vector4 = around.Value - cameraPosition;
				float magnitude = vector4.magnitude;
				Vector3 vector5 = vector - cameraPosition;
				float num3 = Vector3.Dot(vector5, vector4 / magnitude);
				if (num3 < magnitude - 0.5f)
				{
					float num4 = (vector5 - vector4 / magnitude * num3).magnitude - num * 0.8f;
					num2 *= 0.06f + 0.94f * Smooth(num4 * magnitude / Mathf.Max(1f, num3) / 3.5f);
				}
			}
			Vector3 vector6 = (vector2 * Mathf.Cos(f) + vector3 * Mathf.Sin(f)) * num;
			Vector3 vector7 = (vector3 * Mathf.Cos(f) - vector2 * Mathf.Sin(f)) * num;
			float num5 = 1f - Smooth(k * 4.5f);
			float t = Smooth((k - 0.35f) / 0.5f);
			Color color = new Color(Mathf.Lerp(Mathf.Lerp(c.r, 1f, num5), 0.2f, t), Mathf.Lerp(Mathf.Lerp(c.g * 0.8f, 0.95f, num5), 0.1f, t), Mathf.Lerp(Mathf.Lerp(c.b * 0.8f, 0.84f, num5), 0.12f, t), (1f - Smooth((k - 0.45f) / 0.55f)) * 0.92f * num2);
			for (int i = 0; i < 44; i++)
			{
				float num6 = Mathf.Min(1f, i);
				p.v[i * 2] = vector + vector6 * (num6 * 2f - 1f) + vector7;
				p.v[i * 2 + 1] = vector + vector6 * (num6 * 2f - 1f) - vector7;
				p.uv[i * 2] = new Vector2(((float)which + num6) * 0.25f, 1f);
				p.uv[i * 2 + 1] = new Vector2(((float)which + num6) * 0.25f, 0f);
				p.col[i * 2] = (p.col[i * 2 + 1] = color);
			}
			p.own.vertices = p.v;
			p.own.uv = p.uv;
			p.own.colors = p.col;
			p.own.bounds = new Bounds(vector, Vector3.one * (size * 3f));
			Paint(p.mr, Color.white, 1f + 0.5f * num5, 1f);
		};
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		piece.step(piece, 0f);
	}

	public void Pillar(Vector3 ground, float height, float width, float life, Color c, float strength)
	{
		Quad("pillar", ground, Quaternion.identity, 1f, life, (Piece p, float k) =>
		{
			Vector3 vector = ground - cameraPosition;
			vector.y = 0f;
			float num = Out(k * 5f);
			p.tr.rotation = Quaternion.LookRotation((vector.sqrMagnitude > 0.01f) ? vector : Vector3.forward);
			p.tr.position = ground + Vector3.up * (height * 0.5f * num);
			p.tr.localScale = new Vector3(width * (0.55f + 0.45f * Out(k * 3f)) * (1f - 0.7f * Smooth((k - 0.4f) / 0.6f)), height * 0.5f * num, 1f);
			Paint(p.mr, c, strength, 1f - Smooth((k - 0.25f) / 0.75f));
		}, add: true, 4);
	}

	public void Sun(Vector3 pos, Vector3 ground, float radius, Color c, bool great)
	{
		float num = (great ? 1.35f : 1f);
		Glint(pos, radius * 1.9f, Paper, 9f, 0.34f * num, 14f);
		Glow(pos, radius * 2.3f, c, 2.4f, 0.75f * num);
		Shell(pos, radius * 0.15f, radius * 0.8f, 0.4f * num, Paper, 4.2f, 8);
		Shell(pos, radius * 0.2f, radius, 0.85f * num, c, 3f);
		Shell(pos, radius * 0.5f, radius * 1.42f, 0.55f * num, Gold, 1.7f);
		Seal seal = Rune(pos, cameraRotation, radius * 0.92f, 0.9f * num, c);
		seal.fadeIn = 0.12f;
		seal.fadeOut = 0.55f * num;
		seal.speed = 6f;
		seal.strength = 2.7f;
		Seal seal2 = Rune(ground + Vector3.up * 0.06f, Floor, radius * 1.35f, 1.9f * num, c);
		seal2.fadeIn = 0.16f;
		seal2.fadeOut = 1.2f * num;
		seal2.speed = 1.2f;
		seal2.strength = 2.4f;
		Pillar(ground, radius * 4.2f, radius * 0.62f, 0.95f * num, c, 2.4f);
		Pillar(ground, radius * 5f, radius * 0.26f, 0.75f * num, Paper, 3f);
		Ring(ground + Vector3.up * 0.1f, Floor, radius * 0.3f, radius * 2.5f, 0.75f * num, Paper, 2.4f);
		Ring(ground + Vector3.up * 0.14f, Floor, radius * 0.2f, radius * 1.9f, 0.95f * num, c, 2.6f, "brush_ring");
		Ring(pos, cameraRotation, radius * 0.4f, radius * 2f, 0.5f * num, c, 2.2f);
		int num2 = (great ? 16 : 9);
		for (int i = 0; i < num2; i++)
		{
			float f = ((float)i + Range(-0.3f, 0.3f)) / (float)num2 * MathF.PI * 2f;
			Vector3 vector = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			Billow(ground + vector * radius * 0.35f + Vector3.up * radius * 0.14f, vector * radius * Range(1.3f, 2f), radius * Range(0.24f, 0.36f), Range(0.8f, 1.15f) * num, c, 0.5f);
		}
		int num3 = (great ? 14 : 7);
		for (int j = 0; j < num3; j++)
		{
			float f2 = (float)j / (float)num3 * MathF.PI * 2f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f2), 0f, Mathf.Sin(f2));
			float num4 = ((j % 3 == 0) ? 1.55f : 1.2f);
			Billow(pos + vector2 * radius * 0.18f, (vector2 * ((j % 3 == 0) ? 0.25f : 0.72f) + Vector3.up * num4) * radius * Range(0.85f, 1.1f) / (great ? 1.6f : 1f), radius * Range(0.3f, 0.46f), Range(1f, 1.35f) * (great ? 2.1f : 1f), c, great ? 0.55f : 1.2f);
		}
		if (great)
		{
			for (int k = 0; k < 12; k++)
			{
				float f3 = (float)k * 2.4f;
				float num5 = (float)k / 12f;
				Billow(ground + new Vector3(Mathf.Cos(f3), 0f, Mathf.Sin(f3)) * (radius * 0.13f) + Vector3.up * (radius * (0.15f + 0.35f * num5)), Vector3.up * (radius * (0.35f + 0.85f * num5)), radius * Range(0.17f, 0.24f), Range(1.7f, 2.3f), c, 0.5f);
			}
			Vector3 heart = pos + Vector3.up * (radius * 0.95f);
			Quad("glow", heart, cameraRotation, 0f, 2.3f, (Piece p, float num7) =>
			{
				p.tr.position = heart + Vector3.up * (radius * 0.45f * Out(num7));
				p.tr.localScale = Vector3.one * (radius * (0.7f + 0.5f * Out(num7)));
				Paint(p.mr, Color.Lerp(Gold, c, Smooth(num7 * 1.8f)), 1.7f * (1f - num7), Smooth((num7 - 0.12f) / 0.12f) * (1f - num7));
			}, add: true, 4).face = true;
			Ring(pos + Vector3.up * (radius * 0.9f), Floor, radius * 0.3f, radius * 1.5f, 1.4f, c, 2f, "brush_ring");
		}
		Crown(pos, great ? 18 : 8, radius, c, num);
		Burst(pos, great ? 90 : 34, 6f + radius * 3.4f, c, 0.9f * num, 0.04f, 5.5f, 5f);
		Petals(pos + Vector3.up * radius * 0.3f, great ? 90 : 26, radius * 0.8f, 3f + radius * 1.5f, great ? 3.4f : 2.4f);
		Scraps(pos, great ? 26 : 9, 3f + radius, 1.6f);
		for (int num6 = 0; num6 < (great ? 40 : 14); num6++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y);
			motes.Add(pos + onUnitSphere * radius * 0.5f, onUnitSphere * Range(1f, 3f) + Vector3.up * Range(0.5f, 2.2f), Range(0.9f, 2f) * num, Range(0.03f, 0.07f), (num6 % 3 == 0) ? Gold : c, 5f, -0.3f, 1.4f);
		}
	}

	public void Heaven(Vector3 centre, Vector3 ground, float radius, float reach, Color c, Color deep, float pace)
	{
		Vector3 vector = ground + Vector3.up * 0.07f;
		float high = centre.y - ground.y;
		float gone = 1.65f * pace;
		float stands = 1.05f * pace;
		float second = 0.6f * pace;
		float waves = gone - second;
		Globe(centre, add: false, gone, 1, (Piece p, float t) =>
		{
			p.tr.localRotation = Quaternion.AngleAxis(26f * t, Vector3.up) * p.rot;
			PaintGlobe(p, Size(t), 0f, 0.86f, 0.5f, 0f);
			float num3 = 1f - Smooth(t / 0.26f);
			Paint(p.mr, Color.Lerp(c, Paper, 0.55f * num3), 1.05f + 0.45f * num3, Left(t));
		}, deep);
		Globe(centre, add: true, gone, 6, (Piece p, float t) =>
		{
			p.tr.localRotation = Quaternion.AngleAxis(-40f * t, Vector3.up) * p.rot;
			PaintGlobe(p, Size(t), 0.13f, 0.1f, 0.16f, 1f);
			float num3 = 1f - Smooth(t / 0.3f);
			Paint(p.mr, Color.Lerp(c, Paper, 0.3f + 0.35f * num3), 1.5f + 0.35f * num3, Left(t));
		}, Color.white);
		Outline(centre, gone, (float t) => Size(t), (float t) => (1.9f + 1.1f * (1f - Smooth(t / 0.4f)), Left(t)), Color.Lerp(c, Paper, 0.72f));
		Contact(vector, high, gone, (float t) => Size(t), (float t) => 2.6f * Left(t), Color.Lerp(c, Paper, 0.55f));
		Globe(centre, add: true, 0.2f, 7, (Piece p, float t) =>
		{
			PaintGlobe(p, radius * 0.46f * Out(t / 0.18f) + 0.2f, 0.9f, 0.1f, 0.1f, 0f);
			Paint(p.mr, Color.Lerp(Paper, c, Smooth(t / 0.2f) * 0.5f), 1.5f, 1f - Smooth((t - 0.06f) / 0.13f));
		}, Color.white);
		Glint(centre, radius * 0.55f, Paper, 5f, 0.24f, 16f);
		Globe(centre, add: true, gone, 5, (Piece p, float t) =>
		{
			PaintGlobe(p, WaveSize(t), 0f, 0f, 0.05f, 0.8f);
			Paint(p.mr, Color.Lerp(Paper, c, Smooth((t - second) / waves * 1.8f)), 2.2f, WaveLeft(t));
		}, Color.white);
		Outline(centre, gone, (float t) => WaveSize(t), (float t) => (2.4f, WaveLeft(t)), Color.Lerp(c, Paper, 0.55f));
		Contact(vector, high, gone, (float t) => WaveSize(t), (float t) => 2.8f * WaveLeft(t), Paper);
		Beam[] beams = new Beam[64];
		for (int num = 0; num < beams.Length; num++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = ((onUnitSphere.y < -0.12f) ? (0f - onUnitSphere.y) : onUnitSphere.y);
			beams[num] = new Beam
			{
				way = onUnitSphere,
				starts = Range(-0.55f, 0.4f),
				every = Range(0.5f, 0.85f),
				length = Range(0.22f, 0.62f) * radius,
				width = Range(0.035f, 0.12f),
				color = ((num % 4 == 0) ? Paper : ((num % 4 == 1) ? Sky : ((num % 4 == 2) ? c : Rose)))
			};
		}
		Quad("glow", centre, cameraRotation, 0f, gone, (Piece p, float _) =>
		{
			float age = p.age;
			Beam[] array = beams;
			for (int i = 0; i < array.Length; i++)
			{
				Beam beam = array[i];
				float num3 = (age / pace - beam.starts) / beam.every;
				if (!(num3 < 0f))
				{
					num3 -= (float)(int)num3;
					float num4 = Size(age) * (0.12f + 1.28f * num3);
					float len = Mathf.Min(beam.length * Smooth(num3 * 3f), num4 - radius * 0.06f);
					rays.Add(centre + beam.way * num4, beam.way, len, beam.width * (1f + 0.8f * num3), beam.color, Left(age) * Smooth(num3 * 5f) * (1f - Smooth((num3 - 0.6f) / 0.4f)) * 0.55f);
				}
			}
		});
		Seal seal = Rune(vector, Floor, radius * 0.97f, gone, c, full: false);
		seal.fadeIn = 0.16f;
		seal.fadeOut = gone - stands;
		seal.speed = 3f;
		seal.strength = 1.1f;
		Ring(vector + Vector3.up * 0.05f, Floor, 0.6f, reach * 1.04f, 0.55f, c, 2.6f, "brush_ring");
		Burst(centre, 36, 10f + radius * 1.6f, c, 0.8f, 0.045f, 5.5f, 3f);
		Petals(ground + Vector3.up * 1.5f, 34, radius * 0.5f, 11f, 2.4f);
		Scraps(ground + Vector3.up * 1.2f, 8, 12f, 1.5f);
		for (int num2 = 0; num2 < 18; num2++)
		{
			float f = Range(0f, 6.283f);
			Vector3 vector2 = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			motes.Add(ground + vector2 * Range(1f, radius * 0.95f) + Vector3.up * Range(0.1f, 1f), Vector3.up * Range(1f, 3.6f) + vector2 * 0.4f, Range(0.8f, 1.6f), Range(0.04f, 0.08f), (num2 % 2 == 0) ? c : Sky, 5f, -0.3f, 1f);
		}
		float Left(float t)
		{
			return 1f - Smooth((t - stands) / (gone - stands));
		}
		float Size(float t)
		{
			return BurstTo(radius, t, 0.2f);
		}
		float WaveLeft(float t)
		{
			if (!(t < second))
			{
				return Smooth((t - second) / 0.09f) * (1f - (t - second) / waves) * (1f - 0.4f * (t - second) / waves);
			}
			return 0f;
		}
		float WaveSize(float t)
		{
			return Mathf.Lerp(radius, reach, Out((t - second) / waves));
		}
	}

	private static float BurstTo(float radius, float t, float seconds)
	{
		float num = Mathf.Clamp01(t / seconds);
		float num2 = 1f - num;
		return radius * Mathf.Max(0.02f, 1f - num2 * num2 * num2 * num2 + 0.05f * Mathf.Sin(MathF.PI * Mathf.Clamp01(t / (seconds * 1.7f))));
	}

	private void Globe(Vector3 centre, bool add, float life, int order, Action<Piece, float> step, Color shade)
	{
		Piece piece = Take(Shape.Globe, add ? "skin" : "plasma", add, life, order);
		piece.pos = centre;
		piece.rot = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * Quaternion.AngleAxis(Range(-20f, 20f), Vector3.right);
		piece.tr.position = centre;
		piece.tr.rotation = piece.rot;
		piece.shade = shade;
		piece.step = (Piece p, float _) =>
		{
			step(p, p.age);
		};
		piece.step(piece, 0f);
	}

	private void PaintGlobe(Piece p, float radius, float near, float far, float within, float rim)
	{
		p.tr.localScale = Vector3.one * radius;
		Quaternion quaternion = Quaternion.Inverse(p.tr.rotation);
		Vector3 vector = quaternion * ((cameraPosition - p.pos) / Mathf.Max(0.01f, radius));
		Vector3 vector2 = quaternion * SkyLight;
		float num = Smooth((vector.magnitude - 1f) / 0.18f);
		far = Mathf.Lerp(within, far, num);
		rim *= 0.25f + 0.75f * num;
		Color shade = p.shade;
		Color color = default;
		for (int i = 0; i < globePoints.Length; i++)
		{
			float x = globePoints[i].x;
			float y = globePoints[i].y;
			float z = globePoints[i].z;
			float num2 = vector.x - x;
			float num3 = vector.y - y;
			float num4 = vector.z - z;
			float num5 = (x * num2 + y * num3 + z * num4) / Mathf.Sqrt(num2 * num2 + num3 * num3 + num4 * num4 + 1E-06f);
			float num6 = 1f - ((num5 < 0f) ? (0f - num5) : num5);
			float num7 = 0.5f + num5 * 5f;
			if (num7 <= 0f)
			{
				num7 = 0f;
			}
			else
			{
				num7 = ((num7 >= 1f) ? 1f : (num7 * num7 * (3f - 2f * num7)));
			}
			float num8 = far + (near - far) * num7 + rim * num6 * num6 * num6 * num6;
			float num9 = 0.5f + 0.62f * (x * vector2.x + y * vector2.y + z * vector2.z);
			if (num9 <= 0f)
			{
				num9 = 0f;
			}
			else
			{
				num9 = ((num9 >= 1f) ? 1f : (num9 * num9 * (3f - 2f * num9)));
			}
			color.r = shade.r + (1f - shade.r) * num9;
			color.g = shade.g + (1f - shade.g) * num9;
			color.b = shade.b + (1f - shade.b) * num9;
			color.a = ((num8 > 1f) ? 1f : num8);
			p.col[i] = color;
		}
		p.own.colors = p.col;
	}

	private void Outline(Vector3 centre, float life, Func<float, float> size, Func<float, (float, float)> light, Color c)
	{
		Quad("edge", centre, cameraRotation, 0f, life, (Piece p, float _) =>
		{
			float num = size(p.age);
			Vector3 vector = cameraPosition - centre;
			float magnitude = vector.magnitude;
			float num2 = num / Mathf.Max(0.01f, magnitude);
			if (num2 > 0.985f)
			{
				Paint(p.mr, c, 1f, 0f);
			}
			else
			{
				p.tr.position = centre + vector * (num2 * num2);
				p.tr.rotation = Quaternion.LookRotation(-vector, cameraRotation * Vector3.up);
				p.tr.localScale = Vector3.one * (num * Mathf.Sqrt(1f - num2 * num2) / 0.97f);
				var (strength, num3) = light(p.age);
				Paint(p.mr, c, strength, num3 * Smooth((0.985f - num2) / 0.06f));
			}
		}, add: true, 8);
	}

	private void Contact(Vector3 floor, float high, float life, Func<float, float> size, Func<float, float> strength, Color c)
	{
		Quad("edge", floor, Floor, 0f, life, (Piece p, float _) =>
		{
			float num = size(p.age);
			float num2 = num * num - high * high;
			p.tr.localScale = Vector3.one * (Mathf.Sqrt(Mathf.Max(0f, num2)) / 0.97f);
			float num3 = strength(p.age);
			Paint(p.mr, c, num3, (num2 > 0f) ? Mathf.Clamp01(num3) : 0f);
		}, add: true, 4);
	}

	public void Crown(Vector3 pos, int n, float radius, Color c, float time)
	{
		for (int i = 0; i < n; i++)
		{
			float f = ((float)i + Range(-0.2f, 0.2f)) / (float)n * MathF.PI * 2f;
			Vector3 d = new Vector3(Mathf.Cos(f), Range(-0.05f, 0.45f), Mathf.Sin(f)).normalized;
			Paper paper = papers.Take(pos + d * radius * 0.4f);
			paper.halo = c;
			paper.haloStrength = 2.4f;
			paper.size = 0.22f;
			float spin = Range(300f, 760f);
			float life = Range(0.55f, 0.85f) * time;
			Quad("glow", pos, cameraRotation, 0f, life, (Piece p, float k) =>
			{
				paper.position = pos + d * radius * Mathf.Lerp(0.4f, 2.1f, Out(k)) + Vector3.down * (0.9f * k * k);
				paper.along = Quaternion.AngleAxis(spin * p.age, Vector3.up) * d;
				paper.face = Quaternion.AngleAxis(spin * 0.6f * p.age, d) * Vector3.up;
				paper.heat = Smooth(k * 1.4f);
				paper.alpha = 1f - Smooth((k - 0.55f) / 0.4f);
			}).done = () =>
			{
				paper.free = true;
			};
		}
	}

	private static int[] RibbonTriangles(int segments)
	{
		int[] array = new int[(segments - 1) * 6];
		int i = 0;
		int num = 0;
		for (; i < segments - 1; i++)
		{
			int num2 = i * 2;
			array[num++] = num2;
			array[num++] = num2 + 1;
			array[num++] = num2 + 2;
			array[num++] = num2 + 2;
			array[num++] = num2 + 1;
			array[num++] = num2 + 3;
		}
		return array;
	}

	static Fx()
	{
		InkBlack = new Color(0.012f, 0.006f, 0.01f);
		SkyLight = new Vector3(-0.35f, 0.88f, -0.32f).normalized;
		Vermilion = new Color(1f, 0.075f, 0.045f);
		Crimson = new Color(0.85f, 0.012f, 0.035f);
		Paper = new Color(1f, 0.97f, 0.92f);
		Gold = new Color(1f, 0.7f, 0.28f);
		Rose = new Color(1f, 0.52f, 0.62f);
		Violet = new Color(0.62f, 0.26f, 1f);
		Sky = new Color(0.3f, 0.62f, 1f);
		Jade = new Color(0.28f, 1f, 0.62f);
		Ink = new Color(0.045f, 0.008f, 0.014f);
		Floor = new Quaternion(0.70710677f, 0f, 0f, 0.70710677f);
		stripTriangles = RibbonTriangles(44);
		bandTriangles = RibbonTriangles(56);
		domePoints = new Vector3[573];
		domeTriangles = new int[3276];
		sheetPoints = new Vector3[169];
		sheetCorners = new Vector2[169];
		sheetTriangles = new int[864];
		globePoints = new Vector3[1225];
		globeCorners = new Vector2[1225];
		globeTriangles = new int[6912];
		LightFrom = new Vector3(-0.42f, 0.7f, -0.58f).normalized;
		domePoints[0] = new Vector3(0f, 0f, -1f);
		for (int i = 0; i < 11; i++)
		{
			float f = Mathf.Sin(((float)i + 1f) / 11f * MathF.PI * 0.5f) * MathF.PI * 0.5f;
			for (int j = 0; j < 52; j++)
			{
				float f2 = (float)j * MathF.PI * 2f / 52f;
				domePoints[1 + i * 52 + j] = new Vector3(Mathf.Cos(f2) * Mathf.Sin(f), Mathf.Sin(f2) * Mathf.Sin(f), 0f - Mathf.Cos(f));
			}
		}
		int num = 0;
		for (int k = 0; k < 52; k++)
		{
			int num2 = (k + 1) % 52;
			domeTriangles[num++] = 0;
			domeTriangles[num++] = 1 + num2;
			domeTriangles[num++] = 1 + k;
			for (int l = 0; l < 10; l++)
			{
				int num3 = 1 + l * 52;
				int num4 = num3 + 52;
				domeTriangles[num++] = num3 + k;
				domeTriangles[num++] = num3 + num2;
				domeTriangles[num++] = num4 + k;
				domeTriangles[num++] = num3 + num2;
				domeTriangles[num++] = num4 + num2;
				domeTriangles[num++] = num4 + k;
			}
		}
		num = 0;
		for (int m = 0; m < globePoints.Length; m++)
		{
			int num5 = m % 49;
			int num6 = m / 49;
			float f3 = (float)num5 * MathF.PI * 2f / 48f;
			float num7 = (float)num6 * MathF.PI / 24f;
			globePoints[m] = new Vector3(Mathf.Cos(f3) * Mathf.Sin(num7), Mathf.Cos(num7), Mathf.Sin(f3) * Mathf.Sin(num7));
			float num8 = ((num7 < MathF.PI / 2f) ? num7 : (MathF.PI - num7));
			num8 *= 97f / (100f * MathF.PI);
			globeCorners[m] = new Vector2(0.5f + Mathf.Cos(f3) * num8, 0.5f + Mathf.Sin(f3) * num8);
			if (num5 < 48 && num6 < 24)
			{
				int num9 = m + 48 + 1;
				globeTriangles[num++] = m;
				globeTriangles[num++] = m + 1;
				globeTriangles[num++] = num9;
				globeTriangles[num++] = m + 1;
				globeTriangles[num++] = num9 + 1;
				globeTriangles[num++] = num9;
			}
		}
		num = 0;
		for (int n = 0; n < sheetPoints.Length; n++)
		{
			int num10 = n % 13;
			int num11 = n / 13;
			sheetCorners[n] = new Vector2((float)num10 / 12f, (float)num11 / 12f);
			sheetPoints[n] = new Vector3(sheetCorners[n].x * 2f - 1f, sheetCorners[n].y * 2f - 1f, 0f);
			if (num10 < 12 && num11 < 12)
			{
				sheetTriangles[num++] = n;
				sheetTriangles[num++] = n + 13;
				sheetTriangles[num++] = n + 1;
				sheetTriangles[num++] = n + 1;
				sheetTriangles[num++] = n + 13;
				sheetTriangles[num++] = n + 13 + 1;
			}
		}
	}

	public Fx(Transform parent, Func<string, Texture2D> loader)
	{
		holder = parent;
		load = loader;
		quad = new Mesh
		{
			name = "reimu quad"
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
		sparks = new Field(this, "line", add: true, 420);
		motes = new Field(this, "glow", add: true, 420);
		petals = new Field(this, "petal", add: false, 240);
		scraps = new Field(this, "scrap", add: false, 160);
		papers = new Papers(this, parent);
		rays = new Streaks(this, parent);
	}

	private Texture2D Picture(string name)
	{
		if (!pictures.TryGetValue(name, out var value))
		{
			value = (pictures[name] = load(name));
		}
		return value;
	}

	public IEnumerator LoadPictures(IEnumerable<string> names)
	{
		foreach (string name in names)
		{
			if (!pictures.ContainsKey(name))
			{
				Picture(name);
				yield return null;
			}
		}
	}

	public Material MaterialFor(string picture, bool add = true, bool behind = false, bool ink = false)
	{
		string text = picture + (add ? "+" : "=") + (behind ? "-" : "") + (ink ? "#" : "");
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
			mainTexture = Picture(picture),
			name = "reimu " + text
		};
		Material material = value;
		int renderQueue;
		if (ink)
		{
			renderQueue = 3900;
		}
		else if (behind)
		{
			renderQueue = 3040;
		}
		else
		{
			renderQueue = (add ? 3100 : 3050);
		}
		material.renderQueue = renderQueue;
		value.SetFloat("_InvFade", 3f);
		return materials[text] = value;
	}

	public void Paint(Renderer r, Color c, float strength, float alpha)
	{
		block.Clear();
		block.SetColor(tint, new Color(c.r * strength * 0.5f, c.g * strength * 0.5f, c.b * strength * 0.5f, Mathf.Clamp01(alpha) * 0.5f));
		r.SetPropertyBlock(block);
	}

	private Piece Make(Shape shape)
	{
		GameObject gameObject = new GameObject("reimu " + shape);
		gameObject.transform.SetParent(holder, worldPositionStays: false);
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		Piece piece = new Piece
		{
			go = gameObject,
			tr = gameObject.transform,
			mr = gameObject.AddComponent<MeshRenderer>(),
			shape = shape
		};
		piece.mr.shadowCastingMode = ShadowCastingMode.Off;
		piece.mr.receiveShadows = false;
		int num;
		switch (shape)
		{
		case Shape.Quad:
			meshFilter.sharedMesh = quad;
			return piece;
		default:
			num = 112;
			break;
		case Shape.Globe:
			num = globePoints.Length;
			break;
		case Shape.Sheet:
			num = sheetPoints.Length;
			break;
		case Shape.Dome:
			num = domePoints.Length;
			break;
		case Shape.Strip:
			num = 88;
			break;
		}
		int num2 = num;
		piece.own = new Mesh();
		piece.own.MarkDynamic();
		piece.col = new Color[num2];
		if (shape == Shape.Globe)
		{
			piece.own.vertices = globePoints;
			piece.own.uv = globeCorners;
			piece.own.colors = piece.col;
			piece.own.triangles = globeTriangles;
			piece.own.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
			meshFilter.sharedMesh = piece.own;
			return piece;
		}
		piece.v = new Vector3[num2];
		piece.uv = new Vector2[num2];
		if (shape == Shape.Strip)
		{
			piece.src0 = new Vector3[44];
			piece.src1 = new Vector3[44];
		}
		piece.own.vertices = shape switch
		{
			Shape.Sheet => sheetPoints, 
			Shape.Dome => domePoints, 
			_ => piece.v, 
		};
		piece.own.uv = ((shape == Shape.Sheet) ? sheetCorners : piece.uv);
		piece.own.colors = piece.col;
		piece.own.triangles = shape switch
		{
			Shape.Sheet => sheetTriangles, 
			Shape.Dome => domeTriangles, 
			Shape.Strip => stripTriangles, 
			_ => bandTriangles, 
		};
		piece.own.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
		meshFilter.sharedMesh = piece.own;
		return piece;
	}

	private Piece Take(Shape shape, string picture, bool add, float life, int order)
	{
		Stack<Piece> stack = pools[(int)shape];
		Piece piece = ((stack.Count > 0) ? stack.Pop() : Make(shape));
		piece.go.SetActive(value: true);
		piece.age = 0f;
		piece.life = life;
		piece.follow = null;
		piece.offset = Vector3.zero;
		piece.face = false;
		piece.roll = 0f;
		piece.step = null;
		piece.done = null;
		piece.dead = false;
		piece.floor = -9999f;
		piece.ink = order >= 40;
		piece.mr.sharedMaterial = MaterialFor(picture, add, order < 0, order >= 40);
		piece.mr.sortingOrder = order;
		piece.tr.localScale = Vector3.one;
		active.Add(piece);
		return piece;
	}

	public Piece Quad(string picture, Vector3 pos, Quaternion rot, float size, float life, Action<Piece, float> step, bool add = true, int order = 5, float reach = 0f)
	{
		float num = -9999f;
		if (reach > 0f && ground != null && Mathf.Abs((rot * Vector3.forward).y) < 0.8f)
		{
			num = ground(pos);
			reach = ((pos.y - reach < num + 0.75f) ? reach : 0f);
		}
		else
		{
			reach = 0f;
		}
		Piece piece = Take((reach > 0f) ? Shape.Sheet : Shape.Quad, picture, add, life, order);
		piece.floor = num;
		piece.pos = pos;
		piece.rot = rot;
		piece.tr.position = pos;
		piece.tr.rotation = rot;
		piece.tr.localScale = Vector3.one * size;
		piece.step = step;
		step?.Invoke(piece, 0f);
		MeltIntoGround(piece);
		return piece;
	}

	private void MeltIntoGround(Piece p)
	{
		if (p.shape == Shape.Sheet)
		{
			float x = p.tr.localScale.x;
			Quaternion rotation = p.tr.rotation;
			float num = (rotation * Vector3.right).y * x;
			float num2 = (rotation * Vector3.up).y * x;
			float num3 = p.tr.position.y - p.floor;
			for (int i = 0; i < sheetPoints.Length; i++)
			{
				float num4 = num3 + sheetPoints[i].x * num + sheetPoints[i].y * num2;
				p.col[i] = new Color(1f, 1f, 1f, Smooth(num4 / 0.75f));
			}
			p.own.colors = p.col;
		}
	}

	private float FloorBelow(Vector3 at)
	{
		if (ground == null)
		{
			return -9999f;
		}
		return ground(at);
	}

	public void Update(float dt)
	{
		float num = dt;
		dt = PassImpact(dt);
		for (int num2 = active.Count - 1; num2 >= 0; num2--)
		{
			Piece piece = active[num2];
			piece.age += (piece.ink ? num : dt);
			float num3 = ((piece.life > 0f) ? (piece.age / piece.life) : 0f);
			if (piece.dead || (piece.life > 0f && num3 >= 1f) || !piece.go)
			{
				active[num2] = active[active.Count - 1];
				active.RemoveAt(active.Count - 1);
				Action done = piece.done;
				piece.done = null;
				done?.Invoke();
				if ((bool)piece.go)
				{
					piece.go.SetActive(value: false);
					pools[(int)piece.shape].Push(piece);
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
					piece.tr.rotation = Facing(piece.tr.position) * Quaternion.AngleAxis(piece.roll, Vector3.forward);
				}
				piece.step?.Invoke(piece, num3);
				MeltIntoGround(piece);
			}
		}
		rays.End();
		rays.Begin();
		sparks.Update(dt);
		motes.Update(dt);
		petals.Update(dt);
		scraps.Update(dt);
		papers.Update(dt);
	}

	public Quaternion Facing(Vector3 at)
	{
		return Quaternion.LookRotation(at - cameraPosition, cameraRotation * Vector3.up);
	}

	public void Clear()
	{
		foreach (Piece item in active)
		{
			item.dead = true;
		}
		sparks.n = (motes.n = (petals.n = (scraps.n = 0)));
		impactAge = -1f;
		putCutOutsAway?.Invoke();
		papers.Clear();
		rays.Clear();
	}

	public static float Out(float x)
	{
		x = 1f - Mathf.Clamp01(x);
		return 1f - x * x * x;
	}

	public static float In(float x)
	{
		x = Mathf.Clamp01(x);
		return x * x * x;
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

	public static float Snap(float x)
	{
		x = Mathf.Clamp01(x) - 1f;
		return 1f + x * x * (2.7f * x + 1.7f);
	}

	private static float Range(float a, float b)
	{
		return UnityEngine.Random.Range(a, b);
	}

	public void Glint(Vector3 pos, float size, Color c, float strength = 3f, float life = 0.22f, float spin = 40f)
	{
		float roll = Range(-12f, 12f);
		Quad("glint", pos, cameraRotation, size, life, (Piece p, float k) =>
		{
			p.roll = roll + spin * k;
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
		}, add: true, 4, (size > 1f) ? (size * 0.8f) : 0f).face = true;
	}

	public void Ring(Vector3 pos, Quaternion rot, float r0, float r1, float life, Color c, float strength, string picture = "ring")
	{
		float angle = Range(0f, 360f);
		if (picture == "brush_ring")
		{
			Quad(picture, pos, rot * Quaternion.AngleAxis(angle, Vector3.forward), r0, life * 1.15f, (Piece p, float k) =>
			{
				p.tr.localScale = Vector3.one * Mathf.Lerp(r0, r1, Out(k * 1.15f)) * 1.015f;
				Paint(p.mr, Ink, 1f, 0.8f * (1f - k) * (1f - k * k));
			}, add: false, 2, r1);
		}
		Quad(picture, pos, rot * Quaternion.AngleAxis(angle, Vector3.forward), r0, life, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * Mathf.Lerp(r0, r1, Out(k));
			Paint(p.mr, c, strength, (1f - k) * (1f - k));
		}, add: true, 6, r1);
	}

	public void Cut(Vector3 pos, Vector3 along, float len, float width, float life, Color c, float strength, float hold = 0f)
	{
		Quad("line", pos, cameraRotation, 1f, life, (Piece p, float k) =>
		{
			Lay(p, along);
			float num = 1f - Smooth((k - hold) / Mathf.Max(0.01f, 1f - hold));
			p.tr.localScale = new Vector3(len * Out(p.age / 0.07f), width * (0.3f + 0.7f * num), 1f);
			Paint(p.mr, c, strength, num);
		}, add: true, 8);
	}

	public void Stroke(Vector3 from, Vector3 to, float width, float life, Color c, float strength)
	{
		Vector3 along = to - from;
		float len = along.magnitude * 0.5f;
		for (int i = 0; i < 2; i++)
		{
			bool ink = i == 0;
			Quad("stroke", from, cameraRotation, 1f, life * (ink ? 1.25f : 1f), (Piece p, float k) =>
			{
				Lay(p, along);
				float num = Out(p.age / 0.1f);
				p.tr.position = from + along * (0.5f * num);
				p.tr.localScale = new Vector3(len * num, width * (ink ? 1.25f : 1f) * (1f - 0.35f * k), 1f);
				Paint(p.mr, ink ? Ink : c, ink ? 1f : strength, (1f - k * k) * (ink ? 0.8f : 1f));
			}, !ink, ink ? 2 : 7);
		}
	}

	private void Lay(Piece p, Vector3 along)
	{
		Vector3 vector = Vector3.Cross((p.tr.position - cameraPosition).normalized, along);
		if (vector.sqrMagnitude < 1E-05f)
		{
			vector = cameraRotation * Vector3.up;
		}
		p.tr.rotation = Quaternion.LookRotation(Vector3.Cross(along, vector), vector);
	}

	private Vector3 InFront(Vector3 at, float by)
	{
		Vector3 vector = cameraPosition - at;
		float magnitude = vector.magnitude;
		if (!(magnitude < 0.5f))
		{
			return at + vector * (Mathf.Min(by, magnitude * 0.3f) / magnitude);
		}
		return at;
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

	private void Layer(string picture, bool add, Vector3[] inner, Vector3[] outer, float width, Color c, float strength, float alpha, float life, int order, Transform carry)
	{
		Piece piece = Take(Shape.Strip, picture, add, life, order);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		int num = inner.Length;
		Vector3 mid = Vector3.zero;
		bool core = width < 0.5f;
		Vector3 origin = (carry ? carry.position : Vector3.zero);
		float num2 = Range(0f, 6f);
		for (int i = 0; i < 44; i++)
		{
			float num3 = (float)i / 43f;
			float num4 = num3 * (float)(num - 1);
			int num5 = Mathf.Min((int)num4, num - 2);
			Vector3 vector = Curve(outer, num5, num4 - (float)num5);
			Vector3 b = Curve(inner, num5, num4 - (float)num5);
			float num6 = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(MathF.PI * Mathf.Pow(num3, 1.7f))), 0.8f) * (core ? 1f : (0.78f + 0.12f * Mathf.Sin(num3 * 9f + num2)));
			piece.src0[i] = (core ? Vector3.LerpUnclamped(vector, b, (0f - width) * 0.5f * num6) : vector);
			piece.src1[i] = Vector3.Lerp(vector, b, width * num6);
			mid += vector / 44f;
			float x = (core ? Mathf.Lerp(0.1f, 0.9f, num3) : (num3 * 0.94f + 0.03f));
			piece.uv[i * 2] = new Vector2(x, core ? 1f : 0.985f);
			piece.uv[i * 2 + 1] = new Vector2(x, core ? 0f : Mathf.Max(0.02f, 0.985f - num6));
		}
		piece.own.uv = piece.uv;
		piece.step = (Piece p, float k) =>
		{
			Vector3 vector2 = (carry ? ((carry.position - origin) * 0.35f) : Vector3.zero);
			float num7 = p.age / 0.06f;
			float num8 = Mathf.Clamp01((p.age - 0.05f) / (p.life - 0.05f));
			num8 = num8 * num8 * (3f - 2f * num8) * 1.12f;
			for (int j = 0; j < 44; j++)
			{
				float num9 = (float)j / 43f;
				float a = Mathf.Clamp01((num7 - num9) * 5f + 0.2f) * Mathf.Clamp01((num9 - num8 * 0.9f + 0.1f) * 5f) * (1f - k * k) * (0.4f + 0.6f * Mathf.Clamp01(num9 * 1.7f));
				float num10 = Mathf.Clamp01(1.1f - (num9 - 0.6f) * (num9 - 0.6f) * 4.5f) * (1f - 0.75f * k);
				Color color = (add ? new Color(1f, 0.3f + 0.7f * num10, 0.28f + 0.62f * num10, a) : new Color(1f, 1f, 1f, a));
				Vector3 vector3 = (p.src0[j] - p.src1[j]) * (0.1f * Out(k * 1.6f));
				p.v[j * 2] = p.src0[j] + vector3 + vector2;
				p.v[j * 2 + 1] = p.src1[j] + vector3 * 0.4f + vector2;
				p.col[j * 2] = color;
				if (!core)
				{
					color.a *= 0.16f;
				}
				p.col[j * 2 + 1] = color;
			}
			p.own.vertices = p.v;
			p.own.colors = p.col;
			p.own.bounds = new Bounds(mid + vector2, Vector3.one * 9f);
			Paint(p.mr, c, strength, alpha);
		};
		piece.step(piece, 0f);
	}

	private void PaintBall(Piece p, Vector3 centre, float radius, Quaternion turned, float brightness)
	{
		Quaternion quaternion = Facing(centre);
		p.tr.position = (p.pos = centre);
		p.tr.rotation = quaternion;
		p.tr.localScale = Vector3.one * radius;
		Quaternion quaternion2 = Quaternion.Inverse(turned) * quaternion;
		for (int i = 0; i < domePoints.Length; i++)
		{
			Vector3 vector = domePoints[i];
			Vector3 vector2 = quaternion2 * vector;
			p.uv[i] = new Vector2(0.5f + vector2.x * 0.492f, 0.5f + vector2.y * 0.492f);
			float num = Vector3.Dot(vector, LightFrom);
			float num2 = 0.6f + 0.24f * Smooth((num + 0.28f) / 0.22f) + 0.16f * Smooth((num - 0.3f) / 0.3f);
			float num3 = 1f - 0.55f * Smooth(((0f - vector.z < 0.34f) ? (0.34f + vector.z) : 0f) / 0.3f);
			num2 *= num3 * brightness;
			p.col[i] = new Color(num2, num2 * (0.93f + 0.07f * num2), num2 * (0.92f + 0.08f * num2), 1f);
		}
		p.own.uv = p.uv;
		p.own.colors = p.col;
	}

	private void PaintShell(Piece p, Vector3 centre, float radius, float hardness, float floor)
	{
		p.tr.position = (p.pos = centre);
		p.tr.rotation = Facing(centre);
		p.tr.localScale = Vector3.one * radius;
		float y = (p.tr.rotation * Vector3.right).y;
		float y2 = (p.tr.rotation * Vector3.up).y;
		float y3 = (p.tr.rotation * Vector3.forward).y;
		for (int i = 0; i < domePoints.Length; i++)
		{
			float num = 1f + domePoints[i].z;
			float num2 = Mathf.Pow(num, hardness);
			float a = (floor + (1f - floor) * num2) * Mathf.Clamp01((1f - num) * 14f + 0.02f) * Smooth((centre.y - p.floor + (y * domePoints[i].x + y2 * domePoints[i].y + y3 * domePoints[i].z) * radius) / 0.75f);
			p.col[i] = new Color(1f, 1f, 1f, a);
		}
		p.own.colors = p.col;
	}

	public static Vector2[] QuadCorners(int max)
	{
		Vector2[] array = new Vector2[max * 4];
		for (int i = 0; i < max; i++)
		{
			array[i * 4 + 1] = new Vector2(1f, 0f);
			array[i * 4 + 2] = new Vector2(0f, 1f);
			array[i * 4 + 3] = new Vector2(1f, 1f);
		}
		return array;
	}

	public static int[] QuadTriangles(int max)
	{
		int[] array = new int[max * 6];
		int i = 0;
		int num = 0;
		for (; i < max; i++)
		{
			int num2 = i * 4;
			array[num++] = num2;
			array[num++] = num2 + 2;
			array[num++] = num2 + 1;
			array[num++] = num2 + 1;
			array[num++] = num2 + 2;
			array[num++] = num2 + 3;
		}
		return array;
	}
}
