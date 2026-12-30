// Skirt.cs (Remilia): Keeps her skirt and dress from passing through the legs.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

public class Skirt
{
	private class Strand
	{
		public Transform[] bone;

		public Quaternion[] rest;

		public Vector3[] place;

		public Vector3[] home;

		public Vector3[] there;

		public Vector3[] outwards;

		public Vector3[] axis;

		public float[] length;

		public Vector3[] now;

		public Vector3[] before;

		public float turn;

		public Quaternion[] sits;

		public Vector3 round;

		public float front;

		public float side;

		public Vector3[] lap;

		public Vector3 hem;

		public float folded;

		public float give = 1f;
	}

	private class Limb
	{
		public Transform from;

		public Transform to;

		public float radius;

		public Vector3 at;

		public Vector3 along;

		public float square;
	}

	private const float MostGive = 1.75f;

	private readonly List<Strand> strands = new List<Strand>();

	private readonly List<Limb> limbs = new List<Limb>();

	private readonly Transform hips;

	private float[][] apart;

	private float size = 1f;

	private Vector3 stood;

	private bool started;

	public float floor;

	public float room;

	public float streams;

	public Vector3 streamWay = Vector3.down;

	private Vector3 upright;

	private Transform[] thigh = new Transform[2];

	private Transform[] knee = new Transform[2];

	private Transform[] foot = new Transform[2];

	private Vector3 hipsAt;

	public int Count => strands.Count;

	public Skirt(Transform hips, IEnumerable<Transform> roots, Func<Transform, Transform> childOf, float scale)
	{
		this.hips = hips;
		upright = hips.InverseTransformDirection(Vector3.up);
		size = scale;
		foreach (Transform root in roots)
		{
			List<Transform> list = new List<Transform>();
			Transform transform = root;
			while ((bool)transform)
			{
				list.Add(transform);
				transform = childOf(transform);
			}
			if (list.Count < 3)
			{
				continue;
			}
			int count = list.Count;
			Strand strand = new Strand
			{
				bone = list.ToArray(),
				rest = new Quaternion[count],
				place = new Vector3[count],
				home = new Vector3[count],
				there = new Vector3[count],
				outwards = new Vector3[count],
				axis = new Vector3[count],
				length = new float[count],
				now = new Vector3[count],
				before = new Vector3[count]
			};
			for (int i = 0; i < count; i++)
			{
				strand.rest[i] = list[i].localRotation;
				strand.place[i] = list[i].localPosition;
				strand.home[i] = hips.InverseTransformPoint(list[i].position);
				if (i > 0)
				{
					strand.axis[i - 1] = list[i].localPosition.normalized;
					strand.length[i] = (list[i].position - list[i - 1].position).magnitude;
				}
			}
			_ = ref strand.home[count - 1];
			strands.Add(strand);
		}
		Vector3 zero = Vector3.zero;
		foreach (Strand strand4 in strands)
		{
			zero += strand4.home[strand4.home.Length - 1] / strands.Count;
		}
		foreach (Strand strand5 in strands)
		{
			Vector3 hem = hips.TransformPoint(strand5.home[strand5.home.Length - 1]) - hips.TransformPoint(zero);
			Vector3 normalized = new Vector3(hem.x, 0f, hem.z).normalized;
			strand5.turn = Mathf.Atan2(normalized.x, normalized.z);
			strand5.front = Mathf.Clamp01((normalized.z + 0.35f) / 0.7f);
			strand5.side = ((Mathf.Abs(normalized.x) < 0.3f) ? 0f : (0f - Mathf.Sign(normalized.x)));
			strand5.lap = new Vector3[strand5.home.Length];
			strand5.hem = hem;
			Vector3 vector = Vector3.Cross(Vector3.up, normalized);
			strand5.round = hips.InverseTransformDirection(vector);
			strand5.sits = new Quaternion[strand5.home.Length];
			for (int j = 0; j < strand5.bone.Length - 1; j++)
			{
				Vector3 normalized2 = (strand5.bone[j + 1].position - strand5.bone[j].position).normalized;
				strand5.sits[j] = Quaternion.Inverse(Quaternion.LookRotation(normalized2, Vector3.Cross(vector, normalized2))) * strand5.bone[j].rotation;
			}
		}
		strands.Sort((Strand a, Strand b) => a.turn.CompareTo(b.turn));
		apart = new float[strands.Count][];
		for (int num = 0; num < strands.Count; num++)
		{
			Strand strand2 = strands[num];
			Strand strand3 = strands[(num + 1) % strands.Count];
			int num2 = Mathf.Min(strand2.bone.Length, strand3.bone.Length);
			apart[num] = new float[num2];
			for (int num3 = 0; num3 < num2; num3++)
			{
				apart[num][num3] = (strand2.bone[num3].position - strand3.bone[num3].position).magnitude;
			}
		}
	}

	public void SetLeg(int left, Transform upper, Transform lower, Transform ankle)
	{
		thigh[left] = upper;
		knee[left] = lower;
		foot[left] = ankle;
		AddLimb(upper, lower, 0.108f);
		AddLimb(lower, ankle, 0.088f);
	}

	private void LayOverKnees()
	{
		if (!thigh[0] || !thigh[1] || !foot[0] || !foot[1])
		{
			return;
		}
		float num = Mathf.Clamp01((hips.TransformDirection(upright).y - 0.15f) / 0.35f) * Mathf.Clamp01(1.6f - (Mathf.Min(foot[0].position.y, foot[1].position.y) - floor) / (0.45f * size));
		float[] array = new float[2];
		for (int i = 0; i < 2; i++)
		{
			float y = (knee[i].position - thigh[i].position).normalized.y;
			array[i] = num * Mathf.Clamp01((y + 0.42f) / 0.52f);
		}
		Vector3 vector = (knee[0].position + knee[1].position - thigh[0].position - thigh[1].position) * 0.5f;
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 normalized = (thigh[1].position - thigh[0].position).normalized;
		foreach (Strand strand in strands)
		{
			int num2 = ((!(strand.side < 0f)) ? 1 : 0);
			int num3 = ((strand.side > 0f) ? 1 : 0);
			float t = ((num2 == num3) ? 0.5f : (array[num3] / Mathf.Max(array[num2] + array[num3], 0.001f)));
			strand.folded = Mathf.Clamp01((strand.front - 0.6f) / 0.3f) * ((num2 == num3) ? array[num2] : Mathf.Max(Mathf.Min(array[num2], array[num3]), 0.8f * Mathf.Max(array[num2], array[num3])));
			if (strand.folded <= 0f)
			{
				strand.give = 1f;
				continue;
			}
			float num4 = Mathf.Abs(strand.hem.x);
			Vector3 vector2 = normalized * (strand.side * num4);
			Vector3 vector3 = strand.now[0];
			Vector3 vector4 = Vector3.Lerp(knee[num2].position, knee[num3].position, t) + vector2 * 0.36f + Vector3.up * ((0.062f + room * 0.7f) * size - num4 * 0.1f) + vector * ((0.034f + room) * size);
			Vector3 vector5 = Vector3.Lerp(foot[num2].position, foot[num3].position, t) + vector2 * 0.95f + vector * ((0.14f + room) * size - num4 * 0.3f);
			vector5.y = floor + 0.06f * size;
			float magnitude = (vector4 - vector3).magnitude;
			float magnitude2 = (vector5 - vector4).magnitude;
			float num5 = 0f;
			for (int j = 1; j < strand.length.Length; j++)
			{
				num5 += strand.length[j];
			}
			strand.give = Mathf.Lerp(1f, Mathf.Clamp((magnitude + magnitude2) / Mathf.Max(num5, 0.01f), 1f, 1.75f), strand.folded);
			float num6 = 0f;
			float num7 = 0.11f * size;
			for (int k = 0; k < strand.lap.Length; k++)
			{
				strand.lap[k] = Vector3.Lerp(Over(vector3, vector4, vector5, num6 - num7, magnitude, magnitude2, vector), Over(vector3, vector4, vector5, num6 + num7, magnitude, magnitude2, vector), 0.5f);
				strand.lap[k] = Vector3.Lerp(strand.lap[k], Over(vector3, vector4, vector5, num6, magnitude, magnitude2, vector), 0.4f);
				if (k + 1 < strand.lap.Length)
				{
					num6 += strand.length[k + 1] * strand.give;
				}
			}
		}
	}

	private Vector3 Over(Vector3 from, Vector3 top, Vector3 end, float along, float first, float second, Vector3 ahead)
	{
		along = Mathf.Max(along, 0f);
		if (along < first)
		{
			float num = along / Mathf.Max(first, 0.01f);
			return Vector3.Lerp(from, top, num) + Vector3.up * (0.055f * size * Mathf.Sin(MathF.PI * num));
		}
		float num2 = Mathf.Clamp01((along - first) / Mathf.Max(second, 0.01f));
		return Vector3.Lerp(top, end, num2) + ahead * (0.03f * size * Mathf.Sin(MathF.PI * num2));
	}

	public void AddLimb(Transform from, Transform to, float radius)
	{
		if ((bool)from && (bool)to)
		{
			limbs.Add(new Limb
			{
				from = from,
				to = to,
				radius = radius * size
			});
		}
	}

	public void Update(float dt)
	{
		if (strands.Count < 3 || dt <= 0f)
		{
			return;
		}
		dt = Mathf.Min(dt, 0.034f);
		LookOnce();
		Vector3 vector = hipsAt;
		Vector3 vector2 = (started ? (vector - stood) : Vector3.zero);
		stood = vector;
		float num = ((vector2.magnitude > 2.5f * size) ? 1f : Mathf.Lerp(0.82f, 0.985f, vector2.magnitude / (dt * 22f * size)));
		foreach (Strand strand in strands)
		{
			for (int i = 0; i < strand.bone.Length; i++)
			{
				if (!started)
				{
					strand.now[i] = (strand.before[i] = strand.there[i]);
					continue;
				}
				strand.now[i] += vector2 * num;
				strand.before[i] += vector2 * num;
			}
		}
		started = true;
		LayOverKnees();
		float h = dt / 3f;
		for (int j = 0; j < 3; j++)
		{
			Swing(h);
			for (int k = 0; k < 5; k++)
			{
				HoldTogether();
				LieOn();
			}
		}
		foreach (Strand strand2 in strands)
		{
			float num2 = 0.85f * strand2.folded * strand2.folded;
			int num3 = 1;
			while (num2 > 0f && num3 < strand2.now.Length)
			{
				Vector3 vector3 = (strand2.lap[num3] - strand2.now[num3]) * num2;
				strand2.now[num3] += vector3;
				strand2.before[num3] += vector3;
				num3++;
			}
		}
		Write();
	}

	private void LookOnce()
	{
		hipsAt = hips.position;
		foreach (Strand strand in strands)
		{
			for (int i = 0; i < strand.home.Length; i++)
			{
				strand.there[i] = hips.TransformPoint(strand.home[i]);
				Vector3 vector = strand.there[i] - hipsAt;
				vector.y = 0f;
				strand.outwards[i] = vector.normalized;
			}
		}
		foreach (Limb limb in limbs)
		{
			limb.at = limb.from.position;
			limb.along = limb.to.position - limb.at;
			limb.square = Mathf.Max(limb.along.sqrMagnitude, 1E-06f);
		}
	}

	public void Tell(Vector3 o)
	{
		Func<Vector3, string> f = (Vector3 v) => $"({(v - o).x:F2},{(v - o).y:F2},{(v - o).z:F2})";
		for (int num = 0; num < 2; num++)
		{
			Console.WriteLine($"leg {num} hip {f(thigh[num].position)} knee {f(knee[num].position)} foot {f(foot[num].position)}");
		}
		foreach (Strand strand in strands)
		{
			Console.WriteLine(string.Format("turn {0:F0} front {1:F1} side {2} fold {3:F2} now {4} home0 {5}", strand.turn * 57.3f, strand.front, strand.side, strand.folded, string.Join(" ", Array.ConvertAll(strand.now, (Vector3 x) => f(x))), f(hips.TransformPoint(strand.home[strand.home.Length - 1]))));
		}
	}

	private void Swing(float h)
	{
		float num = Mathf.Exp(-9f * h);
		foreach (Strand strand in strands)
		{
			int num2 = strand.bone.Length;
			strand.now[0] = (strand.before[0] = strand.there[0]);
			for (int i = 1; i < num2; i++)
			{
				Vector3 vector = strand.now[i];
				Vector3 vector2 = (vector - strand.before[i]) * num;
				vector2 = vector2.normalized * Mathf.Min(vector2.magnitude, 9f * size * h);
				strand.before[i] = vector;
				float num3 = (float)i / ((float)num2 - 1f);
				float num4 = 1f - Mathf.Exp((0f - Mathf.Lerp(48f, 20f, num3)) * h);
				Vector3 vector3 = strand.there[i];
				if (strand.folded > 0f)
				{
					vector3 = Vector3.Lerp(vector3, strand.lap[i], strand.folded);
					num4 = Mathf.Lerp(num4, 1f - Mathf.Exp(-110f * h), strand.folded);
				}
				if (streams > 0f)
				{
					Vector3 vector4 = strand.there[i] - strand.there[0];
					vector4 -= streamWay * Vector3.Dot(vector4, streamWay);
					float num5 = 0.01f * size * num3 * Mathf.Sin(Time.time * 60f + strand.turn * 2f - (float)i * 1.1f);
					Vector3 b = strand.now[0] + streamWay * (Down(strand, i) * 0.985f) + vector4 * (0.3f + num5 / Mathf.Max(vector4.magnitude, 0.05f));
					vector3 = Vector3.Lerp(vector3, b, streams);
					num4 = Mathf.Lerp(num4, 1f - Mathf.Exp(-120f * h), streams);
				}
				strand.now[i] = vector + vector2 + Vector3.down * (9f * size * h * h) + (vector3 - vector) * num4;
			}
		}
	}

	private static float Down(Strand s, int i)
	{
		float num = 0f;
		for (int j = 1; j <= i; j++)
		{
			num += s.length[j];
		}
		return num;
	}

	private void HoldTogether()
	{
		int count = strands.Count;
		for (int i = 0; i < count; i++)
		{
			Strand strand = strands[i];
			Strand strand2 = strands[(i + 1) % count];
			for (int j = 1; j < apart[i].Length; j++)
			{
				Vector3 vector = strand2.now[j] - strand.now[j];
				float magnitude = vector.magnitude;
				float num = apart[i][j] * (1.1f + 0.5f * Mathf.Max(strand.folded, strand2.folded));
				if (magnitude > num)
				{
					vector *= (magnitude - num) / magnitude * 0.5f;
					strand.now[j] += vector;
					strand2.now[j] -= vector;
				}
			}
		}
		foreach (Strand strand3 in strands)
		{
			if (streams > 0.3f || strand3.folded > 0.5f || strand3.now[0].y - floor > 0.62f * size)
			{
				continue;
			}
			Vector3 vector2 = strand3.there[strand3.there.Length - 1] - strand3.there[0];
			vector2.y = 0f;
			vector2 = vector2.normalized;
			for (int k = 2; k < strand3.bone.Length; k++)
			{
				Vector3 vector3 = strand3.now[k] - strand3.now[k - 2];
				float magnitude2 = vector3.magnitude;
				float num2 = (strand3.length[k] + strand3.length[k - 1]) * 0.93f;
				if (magnitude2 < num2)
				{
					vector3 = (vector3 / Mathf.Max(magnitude2, 0.0001f) + vector2 * 0.5f).normalized * (num2 - magnitude2);
					strand3.now[k] += vector3 * 0.7f;
					strand3.now[k - 1] += vector2 * (Mathf.Max(0f, Vector3.Dot(strand3.now[k - 2] - strand3.now[k - 1], vector2)) * 0.5f);
				}
			}
		}
		foreach (Strand strand4 in strands)
		{
			for (int l = 1; l < strand4.bone.Length; l++)
			{
				Vector3 vector4 = strand4.now[l] - strand4.now[l - 1];
				float magnitude3 = vector4.magnitude;
				if (magnitude3 > 1E-05f)
				{
					strand4.now[l] = strand4.now[l - 1] + vector4 * (strand4.length[l] * strand4.give / magnitude3);
				}
			}
		}
	}

	private void LieOn()
	{
		float num = floor + 0.035f * size;
		for (int i = 0; i < strands.Count; i++)
		{
			Strand strand = strands[i];
			Strand strand2 = strands[(i + 1) % strands.Count];
			for (int j = 1; j < strand.bone.Length; j++)
			{
				strand.now[j] += Off(strand, j, strand.now[j], strand.folded);
				if (j < strand2.bone.Length)
				{
					Vector3 vector = Off(strand, j, (strand.now[j] + strand2.now[j]) * 0.5f, Mathf.Max(strand.folded, strand2.folded));
					strand.now[j] += vector;
					strand2.now[j] += vector;
				}
				float a = Mathf.Max(hipsAt.y - 0.3f * size * (float)j / (float)strand.bone.Length, strand.there[j].y + 0.08f * size) + 0.5f * size * strand.folded;
				strand.now[j].y = Mathf.Clamp(strand.now[j].y, num, Mathf.Max(a, num));
			}
		}
	}

	private Vector3 Off(Strand s, int i, Vector3 p, float folded)
	{
		Vector3 zero = Vector3.zero;
		foreach (Limb limb in limbs)
		{
			float num = Mathf.Clamp01(Vector3.Dot(p - limb.at, limb.along) / limb.square);
			Vector3 vector = p - (limb.at + limb.along * num);
			float magnitude = vector.magnitude;
			float num2 = limb.radius * (1f - ((room > 0f) ? 0f : 0.8f) * folded * folded);
			if (!(magnitude >= num2))
			{
				Vector3 vector2 = (((magnitude > 0.0001f) ? (vector / magnitude) : s.outwards[i]) + s.outwards[i] * 0.8f).normalized * (num2 - magnitude);
				p += vector2;
				zero += vector2;
			}
		}
		return zero;
	}

	private void Write()
	{
		int count = strands.Count;
		for (int i = 0; i < count; i++)
		{
			Strand strand = strands[i];
			Strand strand2 = strands[(i + count - 1) % count];
			Strand strand3 = strands[(i + 1) % count];
			Vector3 vector = hips.TransformDirection(strand.round);
			Vector3 vector2 = Vector3.zero;
			for (int j = 0; j < strand.bone.Length - 1; j++)
			{
				Transform transform = strand.bone[j];
				if (j > 0)
				{
					if (strand.give > 1f)
					{
						transform.position = strand.now[j];
					}
					else
					{
						transform.localPosition = strand.place[j];
					}
				}
				Vector3 vector3 = strand.now[j + 1] - transform.position;
				if (!(vector3.sqrMagnitude < 1E-08f))
				{
					vector3 = vector3.normalized;
					Vector3 vector4 = vector;
					if (j > 0 && j < strand2.now.Length && j < strand3.now.Length)
					{
						vector4 = (vector4 + (strand3.now[j] - strand2.now[j]).normalized).normalized;
					}
					Vector3 vector5 = Vector3.Cross(vector4, vector3);
					if (j > 0)
					{
						vector5 += (vector2 - vector3 * Vector3.Dot(vector2, vector3)) * 0.5f;
					}
					if (!(vector5.sqrMagnitude < 1E-06f))
					{
						vector2 = vector5.normalized;
						transform.rotation = Quaternion.LookRotation(vector3, vector2) * strand.sits[j];
					}
				}
			}
		}
	}
}
