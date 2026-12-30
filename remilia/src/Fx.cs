// Fx.cs (Remilia): Draws her visual effects.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RemiliaScarlet;

public class Fx
{
	public class GreatClaw
	{
		public Vector3 palm;

		public Vector3 forward = Vector3.forward;

		public Vector3 up = Vector3.up;

		public Vector3 wrist;

		public float size = 1f;

		public float closed;

		public float alpha = 1f;

		public bool left;

		public bool gone;
	}

	public class Crosshair
	{
		public Vector3 place;

		public float reach = 5f;

		public bool onSomebody;

		public float left = 1f;

		public bool gone;

		public bool closes;

		public void Close()
		{
			closes = true;
		}
	}

	public class Spear
	{
		public Vector3 tail;

		public Vector3 tip = Vector3.forward;

		public float breadth = 1f;

		public float alpha = 1f;

		public float heat = 1f;

		public float wild = 0.5f;

		public bool gone;

		public Vector3 Along => (tip - tail).normalized;

		public float Length => (tip - tail).magnitude;
	}

	public class GreatWings
	{
		public Vector3 root;

		public Vector3 forward = Vector3.forward;

		public float span = 3f;

		public float open;

		public float lift = 20f;

		public float alpha = 1f;

		public float heat = 1f;

		public bool gone;
	}

	public class Mark
	{
		public Vector3 over;

		public Vector3 ground;

		public float left = 1f;

		public float alpha = 1f;

		public float jump;

		public bool gone;
	}

	public class Moon
	{
		public Vector3 at;

		public float size = 5f;

		public float risen;

		public float alpha = 1f;

		public float heat = 1f;

		public bool gone;
	}

	public class HeartWave
	{
		public Vector3 at;

		public Vector3 way = Vector3.forward;

		public float size = 0.2f;

		public float alpha = 1f;

		public float wake;

		public bool gone;
	}

	public class Token
	{
		public Vector3 at;

		public Vector3 way = Vector3.forward;

		public float size;

		public float heat = 1f;

		public bool gone;
	}

	public class Cross
	{
		public Vector3 centre;

		public Vector3 across = Vector3.right;

		public float up = 10.5f;

		public float down = 16f;

		public float arm = 12.5f;

		public float size = 1f;

		public float open;

		public float broad = 1f;

		public float alpha = 1f;

		public float heat = 1f;

		public bool gone;
	}

	public class Comet
	{
		public Vector3 at;

		public Vector3 way = Vector3.down;

		public float power;

		public bool gone;
	}

	public class Tether
	{
		public Vector3 hand;

		public Vector3 end;

		public float reach = 1f;

		public Vector3 slack;

		public float alpha = 1f;

		public float grip;

		public float girth = 0.42f;

		public bool gone;
	}

	public class Ember
	{
		public Vector3 at;

		public float full;

		public bool gone;
	}

	public class Web
	{
		public bool torn;

		public bool gone;
	}

	public enum Shape
	{
		Quad,
		Strip,
		Dome,
		Band,
		Sheet,
		Globe,
		Rake,
		Bell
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

			public float show;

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

		private readonly bool bat;

		private readonly bool rock;

		private readonly bool cloud;

		private readonly float full;

		private int shown;

		public Field(Fx f, string picture, bool add, int max)
		{
			fx = f;
			streak = picture == "line";
			leaf = picture == "drop";
			bat = picture == "bat";
			rock = picture == "rock";
			cloud = picture == "smoke";
			full = (add ? 6f : 1f);
			a = new P[max];
			v = new Vector3[max * 4];
			col = new Color[max * 4];
			GameObject gameObject = new GameObject("remilia " + picture + " field");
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
			meshRenderer.sortingOrder = (add ? 8 : (cloud ? 1 : 5));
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
				if (bat)
				{
					float num2 = reference.age * 7f + reference.spin;
					reference.v += (vector * Mathf.Sin(num2) + vector2 * Mathf.Sin(num2 * 1.37f + 1f)) * (9f * dt);
				}
				reference.p += reference.v * dt;
				if (rock && reference.v.y < 0f && reference.p.y < fx.rubbleFloor + reference.size * 0.6f)
				{
					reference.p.y = fx.rubbleFloor + reference.size * 0.6f;
					reference.v = new Vector3(reference.v.x * 0.55f, (0f - reference.v.y) * 0.34f, reference.v.z * 0.55f);
					reference.spin *= 0.5f;
				}
				reference.roll += reference.spin * (cloud ? 0.06f : 1f) * dt;
				float num3 = reference.age / reference.life;
				float num4 = (cloud ? (Mathf.Clamp01(num3 / 0.1f) * (1f - num3) * (1f - num3) * 0.62f) : (Mathf.Clamp01(num3 / 0.08f) * ((leaf || bat || rock) ? Mathf.Clamp01((1f - num3) * 4f) : (1f - num3 * num3))));
				Color color = new Color(reference.c.r * reference.st, reference.c.g * reference.st, reference.c.b * reference.st, num4);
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
				else if (bat)
				{
					float num5 = Mathf.Sin(reference.age * 34f + reference.spin);
					float num6 = Mathf.Clamp(Vector3.Dot(reference.v, vector) * -0.09f, -0.6f, 0.6f);
					vector3 = (vector + vector2 * num6) * (reference.size * (0.66f + 0.34f * num5));
					vector4 = (vector2 - vector * num6) * (reference.size * (0.5f - 0.16f * num5));
				}
				else
				{
					if (cloud)
					{
						reference.show = reference.size * (0.55f + 1.15f * Out(num3 * 1.1f));
					}
					else
					{
						reference.show = reference.size;
					}
					float num7 = Mathf.Sin(reference.roll * (MathF.PI / 180f));
					float num8 = Mathf.Cos(reference.roll * (MathF.PI / 180f));
					vector3 = (vector * num8 + vector2 * num7) * reference.show;
					vector4 = (vector2 * num8 - vector * num7) * reference.show;
					if (leaf)
					{
						vector3 *= 0.3f + 0.7f * Mathf.Abs(Mathf.Sin(reference.age * 4.3f + reference.spin * 0.7f));
						float num9 = 0.8f + 0.2f * Mathf.Sin(reference.age * 4.3f + reference.spin * 0.7f);
						color.r *= num9;
						color.g *= num9;
						color.b *= num9;
					}
				}
				int num10 = i * 4;
				v[num10] = reference.p - vector3 - vector4;
				v[num10 + 1] = reference.p + vector3 - vector4;
				v[num10 + 2] = reference.p - vector3 + vector4;
				v[num10 + 3] = reference.p + vector3 + vector4;
				col[num10] = (col[num10 + 1] = (col[num10 + 2] = (col[num10 + 3] = color)));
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

	private const float AuraPace = 20f;

	private const float AuraLow = 1.6f;

	private const float AuraHigh = 2.65f;

	private Crown auraFlames;

	private Crown auraGlow;

	private Crown auraHeart;

	private Crown auraFever;

	private float auraClock;

	private float auraBeat;

	private float auraEmbers;

	private float auraFoot;

	private Vector3 auraWas;

	private Vector3 auraWind;

	private const float ThinAura = 0.12f;

	private const float ThickAura = 0.95f;

	private static readonly Color Reddest;

	private static readonly float[] fingerLength;

	private static readonly float[] fingerSide;

	private static readonly float[] fingerSplay;

	private static readonly Vector2[] armVeins;

	private static readonly Color DustColour;

	private static readonly Color PaleDust;

	private const float CrosshairSize = 0.085f;

	private const float SpearHead = 0.29f;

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

	private const float HeartFills = 0.696f;

	private const float CrossBreadth = 3.5f;

	private static readonly Color Air;

	private static readonly Color Furrow;

	private static readonly Color Stone;

	public static readonly Color Blood;

	public static readonly Color Crimson;

	public static readonly Color Scarlet;

	public static readonly Color Rose;

	public static readonly Color Pale;

	public static readonly Color Night;

	public static readonly Quaternion Floor;

	private readonly Transform holder;

	private readonly Func<string, Texture2D> load;

	private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private readonly List<Piece> active = new List<Piece>();

	private readonly Stack<Piece>[] pools = new Stack<Piece>[8]
	{
		new Stack<Piece>(),
		new Stack<Piece>(),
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

	public const int RakeLines = 5;

	public const int RakeSegments = 22;

	private const float Melt = 0.75f;

	public Func<Vector3, float> ground;

	private static readonly int[] stripTriangles;

	private static readonly int[] bandTriangles;

	private static readonly int[] rakeTriangles;

	private const int BellRings = 12;

	private const int BellSides = 48;

	private static readonly int[] bellTriangles;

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

	public readonly Field drops;

	public readonly Field bats;

	public readonly Field rocks;

	public readonly Field smoke;

	public float rubbleFloor = -9999f;

	public readonly Streaks rays;

	public readonly Streaks arrows;

	public readonly Streaks arrowShades;

	private Streaks[] told;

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

	public void Bloodlust(List<Vector3> body, Vector3 hips, Vector3 ground, float full, float size, float flares, float dt)
	{
		if (dt <= 0f || body.Count == 0)
		{
			ShowCrown(hips, full, size, flares);
			return;
		}
		Vector3 vector = (hips - auraWas) / dt;
		auraWas = hips;
		bool flag = vector.magnitude > 40f;
		auraWind = Vector3.Lerp(auraWind, flag ? Vector3.zero : vector, 1f - Mathf.Exp(-9f * dt));
		auraClock += dt * 20f;
		float num = hips.y;
		foreach (Vector3 item in body)
		{
			num = Mathf.Min(num, item.y);
		}
		num = Mathf.Max(Mathf.Max(num - 0.05f * size, hips.y - 0.72f * size), ground.y) - hips.y;
		auraFoot = (flag ? num : Mathf.Lerp(auraFoot, num, 1f - Mathf.Exp(-14f * dt)));
		ShowCrown(hips, full, size, flares);
		if (full <= 0.01f)
		{
			auraBeat = 0f;
			return;
		}
		auraEmbers += dt * (3f + 34f * full * full + 60f * flares);
		while (auraEmbers >= 1f)
		{
			auraEmbers--;
			Vector3 p = body[UnityEngine.Random.Range(0, body.Count)] + UnityEngine.Random.insideUnitSphere * (0.45f * size);
			motes.Add(p, Vector3.up * UnityEngine.Random.Range(0.9f, 1.8f + 2.2f * full) + UnityEngine.Random.insideUnitSphere * (0.3f + 0.8f * full), UnityEngine.Random.Range(0.3f, 0.7f), UnityEngine.Random.Range(0.01f, 0.02f + 0.01f * full), (UnityEngine.Random.value < 0.2f) ? Pale : Blood, 3.6f, -0.5f, 0.8f);
		}
		if (full < 0.999f)
		{
			auraBeat = 0f;
			return;
		}
		auraBeat -= dt;
		if (auraBeat <= 0f)
		{
			auraBeat = 1.05f;
			Ring(ground + Vector3.up * 0.04f, Floor, 0.25f * size, 1.7f * size, 0.62f, Blood, 1.7f, "torn_ring");
			Bats(hips, 2, 2.2f, Vector3.up * 0.8f, 0.45f, 0.1f);
		}
	}

	private static Crown.Ring[] Flames()
	{
		return new Crown.Ring[4]
		{
			new Crown.Ring(0.12f, 24f, -5f, 1f, 0, 0f),
			new Crown.Ring(0.135f, 42f, 10f, 0.8f, 2, 0.37f),
			new Crown.Ring(0.15f, 62f, 36f, 0.58f, 1, 0.71f),
			new Crown.Ring(0.155f, 82f, 64f, 0.46f, 3, 0.19f)
		};
	}

	private static Crown.Ring[] Heart()
	{
		return new Crown.Ring[3]
		{
			new Crown.Ring(0.15f, 26f, -4f, 0.72f, 1, 0.53f),
			new Crown.Ring(0.165f, 50f, 24f, 0.52f, 3, 0.11f),
			new Crown.Ring(0.17f, 76f, 56f, 0.36f, 0, 0.83f)
		};
	}

	private void ShowCrown(Vector3 hips, float full, float size, float flares)
	{
		if (!(full <= 0.01f) || !(flares <= 0f))
		{
			if (auraFlames == null)
			{
				auraFlames = new Crown(this, holder, "aura", add: false, 1, 1f, Flames());
				auraHeart = new Crown(this, holder, "aura_core", add: false, 2, 1f, Heart());
				auraFever = new Crown(this, holder, "aura", add: false, 3, 1f, Heart());
				auraGlow = new Crown(this, holder, "aura", add: true, 4, 0.38f, Flames());
			}
			Vector3 vector = hips - cameraPosition;
			float magnitude = vector.magnitude;
			vector.y = 0f;
			vector = ((vector.sqrMagnitude > 0.0001f) ? vector.normalized : Vector3.ProjectOnPlane(cameraRotation * Vector3.up, Vector3.up).normalized);
			Vector3 foot = new Vector3(hips.x, hips.y + auraFoot, hips.z);
			float num = Mathf.Lerp(1.6f, 2.65f, Mathf.Pow(full, 1.2f)) * size * (1f + 0.22f * flares);
			float breadth = Mathf.Lerp(1.15f, 1f, full);
			Vector3 blown = -Vector3.ClampMagnitude(auraWind, 9f) * (0.1f * num);
			int num2 = Mathf.FloorToInt(auraClock);
			float num3 = Mathf.Clamp01(full * 9f + flares) * Mathf.Clamp01((magnitude - 0.9f * size) / (0.8f * size));
			float num4 = Mathf.Lerp(0.12f, 0.95f, Mathf.Pow(full, 1.25f)) * num3;
			Color c = Color.Lerp(Color.white, Reddest, full);
			auraFlames.Show(foot, vector, num, breadth, blown, num2, c, num4);
			auraGlow.Show(foot, vector, num, breadth, blown, num2, c, num4);
			auraHeart.Show(foot, vector, num, breadth, blown, num2 + 2, Color.white, Mathf.Lerp(0.42f, 0.14f, full) * num3);
			auraFever.Show(foot, vector, num, breadth, blown, num2 + 3, c, num4 * full);
		}
	}

	private void EndAura()
	{
		auraFlames?.End();
		auraGlow?.End();
		auraHeart?.End();
		auraFever?.End();
	}

	private void ClearAura()
	{
		auraFlames?.Clear();
		auraGlow?.Clear();
		auraHeart?.Clear();
		auraFever?.Clear();
	}

	public void Tear(Vector3[][] lines, float width, Color c, float strength, float life, Transform carry = null, bool flat = false, float opens = 0.05f)
	{
		if (!flat)
		{
			TearLayer("claw_dark", add: false, lines, width * 1.5f, Night, 1f, 0.8f, life * 1.15f, 2, carry, flat: false, opens);
		}
		TearLayer(flat ? "furrow" : "claw", !flat, lines, width, c, strength, 1f, life, flat ? 3 : 6, carry, flat, opens);
		TearLayer("line", add: true, lines, width * (flat ? 0.9f : 0.34f), flat ? c : Pale, strength * (flat ? 1.3f : 1.5f), 1f, life * (flat ? 0.45f : 0.7f), 7, carry, flat, opens * 0.9f);
	}

	private void TearLayer(string picture, bool add, Vector3[][] lines, float width, Color c, float strength, float alpha, float life, int order, Transform carry, bool flat, float opens)
	{
		Piece piece = Take(Shape.Rake, picture, add, life, order);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		Vector3 mid = lines[0][lines[0].Length / 2];
		Vector3 origin = (carry ? carry.position : Vector3.zero);
		float num = 0f;
		for (int i = 0; i < 5; i++)
		{
			bool flag = i < lines.Length;
			Vector3[] line = lines[flag ? i : 0];
			float num2 = (flag ? (width * (1f - 0.12f * Mathf.Abs((float)i - (float)(lines.Length - 1) * 0.5f))) : 0f);
			for (int j = 0; j < 22; j++)
			{
				float num3 = (float)j / 21f;
				Vector3 vector = Along(line, num3);
				Vector3 normalized = Vector3.Cross(Along(line, Mathf.Min(1f, num3 + 0.04f)) - Along(line, Mathf.Max(0f, num3 - 0.04f)), flat ? Vector3.up : (vector - cameraPosition)).normalized;
				if (num == 0f)
				{
					num = 1f;
				}
				float num4 = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(MathF.PI * Mathf.Pow(num3, flat ? 0.55f : 1.45f))), 0.75f);
				int num5 = i * 22 + j;
				piece.src0[num5] = vector;
				piece.src1[num5] = normalized * (num2 * num4);
				piece.uv[num5 * 2] = new Vector2(num3, 1f);
				piece.uv[num5 * 2 + 1] = new Vector2(num3, 0f);
			}
		}
		piece.own.uv = piece.uv;
		piece.step = (Piece p, float x) =>
		{
			Vector3 vector2 = (carry ? ((carry.position - origin) * 0.3f) : Vector3.zero);
			float num6 = Smooth((p.age - opens) / Mathf.Max(0.01f, p.life - opens));
			for (int k = 0; k < 5; k++)
			{
				float num7 = (p.age - (float)k * 0.004f) / opens;
				for (int l = 0; l < 22; l++)
				{
					float num8 = (float)l / 21f;
					int num9 = k * 22 + l;
					float a = Mathf.Clamp01((num7 - num8) * 4f + 0.25f) * (flat ? (1f - num6) : (Mathf.Clamp01((num8 - num6 * 1.15f + 0.15f) * 4f) * (1f - x * x)));
					Vector3 vector3 = p.src1[num9] * (flat ? 1f : (1f - 0.65f * num6));
					p.v[num9 * 2] = p.src0[num9] + vector3 + vector2;
					p.v[num9 * 2 + 1] = p.src0[num9] - vector3 + vector2;
					p.col[num9 * 2] = (p.col[num9 * 2 + 1] = new Color(1f, 1f, 1f, a));
				}
			}
			p.own.vertices = p.v;
			p.own.colors = p.col;
			p.own.bounds = new Bounds(mid + vector2, Vector3.one * 9f);
			float strength2 = (flat ? Mathf.Lerp(strength, 0.22f, Smooth(x * 1.7f)) : strength);
			Paint(p.mr, flat ? Color.Lerp(c, Night, Smooth(x * 1.5f)) : c, strength2, alpha);
		};
		piece.step(piece, 0f);
	}

	private static Vector3 Along(Vector3[] line, float s)
	{
		float num = Mathf.Clamp01(s) * (float)(line.Length - 1);
		int num2 = Mathf.Min((int)num, line.Length - 2);
		return Curve(line, num2, num - (float)num2);
	}

	public GreatClaw Grow(GreatClaw claw)
	{
		Piece piece = Take(Shape.Rake, "talon", add: false, 0f, 4);
		Piece piece2 = Take(Shape.Rake, "talon", add: true, 0f, 6);
		Piece[] array = new Piece[3];
		for (int i = 0; i < array.Length; i++)
		{
			int n = i;
			array[n] = Take(Shape.Rake, (n == 2) ? "line" : "talon", n == 2, 0f, (n == 2) ? 6 : 3);
			array[n].step = (Piece p, float _) =>
			{
				ShapeArm(p, claw, n);
			};
		}
		piece.step = (Piece p, float _) =>
		{
			ShapeFingers(p, claw, 1f, Crimson, 1f, 0.9f);
		};
		piece2.step = (Piece p, float _) =>
		{
			ShapeFingers(p, claw, 1.04f, Blood, 1.9f, 0.85f);
		};
		Piece[] array2 = new Piece[5]
		{
			piece,
			piece2,
			array[0],
			array[1],
			array[2]
		};
		foreach (Piece piece3 in array2)
		{
			piece3.tr.position = Vector3.zero;
			piece3.tr.rotation = Quaternion.identity;
			piece3.step(piece3, 0f);
		}
		return claw;
	}

	private void ShapeFingers(Piece p, GreatClaw h, float fat, Color c, float strength, float alpha)
	{
		if (h.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 normalized = h.forward.normalized;
		Vector3 vector = Vector3.Cross(h.up, normalized).normalized * (h.left ? (-1f) : 1f);
		Vector3 vector2 = Vector3.Cross(normalized, vector).normalized * (h.left ? (-1f) : 1f);
		for (int i = 0; i < 5; i++)
		{
			bool flag = i == 0;
			Vector3 vector3 = Quaternion.AngleAxis(fingerSplay[i] * (1f - 0.55f * h.closed) * (h.left ? (-1f) : 1f), vector2) * normalized;
			Vector3 vector4 = h.palm + (vector * fingerSide[i] + normalized * (flag ? (-0.12f) : 0.1f)) * h.size;
			float num = fingerLength[i] * h.size / 21f;
			float num2 = (float)i * 1.7f;
			for (int j = 0; j < 22; j++)
			{
				float num3 = (float)j / 21f;
				float f = (Mathf.Lerp(-24f, 8f, h.closed) + (38f + 118f * h.closed) * Mathf.Pow(num3, 1.15f) + 2.5f * Mathf.Sin(p.age * 9f + num2)) * (MathF.PI / 180f);
				Vector3 vector5 = vector3 * Mathf.Cos(f) - vector2 * Mathf.Sin(f);
				float num4 = (flag ? 0.085f : 0.092f) * h.size * fat * (Mathf.Pow(1f - num3, 0.62f) * 0.92f + 0.1f * Mathf.Exp(0f - Mathf.Pow((num3 - 0.36f) / 0.07f, 2f)) + 0.08f * Mathf.Exp(0f - Mathf.Pow((num3 - 0.66f) / 0.06f, 2f)));
				Vector3 vector6 = Vector3.Cross(vector5, vector4 - cameraPosition).normalized * num4;
				int num5 = i * 22 + j;
				p.v[num5 * 2] = vector4 + vector6;
				p.v[num5 * 2 + 1] = vector4 - vector6;
				p.uv[num5 * 2] = new Vector2(num3, 1f);
				p.uv[num5 * 2 + 1] = new Vector2(num3, 0f);
				p.col[num5 * 2] = (p.col[num5 * 2 + 1] = new Color(1f, 1f, 1f, Smooth(num3 * 4.5f)));
				vector4 += vector5 * num;
			}
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(h.palm, Vector3.one * 5f);
		Paint(p.mr, c, strength, alpha * h.alpha);
	}

	private void ShapeArm(Piece p, GreatClaw h, int n)
	{
		if (h.gone)
		{
			p.dead = true;
			return;
		}
		bool flag = n == 2;
		Vector3 vector = h.palm + h.forward.normalized * (0.1f * h.size);
		Vector3 vector2 = vector - h.wrist;
		Vector3 normalized = vector2.normalized;
		Vector3 normalized2 = Vector3.Cross(h.up, normalized).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		for (int i = 0; i < 5; i++)
		{
			float num = (flag ? armVeins[i].x : ((float)(i * 2 + n) * MathF.PI / 5f));
			float num2 = (flag ? armVeins[i].y : 0f);
			float num3 = (float)i * 2.3f + (float)n * 1.1f;
			for (int j = 0; j < 22; j++)
			{
				float num4 = (float)j / 21f;
				float f = num + num2 * Smooth((num4 - 0.12f - 0.11f * (float)i) / 0.3f) + (flag ? (0.1f * Mathf.Sin(num4 * 17f + num3)) : (0.05f * Mathf.Sin(num4 * 9f + num3)));
				float num5 = ForearmAt(num4) * h.size * (flag ? 1.12f : (1f + 0.05f * Mathf.Sin(num4 * 11f + num3 * 2f)));
				Vector3 vector3 = h.wrist + vector2 * num4 + normalized2 * (Mathf.Cos(f) * num5) + normalized3 * (Mathf.Sin(f) * num5 * 0.72f);
				float num6 = (flag ? (0.021f * h.size * (1f + 0.35f * Mathf.Sin(num4 * 23f + num3))) : (num5 * 0.46f));
				Vector3 vector4 = Vector3.Cross(normalized, vector3 - cameraPosition).normalized * num6;
				int num7 = i * 22 + j;
				p.v[num7 * 2] = vector3 + vector4;
				p.v[num7 * 2 + 1] = vector3 - vector4;
				p.uv[num7 * 2] = new Vector2(0.08f + num4 * 0.8f, 1f);
				p.uv[num7 * 2 + 1] = new Vector2(0.08f + num4 * 0.8f, 0f);
				float num8 = 0.72f + 0.28f * Mathf.Pow(0.5f + 0.5f * Mathf.Cos((num4 * 1.3f - p.age * 5.5f) * MathF.PI * 2f), 3f);
				float a = Smooth(num4 * 9f) * (flag ? Smooth((1f - num4) * 7f) : 1f);
				p.col[num7 * 2] = (p.col[num7 * 2 + 1] = new Color(num8, num8, num8, a));
			}
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(vector, Vector3.one * 9f);
		Paint(p.mr, flag ? Scarlet : Crimson, flag ? 2.6f : 1.05f, (flag ? 0.95f : 0.92f) * h.alpha);
	}

	private static float ForearmAt(float s)
	{
		return Mathf.Lerp(0.03f, 1f, Smooth(s / 0.2f)) * (0.088f + 0.07f * Mathf.Exp(0f - Mathf.Pow((s - 0.34f) / 0.24f, 2f)) + 0.016f * Smooth((s - 0.86f) / 0.14f));
	}

	public void Impact(Vector3 pos, Vector3 along, float power, Color c)
	{
		along = along.normalized;
		pos = InFront(pos, 0.45f);
		if (power < 0.5f)
		{
			Glint(pos, 0.24f, c, 3f, 0.13f);
			Spill(pos, along * 2f, 3, 0.8f);
			return;
		}
		Glint(pos, 0.46f * power, Pale, 4.2f, 0.18f);
		Glow(pos, 0.55f * power, c, 1.5f, 0.22f);
		Vector3 normalized = Vector3.Cross(along, cameraRotation * Vector3.forward).normalized;
		for (int i = -1; i <= 1; i++)
		{
			Cut(pos + normalized * ((float)i * 0.13f * power), along, (1f - 0.2f * (float)Mathf.Abs(i)) * power, 0.05f * power, 0.24f, c, 2.8f);
		}
		Spill(pos, along * 3.4f, (int)(8f * power), power);
		for (int j = 0; (float)j < 5f * power; j++)
		{
			sparks.Add(pos, (along * Range(1.5f, 6f) + UnityEngine.Random.onUnitSphere * 2.6f) * Mathf.Sqrt(power), Range(0.14f, 0.34f), 0.017f, (j % 3 == 0) ? Pale : c, 5f, 6f, 2.4f);
		}
	}

	public void Spill(Vector3 pos, Vector3 along, int n, float power)
	{
		for (int i = 0; i < n; i++)
		{
			drops.Add(pos, along * Range(0.3f, 1.2f) + (UnityEngine.Random.onUnitSphere * 2.2f + Vector3.up * 1.3f) * Mathf.Sqrt(power), Range(0.3f, 0.6f), Range(0.012f, 0.034f), Color.white, 1f, 10f, 1.4f);
		}
	}

	public void Embers(Vector3 pos, int n, float speed, Color c, float life, float size = 0.02f, float strength = 5f, float gravity = 3f)
	{
		for (int i = 0; i < n; i++)
		{
			sparks.Add(pos, UnityEngine.Random.onUnitSphere * speed * Range(0.35f, 1f), life * Range(0.5f, 1.1f), size, (i % 4 == 0) ? Pale : c, strength, gravity, 2f);
		}
	}

	public void Crash(Vector3 ground, Vector3 forward, float reach)
	{
		Vector3 vector = ground + forward * 0.55f + Vector3.up * 0.04f;
		Vector3 normalized = Vector3.Cross(Vector3.up, forward).normalized;
		for (int i = -1; i <= 1; i += 2)
		{
			Vector3[][] array = new Vector3[4][];
			for (int j = 0; j < 4; j++)
			{
				array[j] = new Vector3[8];
				Vector3 vector2 = Quaternion.AngleAxis((float)i * (3f + (float)j * 7.5f), Vector3.up) * forward;
				float num = reach * (1f - 0.1f * (float)j) * Range(0.9f, 1.05f);
				for (int k = 0; k < 8; k++)
				{
					float num2 = (float)k / 7f;
					Vector3 vector3 = ground + normalized * ((float)i * (0.07f + 0.075f * (float)j)) + forward * 0.25f + vector2 * (num * num2) + normalized * (0.05f * Mathf.Sin(num2 * 7f + (float)j * 2f) * num2);
					vector3.y = FloorBelow(vector3 + Vector3.up) + 0.03f;
					array[j][k] = vector3;
				}
			}
			Tear(array, 0.075f, Blood, 2.6f, 1.5f, null, flat: true);
		}
		Ring(vector, Floor, 0.2f, reach * 0.62f, 0.42f, Blood, 2.4f, "torn_ring");
		Ring(vector + Vector3.up * 0.02f, Floor, 0.1f, reach * 0.85f, 0.34f, Rose, 1.6f);
		Glow(vector + forward * 0.4f + Vector3.up * 0.2f, 1.25f, Blood, 1.15f, 0.28f);
		Glint(vector + forward * 0.35f + Vector3.up * 0.15f, 0.62f, Pale, 3.4f, 0.16f);
		for (int l = 0; l < 7; l++)
		{
			float num3 = ((float)l + 0.6f) / 7f;
			Vector3 p = ground + forward * (0.35f + reach * num3 * 0.9f) + normalized * (((l % 2 == 0) ? 1f : (-1f)) * (0.1f + 0.34f * num3));
			float high = Mathf.Lerp(0.8f, 0.42f, num3) * Range(0.85f, 1.15f);
			float wait = num3 * 0.1f;
			Quad("flame", p, cameraRotation, 0.01f, 0.34f + wait, (Piece q, float _) =>
			{
				float num5 = Mathf.Clamp01((q.age - wait) / 0.34f);
				Vector3 forward2 = q.tr.position - cameraPosition;
				forward2.y = 0f;
				q.tr.rotation = Quaternion.LookRotation(forward2);
				float num6 = high * (0.35f + 0.65f * Out(num5 * 2.2f));
				q.tr.position = p + Vector3.up * (num6 * 0.86f);
				q.tr.localScale = new Vector3(0.2f * (1f - 0.5f * num5), num6, 1f);
				Paint(q.mr, Blood, 2.8f, (q.age < wait) ? 0f : ((1f - num5) * (1f - num5 * num5)));
			}, add: true, 6);
		}
		for (int num4 = 0; num4 < 26; num4++)
		{
			Vector3 vector4 = Quaternion.AngleAxis(Range(-38f, 38f), Vector3.up) * forward;
			sparks.Add(vector + vector4 * Range(0f, reach * 0.5f), vector4 * Range(1f, 6f) + Vector3.up * Range(1.5f, 6.5f), Range(0.25f, 0.6f), 0.02f, (num4 % 4 == 0) ? Pale : Blood, 5f, 11f, 1.2f);
		}
		Spill(vector + Vector3.up * 0.1f, forward * 2f + Vector3.up * 2.2f, 22, 1.6f);
		Dust(vector, forward, 7);
	}

	public void Dust(Vector3 at, Vector3 forward, int n, float power = 1f)
	{
		for (int i = 0; i < n; i++)
		{
			Vector3 vector = Quaternion.AngleAxis(Range(-95f, 95f), Vector3.up) * forward * (Range(1.4f, 4.2f) * power) + Vector3.up * Range(0.1f, 0.8f);
			Smoke(at + vector * 0.08f + Vector3.up * 0.15f, vector, Range(0.34f, 0.62f) * power, Range(0.5f, 0.95f));
		}
	}

	public void Smoke(Vector3 at, Vector3 v, float size, float life, float gravity = -0.5f, bool pale = false)
	{
		smoke.Add(at, v, life, size, pale ? PaleDust : DustColour, 1f, gravity, 3.2f);
	}

	public void Gust(Vector3 at, Vector3 way, float power)
	{
		for (int i = 0; (float)i < 9f * power; i++)
		{
			motes.Add(at + UnityEngine.Random.onUnitSphere * 0.35f, way * Range(0.6f, 2.6f) * power + UnityEngine.Random.onUnitSphere * 0.8f, Range(0.3f, 0.6f), Range(0.012f, 0.026f), (i % 3 == 0) ? Rose : Blood, 4f, -0.4f, 2.6f);
		}
	}

	public Crosshair ShowCrosshair(Crosshair c)
	{
		float hot = 0f;
		float shut = 0f;
		for (int i = 0; i < 4; i++)
		{
			bool ring = i > 1;
			bool dark = i % 2 == 0;
			Piece piece = Take(Shape.Quad, ring ? "aim_ring" : "aim_cross", !dark, 0f, 30 + i);
			piece.step = (Piece q, float _) =>
			{
				if (!ring & dark)
				{
					hot = Mathf.MoveTowards(hot, c.onSomebody ? 1f : 0f, Time.deltaTime * 9f);
					shut = (c.closes ? (shut + Time.deltaTime / 0.16f) : 0f);
				}
				if (c.gone || shut >= 1f)
				{
					q.dead = true;
				}
				else
				{
					float num2 = Out(q.age / 0.22f);
					float size = HalfHeight * 0.085f * (ring ? Mathf.Lerp(1.05f, 1.75f, c.left) : (1f - 0.14f * hot)) * (2f - num2) * (1f - 0.55f * Smooth(shut));
					Lie(q, dark ? (new Vector2(0.0012f, -0.0012f) * HalfHeight) : Vector2.zero, size, ring ? (q.age * -26f) : (45f * hot));
					float num3 = num2 * (1f - shut) * (ring ? 0.85f : 1f);
					Paint(q.mr, dark ? Night : (ring ? Color.Lerp(Pale, Blood, Mathf.Max(hot, shut)) : Pale), dark ? 1f : (1.5f + 1.1f * hot + 2f * shut), dark ? (0.7f * num3) : num3);
				}
			};
			piece.step(piece, 0f);
		}
		for (int num = 0; num < 2; num++)
		{
			bool seal = num == 1;
			Piece piece2 = Take(Shape.Quad, seal ? "seal" : "ring", add: true, 0f, 4);
			piece2.step = (Piece q, float _) =>
			{
				if (c.gone || (c.closes && shut >= 1f))
				{
					q.dead = true;
				}
				else
				{
					float num2 = Out(q.age / 0.3f);
					q.tr.position = c.place + Vector3.up * 0.06f;
					q.tr.rotation = Floor * Quaternion.AngleAxis(q.age * (seal ? 24f : 0f), Vector3.forward);
					q.tr.localScale = Vector3.one * (c.reach * (seal ? 0.42f : 1f) * num2);
					Paint(q.mr, Blood, seal ? 1.5f : 1.9f, num2 * (seal ? 0.22f : (0.62f + 0.16f * Mathf.Sin(q.age * 7f))));
				}
			};
			piece2.step(piece2, 0f);
		}
		return c;
	}

	public Spear Conjure(Spear s)
	{
		Piece piece = Quad("spear_dark", s.tail, Quaternion.identity, 1f, 0f, null, add: false, 2);
		Piece piece2 = Quad("spear", s.tail, Quaternion.identity, 1f, 0f, null, add: true, 7);
		Piece piece3 = Quad("spear", s.tail, Quaternion.identity, 1f, 0f, null, add: true, 6);
		Piece piece4 = Quad("spearhead_dark", s.tail, Quaternion.identity, 1f, 0f, null, add: false, 3);
		Piece piece5 = Quad("spearhead", s.tail, Quaternion.identity, 1f, 0f, null, add: true, 9);
		Piece piece6 = Take(Shape.Strip, "plasma", add: true, 0f, 8);
		Piece piece7 = Take(Shape.Rake, "streak", add: true, 0f, 8);
		Piece piece8 = Take(Shape.Rake, "line", add: true, 0f, 9);
		piece.step = (Piece p, float _) =>
		{
			LaySpear(p, s, 1.06f, 1.25f, Night, 1f, 0.75f, 0f);
		};
		piece2.step = (Piece p, float _) =>
		{
			LaySpear(p, s, 1f, 1f, Scarlet, 2.5f * s.heat, 1f, 23f);
		};
		piece3.step = (Piece p, float _) =>
		{
			LaySpear(p, s, 1.03f, 1.45f, Blood, 1.1f * s.heat, 0.75f, 31f);
		};
		piece4.step = (Piece p, float _) =>
		{
			LayHead(p, s, 1.12f, Night, 1f, 1f);
		};
		piece5.step = (Piece p, float _) =>
		{
			LayHead(p, s, 1f, Scarlet, 4.2f * s.heat, 1f);
		};
		piece6.step = (Piece p, float _) =>
		{
			ShapeStream(p, s);
		};
		piece7.step = (Piece p, float _) =>
		{
			ShapeCoils(p, s);
		};
		piece8.step = (Piece p, float _) =>
		{
			ShapeBolts(p, s);
		};
		Piece[] array = new Piece[3] { piece6, piece7, piece8 };
		foreach (Piece obj in array)
		{
			obj.tr.position = Vector3.zero;
			obj.tr.rotation = Quaternion.identity;
		}
		array = new Piece[8] { piece, piece2, piece3, piece4, piece5, piece6, piece7, piece8 };
		foreach (Piece piece9 in array)
		{
			piece9.step(piece9, 0f);
		}
		return s;
	}

	private void LaySpear(Piece p, Spear s, float longer, float broader, Color c, float strength, float alpha, float flicker)
	{
		if (s.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = s.tip - s.tail;
		float magnitude = vector.magnitude;
		int num = (int)(p.age * flicker);
		float num2 = ((flicker > 0f) ? (0.82f + 0.36f * Mathf.Abs(Mathf.Sin((float)num * 12.9898f) * 43758.5f % 1f)) : 1f);
		p.tr.position = s.tail + vector * (0.5f + (longer - 1f) * 0.3f);
		Lay(p, vector);
		p.tr.localScale = new Vector3(magnitude * 0.5f * longer, magnitude * 0.125f * s.breadth * broader * num2 * ((num % 2 == 0) ? 1f : (-1f)), 1f);
		Paint(p.mr, c, strength * (0.9f + 0.2f * num2), alpha * s.alpha);
	}

	private void LayHead(Piece p, Spear s, float larger, Color c, float strength, float alpha)
	{
		if (s.gone)
		{
			p.dead = true;
			return;
		}
		float length = s.Length;
		float num = 0.29f * length * 0.5f * larger * Mathf.Lerp(1f, s.breadth, 0.5f);
		p.tr.position = s.tip - s.Along * (0.29f * length * 0.5f - 0.012f * length);
		Lay(p, s.Along);
		p.tr.localScale = new Vector3(num * 1.1f, num * 0.98f * (1f + 0.03f * Mathf.Sin(p.age * 47f)), 1f);
		Paint(p.mr, c, strength, alpha * s.alpha);
	}

	private static float SpearProfile(float x)
	{
		if (!(x < 0.68f))
		{
			if (!(x < 0.82f))
			{
				return Mathf.Lerp(0.62f, 0.02f, In((x - 0.82f) / 0.18f));
			}
			return Mathf.Lerp(0.34f, 0.62f, Smooth((x - 0.68f) / 0.14f));
		}
		return Mathf.Lerp(0.1f, 0.34f, x / 0.68f);
	}

	private void ShapeStream(Piece p, Spear s)
	{
		if (s.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = s.tip - s.tail;
		float magnitude = vector.magnitude;
		Vector3 vector2 = vector / Mathf.Max(magnitude, 0.01f);
		for (int i = 0; i < 44; i++)
		{
			float num = (float)i / 43f;
			Vector3 vector3 = s.tail + vector * num;
			Vector3 vector4 = Vector3.Cross(vector2, vector3 - cameraPosition).normalized * (SpearProfile(num) * magnitude * 0.058f * s.breadth * (1f + 0.14f * Mathf.Sin(num * 23f - p.age * 41f)));
			p.v[i * 2] = vector3 + vector4;
			p.v[i * 2 + 1] = vector3 - vector4;
			float x = num * magnitude * 0.42f + p.age * 5.2f;
			p.uv[i * 2] = new Vector2(x, 1f);
			p.uv[i * 2 + 1] = new Vector2(x, 0f);
			p.col[i * 2] = (p.col[i * 2 + 1] = new Color(1f, 1f, 1f, Mathf.Clamp01(num * 6f) * Mathf.Clamp01((1f - num) * 9f)));
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(s.tail + vector * 0.5f, Vector3.one * (magnitude + 2f));
		Paint(p.mr, Scarlet, 3.4f * s.heat, s.alpha);
		if (s.wild > 0f && s.alpha > 0.3f)
		{
			float num2 = Range(0.45f, 0.97f);
			Vector3 normalized = Vector3.Cross(vector2, UnityEngine.Random.onUnitSphere).normalized;
			if (Range(0f, 1f) < s.wild)
			{
				sparks.Add(s.tail + vector * num2 + normalized * (SpearProfile(num2) * magnitude * 0.03f), normalized * Range(0.6f, 2.6f) - vector2 * Range(0.5f, 4.5f), Range(0.12f, 0.34f), 0.012f + 0.004f * magnitude, (Range(0f, 1f) < 0.3f) ? Pale : Blood, 5f, 0f, 2f);
				motes.Add(s.tail + vector * num2, normalized * Range(0.2f, 0.9f) - vector2 * Range(0.2f, 1.2f), Range(0.25f, 0.55f), Range(0.01f, 0.022f), Scarlet, 4f, -0.6f, 2f);
			}
		}
	}

	private void Weave(Piece p, int line, int i, Vector3 at, Vector3 along, float wide, float a)
	{
		int num = line * 22 + i;
		Vector3 vector = Vector3.Cross(along, at - cameraPosition).normalized * wide;
		p.v[num * 2] = at + vector;
		p.v[num * 2 + 1] = at - vector;
		float x = (float)i / 21f;
		p.uv[num * 2] = new Vector2(x, 1f);
		p.uv[num * 2 + 1] = new Vector2(x, 0f);
		p.col[num * 2] = (p.col[num * 2 + 1] = new Color(1f, 1f, 1f, Mathf.Clamp01(a)));
	}

	private void Woven(Piece p, Vector3 middle, float size)
	{
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(middle, Vector3.one * size);
	}

	private void ShapeCoils(Piece p, Spear s)
	{
		if (s.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = s.tip - s.tail;
		float magnitude = vector.magnitude;
		Vector3 vector2 = vector / Mathf.Max(magnitude, 0.01f);
		Vector3 normalized = Vector3.Cross((Mathf.Abs(vector2.y) < 0.9f) ? Vector3.up : Vector3.right, vector2).normalized;
		Vector3 vector3 = Vector3.Cross(vector2, normalized);
		for (int i = 0; i < 5; i++)
		{
			float num = (p.age * 1.9f + (float)i * 0.2f) % 1f;
			Vector3 vector4 = s.tail;
			for (int j = 0; j < 22; j++)
			{
				float num2 = (float)j / 21f;
				float num3 = Mathf.Lerp(num * 1.15f - 0.3f, num * 1.15f, num2);
				float f = (float)i * 1.257f + num3 * 13f - p.age * 9f;
				float num4 = magnitude * (0.02f + 0.055f * Mathf.Exp(0f - Mathf.Pow((num3 - 0.74f) / 0.13f, 2f))) * s.breadth;
				Vector3 vector5 = s.tail + vector * num3 + (normalized * Mathf.Cos(f) + vector3 * Mathf.Sin(f)) * num4;
				Weave(p, i, j, vector5, (j == 0) ? vector2 : (vector5 - vector4), 0.0065f * magnitude * (0.3f + 0.7f * num2), (num3 < 0f || num3 > 0.96f) ? 0f : (num2 * Smooth((0.96f - num3) * 8f)));
				vector4 = vector5;
			}
		}
		Woven(p, s.tail + vector * 0.5f, magnitude + 2f);
		Paint(p.mr, Rose, 3f * s.heat, s.alpha);
	}

	private void ShapeBolts(Piece p, Spear s)
	{
		if (s.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = s.tip - s.tail;
		float magnitude = vector.magnitude;
		Vector3 lhs = vector / Mathf.Max(magnitude, 0.01f);
		for (int i = 0; i < 5; i++)
		{
			float num = p.age * 21f + (float)i * 0.37f;
			int num2 = (int)num;
			float a = ((Hash(num2 * 7 + i) < s.wild) ? (1f - 0.6f * (num - (float)num2)) : 0f);
			float num3 = 0.3f + 0.55f * Hash(num2 * 3 + i * 11);
			Vector3 normalized = Vector3.Cross(lhs, new Vector3(Hash(num2 + i * 5) - 0.5f, Hash(num2 * 2 + i * 3) - 0.5f, Hash(num2 * 5 + i) - 0.5f)).normalized;
			Vector3 to = s.tail + vector * Mathf.Min(0.98f, num3 + 0.22f) + normalized * (magnitude * (0.03f + 0.05f * Hash(num2 + i)));
			Jag(p, i, s.tail + vector * num3, to, normalized, magnitude * 0.035f, 0.0042f * magnitude, a, num2 * 31 + i * 17);
		}
		Woven(p, s.tail + vector * 0.5f, magnitude + 2f);
		Paint(p.mr, Pale, 3.6f * s.heat, s.alpha);
	}

	private static float Hash(int n)
	{
		float num = Mathf.Sin((float)n * 12.9898f + 4.1f) * 43758.547f;
		return num - Mathf.Floor(num);
	}

	private void Jag(Piece p, int line, Vector3 from, Vector3 to, Vector3 arch, float rough, float wide, float a, int seed)
	{
		Vector3 vector = to - from;
		Vector3 normalized = Vector3.Cross(vector, arch).normalized;
		Vector3 vector2 = from;
		for (int i = 0; i < 22; i++)
		{
			float num = (float)i / 21f;
			float num2 = Mathf.Sin(MathF.PI * num);
			Vector3 vector3 = from + vector * num + arch * (rough * (1.3f * num2 + (Hash(seed + i * 3) - 0.5f) * 2f * num2)) + normalized * (rough * (Hash(seed + i * 5 + 1) - 0.5f) * 2f * num2);
			Weave(p, line, i, vector3, (i == 0) ? vector : (vector3 - vector2), wide * (1.1f - 0.7f * num), a);
			vector2 = vector3;
		}
	}

	public void SpearIsBorn(Vector3 at, Vector3 along, float len)
	{
		Glint(at, 0.17f * len, Pale, 4f, 0.15f);
		Ring(at, Quaternion.LookRotation(along), 0.1f * len, 0.3f * len, 0.22f, Blood, 2.6f);
		for (int i = 0; i < 26; i++)
		{
			float num = Range(-0.45f, 0.5f);
			Vector3 normalized = Vector3.Cross(along, UnityEngine.Random.onUnitSphere).normalized;
			sparks.Add(at + along * (num * len) + normalized * Range(0.2f, 0.7f), normalized * (0f - Range(2f, 5f)), Range(0.08f, 0.16f), 0.014f, (i % 3 == 0) ? Pale : Blood, 5f, 0f, 0f);
		}
	}

	public void SpearIsSpent(Spear s, float speed = 2.4f)
	{
		Vector3 vector = s.tip - s.tail;
		float magnitude = vector.magnitude;
		for (int i = 0; i < 44; i++)
		{
			float num = Mathf.Pow(Range(0f, 1f), 0.7f);
			Vector3 normalized = Vector3.Cross(vector, UnityEngine.Random.onUnitSphere).normalized;
			Vector3 p = s.tail + vector * num + normalized * (SpearProfile(num) * magnitude * 0.03f);
			motes.Add(p, normalized * Range(0.2f, speed) + Vector3.up * Range(0.1f, 1.4f), Range(0.35f, 0.95f), Range(0.01f, 0.028f), (i % 4 == 0) ? Pale : Blood, 4.6f, -0.9f, 2.4f);
		}
	}

	public void ThrustTrail(Vector3 from, Vector3 to, float wide, float life)
	{
		Vector3 along = to - from;
		for (int i = 0; i < 2; i++)
		{
			bool thin = i == 1;
			Quad(thin ? "line" : "spear", from, cameraRotation, 1f, life * (thin ? 0.8f : 1f), (Piece p, float k) =>
			{
				p.tr.position = from + along * 0.5f;
				Lay(p, along);
				p.tr.localScale = new Vector3(along.magnitude * 0.5f, wide * (thin ? 0.16f : 1f) * (1f - 0.75f * Smooth(k)), 1f);
				Paint(p.mr, thin ? Pale : Blood, thin ? 3f : 2.2f, (1f - k) * (1f - k));
			}, add: true, thin ? 8 : 6);
		}
	}

	public void Swing(Vector3[] inner, Vector3[] outer, float life, Transform carry)
	{
		Layer("brush_ink", add: false, inner, outer, 1f, Night, 1f, 0.8f, life * 1.2f, 2, carry);
		Layer("brush", add: true, inner, outer, 0.95f, Blood, 2.6f, 1f, life, 6, carry);
		Layer("line", add: true, inner, outer, 0.1f, Pale, 3.4f, 1f, life * 0.75f, 8, carry);
	}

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

	public GreatWings Spread(GreatWings w)
	{
		for (int i = 0; i < 6; i++)
		{
			float side = ((i % 2 == 0) ? 1f : (-1f));
			int coat = i / 2;
			Piece p = Take(Shape.Sheet, (coat == 0) ? "wing_dark" : "wing", coat != 0, 0f, (coat == 0) ? 1 : ((coat == 1) ? 4 : 3));
			p.tr.position = Vector3.zero;
			p.tr.rotation = Quaternion.identity;
			p.done = () =>
			{
				p.own.vertices = sheetPoints;
			};
			p.step = (Piece q, float _) =>
			{
				q.dead = w.gone;
				ShapeWing(q, w, side, coat);
				float num = 1f + 0.06f * Mathf.Sin(q.age * 37f + (float)coat);
				Paint(q.mr, (coat == 0) ? Night : ((coat == 1) ? Color.white : Blood), (coat == 0) ? 1f : (((coat == 1) ? 1.35f : 0.8f) * w.heat * num), w.alpha * ((coat == 0) ? 0.72f : ((coat == 1) ? 1f : 0.5f)));
			};
			p.step(p, 0f);
		}
		return w;
	}

	private void ShapeWing(Piece p, GreatWings w, float side, int coat)
	{
		Vector3 vector = Vector3.Cross(Vector3.up, w.forward) * side;
		Vector3 vector2 = -w.forward;
		float num = w.span * ((coat == 2) ? 1.07f : 1f);
		float num2 = Mathf.Lerp(82f, 16f, w.open);
		float num3 = Mathf.Lerp(46f, 24f, w.open);
		for (int i = 0; i < sheetPoints.Length; i++)
		{
			float x = sheetCorners[i].x;
			float y = sheetCorners[i].y;
			float num4 = (num2 + num3 * x) * (MathF.PI / 180f);
			float f = (num2 * (MathF.PI / 180f) + num4) * 0.5f;
			Vector3 vector3 = (vector * Mathf.Cos(f) + vector2 * Mathf.Sin(f)) * (x * num);
			float num5 = (y - 0.32f) * num * 0.75f + Mathf.Sin(w.lift * (MathF.PI / 180f)) * x * num;
			float num6 = Mathf.Sin(MathF.PI * x) * Mathf.Sin(MathF.PI * y) * 0.16f + 0.012f * Mathf.Sin(p.age * 11f + x * 7f + y * 3f) * x;
			p.v[i] = w.root + vector * 0.06f + vector3 + Vector3.up * num5 + vector2 * (num6 * num + 0.06f);
		}
		p.own.vertices = p.v;
		p.own.bounds = new Bounds(w.root, Vector3.one * (num * 3f));
	}

	public void WingsBurst(Vector3 root, Vector3 ground, Vector3 forward, float reach)
	{
		Vector3 vector = Vector3.Cross(Vector3.up, forward);
		Vector3 vector2 = ground + Vector3.up * 0.06f;
		rubbleFloor = ground.y;
		Flash(Scarlet, 0.26f, 0.16f);
		Burst(root, 2.2f, Blood, 3f, 0.24f);
		Glint(root, 1.6f, Pale, 4.6f, 0.18f);
		Ring(vector2, Floor, 0.4f, reach * 1.05f, 0.46f, Blood, 3f, "torn_ring");
		Ring(vector2 + Vector3.up * 0.02f, Floor, 0.3f, reach * 0.8f, 0.34f, Pale, 1.6f);
		Seal(vector2, Floor, reach * 0.62f, 1f, 1.8f, 0f, 220f);
		for (int i = 0; i < 2; i++)
		{
			int n = i;
			Wall("gale", vector2, Quaternion.LookRotation(Vector3.up, forward), 0.44f + 0.08f * (float)i, add: true, 5, (Piece p, float k) =>
			{
				float num3 = reach * (0.12f + 0.94f * Out(k));
				ShapeWall(p, num3, num3 * (1.1f + 0.1f * (float)n), 0f, (1.9f + 0.8f * (float)n) * Mathf.Sin(MathF.PI * Mathf.Sqrt(k * 0.92f + 0.04f)), 5f, ((n == 0) ? 1f : (-0.7f)) * p.age * 1.6f, 1f, 0.4f);
				Paint(p.mr, (n == 0) ? Blood : Rose, 2.6f - 0.8f * (float)n, (1f - k) * (1f - k * k));
			});
		}
		for (int num = 0; num < 40; num++)
		{
			Vector3 vector3 = Quaternion.AngleAxis((float)num * 9f + Range(-4f, 4f), Vector3.up) * forward;
			rays.Add(ground + vector3 * Range(0.6f, 2.4f) + Vector3.up * Range(0.2f, 1.9f), vector3, Range(1.2f, 3.4f), Range(0.01f, 0.024f), (num % 3 == 0) ? Pale : Blood, 1.3f);
			sparks.Add(root + vector3 * 0.3f, vector3 * Range(6f, 20f) + Vector3.up * Range(-1f, 4f), Range(0.2f, 0.5f), Range(0.013f, 0.024f), (num % 3 == 0) ? Pale : Blood, 5f, 3f, 2.2f);
		}
		for (int num2 = 0; num2 < 10; num2++)
		{
			Dust(ground, Quaternion.AngleAxis((float)num2 * 36f, Vector3.up) * forward, 5, 1.9f);
		}
		Bats(root + vector * 1.2f, 14, 8f, vector * 4f + Vector3.up * 2f, 1.1f, 0.16f);
		Bats(root - vector * 1.2f, 14, 8f, -vector * 4f + Vector3.up * 2f, 1.1f, 0.16f);
	}

	public void WingsShed(GreatWings w)
	{
		if (!(Range(0f, 1f) > 0.55f))
		{
			float num = ((Range(0f, 1f) < 0.5f) ? 1f : (-1f));
			Vector3 vector = Vector3.Cross(Vector3.up, w.forward) * num;
			Vector3 p = w.root + vector * (w.span * Range(0.3f, 0.95f) * Mathf.Lerp(0.4f, 0.85f, w.open)) - w.forward * (w.span * Range(0.2f, 0.5f)) + Vector3.up * (w.span * Range(-0.2f, 0.5f));
			motes.Add(p, Vector3.down * Range(0.1f, 0.6f) - w.forward * Range(0f, 0.6f), Range(0.5f, 1.1f), Range(0.01f, 0.024f), (Range(0f, 1f) < 0.25f) ? Pale : Blood, 4.2f, 0.3f, 1f);
		}
	}

	public Mark Brand(Mark m)
	{
		for (int i = 0; i < 2; i++)
		{
			bool dark = i == 0;
			Quad(dark ? "prey_dark" : "prey", m.over, cameraRotation, 0.34f, 0f, (Piece p, float _) =>
			{
				p.dead = m.gone;
				float t = In(p.age / 0.16f);
				float num = 0.34f * (Mathf.Lerp(3.4f, 1f, t) + 0.3f * m.jump) * (1f + 0.035f * Mathf.Sin(p.age * 5f));
				p.roll = Mathf.Lerp(120f, 0f, t);
				p.tr.position = InFront(m.over, 0.25f);
				p.tr.localScale = Vector3.one * num;
				Paint(p.mr, dark ? Night : Color.white, dark ? 1f : (1.5f + 2.2f * m.jump + ((m.left < 0.2f) ? (0.8f * Mathf.Sin(p.age * 26f)) : 0f)), m.alpha * Mathf.Clamp01(p.age / 0.06f) * (dark ? 0.8f : 1f));
			}, !dark, dark ? 11 : 12).face = true;
		}
		Piece piece = Take(Shape.Strip, "line", add: true, 0f, 12);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		piece.step = (Piece p, float _) =>
		{
			p.dead = m.gone;
			Vector3 vector = InFront(m.over, 0.25f);
			Quaternion quaternion = Facing(vector);
			for (int j = 0; j < 44; j++)
			{
				float f = (float)j / 43f * Mathf.Clamp01(m.left) * MathF.PI * 2f;
				Vector3 vector2 = quaternion * new Vector3(Mathf.Sin(f), Mathf.Cos(f), 0f);
				float num = 0.3808f;
				p.v[j * 2] = vector + vector2 * (num + 0.02f);
				p.v[j * 2 + 1] = vector + vector2 * (num - 0.02f);
				p.uv[j * 2] = new Vector2(0.5f, 1f);
				p.uv[j * 2 + 1] = new Vector2(0.5f, 0f);
				p.col[j * 2] = (p.col[j * 2 + 1] = Color.white);
			}
			p.own.vertices = p.v;
			p.own.uv = p.uv;
			p.own.colors = p.col;
			p.own.bounds = new Bounds(vector, Vector3.one);
			Paint(p.mr, (m.left < 0.25f) ? Pale : Rose, 3.2f, m.alpha * Smooth((p.age - 0.16f) / 0.2f));
		};
		piece.step(piece, 0f);
		Quad("torn_ring", m.ground, Floor, 0.8f, 0f, (Piece p, float _) =>
		{
			p.dead = m.gone;
			p.tr.position = m.ground + Vector3.up * 0.05f;
			p.tr.rotation = Quaternion.AngleAxis(p.age * 50f, Vector3.up) * Floor;
			p.tr.localScale = Vector3.one * (0.8f + 0.05f * Mathf.Sin(p.age * 5f));
			Paint(p.mr, Blood, 1.8f, 0.7f * m.alpha * Smooth(p.age / 0.25f));
		}, add: true, 3);
		return m;
	}

	public void Branded(Vector3 over, Vector3 body)
	{
		Ring(over, Facing(over), 0.1f, 0.95f, 0.26f, Blood, 3f, "torn_ring");
		Glint(over, 0.8f, Pale, 4.4f, 0.18f);
		Shockball(body, 0.85f, 0.28f, Blood, 1.8f);
		Embers(over, 16, 4.5f, Blood, 0.35f);
	}

	public void Unbranded(Vector3 over)
	{
		Embers(over, 14, 2.4f, Blood, 0.5f);
		Ring(over, Facing(over), 0.34f, 0.6f, 0.22f, Blood, 2f);
	}

	public void HuntingWind(Vector3 body, Vector3 way, float power)
	{
		Quaternion quaternion = Quaternion.LookRotation(way);
		for (int i = 0; i < 7; i++)
		{
			float f = Range(0f, MathF.PI * 2f);
			Vector3 vector = quaternion * new Vector3(Mathf.Cos(f) * Range(0.35f, 0.85f), Mathf.Sin(f) * Range(0.35f, 0.85f), Range(-0.6f, 0.9f));
			rays.Add(body + vector, way, Range(0.6f, 1.8f) * power, Range(0.006f, 0.015f), (i % 3 == 0) ? Pale : Blood, 0.8f * power);
		}
	}

	public void Say(string picture, Func<Vector3> at, float size, float life, bool shakes)
	{
		Quad(picture, at(), cameraRotation, size, life, (Piece p, float k) =>
		{
			float num = Snap(p.age / 0.13f);
			float num2 = Smooth((life - p.age) / 0.12f);
			float num3 = size * num * (1f + 0.1f * (1f - num2));
			float num4 = (shakes ? (0.01f * size) : 0f);
			Vector3 vector = cameraRotation * Vector3.up;
			Vector3 vector2 = cameraRotation * Vector3.right;
			p.tr.position = InFront(at() + vector2 * (num3 * 0.6f + 0.3f) + vector * (num3 * 0.36f + 0.08f), 0.5f) + vector2 * (num4 * Mathf.Sin(p.age * 83f)) + vector * (num4 * Mathf.Sin(p.age * 71f + 1f));
			p.tr.rotation = cameraRotation * Quaternion.AngleAxis(shakes ? (1.4f * Mathf.Sin(p.age * 61f)) : (3f * (1f - num)), Vector3.forward);
			p.tr.localScale = new Vector3(num3, num3 * 0.5f, 1f);
			Paint(p.mr, Color.white, 1f, num2);
		}, add: false, 14);
	}

	public Moon CallMoon(Moon m)
	{
		for (int i = 0; i < 2; i++)
		{
			bool glow = i == 1;
			Quad(glow ? "glow" : "moon", m.at, cameraRotation, 0.1f, 0f, (Piece p, float _) =>
			{
				p.dead = m.gone;
				p.tr.position = m.at;
				p.tr.localScale = Vector3.one * (m.size * (glow ? 2.1f : 1.25f) * (0.82f + 0.18f * m.risen));
				Paint(p.mr, glow ? Blood : Color.white, glow ? (0.55f * m.heat) : (1.25f * m.heat), m.alpha * m.risen * (glow ? 0.8f : 1f));
			}, glow, (!glow) ? 1 : 0).face = true;
		}
		return m;
	}

	public void Moonlight(Moon m, Vector3 hand, float power, float clock)
	{
		Vector3 vector = hand - m.at;
		float magnitude = vector.magnitude;
		vector /= Mathf.Max(magnitude, 0.01f);
		Vector3 normalized = Vector3.Cross(vector, Vector3.up).normalized;
		Vector3 vector2 = Vector3.Cross(normalized, vector);
		for (int i = 0; i < 84; i++)
		{
			float num = (clock * (1.3f + 0.5f * Hash(i * 5)) + Hash(i * 3)) % 1f;
			float num2 = 1f - (1f - num) * (1f - num);
			float f = (float)i * 2.39996f + clock * 1.5f;
			float num3 = m.size * 0.85f * Mathf.Sqrt(Hash(i * 7)) * (1f - num2) * (1f - num2) + 0.55f * Mathf.Sqrt(Hash(i * 11)) * Mathf.Sqrt(1f - num2);
			Vector3 vector3 = m.at + vector * (magnitude * num2) + (normalized * Mathf.Cos(f) + vector2 * Mathf.Sin(f)) * num3;
			Vector3 vector4 = hand - vector3;
			rays.Add(vector3, vector4.normalized, Mathf.Min(vector4.magnitude, 0.5f + 1.5f * (1f - num2)), 0.012f + 0.034f * (1f - num2), (i % 4 == 0) ? Rose : Blood, power * Mathf.Clamp01(num2 * 5f) * Mathf.Clamp01((1f - num2) * 14f) * 2.2f);
		}
	}

	public void MoonBreaks(Moon m)
	{
		for (int i = 0; i < 70; i++)
		{
			float f = Range(0f, MathF.PI * 2f);
			float num = Mathf.Sqrt(Range(0f, 1f)) * m.size;
			Vector3 vector = cameraRotation * new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f);
			motes.Add(m.at + vector * num, vector * Range(0.4f, 2.4f) + Vector3.down * Range(0.2f, 1.4f), Range(0.8f, 1.7f), Range(0.05f, 0.13f), (i % 5 == 0) ? Rose : Blood, 3.4f, 0.6f, 0.8f);
		}
	}

	public void LightRunsAlong(Spear s, float k, float power)
	{
		if (!(k > 1f))
		{
			Vector3 vector = Vector3.Lerp(s.tail, s.tip, k);
			Vector3 normalized = Vector3.Cross(s.Along, Vector3.up).normalized;
			Vector3 vector2 = Vector3.Cross(normalized, s.Along);
			for (int i = 0; i < 12; i++)
			{
				float f = (float)i * MathF.PI / 6f + k * 5f;
				Vector3 vector3 = normalized * Mathf.Cos(f) + vector2 * Mathf.Sin(f);
				float num = 0.3f + 0.34f * Mathf.Sin(MathF.PI * k);
				rays.Add(vector + vector3 * num - s.Along * 0.5f, s.Along, 0.55f + 0.5f * power, 0.014f, (i % 3 == 0) ? Pale : Blood, 1.3f * power);
			}
		}
	}

	public void PointBurns(Spear s, float k)
	{
		for (int i = 0; i < 4; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			float num = Range(0.8f, 2.4f);
			rays.Add(s.tip + onUnitSphere * num, -onUnitSphere, num * Range(0.35f, 0.75f), 0.012f, (i % 2 == 0) ? Pale : Blood, 0.5f + 1.2f * k);
		}
		if (Range(0f, 1f) < 0.3f)
		{
			Glint(s.tip, (0.5f + 1.3f * k) * Range(0.8f, 1.2f), (Range(0f, 1f) < 0.5f) ? Pale : Scarlet, 4.4f, 0.07f, Range(0f, 90f));
		}
	}

	public void Pebbles(Vector3 ground, float power)
	{
		rubbleFloor = ground.y;
		if (!(Range(0f, 1f) > 0.45f * power))
		{
			float f = Range(0f, MathF.PI * 2f);
			Vector3 vector = ground + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * Range(0.6f, 2.8f);
			rocks.Add(vector + Vector3.up * 0.04f, Vector3.up * Range(0.5f, 1.5f) * power, Range(0.6f, 1.1f), Range(0.022f, 0.06f), Stone, 1f, -0.25f, 0.7f);
			motes.Add(vector, Vector3.up * Range(0.6f, 2.2f) * power, Range(0.5f, 0.9f), Range(0.01f, 0.022f), Blood, 4.4f, -0.4f, 0.6f);
		}
	}

	public void Hurled(Vector3 hand, Vector3 way, Vector3 ground, float power)
	{
		Flash(Scarlet, 0.24f, 0.12f);
		Glint(hand, 1.5f * power, Pale, 5f, 0.2f);
		for (int i = 0; i < 4; i++)
		{
			AirRing(hand + way * (1.2f + 2.6f * (float)i), way, (1f + 0.42f * (float)i) * power, 0.016f * (float)i);
		}
		Ring(hand + way * 0.8f, Quaternion.LookRotation(way), 0.2f, 2f * power, 0.3f, Blood, 3.2f, "torn_ring");
		for (int j = 0; j < 46; j++)
		{
			Vector3 normalized = Vector3.Cross(way, UnityEngine.Random.onUnitSphere).normalized;
			sparks.Add(hand + way * Range(0f, 3f) + normalized * 0.15f, way * Range(12f, 34f) + normalized * Range(0.5f, 6f), Range(0.14f, 0.4f), Range(0.013f, 0.024f), (j % 3 == 0) ? Pale : Blood, 5f, 1f, 2f);
		}
		if (!(ground.y < -9000f))
		{
			Dust(ground, way, 14, 2f);
			Dust(ground, -way, 18, 2.2f);
			Ring(ground + Vector3.up * 0.05f, Floor, 0.2f, 3.2f, 0.36f, Blood, 2.6f, "torn_ring");
		}
	}

	public void ScarletRuin(Vector3 at, Vector3 ground, Vector3 forward, float reach, bool pillar)
	{
		RedExplosion(at, reach * 0.42f, ground);
		Cataclysm(ground, forward, reach);
		if (!pillar)
		{
			return;
		}
		Vector3 vector = ground + Vector3.up * 0.05f;
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			Wall((n == 0) ? "plasma" : "gale", vector, Quaternion.LookRotation(Vector3.up, forward), 0.95f - 0.12f * (float)i, add: true, 6, (Piece p, float k) =>
			{
				float num3 = Out(p.age / 0.12f);
				float num4 = reach * (0.13f + 0.1f * (float)n) * num3 * (1f - 0.75f * Smooth((k - 0.45f) / 0.55f));
				ShapeWall(p, num4 * 1.25f, num4 * (0.8f + 0.15f * (float)n), 0f, (26f - 6f * (float)n) * num3, 3f, ((n % 2 == 0) ? 1f : (-1f)) * p.age * 2.4f, 1f, 0f, (0f - p.age) * 5f);
				Paint(p.mr, (n == 0) ? Rose : ((n == 1) ? Scarlet : Blood), 3.2f - 0.7f * (float)n, 1f - Smooth((k - 0.4f) / 0.6f));
			});
		}
		for (int num = 0; num < 2; num++)
		{
			float wait = 0.16f + 0.14f * (float)num;
			Quad("torn_ring", vector, Floor, 0.1f, 0.7f + wait, (Piece p, float _) =>
			{
				float num3 = Mathf.Clamp01((p.age - wait) / 0.7f);
				p.tr.localScale = Vector3.one * (reach * (0.3f + 1.35f * Out(num3)));
				Paint(p.mr, Blood, 2.6f, (p.age < wait) ? 0f : ((1f - num3) * (1f - num3)));
			}, add: true, 4);
		}
		for (int num2 = 0; num2 < 40; num2++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			motes.Add(ground + new Vector3(onUnitSphere.x, Mathf.Abs(onUnitSphere.y) * 1.6f, onUnitSphere.z) * Range(0.5f, reach * 0.8f), Vector3.up * Range(1f, 5f) + onUnitSphere, Range(0.8f, 1.8f), Range(0.03f, 0.08f), (num2 % 4 == 0) ? Pale : Blood, 4.4f, -0.8f, 0.9f);
		}
	}

	public void DrivenIn(Vector3 ground, Vector3 way, float reach)
	{
		Vector3 normalized = new Vector3(way.x, 0f, way.z).normalized;
		Quaternion rot = Floor * Quaternion.AngleAxis(Range(0f, 360f), Vector3.forward);
		Quad("crack_dark", ground + Vector3.up * 0.025f, rot, 1f, 2f, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * (reach * (0.3f + 0.7f * Out(p.age / 0.1f)));
			Paint(p.mr, Night, 1f, 0.95f * Smooth((1f - k) * 3f));
		}, add: false, 1);
		Quad("crack", ground + Vector3.up * 0.04f, rot, 1f, 1.8f, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * (reach * (0.3f + 0.7f * Out(p.age / 0.1f)));
			Paint(p.mr, Scarlet, Mathf.Lerp(4.2f, 0.8f, Smooth(k * 2f)), 1f - k);
		}, add: true, 3);
		Ring(ground + Vector3.up * 0.06f, Floor, 0.2f, reach * 1.5f, 0.3f, Blood, 3f, "torn_ring");
		Glint(ground + Vector3.up * 0.2f, 1.5f, Pale, 5f, 0.2f);
		Dust(ground, normalized, 14, 1.7f);
		rubbleFloor = ground.y;
		for (int num = 0; num < 22; num++)
		{
			Vector3 vector = Quaternion.AngleAxis(Range(-75f, 75f), Vector3.up) * -normalized * Range(1f, 5f) + Vector3.up * Range(2.5f, 8f);
			rocks.Add(ground + vector * 0.02f, vector, Range(0.6f, 1.1f), Range(0.03f, 0.11f), Stone, 1f, 14f, 0.5f);
			sparks.Add(ground + Vector3.up * 0.1f, vector * 1.3f, Range(0.15f, 0.4f), Range(0.012f, 0.022f), (num % 3 == 0) ? Pale : Blood, 5f, 9f, 1.5f);
		}
	}

	private static Vector2 HeartLine(float s)
	{
		float num = (s + 0.5f) * MathF.PI * 2f;
		float num2 = Mathf.Sin(num);
		return new Vector2(16f * num2 * num2 * num2, 13f * Mathf.Cos(num) - 5f * Mathf.Cos(2f * num) - 2f * Mathf.Cos(3f * num) - Mathf.Cos(4f * num) + 2.6f) / 16f;
	}

	public HeartWave Send(HeartWave h)
	{
		for (int i = 0; i < 4; i++)
		{
			int n = i;
			bool dark = i == 3;
			Quad(dark ? "heart_dark" : "heart", h.at, Quaternion.identity, 0.1f, 0f, (Piece p, float _) =>
			{
				p.dead = h.gone;
				float num2 = (dark ? 0f : Mathf.Min(h.wake, 0.62f * (float)n));
				float num3 = h.size * (dark ? 1f : (1f - 0.13f * (float)n)) * (1f + 0.025f * Mathf.Sin(p.age * 55f + (float)n));
				p.tr.position = h.at - h.way * num2;
				p.tr.rotation = Quaternion.LookRotation(h.way);
				p.tr.localScale = Vector3.one * (num3 / 0.696f);
				Paint(p.mr, dark ? Night : ((n == 0) ? Scarlet : ((n == 1) ? Blood : Rose)), dark ? 1f : ((n == 0) ? 4.2f : (2.2f - 0.5f * (float)n)), h.alpha * (dark ? 0.75f : (1f - 0.3f * (float)n)));
			}, !dark, dark ? 2 : (8 - n));
		}
		for (int num = 0; num < 2; num++)
		{
			int n2 = num;
			Piece piece = Take(Shape.Strip, "blast", add: true, 0f, 5);
			piece.step = (Piece p, float _) =>
			{
				p.dead = h.gone;
				ShapeHeartWall(p, h, n2);
				Paint(p.mr, (n2 == 0) ? Blood : Pale, (n2 == 0) ? 2.4f : 1.5f, h.alpha * ((n2 == 0) ? 0.8f : 0.45f));
			};
			piece.step(piece, 0f);
		}
		return h;
	}

	private void ShapeHeartWall(Piece p, HeartWave h, int layer)
	{
		p.tr.position = h.at;
		p.tr.rotation = Quaternion.LookRotation(h.way);
		float num = h.wake * ((layer == 0) ? 1f : 0.7f);
		for (int i = 0; i < 44; i++)
		{
			float num2 = (float)i / 43f;
			Vector2 vector = HeartLine(num2) * h.size;
			p.v[i * 2] = new Vector3(vector.x, vector.y, 0f) * ((layer == 0) ? 1f : 1.06f);
			p.v[i * 2 + 1] = new Vector3(vector.x * 0.62f, vector.y * 0.62f, 0f - num);
			p.uv[i * 2] = new Vector2(num2 * 3f + (float)layer * 0.37f, (0f - p.age) * 5f);
			p.uv[i * 2 + 1] = new Vector2(num2 * 3f + (float)layer * 0.37f, num * 0.22f - p.age * 5f);
			p.col[i * 2] = new Color(1f, 1f, 1f, 0.75f);
			p.col[i * 2 + 1] = new Color(1f, 1f, 1f, 0f);
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(Vector3.back * (num * 0.5f), Vector3.one * (h.size * 3f + num));
	}

	public void HeartWind(HeartWave h, float power)
	{
		Quaternion quaternion = Quaternion.LookRotation(h.way);
		for (int i = 0; i < 16; i++)
		{
			Vector2 vector = HeartLine(Range(0f, 1f)) * h.size;
			Vector3 vector2 = h.at + quaternion * new Vector3(vector.x, vector.y, 0f) * Range(0.86f, 1.16f);
			rays.Add(vector2 - h.way * Range(0f, 1.2f), h.way, Mathf.Min(h.wake, Range(0.8f, 3f) * power), Range(0.007f, 0.018f), (i % 3 == 0) ? Blood : Pale, 0.75f * h.alpha * power);
		}
		for (int j = 0; j < 3; j++)
		{
			Vector2 vector3 = HeartLine(Range(0f, 1f)) * h.size;
			sparks.Add(h.at + quaternion * new Vector3(vector3.x, vector3.y, 0f), h.way * Range(4f, 14f) + quaternion * new Vector3(vector3.x, vector3.y, 0f) * Range(0.5f, 3f), Range(0.12f, 0.3f), 0.014f, (j == 0) ? Pale : Blood, 4.6f, 0f, 2f);
		}
	}

	public void HeartCuts(HeartWave h, float floor)
	{
		float num = (floor - h.at.y) / Mathf.Max(0.01f, h.size);
		if (num < -1.02f)
		{
			return;
		}
		float num2 = 0f;
		for (int i = 0; i < 24; i++)
		{
			Vector2 vector = HeartLine((float)i / 48f);
			if (vector.y >= num)
			{
				num2 = Mathf.Abs(vector.x);
				break;
			}
		}
		Vector3 normalized = Vector3.Cross(Vector3.up, h.way).normalized;
		rubbleFloor = floor;
		for (int j = -1; j <= 1; j += 2)
		{
			Vector3 vector2 = new Vector3(h.at.x, floor + 0.04f, h.at.z) + normalized * ((float)j * num2 * h.size);
			rays.Add(vector2, h.way, Mathf.Min(h.wake, 1.6f), 0.05f, Blood, 1.2f * h.alpha);
			rays.Add(vector2, h.way, Mathf.Min(h.wake, 1.1f), 0.018f, Pale, 1.2f * h.alpha);
			for (int k = 0; k < 3; k++)
			{
				sparks.Add(vector2, Vector3.up * Range(2f, 6f) + normalized * ((float)j * Range(0.5f, 3f)) - h.way * Range(0f, 3f), Range(0.15f, 0.4f), 0.016f, (k == 0) ? Pale : Blood, 5f, 12f, 1f);
			}
			if (Range(0f, 1f) < 0.5f)
			{
				rocks.Add(vector2, Vector3.up * Range(2f, 5f) + normalized * ((float)j * Range(0.5f, 2f)), Range(0.5f, 0.9f), Range(0.03f, 0.08f), Stone, 1f, 14f, 0.25f);
				Dust(vector2, h.way, 1, 0.8f);
			}
		}
	}

	public Token Show(Token t)
	{
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			Quad((n == 2) ? "glow" : "heart", t.at, Quaternion.identity, 0.1f, 0f, (Piece p, float _) =>
			{
				p.dead = t.gone;
				p.tr.position = t.at;
				p.tr.rotation = Quaternion.LookRotation(t.way);
				p.tr.localScale = Vector3.one * (t.size * ((n == 0) ? 1f : ((n == 1) ? 0.62f : 1.5f)) / 0.696f);
				Paint(p.mr, (n == 0) ? Scarlet : ((n == 1) ? Rose : Blood), ((n == 2) ? 0.45f : 2.6f) * t.heat, (n == 2) ? 0.5f : 1f);
			}, add: true, 7 + n);
		}
		return t;
	}

	public void HeartBeat(Vector3 at, Vector3 way)
	{
		Quad("heart", at, Quaternion.LookRotation(way), 0.1f, 0.3f, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * (Mathf.Lerp(0.08f, 0.46f, Out(k)) / 0.696f);
			Paint(p.mr, Rose, 2f, (1f - k) * (1f - k));
		}, add: true, 6);
	}

	public void HeartIsSent(Vector3 at, Vector3 way, Vector3 ground)
	{
		Quaternion quaternion = Quaternion.LookRotation(way);
		Flash(Scarlet, 0.14f, 0.12f);
		Glint(at, 0.9f, Pale, 4.4f, 0.2f);
		HeartBeat(at, way);
		for (int i = 0; i < 30; i++)
		{
			Vector2 vector = HeartLine((float)i / 30f);
			Vector3 vector2 = quaternion * new Vector3(vector.x, vector.y, 0f);
			sparks.Add(at + vector2 * 0.15f, vector2 * Range(4f, 8f) + way * Range(1f, 7f), Range(0.18f, 0.4f), 0.015f, (i % 3 == 0) ? Pale : Blood, 5f, 1f, 3f);
		}
		Dust(ground, way, 12, 1.5f);
		Dust(ground, -way, 8, 1.1f);
	}

	public void RedExplosion(Vector3 at, float size, Vector3 ground)
	{
		Flash(Blood, 0.3f, 0.15f);
		float roll0 = Range(0f, 360f);
		Quad("flash", at, cameraRotation, 0.1f, 0.3f, (Piece p, float k) =>
		{
			p.roll = roll0 - 12f * k;
			p.tr.localScale = Vector3.one * (2.5f * size * (0.45f + 0.55f * Out(k * 3f)));
			Paint(p.mr, Blood, 1.9f, (1f - k) * (1f - k * k));
		}, add: true, 8).face = true;
		Glint(at, 0.9f * size, Rose, 3f, 0.1f);
		Glow(at, 2.6f * size, Blood, 1.2f, 0.5f);
		Piece piece = Take(Shape.Dome, "white", add: true, 0.3f, 6);
		piece.floor = FloorBelow(at);
		piece.step = (Piece p, float k) =>
		{
			PaintShell(p, at, 1.5f * size * (0.12f + 0.88f * Out(p.age / 0.13f)), 1.2f + 3f * Smooth(k * 1.6f), 0.55f * (1f - Smooth(k * 1.8f)));
			Paint(p.mr, Blood, 1.7f, (1f - k) * (1f - k));
		};
		piece.step(piece, 0f);
		for (int num = 0; num < 16; num++)
		{
			Vector3 d = Quaternion.AngleAxis((float)num * 137.5f, Vector3.up) * new Vector3(0f, Mathf.Lerp(-0.55f, 0.95f, (float)num / 15f), 1f).normalized;
			float far = Range(0.75f, 1.35f) * size;
			float wide = Range(0.6f, 0.95f) * size;
			float turn = Range(0f, 360f);
			float num2 = Range(0.34f, 0.6f);
			for (int num3 = 0; num3 < 2; num3++)
			{
				bool light = num3 == 1;
				Quad("smoke", at, cameraRotation, 0.01f, num2 * (light ? 0.8f : 1.25f), (Piece p, float k) =>
				{
					p.roll = turn + 55f * k;
					p.tr.position = at + d * (far * Out(k * 1.7f)) + Vector3.up * (0.5f * k * k * size);
					p.tr.localScale = Vector3.one * (wide * (0.35f + 0.65f * Out(k * 2.2f)));
					Color c = (light ? Color.Lerp(Blood, Crimson, Smooth(k * 1.6f)) : Color.Lerp(Crimson, Night, Smooth(k * 1.3f)));
					Paint(p.mr, c, light ? Mathf.Lerp(1.7f, 0.5f, Smooth(k * 1.4f)) : 1.2f, (1f - k) * (light ? 0.75f : 0.8f));
				}, light, light ? 7 : 3, 2.2f * size).face = true;
			}
		}
		for (int num4 = 0; num4 < 16; num4++)
		{
			float num5 = 1f - 2f * ((float)num4 + 0.5f) / 16f;
			float f = (float)num4 * 2.39996f;
			float num6 = Mathf.Sqrt(1f - num5 * num5);
			Vector3 vector = new Vector3(Mathf.Cos(f) * num6, num5, Mathf.Sin(f) * num6);
			Thorn(at + vector * (0.25f * size), vector, Range(1.2f, 2.1f) * size, 0.15f * size, 0.005f * (float)(num4 % 5), 0.07f + 0.02f * (float)(num4 % 4));
		}
		Ring(ground + Vector3.up * 0.05f, Floor, 0.3f, 3.4f * size, 0.42f, Blood, 3f, "torn_ring");
		Lightning(at, (int j) => at + UnityEngine.Random.onUnitSphere * (2f * size), Vector3.up, 0.18f * size, 0.024f * size, 0.22f, Rose);
		for (int num7 = 0; num7 < 90; num7++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			sparks.Add(at + onUnitSphere * 0.2f, onUnitSphere * Range(4f, 19f), Range(0.18f, 0.55f), Range(0.013f, 0.026f), (num7 % 3 == 0) ? Pale : Blood, 5f, 6f, 2.4f);
		}
		for (int num8 = 0; num8 < 8; num8++)
		{
			Dust(ground, Quaternion.AngleAxis((float)num8 * 45f, Vector3.up) * Vector3.forward, 4, 1.8f);
		}
		Spill(at, Vector3.up * 2f, 44, 3f);
		Bats(at, 14, 7f, Vector3.up);
	}

	public void Jaws(Vector3 throat, Vector3 way, float size)
	{
		Vector3 along = Vector3.Cross(Vector3.up, way);
		Quaternion q = Quaternion.LookRotation(way);
		for (int i = 0; i < 2; i++)
		{
			float up = ((i == 0) ? 1f : (-1f));
			for (int j = 0; j < 6; j++)
			{
				float angle = ((float)j - 2.5f) * 26f + ((i == 0) ? 0f : 7f);
				bool flag = j == 1 || j == 4;
				float len = (flag ? 0.46f : 0.27f) * size;
				Vector3 root = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward * (0.3f * size) - Vector3.forward * (0.1f * size);
				float mirrored = ((j < 3) ? 1f : (-1f)) * up;
				Quad("fang", throat, cameraRotation, 0.01f, 0.36f, (Piece p, float _) =>
				{
					float t = In(p.age / 0.065f);
					float num = Smooth((p.age - 0.2f) / 0.16f);
					float num2 = Mathf.Lerp(0.52f, -0.05f, t) * size;
					Vector3 vector = q * Vector3.up * (0f - up);
					Vector3 vector2 = throat + q * root - vector * num2;
					p.tr.position = vector2 - vector * (len * 0.5f);
					Lay(p, vector);
					p.tr.localScale = new Vector3(len * 0.5f, len * 0.3f * mirrored, 1f);
					Paint(p.mr, Color.white, 1.7f, Mathf.Clamp01(p.age / 0.02f) * (1f - num));
				}, add: false, 8);
			}
		}
		Glint(throat, 0.85f * size, Pale, 4.6f, 0.2f);
		Burst(throat, 0.75f * size, Blood, 3f, 0.22f);
		Cut(throat, along, 1.2f * size, 0.03f, 0.22f, Pale, 4f);
		Spill(throat, Vector3.up * 1.4f - way, 22, 1.8f);
		Embers(throat, 18, 5f, Blood, 0.4f);
	}

	public void Draught(Vector3 lips, Vector3 ground, Vector3 heart, int which)
	{
		Quaternion floor = Floor;
		for (int i = 0; i < 2; i++)
		{
			bool torn = i == 0;
			float wait = 0.05f * (float)i;
			Quad(torn ? "torn_ring" : "ring", ground + Vector3.up * (0.05f + 0.02f * (float)i), floor, 0.1f, 0.34f + wait, (Piece p, float _) =>
			{
				float num2 = Mathf.Clamp01((p.age - wait) / 0.34f);
				p.tr.localScale = Vector3.one * Mathf.Lerp(2.9f + 0.3f * (float)which, 0.35f, num2 * num2 * (3f - 2f * num2));
				Paint(p.mr, torn ? Blood : Rose, 2.4f, (p.age < wait) ? 0f : Mathf.Sin(MathF.PI * Mathf.Min(1f, num2 * 1.05f)));
			}, add: true, 4);
		}
		Glow(heart, 0.75f + 0.12f * (float)which, Blood, 0.9f, 0.36f);
		Glint(lips, 0.34f, Rose, 3.6f, 0.2f);
		for (int num = 0; num < 14; num++)
		{
			Vector3 vector = Quaternion.AngleAxis((float)num * 25.7f, Vector3.up) * Vector3.forward;
			motes.Add(heart + vector * Range(0.25f, 0.5f) - Vector3.up * Range(0.2f, 0.7f), Vector3.up * Range(0.8f, 2f) + vector * 0.2f, Range(0.5f, 0.9f), Range(0.012f, 0.022f), (num % 3 == 0) ? Pale : Rose, 4.6f, -0.5f, 1.4f);
		}
	}

	public void DrinkFrom(Vector3 throat, Vector3 body, Vector3 lips, float clock, float thirst)
	{
		for (int i = 0; i < 26; i++)
		{
			float num = (clock * 1.25f + Hash(i * 3)) % 1f;
			float f = (float)i * 2.4f + num * 7.5f + clock * 2f;
			float num2 = Mathf.Lerp(0.62f, 0.05f, Smooth(num)) * (0.8f + 0.4f * Hash(i * 7));
			Vector3 vector = Vector3.Lerp(body - Vector3.up * 0.75f, throat, Smooth(num)) + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * num2;
			Vector3 vector2 = new Vector3(0f - Mathf.Sin(f), 0f, Mathf.Cos(f)) * num2 * 2.2f + Vector3.up * (0.35f + 1.1f * num) + (throat - vector) * 0.5f;
			rays.Add(vector, vector2.normalized, 0.1f + 0.3f * Mathf.Sin(MathF.PI * num), 0.006f + 0.006f * thirst, (i % 5 == 0) ? Rose : Blood, thirst * Mathf.Sin(MathF.PI * Mathf.Min(1f, num * 1.1f)) * 1.3f);
		}
		if (Range(0f, 1f) < 0.35f)
		{
			drops.Add(lips, UnityEngine.Random.onUnitSphere * 0.3f, Range(0.3f, 0.5f), Range(0.008f, 0.016f), Color.white, 1f, 7f, 1f);
		}
	}

	public void Arrow(Vector3 tip, Vector3 way, float len, float alpha, float heat = 1f)
	{
		Color c = Color.Lerp(Blood, Rose, Mathf.Clamp01(heat - 1f));
		arrowShades.Add(tip + way * (0.02f * len), way, len * 1.02f, len * 0.125f, Night, alpha * 0.85f);
		arrows.Add(tip, way, len, len * 0.104f, c, alpha);
	}

	public void ArrowSigns(Vector3 heart, Vector3 ground, float reach, float life)
	{
		Seal(ground + Vector3.up * 0.05f, Floor, reach * 0.62f, life, 1.8f, 0f, 160f);
		Seal(heart + Vector3.up * (reach * 0.92f), Floor, reach * 0.46f, life * 0.96f, 1.9f, 0.05f, -210f);
		Dim(0.42f, life + 0.5f, 0.18f);
	}

	public void ArrowsMeet(Vector3 at, Vector3 ground, float size)
	{
		Flash(Scarlet, 0.22f, 0.14f);
		Burst(at, 1.75f * size, Scarlet, 3.4f, 0.26f);
		Glint(at, 1.45f * size, Pale, 4.8f, 0.24f);
		Glow(at, 2f * size, Blood, 1f, 0.4f);
		Shockball(at, 2.3f * size, 0.36f, Blood, 2.4f);
		Shockball(at, 1.4f * size, 0.28f, Rose, 1.6f);
		Ring(ground + Vector3.up * 0.05f, Floor, 0.3f, 3.2f * size, 0.44f, Blood, 3f, "torn_ring");
		for (int i = 0; i < 14; i++)
		{
			float num = 1f - 2f * ((float)i + 0.5f) / 14f;
			float f = (float)i * 2.39996f;
			float num2 = Mathf.Sqrt(1f - num * num);
			Vector3 normalized = new Vector3(Mathf.Cos(f) * num2, num * 0.8f + 0.15f, Mathf.Sin(f) * num2).normalized;
			Thorn(at + normalized * 0.15f, normalized, Range(1.1f, 1.9f) * size, 0.13f * size, 0.006f * (float)(i % 5), 0.16f + 0.02f * (float)(i % 4));
		}
		Lightning(at, (int j) => at + UnityEngine.Random.onUnitSphere * (2f * size), Vector3.up, 0.18f * size, 0.024f * size, 0.3f, Pale);
		Embers(at, 60, 11f, Blood, 0.55f);
		Spill(at, Vector3.up * 2f, 26, 2.2f);
		Bats(at, 6, 5f, Vector3.up);
	}

	public Cross Raise(Cross c)
	{
		Beam("inferno_dark", add: false, 2, c, 1.24f, 1.03f, Night, 1f, 0.85f, 0.07f, 3.4f);
		Beam("inferno", add: true, 5, c, 1.16f, 1.02f, Crimson, 1.7f, 0.85f, 0.058f, 3.9f);
		Beam("inferno", add: true, 6, c, 0.92f, 1f, Color.white, 1.45f, 1f, 0.08f, 6f);
		Beam("inferno", add: true, 6, c, 0.58f, 0.99f, Scarlet, 1.3f, 0.9f, 0.115f, 8.5f);
		Beam("plasma", add: true, 7, c, 0.52f, 0.98f, Rose, 2.6f, 0.9f, 0.11f, 10f);
		return c;
	}

	private void Beam(string picture, bool add, int order, Cross c, float broad, float longer, Color colour, float strength, float alpha, float tiles, float speed)
	{
		bool light = add;
		Piece piece = Take(Shape.Rake, picture, add, 0f, order);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		float shift = Range(0f, 1f);
		piece.step = (Piece p, float _) =>
		{
			p.dead = c.gone;
			for (int i = 0; i < 5; i++)
			{
				Vector3 vector = i switch
				{
					2 => c.across, 
					1 => Vector3.down, 
					0 => Vector3.up, 
					_ => -c.across, 
				};
				float num = i switch
				{
					1 => c.down, 
					0 => c.up, 
					_ => c.arm, 
				};
				float num2 = ((i == 4) ? 0f : (num * longer * c.open));
				for (int j = 0; j < 22; j++)
				{
					float num3 = (float)j / 21f;
					float num4 = Smooth((1f - num3) * ((i == 1) ? 6f : 3.6f));
					float num5 = 3.5f * c.size * broad * c.broad * (0.52f + 0.62f * num3 * num3) * (0.94f + 0.06f * Mathf.Sin(p.age * 31f + num3 * 9f + (float)i * 2f)) * ((i == 1) ? 1f : (0.35f + 0.65f * num4));
					Vector3 at = c.centre + vector * (num2 * num3);
					float num6 = (light ? (0.12f + 0.88f * Smooth((num2 * num3 - 0.8f) / 3f)) : 1f);
					Weave(p, i, j, at, vector, (i == 4) ? 0f : num5, num4 * num6);
					int num7 = (i * 22 + j) * 2;
					float x = shift + (float)i * 0.31f + num3 * num2 * tiles - p.age * speed * tiles * 2.2f;
					p.uv[num7] = new Vector2(x, 1f);
					p.uv[num7 + 1] = new Vector2(x, 0f);
				}
			}
			Woven(p, c.centre + Vector3.up * ((c.up - c.down) * 0.5f), (c.up + c.arm) * 2f);
			Paint(p.mr, colour, strength * c.heat, alpha * c.alpha);
		};
		piece.step(piece, 0f);
	}

	public void DrawIn(Vector3 heart, float full, float clock)
	{
		for (int i = 0; i < 46; i++)
		{
			float num = clock * (1.1f + 0.9f * full) + Hash(i * 3);
			float num2 = num - Mathf.Floor(num);
			int num3 = (int)num + i * 13;
			Vector3 normalized = new Vector3(Hash(num3) - 0.5f, (Hash(num3 + 7) - 0.46f) * 0.8f, Hash(num3 + 19) - 0.5f).normalized;
			float num4 = (1f - num2) * (1f - num2) * (8f + 4f * full);
			rays.Add(heart + normalized * (num4 + 0.35f), -normalized, 0.25f + 1.5f * (1f - num2) * num2 * 2f, 0.014f + 0.016f * full, (i % 4 == 0) ? Rose : Blood, num2 * 1.4f * (0.35f + 0.65f * full));
		}
	}

	public void CrossIsNear(Vector3 centre, Vector3 across, float up, float arm, float life)
	{
		for (int i = 0; i < 2; i++)
		{
			bool upright = i == 0;
			Quad("line", centre, cameraRotation, 1f, life, (Piece p, float k) =>
			{
				Lay(p, upright ? Vector3.up : across);
				float x = (upright ? up : arm) * Out(k * 2.2f);
				p.tr.localScale = new Vector3(x, 0.09f + 0.16f * (1f - k), 1f);
				Paint(p.mr, Pale, 4.6f, Mathf.Clamp01(k * 8f) * (1f - In(k)));
			}, add: true, 9);
		}
		Glint(centre, 3.6f, Pale, 5f, life * 1.2f, 0f);
	}

	public void CastleRises(Vector3 centre, Vector3 ground, Vector3 across, float reach, float stands)
	{
		Vector3 vector = ground + Vector3.up * 0.05f;
		Vector3 vector2 = Vector3.Cross(across, Vector3.up);
		rubbleFloor = ground.y;
		Cataclysm(ground, vector2, reach);
		Flash(Scarlet, 0.3f, 0.22f);
		Burst(centre, 11f, Scarlet, 3.4f, 0.28f);
		Glint(centre, 7f, Pale, 5f);
		Seal(centre + vector2 * 0.35f, Quaternion.LookRotation(vector2), 5.6f, stands + 0.25f, 1.7f, 0f, 120f);
		Seal(vector + Vector3.up * 0.05f, Floor, reach * 1.05f, stands + 0.3f, 1.6f, 0.06f, -90f);
		for (int i = 0; i < 12; i++)
		{
			float angle = (float)i * 30f + 15f;
			bool flag = i % 2 == 0;
			Vector3 vector3 = Quaternion.AngleAxis(angle, Vector3.up) * across;
			Vector3 vector4 = ground + vector3 * (reach * (flag ? 0.8f : 0.62f));
			vector4.y = FloorBelow(vector4 + Vector3.up) - 0.08f;
			Thorn(vector4, (Vector3.up * 4f + vector3 * (flag ? 0.7f : 0.4f)).normalized, flag ? Range(4.4f, 5.8f) : Range(2.6f, 3.4f), flag ? 0.46f : 0.32f, 0.05f + 0.035f * (float)(i % 4), stands - 0.25f + Range(0f, 0.2f));
		}
		for (int j = 0; j < 3; j++)
		{
			int n = j;
			Wall("gale", vector, Quaternion.LookRotation(Vector3.up, vector2), stands + 0.3f, add: true, 4, (Piece p, float k) =>
			{
				float num = Out(p.age / 0.2f) * (1f - 0.6f * Smooth((k - 0.8f) / 0.2f));
				float num2 = (2.3f + 1.15f * (float)n) * num;
				ShapeWall(p, num2 * 1.12f, num2 * (0.9f + 0.06f * (float)n), 0f, (2.6f - 0.6f * (float)n) * num, 3f, ((n % 2 == 0) ? 1f : (-1f)) * p.age * 1.1f, 0.9f, 0f, (0f - p.age) * 2.2f);
				Paint(p.mr, (n == 1) ? Rose : Blood, 1.5f, Smooth((1f - k) * 6f) * 0.6f);
			});
		}
		Bats(centre, 34, 15f, Vector3.up * 2f, 1.5f, 0.26f);
	}

	public void CastleBurns(Cross c, Vector3 ground, float reach)
	{
		for (int i = 0; i < 6; i++)
		{
			int num = UnityEngine.Random.Range(0, 4);
			Vector3 vector = num switch
			{
				2 => c.across, 
				1 => Vector3.down, 
				0 => Vector3.up, 
				_ => -c.across, 
			};
			float num2 = num switch
			{
				1 => c.down, 
				0 => c.up, 
				_ => c.arm, 
			};
			Vector3 vector2 = UnityEngine.Random.onUnitSphere * 2.8f;
			sparks.Add(c.centre + vector * (num2 * Range(0.1f, 1f)) + vector2, vector * Range(8f, 30f) + vector2 * 2f + Vector3.up * 2f, Range(0.25f, 0.6f), Range(0.03f, 0.06f), (i % 3 == 0) ? Pale : Scarlet, 5f, -3f, 1.4f);
			motes.Add(c.centre + vector * (num2 * Range(0.1f, 1f)) + vector2, vector2 + Vector3.up * Range(0.6f, 2.4f), Range(0.5f, 1.2f), Range(0.03f, 0.075f), (i % 4 == 0) ? Rose : Blood, 4.6f, -1.4f, 1f);
		}
		Glow(Vector3.Lerp(c.centre, cameraPosition, 0.1f), 1.5f, Rose, 0.08f * c.alpha, 0.1f);
		for (int j = 0; j < 12; j++)
		{
			Vector3 vector3 = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * Vector3.forward;
			rays.Add(ground + vector3 * Range(0.5f, reach) + Vector3.up * Range(0.4f, 5f), Vector3.up, Range(0.4f, 1.6f), 0.012f, (j % 3 == 0) ? Rose : Blood, 0.55f * c.alpha);
		}
	}

	public void CastleBeat(Vector3 centre, Vector3 ground, float reach)
	{
		Vector3 vector = ground + Vector3.up * 0.06f;
		Ring(vector, Floor, 0.8f, reach * 1.12f, 0.42f, Scarlet, 2.6f, "torn_ring");
		Wall("gale", vector, Quaternion.LookRotation(Vector3.up), 0.4f, add: true, 5, (Piece p, float k) =>
		{
			float num = reach * (0.18f + 0.92f * Out(k));
			ShapeWall(p, num, num * 1.06f, 0f, 1.5f * Mathf.Sin(MathF.PI * Mathf.Sqrt(k * 0.92f + 0.04f)), 5f, p.age, 1f, 0.7f);
			Paint(p.mr, Blood, 2.6f, (1f - k) * (1f - k * k));
		});
		Burst(centre, 5f, Scarlet, 1.3f, 0.2f);
	}

	public void CastleFalls(Cross c, Vector3 ground, float reach)
	{
		Flash(Scarlet, 0.2f, 0.18f);
		Shockball(c.centre, 9f, 0.45f, Blood, 2f, 4f);
		Ring(ground + Vector3.up * 0.05f, Floor, 0.5f, reach * 1.35f, 0.55f, Blood, 3f, "torn_ring");
		for (int i = 0; i < 130; i++)
		{
			int num = i % 4;
			Vector3 vector = num switch
			{
				2 => c.across, 
				1 => Vector3.down, 
				0 => Vector3.up, 
				_ => -c.across, 
			};
			float num2 = num switch
			{
				1 => c.down, 
				0 => c.up, 
				_ => c.arm, 
			};
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			motes.Add(c.centre + vector * (num2 * Range(0f, 1f)) + onUnitSphere * Range(0.3f, 3f), onUnitSphere * Range(0.6f, 4f) + Vector3.up * Range(-0.6f, 1f), Range(0.8f, 1.9f), Range(0.024f, 0.06f), (i % 5 == 0) ? Pale : Blood, 4.6f, 0.5f, 1f);
		}
	}

	public void Flash(Color c, float strength, float life)
	{
		Veil(c, strength * 0.5f, 1f, life, add: true, 20);
	}

	public void Dim(float amount, float life, float rise = 0.15f)
	{
		Quad("white", cameraPosition, cameraRotation, 1f, life, (Piece p, float k) =>
		{
			BeforeTheEye(p);
			Paint(p.mr, Night, 1f, amount * Pulse(k, rise));
		}, add: false, 0);
	}

	public void Nightfall(float amount, float life, float falls, float lifts)
	{
		Quad("white", cameraPosition, cameraRotation, 1f, life, (Piece p, float _) =>
		{
			BeforeTheEye(p);
			Paint(p.mr, Night, 1f, amount * Smooth(p.age / falls) * Smooth((life - p.age) / lifts));
		}, add: false, 0);
	}

	private void Veil(Color c, float strength, float alpha, float life, bool add, int order)
	{
		Quad("white", cameraPosition, cameraRotation, 1f, life, (Piece p, float k) =>
		{
			BeforeTheEye(p);
			Paint(p.mr, c, strength * (1f - k) * (1f - k), alpha);
		}, add, order);
	}

	private void BeforeTheEye(Piece p)
	{
		p.tr.position = cameraPosition + cameraRotation * Vector3.forward * 0.45f;
		p.tr.rotation = cameraRotation;
		p.tr.localScale = Vector3.one * 1.6f;
	}

	private void ShapeWall(Piece p, float r0, float r1, float z0, float z1, float tiles, float turned, float a0, float a1, float slide = 0f)
	{
		for (int i = 0; i < 56; i++)
		{
			float num = (float)i / 55f;
			float f = num * MathF.PI * 2f;
			float num2 = Mathf.Cos(f);
			float num3 = Mathf.Sin(f);
			p.v[i * 2] = new Vector3(num2 * r0, num3 * r0, z0);
			p.v[i * 2 + 1] = new Vector3(num2 * r1, num3 * r1, z1);
			p.uv[i * 2] = new Vector2(num * tiles + turned, slide);
			p.uv[i * 2 + 1] = new Vector2(num * tiles + turned, 1f + slide);
			p.col[i * 2] = new Color(1f, 1f, 1f, a0);
			p.col[i * 2 + 1] = new Color(1f, 1f, 1f, a1);
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(new Vector3(0f, 0f, (z0 + z1) * 0.5f), Vector3.one * (Mathf.Max(r0, r1) * 2f + Mathf.Abs(z1 - z0)));
	}

	private Piece Wall(string picture, Vector3 at, Quaternion rot, float life, bool add, int order, Action<Piece, float> step)
	{
		Piece piece = Take(Shape.Band, picture, add, life, order);
		piece.tr.position = (piece.pos = at);
		piece.tr.rotation = (piece.rot = rot);
		piece.step = step;
		step(piece, 0f);
		return piece;
	}

	private void ShapeBell(Piece p, Func<float, Vector3> ring, float tiles, float along, float slide, float reach)
	{
		for (int i = 0; i < 12; i++)
		{
			float num = (float)i / 11f;
			Vector3 vector = ring(num);
			Color color = new Color(1f, 1f, 1f, Mathf.Clamp01(vector.z));
			for (int j = 0; j <= 48; j++)
			{
				float f = (float)j * MathF.PI * 2f / 48f;
				int num2 = i * 49 + j;
				p.v[num2] = new Vector3(Mathf.Cos(f) * vector.x, Mathf.Sin(f) * vector.x, vector.y);
				p.uv[num2] = new Vector2((float)j * tiles / 48f, num * along - slide);
				p.col[num2] = color;
			}
		}
		p.own.vertices = p.v;
		p.own.uv = p.uv;
		p.own.colors = p.col;
		p.own.bounds = new Bounds(Vector3.zero, Vector3.one * (reach * 2.4f));
	}

	private Piece Bell(Vector3 at, Quaternion rot, string picture, bool add, float life, int order, Action<Piece, float> step)
	{
		Piece piece = Take(Shape.Bell, picture, add, life, order);
		piece.tr.position = (piece.pos = at);
		piece.tr.rotation = (piece.rot = rot);
		piece.step = step;
		step(piece, 0f);
		return piece;
	}

	public void ImpactFrame(Vector3 at, float size, float life)
	{
		Quad("white", cameraPosition, cameraRotation, 1f, life, (Piece p, float k) =>
		{
			BeforeTheEye(p);
			Paint(p.mr, Night, 0.35f, 0.8f * (1f - k * k * k));
		}, add: false, 1);
		float roll = Range(0f, 360f);
		for (int num = 0; num < 2; num++)
		{
			int n = num;
			Quad("flash", at, cameraRotation, size, life * 1.3f, (Piece p, float k) =>
			{
				p.roll = roll + (float)n * 61f;
				p.tr.localScale = Vector3.one * (size * ((n == 0) ? 1f : 0.55f) * (0.85f + 0.3f * k));
				Paint(p.mr, Air, (n == 0) ? 2.6f : 4f, 1f - k * k);
			}, add: true, 9, size * 1.1f).face = true;
		}
	}

	public void Shockwave(Vector3 fist, Vector3 way, float reach, float wide, float ground)
	{
		way = new Vector3(way.x, 0f, way.z).normalized;
		Quaternion quaternion = Quaternion.LookRotation(way);
		Vector3 vector = quaternion * Vector3.right;
		Vector3 vector2 = new Vector3(fist.x, ground, fist.z);
		Glint(fist + way * 0.15f, 1.1f, Pale, 5f, 0.22f, 12f);
		Shockball(fist, 2.6f, 0.3f, Pale, 1.1f, 5f);
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			float life = 0.4f;
			Bell(fist, quaternion, (n == 2) ? "blast" : "white", add: true, life, 7, (Piece p, float k) =>
			{
				float front = 0.4f + (reach + 0.6f) * Out(p.age / 0.24f) - 0.9f * (float)n * 0.5f;
				float broad = Mathf.Lerp(0.45f, wide * 1.06f, Mathf.Clamp01(front / reach)) * (1f + 0.25f * k);
				float deep = Mathf.Lerp(0.5f, 2.7f, Mathf.Clamp01(front / reach));
				ShapeBell(p, (float s) => new Vector3(broad * Mathf.Sqrt(s) * (1f - 0.06f * (float)n), front - deep * s * s, (n == 2) ? (s * (1f - s) * 3.2f) : (Mathf.Pow(s, 5f) * (1f - Mathf.Pow(s, 14f)) * 1.6f)), 6f, 1f, 0f, reach);
				Paint(p.mr, (n == 0) ? Pale : ((n == 1) ? Blood : Rose), (n == 0) ? 1.7f : 2.6f, (1f - k) * (1f - k * k) * ((n == 0) ? 0.75f : 1f));
			});
		}
		for (int num = 0; num < 9; num++)
		{
			WindLines(fist, way, vector, reach, wide, num);
		}
		for (int num2 = 0; num2 < 4; num2++)
		{
			float num3 = 0.7f + (reach - 1f) * (float)num2 / 3f;
			float wait = 0.01f + 0.052f * (float)num2;
			float full = Mathf.Lerp(1.5f, wide * 1.35f, (float)num2 / 3f);
			Quad("ring", fist + way * num3, quaternion, 0.01f, 0.36f + wait, (Piece p, float _) =>
			{
				float num10 = Mathf.Clamp01((p.age - wait) / 0.36f);
				p.tr.localScale = Vector3.one * (full * (0.12f + 1f * Out(num10)));
				Paint(p.mr, Air, 1.5f, (p.age < wait) ? 0f : (0.8f * (1f - num10) * (1f - num10)));
			}, add: true, 7, full);
		}
		Vector3 middle = vector2 + way * (reach * 0.5f + 0.25f);
		middle.y = FloorBelow(middle + Vector3.up) + 0.035f;
		Quaternion rot = Quaternion.LookRotation(Vector3.down, Vector3.Cross(Vector3.down, way));
		Quad("trench_dark", middle, rot, 1f, 2.8f, (Piece p, float k) =>
		{
			float num10 = Out(p.age / 0.22f);
			p.tr.position = middle - way * (reach * 0.5f * (1f - num10));
			p.tr.localScale = new Vector3(reach * 0.53f * num10, wide * 1.06f * (0.55f + 0.45f * num10), 1f);
			Paint(p.mr, Furrow, 1f, 0.85f * Smooth((1f - k) * 3f));
		}, add: false, 1);
		rubbleFloor = ground;
		for (int num4 = 0; num4 < 130; num4++)
		{
			float f = Range(0f, 6.283f);
			Vector3 vector3 = vector * Mathf.Cos(f) + Vector3.up * Mathf.Sin(f);
			float num5 = wide / reach * Range(0f, 1f);
			float num6 = Range(16f, 62f);
			sparks.Add(fist + way * Range(0f, 1.5f) + vector3 * Range(0.05f, 0.3f), way * num6 + vector3 * (num6 * num5), Range(0.14f, 0.42f), Range(0.012f, 0.026f), Air, 2.6f, 0f, 2.2f);
		}
		for (int num7 = 0; num7 < 104; num7++)
		{
			float num8 = Mathf.Sqrt(Range(0.004f, 1f));
			float num9 = ((Range(0f, 1f) < 0.5f) ? (-1f) : 1f);
			Vector3 vector4 = vector2 + way * (reach * num8) + vector * (num9 * wide * (0.12f + 0.85f * num8) * Range(0.55f, 1.05f)) + Vector3.up * 0.15f;
			Smoke(vector4, way * Range(3f, 11f) + vector * (num9 * Range(1.5f, 6.5f)) + Vector3.up * Range(0.3f, 3.2f), Range(0.55f, 1.25f), Range(0.6f, 1.4f), -0.5f, pale: true);
			if (num7 % 2 == 0)
			{
				rocks.Add(vector4, way * Range(5f, 17f) + vector * (num9 * Range(1f, 5f)) + Vector3.up * Range(2.5f, 8.5f), Range(0.7f, 1.4f), Range(0.04f, 0.15f), Stone, 1f, 14f, 0.5f);
			}
		}
	}

	private void WindLines(Vector3 fist, Vector3 way, Vector3 right, float reach, float wide, int n)
	{
		Piece piece = Take(Shape.Rake, (n % 3 == 0) ? "line" : "streak", add: true, 0.74f + 0.05f * (float)n, 6);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		Vector3[] from = new Vector3[5];
		Vector3[] along = new Vector3[5];
		float[] late = new float[5];
		for (int i = 0; i < 5; i++)
		{
			float f = Range(0f, 6.283f);
			Vector3 vector = right * Mathf.Cos(f) + Vector3.up * Mathf.Sin(f);
			float num = Mathf.Sqrt(Range(0.02f, 1f));
			from[i] = fist + vector * (0.18f * num);
			along[i] = way + vector * (num * wide * 0.92f / reach);
			late[i] = Range(0f, 0.4f) + 0.012f * (float)n;
		}
		piece.step = (Piece p, float k) =>
		{
			for (int j = 0; j < 5; j++)
			{
				float num2 = p.age - late[j];
				float b = (reach + 2.5f) * Out(num2 / 0.34f);
				float a = (reach + 2.5f) * Smooth((num2 - 0.03f) / 0.42f);
				for (int l = 0; l < 22; l++)
				{
					float num3 = (float)l / 21f;
					Weave(p, j, l, from[j] + along[j] * Mathf.Lerp(a, b, num3), along[j], ((n % 3 == 0) ? 0.018f : 0.05f) * (0.35f + 0.65f * num3), (num2 <= 0f) ? 0f : Mathf.Sin(MathF.PI * Mathf.Clamp01(num3 * 0.93f + 0.05f)));
				}
			}
			Woven(p, fist + way * (reach * 0.5f), reach * 2f + 4f);
			Paint(p.mr, Air, (n % 3 == 0) ? 2.1f : 1.05f, 1f - k * k);
		};
		piece.step(piece, 0f);
	}

	public void AfterWind(Vector3 fist, Vector3 way, float reach, float wide, float left)
	{
		Vector3 vector = Vector3.Cross(Vector3.up, way);
		for (int i = 0; i < 3; i++)
		{
			float num = Range(0f, 0.8f);
			sparks.Add(fist + way * (reach * num) + vector * (Range(-1f, 1f) * wide * (0.15f + num)) + Vector3.up * Range(-0.7f, 1.4f), way * Range(9f, 24f), Range(0.12f, 0.3f), 0.012f, Air, 2.2f * left, 0f, 1f);
		}
	}

	public void Burst(Vector3 at, float size, Color c, float strength, float life)
	{
		float roll = Range(0f, 360f);
		for (int i = 0; i < 2; i++)
		{
			int n = i;
			Quad("burst", at, cameraRotation, size, life * (1f - 0.25f * (float)i), (Piece p, float k) =>
			{
				p.roll = roll + (float)n * 97f + ((n == 0) ? 14f : (-20f)) * k;
				p.tr.localScale = Vector3.one * (size * ((n == 0) ? 1f : 0.66f) * (0.45f + 0.55f * Out(k * 3f)));
				Paint(p.mr, (n == 0) ? c : Pale, strength, (1f - k) * (1f - k * k));
			}, add: true, 8).face = true;
		}
	}

	public void Seal(Vector3 at, Quaternion rot, float size, float life, float strength, float wait = 0f, float spin = 70f, bool melts = false)
	{
		float from = Range(0f, 360f);
		Quad("seal", at, rot, 0.01f, life + wait, (Piece p, float _) =>
		{
			float num = Mathf.Clamp01((p.age - wait) / life);
			p.tr.rotation = rot * Quaternion.AngleAxis(from + spin * Out(num), Vector3.forward);
			p.tr.localScale = Vector3.one * (size * Snap(num * 5f) * (1f + 0.12f * In(num)));
			Paint(p.mr, Blood, strength * (1f + 1.6f * Mathf.Exp((0f - num) * 14f)), (p.age < wait) ? 0f : (Mathf.Clamp01(num * 14f) * (1f - In(num))));
		}, add: true, 5, melts ? size : 0f);
	}

	public void Thorn(Vector3 from, Vector3 way, float len, float wide, float wait, float stands)
	{
		float life = wait + 0.07f + stands + 0.16f;
		bool broken = false;
		Quad("thorn", from, cameraRotation, 0.01f, life, (Piece p, float _) =>
		{
			float num = p.age - wait;
			float b = Snap(num / 0.07f);
			float num2 = Mathf.Clamp01((num - 0.07f - stands) / 0.16f);
			float num3 = len * Mathf.Max(0.01f, b);
			p.tr.position = from + way * (num3 * 0.5f);
			Lay(p, way);
			p.tr.localScale = new Vector3(num3 * 0.5f, wide * (1f - 0.55f * num2), 1f);
			Paint(p.mr, Color.Lerp(Scarlet, Crimson, Smooth(num * 3f)), Mathf.Lerp(3.4f, 1.5f, Smooth(num * 5f)), (num < 0f) ? 0f : (1f - num2));
			if (num2 > 0f && !broken)
			{
				broken = true;
				for (int i = 0; i < 5; i++)
				{
					drops.Add(from + way * (len * Range(0.15f, 0.95f)), way * Range(0.2f, 1.6f) + UnityEngine.Random.onUnitSphere * 1.1f, Range(0.3f, 0.55f), Range(0.014f, 0.036f), Color.white, 1f, 9f, 1f);
				}
			}
		}, add: false, 6);
	}

	public void Lightning(Vector3 from, Func<int, Vector3> to, Vector3 arch, float rough, float wide, float life, Color c)
	{
		Vector3[] ends = new Vector3[5];
		for (int i = 0; i < 5; i++)
		{
			ends[i] = to(i);
		}
		Piece piece = Take(Shape.Rake, "line", add: true, life, 9);
		piece.tr.position = Vector3.zero;
		piece.tr.rotation = Quaternion.identity;
		int seed = UnityEngine.Random.Range(0, 9999);
		piece.step = (Piece p, float k) =>
		{
			int num = (int)(p.age * 26f);
			for (int j = 0; j < 5; j++)
			{
				Jag(p, j, from, ends[j], arch, rough * (0.6f + 0.8f * Hash(num + j * 3 + seed)), wide * (1f - 0.6f * k), (Hash(num * 5 + j + seed) < 0.82f) ? ((1f - k) * (1f - 0.4f * k)) : 0.1f, seed + num * 41 + j * 23);
			}
			Woven(p, from, 12f);
			Paint(p.mr, c, 4f, 1f);
		};
		piece.step(piece, 0f);
	}

	public void ScarletBurst(Vector3 at, Vector3 way, float size, float ground)
	{
		Quaternion quaternion = Quaternion.LookRotation(way);
		Vector3 vector = quaternion * Vector3.right;
		Vector3 vector2 = quaternion * Vector3.up;
		Flash(Scarlet, 0.22f, 0.14f);
		Burst(at, 1.45f * size, Scarlet, 3.2f, 0.24f);
		Glint(at, 1.15f * size, Pale, 4.4f, 0.2f);
		Glow(at, 1.8f * size, Blood, 1f, 0.34f);
		for (int i = 0; i < 3; i++)
		{
			Seal(at + way * ((0.35f + 1.05f * (float)i) * size), quaternion, (0.62f + 0.46f * (float)i) * size, 0.62f - 0.06f * (float)i, 2.5f, 0.025f * (float)i, (i % 2 == 0) ? 120f : (-120f));
		}
		for (int j = 0; j < 3; j++)
		{
			int n = j;
			Wall("gale", at, quaternion, 0.44f - 0.06f * (float)j, add: true, 6, (Piece p, float k) =>
			{
				float num4 = Out(p.age / 0.16f);
				float num5 = In((k - 0.2f) / 0.8f);
				ShapeWall(p, (0.1f + 0.1f * (float)n + 0.5f * num5) * size, (0.35f + (1.35f - 0.4f * (float)n) * num4) * size, 2.2f * num5 * size, (0.4f + 3.6f * num4 + 0.5f * k) * size, 2f, ((n % 2 == 0) ? 1f : (-1f)) * p.age * 3f, 1f, 1f);
				Paint(p.mr, (n == 1) ? Rose : Blood, 3f, 1f - k * k);
			});
		}
		for (int num = 0; num < 11; num++)
		{
			float f = (float)num * 2.399f;
			Vector3 vector3 = Quaternion.AngleAxis(((num == 0) ? 0f : Mathf.Lerp(16f, 74f, Mathf.Sqrt((float)num / 11f))) * Range(0.85f, 1.15f), vector * Mathf.Sin(f) - vector2 * Mathf.Cos(f)) * way;
			Thorn(at + vector3 * 0.12f, vector3, Mathf.Lerp(2.5f, 1.05f, (float)num / 11f) * size * Range(0.85f, 1.15f), Mathf.Lerp(0.23f, 0.13f, (float)num / 11f) * size, 0.008f * (float)num, 0.2f + 0.02f * (float)(num % 4));
		}
		Shockball(at, 1.75f * size, 0.34f, Blood, 2.2f);
		Lightning(at, (int num4) => at + (way * Range(0.6f, 1.6f) + UnityEngine.Random.onUnitSphere) * (1.35f * size), vector2, 0.16f * size, 0.022f * size, 0.3f, Pale);
		Spill(at, way * 5f, 34, 2f);
		for (int num2 = 0; num2 < 70; num2++)
		{
			sparks.Add(at, way * Range(2f, 17f) + UnityEngine.Random.onUnitSphere * Range(2f, 8f), Range(0.2f, 0.6f), Range(0.012f, 0.024f), (num2 % 3 == 0) ? Pale : Blood, 5f, 5f, 2.2f);
		}
		for (int num3 = 0; num3 < 14; num3++)
		{
			Smoke(at + UnityEngine.Random.onUnitSphere * 0.3f, way * Range(1f, 6f) + UnityEngine.Random.onUnitSphere * 2f, Range(0.35f, 0.75f) * size, Range(0.5f, 1f));
		}
		Bats(at, 7, 5f, way * 3f);
	}

	public void Shockball(Vector3 at, float r, float life, Color c, float strength, float hardness = 3.2f)
	{
		Piece piece = Take(Shape.Dome, "white", add: true, life, 5);
		piece.floor = FloorBelow(at);
		piece.step = (Piece p, float k) =>
		{
			PaintShell(p, at, r * (0.22f + 0.78f * Out(k)), hardness, 0.05f);
			Paint(p.mr, c, strength, (1f - k) * (1f - k));
		};
		piece.step(piece, 0f);
	}

	public void Bats(Vector3 at, int n, float speed, Vector3 drift, float life = 0.85f, float size = 0.13f)
	{
		for (int i = 0; i < n; i++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y) * 0.9f + 0.1f;
			bats.Add(at + onUnitSphere * 0.15f, onUnitSphere * (speed * Range(0.5f, 1f)) + drift, life * Range(0.7f, 1.15f), size * Range(0.7f, 1.3f), Color.white, 1.5f, -1.6f, 1.3f);
		}
	}

	public void Cataclysm(Vector3 ground, Vector3 forward, float reach, bool grand = true)
	{
		float num = (grand ? 1f : 0.55f);
		Vector3 at = ground + Vector3.up * 0.05f;
		rubbleFloor = ground.y;
		Flash(Scarlet, grand ? 0.2f : 0.1f, 0.14f);
		if (grand)
		{
			Dim(0.55f, 0.95f, 0.06f);
			Seal(at + Vector3.up * 0.03f, Floor, reach * 0.8f, 1.25f, 2f, 0.02f, 55f);
		}
		Burst(at + Vector3.up * 0.5f, reach * 0.62f, Scarlet, 3.8f, 0.36f);
		Glint(at + Vector3.up * 0.5f, reach * 0.55f, Pale, 5f, 0.3f);
		Glow(at + Vector3.up * 0.8f, reach * 0.62f, Blood, 1.4f, 0.6f);
		float angle = Range(0f, 360f);
		Quaternion rot = Floor * Quaternion.AngleAxis(angle, Vector3.forward);
		Quad("crack_dark", at - Vector3.up * 0.015f, rot, 1f, 2.6f, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * (reach * (0.35f + 0.65f * Out(p.age / 0.16f)));
			Paint(p.mr, Night, 1f, 0.95f * Smooth((1f - k) * 3f));
		}, add: false, 1);
		Quad("crack", at, rot, 1f, 2.3f, (Piece p, float k) =>
		{
			p.tr.localScale = Vector3.one * (reach * (0.35f + 0.65f * Out(p.age / 0.16f)));
			Paint(p.mr, Color.Lerp(Scarlet, Crimson, Smooth(k * 1.6f)), Mathf.Lerp(4.4f, 0.75f, Smooth(k * 2.6f)) * (1f + 0.12f * Mathf.Sin(p.age * 30f)), (1f - k) * Smooth((1f - k) * 2f));
		}, add: true, 3);
		for (int num2 = ((!grand) ? 1 : 0); num2 < 3; num2++)
		{
			int n = num2;
			Wall("gale", at, Quaternion.LookRotation(Vector3.up, forward), 0.62f - 0.08f * (float)num2, add: true, 6, (Piece p, float k) =>
			{
				float num10 = Out(p.age / 0.16f);
				float num11 = 1f - 0.7f * Smooth(k * 1.2f);
				float num12 = (0.95f - 0.26f * (float)n) * num11 * reach * (grand ? 0.19f : 0.26f);
				ShapeWall(p, num12 * 1.25f, num12 * (0.75f + 0.5f * k), 0f, reach * (1.75f + 0.25f * (float)n) * (grand ? 1f : 0.42f) * num10, 2f, ((n % 2 == 0) ? 1f : (-1f)) * p.age * 2.4f, 1f, 0.9f, (0f - p.age) * 1.4f);
				Paint(p.mr, (n == 2) ? Pale : ((n == 1) ? Rose : Blood), 3.2f, 1f - k * k);
			});
		}
		Quad("line", at, cameraRotation, 1f, grand ? 0.4f : 0.001f, (Piece p, float k) =>
		{
			p.tr.position = at + Vector3.up * (reach * 0.95f);
			Lay(p, Vector3.up);
			p.tr.localScale = new Vector3(reach * 1.15f, reach * 0.065f * (1f - Smooth(k)), 1f);
			Paint(p.mr, Pale, 5f, 1f - k);
		}, add: true, 8);
		for (int num3 = 0; num3 < 3; num3++)
		{
			int n2 = num3;
			float wait = 0.07f * (float)num3;
			Wall("gale", at, Quaternion.LookRotation(Vector3.up, forward), 0.52f + wait, add: true, 5, (Piece p, float _) =>
			{
				float num10 = Mathf.Clamp01((p.age - wait) / 0.52f);
				float num11 = reach * (0.12f + (1.28f - 0.14f * (float)n2) * Out(num10));
				ShapeWall(p, num11, num11 * 1.1f, 0f, reach * (0.42f - 0.07f * (float)n2) * Mathf.Sin(MathF.PI * Mathf.Sqrt(num10 * 0.92f + 0.04f)), 5f, p.age * 0.5f, 1f, 1f);
				Paint(p.mr, (n2 == 1) ? Rose : Blood, 2.8f, (p.age < wait) ? 0f : ((1f - num10) * (1f - num10 * num10)));
			});
		}
		Ring(at, Floor, 0.4f, reach * 1.42f, 0.55f, Blood, 3f, "torn_ring");
		Ring(at + Vector3.up * 0.04f, Floor, 0.2f, reach * 1.25f, 0.4f, Pale, 2.2f);
		for (int num4 = 0; num4 < (grand ? 16 : 11); num4++)
		{
			bool flag = num4 >= 6;
			Vector3 vector = Quaternion.AngleAxis((flag ? (((float)(num4 - 6) + 0.5f) * 36f) : ((float)num4 * 60f)) + Range(-9f, 9f), Vector3.up) * forward;
			float num5 = reach * (flag ? Range(0.66f, 0.82f) : Range(0.28f, 0.38f));
			Vector3 vector2 = ground + vector * num5;
			vector2.y = FloorBelow(vector2 + Vector3.up) - 0.06f;
			Thorn(vector2, (Vector3.up * 1.5f + vector * (flag ? 1.25f : 0.55f)).normalized, reach * (flag ? Range(0.26f, 0.38f) : Range(0.38f, 0.5f)), reach * 0.045f, flag ? 0.11f : 0.035f, (flag ? 0.4f : 0.2f) + Range(0f, 0.14f));
		}
		Lightning(at + Vector3.up * 0.1f, (int j) => at + Quaternion.AngleAxis((float)j * 72f + Range(-20f, 20f), Vector3.up) * forward * (reach * Range(0.7f, 1.05f)), Vector3.up, 0.22f, 0.03f, 0.55f, Pale);
		for (int num6 = 0; (float)num6 < 46f * num; num6++)
		{
			Vector3 vector3 = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * forward;
			rocks.Add(at + vector3 * Range(0.2f, reach * 0.5f), vector3 * Range(1f, 6f) + Vector3.up * Range(3f, 10.5f), Range(0.9f, 1.6f), Range(0.04f, 0.15f), Stone, 1f, 14f, 0.25f);
		}
		for (int num7 = 0; (float)num7 < 34f * num; num7++)
		{
			Vector3 vector4 = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * forward;
			Smoke(at + vector4 * Range(0.3f, reach * 0.45f) + Vector3.up * 0.15f, vector4 * Range(3f, 9f) + Vector3.up * Range(0.2f, 2.2f), Range(0.45f, 0.95f), Range(0.7f, 1.5f));
		}
		for (int num8 = 0; (float)num8 < 90f * num; num8++)
		{
			Vector3 vector5 = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * forward;
			sparks.Add(at + vector5 * Range(0f, 0.6f), vector5 * Range(1f, 11f) + Vector3.up * Range(2f, 15f), Range(0.3f, 0.85f), Range(0.014f, 0.028f), (num8 % 4 == 0) ? Pale : Blood, 5f, 12f, 1f);
		}
		for (int num9 = 0; (float)num9 < 60f * num; num9++)
		{
			Vector3 vector6 = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * forward * (reach * Mathf.Sqrt(Range(0f, 1f)));
			motes.Add(at + vector6, Vector3.up * Range(0.3f, 1.8f) + UnityEngine.Random.onUnitSphere * 0.3f, Range(0.7f, 1.8f), Range(0.01f, 0.024f), (num9 % 5 == 0) ? Rose : Blood, 4f, -0.5f, 0.8f);
		}
	}

	public void AirRush(Vector3 at, Vector3 way, float power)
	{
		for (int i = 0; (float)i < 9f * power; i++)
		{
			Vector3 vector = Quaternion.AngleAxis(Range(0f, 360f), way) * Vector3.Cross(way, (Mathf.Abs(way.y) < 0.9f) ? Vector3.up : Vector3.right).normalized * Range(0.5f, 3.6f);
			rays.Add(at + vector + way * Range(-3.5f, 4.5f), way, Range(0.8f, 3.2f) * power, 0.01f + 0.008f * power, (i % 3 == 0) ? Blood : Pale, 0.55f * power);
		}
	}

	public void SoundBarrier(Vector3 at, Vector3 way)
	{
		Quaternion quaternion = Quaternion.LookRotation(way, cameraRotation * Vector3.forward);
		Glint(at, 2.2f, Pale, 5f, 0.2f, 9f);
		Shockball(at, 6.5f, 0.42f, Air, 1.2f, 5.5f);
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			Bell(at, quaternion, (n == 1) ? "blast" : "white", add: true, 0.46f + 0.08f * (float)n, 7, (Piece p, float k) =>
			{
				float num4 = Out(p.age / 0.2f);
				float wide = (3.6f + 1.5f * (float)n) * (0.12f + 0.88f * num4);
				float deep = (1.5f + 0.5f * (float)n) * (1f - 0.55f * k);
				ShapeBell(p, (float s) => new Vector3(wide * (0.22f + 0.78f * s), (0f - deep) * s * s - 0.5f * (float)n, Mathf.Pow(s, 2.2f) * (1f - Mathf.Pow(s, 9f)) * 1.7f), 7f, 1f, 0f, 7f);
				Paint(p.mr, Air, (n == 1) ? 0.75f : 0.42f, (1f - k) * (1f - k));
			});
		}
		for (int num = 0; num < 4; num++)
		{
			AirRing(at + way * (2.2f * (float)num), way, 4.6f - 0.7f * (float)num, 0.01f * (float)num);
		}
		for (int num2 = 0; num2 < 26; num2++)
		{
			Vector3 vector = Quaternion.AngleAxis(Range(0f, 360f), way) * (quaternion * Vector3.right);
			Smoke(at + vector * Range(0.4f, 1.6f), vector * Range(5f, 13f) - way * Range(0f, 3f), Range(0.35f, 0.85f), Range(0.35f, 0.8f), 0f, pale: true);
		}
		for (int num3 = 0; num3 < 60; num3++)
		{
			Vector3 vector2 = Quaternion.AngleAxis(Range(0f, 360f), way) * (quaternion * Vector3.right);
			sparks.Add(at + vector2 * Range(0.5f, 3f), way * Range(30f, 85f), Range(0.12f, 0.3f), Range(0.012f, 0.024f), (num3 % 4 == 0) ? Blood : Air, 3.4f, 0f, 1f);
		}
	}

	public void AirRing(Vector3 at, Vector3 along, float wide, float wait)
	{
		Quaternion rot = Quaternion.LookRotation(along, cameraRotation * Vector3.forward);
		for (int i = 0; i < 2; i++)
		{
			bool pale = i == 0;
			Quad("ring", at, rot, 0.01f, 0.42f + wait, (Piece p, float _) =>
			{
				float num = Mathf.Clamp01((p.age - wait) / 0.42f);
				p.tr.localScale = Vector3.one * (wide * (pale ? 1f : 0.72f) * (0.15f + 0.95f * Out(num)));
				Paint(p.mr, pale ? Pale : Blood, pale ? 1.9f : 3f, (p.age < wait) ? 0f : ((1f - num) * (1f - num)));
			}, add: true, 6);
		}
	}

	public Comet Fall(Comet c)
	{
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			Bell(c.at, Quaternion.identity, (n == 0) ? "white" : "blast", add: true, 0f, 7, (Piece p, float _) =>
			{
				p.dead = c.gone;
				p.tr.position = c.at + c.way * (0.55f - 0.12f * (float)n);
				p.tr.rotation = Quaternion.LookRotation(c.way, cameraRotation * Vector3.forward);
				float wide = ((n == 0) ? 2.3f : (1.5f - 0.45f * (float)n)) * (0.35f + 0.65f * c.power);
				float deep = ((n == 0) ? 5.2f : (6.5f + 3.5f * (float)n)) * (0.3f + 0.7f * c.power);
				ShapeBell(p, (float s) => (n != 0) ? new Vector3(wide * Mathf.Sqrt(s) * (1f - 0.55f * s), (0f - deep) * s * s, (1f - s) * 1.1f) : new Vector3(wide * s, (0f - deep) * s, Mathf.Pow(s, 0.9f) * (1f - s) * (1f - s) * 3.4f), 5f, 1.6f, (0f - p.age) * 9f, 9f);
				Paint(p.mr, (n == 0) ? Pale : ((n == 1) ? Scarlet : Blood), (n == 0) ? 0.26f : 1.35f, c.power);
			});
		}
		return c;
	}

	public void Blitz(Vector3 from, Vector3 to, float wide, float life = 0.32f)
	{
		Vector3 way = to - from;
		float len = way.magnitude;
		if (len < 0.2f)
		{
			return;
		}
		Vector3 vector = way / len;
		Vector3 normalized = Vector3.Cross((Mathf.Abs(vector.y) < 0.9f) ? Vector3.up : Vector3.right, vector).normalized;
		Vector3 vector2 = Vector3.Cross(vector, normalized);
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			string picture;
			if (n != 0)
			{
				picture = ((n == 1) ? "spear" : "line");
			}
			else
			{
				picture = "spear_dark";
			}
			Quad(picture, from, cameraRotation, 1f, life * ((n == 0) ? 1.2f : 1f), (Piece p, float k) =>
			{
				float num2 = Smooth(k * 1.1f);
				p.tr.position = Vector3.Lerp(from, to, 0.5f + 0.5f * num2);
				Lay(p, way);
				p.tr.localScale = new Vector3(len * 0.5f * (1f - num2) + 0.05f, wide * ((n == 0) ? 1.7f : ((n == 1) ? 1.6f : 0.2f)) * (1f - 0.6f * k), 1f);
				Paint(p.mr, (n == 0) ? Night : ((n == 1) ? Blood : Pale), (n == 0) ? 1f : 3.2f, ((n == 0) ? 0.7f : 1f) * (1f - k));
			}, n > 0, (n == 0) ? 2 : (6 + n));
		}
		for (int num = 0; num < 46; num++)
		{
			float f = Range(0f, 6.283f);
			Vector3 vector3 = (normalized * Mathf.Cos(f) + vector2 * Mathf.Sin(f)) * Range(0.1f, wide * 1.5f);
			sparks.Add(Vector3.Lerp(from, to, Range(0f, 0.9f)) + vector3, vector * Range(6f, 26f), Range(0.1f, 0.26f), Range(0.008f, 0.017f), (num % 3 == 0) ? Pale : Blood, 5f, 0f, 3f);
		}
		Bats(from, 9, 3.6f, vector * 2f);
	}

	public void RunThrough(Vector3 at, Vector3 way)
	{
		Quaternion rot = Quaternion.LookRotation(way);
		Flash(Blood, 0.12f, 0.1f);
		Burst(at, 0.95f, Scarlet, 3.2f, 0.22f);
		Glint(at, 0.8f, Pale, 4.4f, 0.2f);
		Ring(at, rot, 0.15f, 1.25f, 0.26f, Blood, 3f, "torn_ring");
		Ring(at + way * 0.5f, rot, 0.1f, 0.8f, 0.2f, Pale, 2f);
		for (int i = 0; i < 7; i++)
		{
			Vector3 normalized = (way * 2.2f + UnityEngine.Random.onUnitSphere).normalized;
			Thorn(at + way * 0.25f, normalized, Range(0.7f, 1.35f), Range(0.07f, 0.11f), 0.006f * (float)i, 0.13f);
		}
		Spill(at + way * 0.3f, way * 5f, 22, 1.5f);
		for (int j = 0; j < 34; j++)
		{
			sparks.Add(at, way * Range(4f, 18f) + UnityEngine.Random.onUnitSphere * 3f, Range(0.12f, 0.32f), 0.016f, (j % 3 == 0) ? Pale : Blood, 5f, 3f, 2.4f);
		}
	}

	public void RipApart(Vector3 at, Vector3 way, float size)
	{
		Vector3 normalized = Vector3.Cross(Vector3.up, way).normalized;
		Flash(Scarlet, 0.2f, 0.13f);
		Quad("line", at, cameraRotation, 1f, 0.3f, (Piece p, float k) =>
		{
			Lay(p, Vector3.up);
			p.tr.localScale = new Vector3(1.15f * size * Out(p.age / 0.05f), 0.24f * size * (1f - Smooth(k)), 1f);
			Paint(p.mr, Pale, 5f, 1f - k);
		}, add: true, 9);
		for (int num = -1; num <= 1; num += 2)
		{
			Vector3[][] array = new Vector3[5][];
			for (int num2 = 0; num2 < 5; num2++)
			{
				array[num2] = new Vector3[10];
				float num3 = (float)(num2 - 2) * 0.23f;
				for (int num4 = 0; num4 < 10; num4++)
				{
					float num5 = (float)num4 / 9f;
					array[num2][num4] = at + normalized * ((float)num * num5 * (1.75f - 0.1f * (float)Mathf.Abs(num2 - 2)) * size) + Vector3.up * ((num3 * (0.25f + 1.25f * num5) + (float)num * 0.3f * num5) * size) - way * (0.55f * num5 * num5 * size) + way * (0.12f * size);
				}
			}
			Tear(array, 0.105f * size, Scarlet, 3f, 0.4f, null, flat: false, 0.055f);
			Spill(at + normalized * ((float)num * 0.3f), normalized * ((float)num * 6f) + Vector3.up, 20, 1.8f);
			for (int num6 = 0; num6 < 26; num6++)
			{
				sparks.Add(at, normalized * ((float)num * Range(3f, 17f)) + UnityEngine.Random.onUnitSphere * 2.5f, Range(0.16f, 0.42f), 0.017f, (num6 % 3 == 0) ? Pale : Blood, 5f, 5f, 2.2f);
			}
		}
		Burst(at, 1.3f * size, Blood, 3f, 0.24f);
		Shockball(at, 1.25f * size, 0.26f, Blood, 2f);
	}

	public void LateCross(Vector3 at, float size)
	{
		Vector3 vector = cameraRotation * Vector3.forward;
		Vector3 vector2 = cameraRotation * Vector3.right;
		Vector3 vector3 = cameraRotation * Vector3.up;
		Flash(Blood, 0.15f, 0.12f);
		for (int i = -1; i <= 1; i += 2)
		{
			Vector3 normalized = (vector2 * i + vector3 * 0.82f).normalized;
			Vector3 normalized2 = Vector3.Cross(vector, normalized).normalized;
			Vector3[][] array = new Vector3[3][];
			for (int j = 0; j < 3; j++)
			{
				array[j] = new Vector3[8];
				float num = ((j == 1) ? 1.75f : 1.2f) * size;
				for (int k = 0; k < 8; k++)
				{
					float num2 = (float)k / 3.5f - 1f;
					array[j][k] = at - vector * 0.5f - normalized * (num2 * num) + normalized2 * (((float)(j - 1) * (0.1f + 0.17f * num2 * num2) + 0.16f * (1f - num2 * num2)) * size);
				}
			}
			Tear(array, 0.16f * size, Scarlet, 3.4f, 0.46f);
		}
		Burst(at, 1.5f * size, Scarlet, 3.4f, 0.26f);
		Glint(at, 1.05f * size, Pale, 4.6f, 0.24f);
		for (int l = 0; l < 9; l++)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y) * 0.7f;
			Thorn(at, onUnitSphere.normalized, Range(0.8f, 1.5f) * size, 0.1f * size, 0.01f * (float)(l % 3), 0.16f);
		}
		Spill(at, Vector3.up * 2.5f, 46, 2.4f);
		Embers(at, 46, 9f, Blood, 0.55f);
		Bats(at, 8, 5f, Vector3.up);
	}

	public Tether Throw(Tether t)
	{
		Piece piece = Take(Shape.Rake, "claw", add: true, 0f, 7);
		Piece piece2 = Take(Shape.Rake, "claw_dark", add: false, 0f, 2);
		Piece piece3 = Take(Shape.Rake, "claw", add: true, 0f, 8);
		Piece piece4 = Take(Shape.Rake, "line", add: true, 0f, 9);
		piece4.step = (Piece p, float _) =>
		{
			ShapeHeart(p, t);
		};
		piece.step = (Piece p, float _) =>
		{
			ShapeRope(p, t, 1f, light: true);
		};
		piece2.step = (Piece p, float _) =>
		{
			ShapeRope(p, t, 2.1f, light: false);
		};
		piece3.step = (Piece p, float _) =>
		{
			ShapeGrip(p, t);
		};
		Piece[] array = new Piece[4] { piece, piece2, piece3, piece4 };
		foreach (Piece piece5 in array)
		{
			piece5.tr.position = Vector3.zero;
			piece5.tr.rotation = Quaternion.identity;
			piece5.step(piece5, 0f);
		}
		return t;
	}

	private void ShapeRope(Piece p, Tether t, float fat, bool light)
	{
		if (t.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = t.end - t.hand;
		float num = Mathf.Max(0.05f, vector.magnitude);
		Vector3 normalized = Vector3.Cross((Mathf.Abs(vector.normalized.y) < 0.9f) ? Vector3.up : Vector3.right, vector).normalized;
		Vector3 normalized2 = Vector3.Cross(vector, normalized).normalized;
		for (int i = 0; i < 5; i++)
		{
			Vector3 vector2 = t.hand;
			for (int j = 0; j < 22; j++)
			{
				float num2 = (float)j / 21f * t.reach;
				float num3 = Mathf.Sin(MathF.PI * num2);
				float f = (float)i * 1.257f + num2 * num * 5.2f - p.age * 16f;
				float num4 = (0.03f + 0.045f * num3) * (1f + 0.3f * Mathf.Sin(num2 * 19f - p.age * 27f + (float)i * 2f));
				Vector3 vector3 = t.hand + vector * num2 + t.slack * num3 + (normalized * Mathf.Cos(f) + normalized2 * Mathf.Sin(f)) * num4;
				Weave(p, i, j, vector3, (j == 0) ? vector : (vector3 - vector2), (0.036f - 0.01f * num2) * fat * (0.65f + 0.7f * Mathf.Abs(Mathf.Sin(num2 * 11f - p.age * 21f + (float)i * 1.9f))), Mathf.Clamp01(num2 * 14f + 0.3f));
				vector2 = vector3;
			}
		}
		Woven(p, t.hand + vector * 0.5f, num + 3f);
		Paint(p.mr, light ? Blood : Night, light ? 3.2f : 1f, t.alpha * (light ? 1f : 0.7f));
		if (light && t.alpha > 0.5f)
		{
			float num5 = Range(0f, t.reach);
			drops.Add(t.hand + vector * num5 + t.slack * Mathf.Sin(MathF.PI * num5), UnityEngine.Random.onUnitSphere * 0.8f, Range(0.25f, 0.45f), Range(0.01f, 0.024f), Color.white, 1f, 8f, 1f);
		}
	}

	private void ShapeHeart(Piece p, Tether t)
	{
		if (t.gone)
		{
			p.dead = true;
			return;
		}
		Vector3 vector = (t.end - t.hand) * t.reach;
		float magnitude = vector.magnitude;
		Vector3 vector2 = ((Mathf.Abs(vector.normalized.y) < 0.9f) ? Vector3.up : Vector3.right);
		int num = (int)(p.age * 30f);
		for (int i = 0; i < 5; i++)
		{
			bool flag = i == 0;
			float num2 = (flag ? 0.035f : (0.1f + 0.12f * Hash(num + i * 7)));
			Vector3 vector3 = t.hand;
			for (int j = 0; j < 22; j++)
			{
				float num3 = (float)j / 21f;
				float num4 = Mathf.Sin(MathF.PI * num3);
				Vector3 vector4 = t.hand + vector * num3 + t.slack * Mathf.Sin(MathF.PI * num3 * t.reach) + new Vector3(Hash(num * 3 + j * 5 + i * 31) - 0.5f, Hash(num * 7 + j * 3 + i * 17) - 0.5f, Hash(num * 5 + j * 11 + i * 13) - 0.5f) * (2f * num2 * num4);
				int line = i;
				int i2 = j;
				Vector3 along = ((j == 0) ? vector2 : (vector4 - vector3));
				float wide = (flag ? 0.03f : 0.011f);
				float a;
				if (flag)
				{
					a = 1f;
				}
				else
				{
					a = ((Hash(num + i * 3) < 0.6f) ? 0.9f : 0f);
				}
				Weave(p, line, i2, vector4, along, wide, a);
				vector3 = vector4;
			}
		}
		Woven(p, t.hand + vector * 0.5f, magnitude + 3f);
		Paint(p.mr, Pale, 3.4f, t.alpha);
	}

	private void ShapeGrip(Piece p, Tether t)
	{
		if (t.gone)
		{
			p.dead = true;
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			float num = (float)(i - 2) * 0.2f;
			float num2 = t.girth * (1f + 1.9f * (1f - t.grip)) * (1f - 0.06f * (float)Mathf.Abs(i - 2)) + 0.012f * Mathf.Sin(p.age * 23f + (float)i);
			float num3 = ((i % 2 == 0) ? 1f : (-1f)) * 0.3f;
			Vector3 vector = Vector3.zero;
			for (int j = 0; j < 22; j++)
			{
				float f = (float)j / 21f * 6.6f + (float)i * 1.7f - p.age * 5f;
				Vector3 vector2 = t.end + new Vector3(Mathf.Cos(f) * num2, num * (0.5f + 0.5f * t.grip) + Mathf.Sin(f) * num2 * num3, Mathf.Sin(f) * num2);
				if (j == 0)
				{
					vector = vector2 - new Vector3(0f - Mathf.Sin(f), 0f, Mathf.Cos(f));
				}
				Weave(p, i, j, vector2, vector2 - vector, 0.046f, 1f);
				vector = vector2;
			}
		}
		Woven(p, t.end, 4f);
		Paint(p.mr, Blood, 3.2f, t.alpha * Smooth(t.grip * 2f));
	}

	public void Charisma(Vector3 ground, float reach)
	{
		Vector3 vector = ground + Vector3.up * 0.05f;
		Vector3 vector2 = ground + Vector3.up * 0.55f;
		Quaternion rot = Quaternion.LookRotation(Vector3.up);
		Flash(Scarlet, 0.2f, 0.15f);
		Dim(0.38f, 0.8f, 0.08f);
		Seal(vector + Vector3.up * 0.02f, Floor, reach * 0.74f, 1f, 1.7f, 0f, 90f);
		Seal(vector + Vector3.up * 0.05f, Floor, reach * 0.36f, 0.85f, 1.4f, 0.05f, -140f);
		for (int i = 0; i < 3; i++)
		{
			int n = i;
			float wait = 0.075f * (float)i;
			Wall("gale", vector, rot, 0.5f + wait, add: true, 5, (Piece p, float _) =>
			{
				float num2 = Mathf.Clamp01((p.age - wait) / 0.5f);
				float num3 = reach * (0.1f + (1.02f - 0.1f * (float)n) * Out(num2));
				ShapeWall(p, num3, num3 * 1.18f, 0f, (1.15f - 0.25f * (float)n) * Mathf.Sin(MathF.PI * Mathf.Sqrt(num2 * 0.92f + 0.04f)), 4f, ((n % 2 == 0) ? 1f : (-1f)) * p.age * 0.9f, 1f, 1f);
				Paint(p.mr, (n == 1) ? Rose : Blood, 2.2f, (p.age < wait) ? 0f : ((1f - num2) * (1f - num2 * num2)));
			});
			if (n < 2)
			{
				Shockball(vector2, reach * (0.96f - 0.3f * (float)n), 0.34f + 0.08f * (float)n, (n == 1) ? Rose : Blood, 1.5f - 0.4f * (float)n, 5f);
			}
		}
		Ring(vector, Floor, 0.3f, reach * 1.08f, 0.46f, Blood, 3f, "torn_ring");
		Ring(vector + Vector3.up * 0.03f, Floor, 0.2f, reach, 0.36f, Pale, 2f);
		Burst(vector2, reach * 0.34f, Blood, 1.8f, 0.18f);
		for (int num = 0; num < 22; num++)
		{
			Vector3 vector3 = Quaternion.AngleAxis((float)num * 16.4f + Range(-6f, 6f), Vector3.up) * Vector3.forward;
			bats.Add(vector2 + vector3 * 0.4f, vector3 * Range(4f, 9.5f) + Vector3.up * Range(0.4f, 3.2f), Range(0.6f, 1.15f), Range(0.1f, 0.19f), Color.white, 1.6f, -1f, 1.6f);
			Smoke(vector + vector3 * 0.5f + Vector3.up * 0.12f, vector3 * Range(4f, 9f) + Vector3.up * 0.3f, Range(0.35f, 0.7f), Range(0.5f, 1f));
			sparks.Add(vector2 + vector3 * 0.3f, vector3 * Range(5f, 15f) + Vector3.up * Range(0f, 4f), Range(0.2f, 0.5f), 0.017f, (num % 3 == 0) ? Pale : Blood, 5f, 5f, 2f);
		}
	}

	public void Gather(Vector3 fist, float full, float clock)
	{
		int num = (int)(10f + 18f * full);
		for (int i = 0; i < num; i++)
		{
			float num2 = (clock * (1.5f + 0.5f * full) + Hash(i * 3)) % 1f;
			int num3 = (int)(clock * (1.5f + 0.5f * full) + Hash(i * 3)) + i * 13;
			Vector3 normalized = new Vector3(Hash(num3) - 0.5f, Hash(num3 + 7) - 0.42f, Hash(num3 + 19) - 0.5f).normalized;
			float num4 = (1f - num2) * (1f - num2) * (0.75f + 0.55f * full);
			Vector3 vector = Vector3.Cross(normalized, Vector3.up).normalized * (num4 * 0.5f * Mathf.Sin(num2 * 3f));
			rays.Add(fist + normalized * (num4 + 0.05f) + vector, -normalized, 0.06f + 0.3f * (1f - num2) * num2 * 2f, 0.011f + 0.01f * full, (i % 4 == 0) ? Rose : Blood, num2 * 1.3f * (0.5f + 0.5f * full));
		}
	}

	public void ChargeStep(Vector3 fist, Vector3 ground, int level)
	{
		float num = 0.75f + 0.25f * (float)level;
		Glint(fist, 0.52f * num, Pale, 4.4f);
		Burst(fist, 0.48f * num, Blood, 3f, 0.2f);
		Ring(ground + Vector3.up * 0.05f, Floor, 0.2f, 1.25f * num, 0.36f, Blood, 2.8f, "torn_ring");
		Shockball(fist, 0.55f * num, 0.24f, Scarlet, 2.2f);
		for (int i = 0; i < 12 * level; i++)
		{
			Vector3 vector = Quaternion.AngleAxis(Range(0f, 360f), Vector3.up) * Vector3.forward;
			sparks.Add(ground + vector * Range(0.3f, 0.9f), Vector3.up * Range(2f, 6f) + vector * 0.4f, Range(0.2f, 0.45f), 0.014f, (i % 3 == 0) ? Pale : Blood, 5f, 0f, 1.6f);
		}
		Bats(ground + Vector3.up * 0.5f, 2 * level, 3f, Vector3.up * 1.5f);
		if (level > 1)
		{
			Seal(ground + Vector3.up * 0.04f, Floor, 0.75f * num, 0.6f, 2f, 0f, 100f);
		}
	}

	public Ember Kindle(Ember e)
	{
		Quad("glow", e.at, cameraRotation, 0.1f, 0f, (Piece p, float _) =>
		{
			p.dead = e.gone;
			p.tr.position = e.at;
			p.tr.localScale = Vector3.one * ((0.16f + 0.22f * e.full) * (1f + 0.12f * Mathf.Sin(p.age * 38f)));
			Paint(p.mr, Blood, 1.6f + 1.8f * e.full, 0.9f);
		}, add: true, 7).face = true;
		Quad("burst", e.at, cameraRotation, 0.1f, 0f, (Piece p, float _) =>
		{
			p.dead = e.gone;
			p.roll = (float)(int)(p.age * 24f) * 77f;
			p.tr.position = e.at;
			p.tr.localScale = Vector3.one * (0.1f + 0.3f * e.full);
			Paint(p.mr, Scarlet, 1.6f + 1.4f * e.full, 0.85f);
		}, add: true, 8).face = true;
		return e;
	}

	public void Weave(Web web, Vector3 from, Vector3 to, float seconds)
	{
		float seed = Range(0f, 6f);
		Vector3 along = (to - from).normalized;
		for (int i = 0; i < 3; i++)
		{
			int coat = i;
			Piece piece = Take(Shape.Strip, (coat == 0) ? "white" : "line", coat != 0, 0f, (coat == 0) ? 2 : (6 + coat));
			piece.tr.position = Vector3.zero;
			piece.tr.rotation = Quaternion.identity;
			float tornAt = -1f;
			piece.step = (Piece q, float _) =>
			{
				q.dead = web.gone;
				if (web.torn && tornAt < 0f)
				{
					tornAt = q.age;
					if (coat == 1)
					{
						ThreadBursts(from, to);
					}
				}
				float num = ((tornAt < 0f) ? 0f : ((q.age - tornAt) / 0.26f));
				if (num >= 1f)
				{
					q.dead = true;
				}
				else
				{
					float num2 = Smooth(Mathf.Lerp(q.age / seconds, 1f, Mathf.Clamp01(q.age / seconds - 0.9f) * 10f));
					float num3 = Mathf.Clamp01(1f - q.age / 0.45f);
					float num4 = ((tornAt < 0f) ? (0.006f * Mathf.Sin(q.age * 60f + seed) * (1f - num3)) : 0f);
					float num5 = ((coat == 0) ? 0.07f : ((coat == 1) ? 0.085f : 0.022f)) * (1f + 2.2f * num3 + ((tornAt < 0f) ? 0f : (3.5f * num)));
					for (int j = 0; j < 44; j++)
					{
						float num6 = (float)j / 43f;
						float t = num6 * num2;
						Vector3 vector = Vector3.Lerp(from, to, t) + Vector3.up * num4;
						Vector3 normalized = Vector3.Cross(vector - cameraPosition, along).normalized;
						float num7 = num5 * Mathf.Min(1f, 9f * Mathf.Min(num6, 1f - num6) + 0.06f);
						q.v[j * 2] = vector + normalized * num7;
						q.v[j * 2 + 1] = vector - normalized * num7;
						q.uv[j * 2] = new Vector2(0.5f, 1f);
						q.uv[j * 2 + 1] = new Vector2(0.5f, 0f);
						q.col[j * 2] = (q.col[j * 2 + 1] = Color.white);
					}
					q.own.vertices = q.v;
					q.own.uv = q.uv;
					q.own.colors = q.col;
					q.own.bounds = new Bounds((from + to) * 0.5f, Vector3.one * ((to - from).magnitude + 2f));
					float num8 = ((tornAt >= 0f) ? (5f * (1f - num)) : (1.15f + 3.4f * num3 + 0.25f * Mathf.Sin(q.age * 23f + seed)));
					Paint(q.mr, (coat == 0) ? Night : ((coat == 1) ? Blood : Pale), (coat == 0) ? 1f : (num8 * ((coat == 1) ? 1.5f : 0.9f)), ((coat == 0) ? 0.55f : 1f) * (1f - num));
				}
			};
			piece.step(piece, 0f);
		}
	}

	private void ThreadBursts(Vector3 from, Vector3 to)
	{
		for (int i = 0; i < 9; i++)
		{
			float t = Range(0.04f, 0.96f);
			Vector3 vector = Vector3.Lerp(from, to, t);
			Vector3 normalized = Vector3.Cross(to - from, UnityEngine.Random.onUnitSphere).normalized;
			sparks.Add(vector, normalized * Range(3f, 11f), Range(0.2f, 0.5f), Range(0.012f, 0.024f), (i % 3 == 0) ? Pale : Blood, 5f, 6f, 2f);
			drops.Add(vector, normalized * Range(1f, 4f) + Vector3.up * Range(0f, 2f), Range(0.4f, 0.8f), Range(0.018f, 0.045f), Color.white, 1f, 12f, 0.4f);
			rays.Add(vector, normalized, Range(0.5f, 1.8f), Range(0.01f, 0.02f), (i % 2 == 0) ? Pale : Blood, 1.4f);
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

	private static int[] BellTriangles()
	{
		int[] array = new int[3168];
		int num = 0;
		for (int i = 0; i < 11; i++)
		{
			for (int j = 0; j < 48; j++)
			{
				int num2 = i * 49 + j;
				int num3 = num2 + 48 + 1;
				array[num++] = num2;
				array[num++] = num3;
				array[num++] = num2 + 1;
				array[num++] = num2 + 1;
				array[num++] = num3;
				array[num++] = num3 + 1;
			}
		}
		return array;
	}

	private static int[] RakeTriangles()
	{
		int[] array = RibbonTriangles(22);
		int[] array2 = new int[array.Length * 5];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[i % array.Length] + i / array.Length * 22 * 2;
		}
		return array2;
	}

	static Fx()
	{
		Reddest = new Color(1f, 0.05f, 0.08f);
		fingerLength = new float[5] { 0.62f, 0.92f, 1f, 0.94f, 0.76f };
		fingerSide = new float[5] { -0.24f, -0.17f, -0.02f, 0.13f, 0.27f };
		fingerSplay = new float[5] { -46f, -15f, -2f, 11f, 25f };
		armVeins = new Vector2[5]
		{
			new Vector2(0.35f, 0.62f),
			new Vector2(1.45f, -0.6f),
			new Vector2(2.75f, 0.66f),
			new Vector2(3.95f, -0.58f),
			new Vector2(5.3f, 0.64f)
		};
		DustColour = new Color(0.2f, 0.08f, 0.1f);
		PaleDust = new Color(0.52f, 0.4f, 0.42f);
		InkBlack = new Color(0.012f, 0.006f, 0.01f);
		Air = new Color(0.9f, 0.9f, 0.96f);
		Furrow = new Color(0.05f, 0.04f, 0.06f);
		Stone = new Color(0.62f, 0.55f, 0.58f);
		Blood = new Color(1f, 0.035f, 0.075f);
		Crimson = new Color(0.8f, 0.006f, 0.04f);
		Scarlet = new Color(1f, 0.1f, 0.16f);
		Rose = new Color(1f, 0.42f, 0.56f);
		Pale = new Color(1f, 0.88f, 0.9f);
		Night = new Color(0.05f, 0f, 0.022f);
		Floor = new Quaternion(0.70710677f, 0f, 0f, 0.70710677f);
		stripTriangles = RibbonTriangles(44);
		bandTriangles = RibbonTriangles(56);
		rakeTriangles = RakeTriangles();
		bellTriangles = BellTriangles();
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
			name = "remilia quad"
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
		drops = new Field(this, "drop", add: false, 260);
		bats = new Field(this, "bat", add: false, 90);
		rocks = new Field(this, "rock", add: false, 120);
		smoke = new Field(this, "smoke", add: false, 150);
		rays = new Streaks(this, parent);
		arrows = new Streaks(this, parent, "arrow", add: true, 8, 3.6f, 96);
		arrowShades = new Streaks(this, parent, "arrow_dark", add: false, 2, 1f, 96);
		told = new Streaks[3] { rays, arrows, arrowShades };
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
			name = "remilia " + text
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
		GameObject gameObject = new GameObject("remilia " + shape);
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
		case Shape.Bell:
			num = 588;
			break;
		case Shape.Rake:
			num = 220;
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
		switch (shape)
		{
		case Shape.Strip:
			piece.src0 = new Vector3[44];
			piece.src1 = new Vector3[44];
			break;
		case Shape.Rake:
			piece.src0 = new Vector3[110];
			piece.src1 = new Vector3[110];
			break;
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
			Shape.Bell => bellTriangles, 
			Shape.Rake => rakeTriangles, 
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
		Streaks[] array = told;
		foreach (Streaks obj in array)
		{
			obj.End();
			obj.Begin();
		}
		EndAura();
		sparks.Update(dt);
		motes.Update(dt);
		drops.Update(dt);
		bats.Update(dt);
		rocks.Update(dt);
		smoke.Update(dt);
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
		sparks.n = (motes.n = (drops.n = (bats.n = (rocks.n = (smoke.n = 0)))));
		impactAge = -1f;
		putCutOutsAway?.Invoke();
		Streaks[] array = told;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clear();
		}
		ClearAura();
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
		if (picture == "torn_ring")
		{
			Quad(picture, pos, rot * Quaternion.AngleAxis(angle, Vector3.forward), r0, life * 1.15f, (Piece p, float k) =>
			{
				p.tr.localScale = Vector3.one * Mathf.Lerp(r0, r1, Out(k * 1.15f)) * 1.015f;
				Paint(p.mr, Night, 1f, 0.8f * (1f - k) * (1f - k * k));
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
