// Rig.cs (Remilia): Carries our animations over to the model's skeleton.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

public class Rig
{
	private class Leg
	{
		public Transform[] line;

		public int[] id;

		public int up;

		public int low;

		public int foot;
	}

	public Pack pack;

	public Transform root;

	public Transform[] bone;

	public float scale = 1f;

	private Vector3 pelvis;

	private Vector3 packPelvis;

	private Quaternion[] toLocal;

	private Quaternion[] fromLocal;

	private int[] parentOf;

	private Vector3[] restPosition;

	private Quaternion[] animatorPose;

	private Quaternion[] lastWritten;

	private Vector3 animatorHips;

	private Vector3 lastWrittenHips;

	private Transform hipsParent;

	private static readonly string[] armBoneNames = new string[9] { "Shoulder", "UpperArm", "LowerArm", "Hand", "Thumb", "Index", "Middle", "Ring", "Little" };

	public bool[] isArm;

	public bool[] isLiftedArm;

	public bool[] isLeg;

	public int leftUpperArm;

	private int leftFinger;

	public float ceiling = 999f;

	private readonly Leg[] legs = new Leg[2];

	private readonly int[] chain = new int[12];

	public bool CanStep
	{
		get
		{
			if (legs[0] != null)
			{
				return legs[1] != null;
			}
			return false;
		}
	}

	public static Rig Build(Pack p, Transform instanceRoot, Transform restRoot, Func<string, Transform> getBone, Func<Transform, Transform> restOf)
	{
		int num = p.bones.Length;
		Rig rig = new Rig
		{
			pack = p,
			root = instanceRoot,
			bone = new Transform[num],
			toLocal = new Quaternion[num],
			fromLocal = new Quaternion[num],
			parentOf = new int[num],
			restPosition = new Vector3[num],
			animatorPose = new Quaternion[num],
			lastWritten = new Quaternion[num],
			isArm = new bool[num],
			isLiftedArm = new bool[num],
			isLeg = new bool[num],
			leftUpperArm = p.IndexOf("leftUpperArm"),
			leftFinger = p.IndexOf("leftIndexIntermediate")
		};
		Quaternion quaternion = Quaternion.Inverse(restRoot.rotation);
		for (int i = 0; i < num; i++)
		{
			rig.isLeg[i] = p.bones[i].EndsWith("Leg") || p.bones[i].EndsWith("Foot") || p.bones[i].EndsWith("Toes");
			string[] array = armBoneNames;
			foreach (string value in array)
			{
				if (p.bones[i].Contains(value))
				{
					rig.isArm[i] = true;
					rig.isLiftedArm[i] = p.bones[i].StartsWith("right");
				}
			}
			rig.parentOf[i] = p.parentOf[i];
			Transform transform = (rig.bone[i] = getBone(p.bones[i]));
			if (!transform)
			{
				rig.restPosition[i] = ((p.parentOf[i] < 0) ? p.restPositions[i] : rig.restPosition[p.parentOf[i]]);
				continue;
			}
			Transform transform2 = restOf(transform);
			if (!transform2)
			{
				throw new Exception("no rest pose for " + p.bones[i]);
			}
			rig.toLocal[i] = Quaternion.Inverse(quaternion * transform2.parent.rotation);
			rig.fromLocal[i] = quaternion * transform2.rotation;
			rig.restPosition[i] = RestPositionOf(transform2, restRoot);
			rig.lastWritten[i] = new Quaternion(0f, 0f, 0f, 0f);
			rig.animatorPose[i] = transform.localRotation;
		}
		int num2 = p.IndexOf("hips");
		if (rig.restPosition[num2].y < 0.05f)
		{
			throw new Exception("the unposed model has its hips on the floor");
		}
		rig.MeasurePelvis();
		rig.SpreadWing("left");
		rig.SpreadWing("right");
		rig.hipsParent = rig.bone[num2].parent;
		rig.animatorHips = rig.bone[num2].localPosition;
		rig.lastWrittenHips = Vector3.one * 999f;
		rig.FindLegs();
		return rig;
	}

	private void MeasurePelvis()
	{
		int num = pack.IndexOf("hips");
		int num2 = pack.IndexOf("leftUpperLeg");
		int num3 = pack.IndexOf("rightUpperLeg");
		scale = restPosition[num].y / pack.restPositions[num].y;
		if ((bool)bone[num2] && (bool)bone[num3])
		{
			Vector3 vector = (restPosition[num2] + restPosition[num3]) * 0.5f;
			Vector3 vector2 = (pack.restPositions[num2] + pack.restPositions[num3]) * 0.5f;
			if (!(vector.y < 0.05f))
			{
				scale = vector.y / vector2.y;
				pelvis = restPosition[num] - vector;
				packPelvis = pack.restPositions[num] - vector2;
			}
		}
	}

	private void SpreadWing(string side)
	{
		int num = pack.IndexOf(side + "Wing");
		int num2 = pack.IndexOf(side + "WingTip");
		if (num >= 0 && num2 >= 0 && (bool)bone[num] && (bool)bone[num2])
		{
			Vector3 vector = restPosition[num2] - restPosition[num];
			Vector3 vector2 = pack.restPositions[num2] - pack.restPositions[num];
			vector.y = (vector2.y = 0f);
			Quaternion quaternion = RotationBetween(vector.normalized, vector2.normalized);
			fromLocal[num] = quaternion * fromLocal[num];
			fromLocal[num2] = quaternion * fromLocal[num2];
			toLocal[num2] *= Quaternion.Inverse(quaternion);
		}
	}

	private float UnderTheCeiling(Clip c, float height)
	{
		float num = 1.3f * scale;
		float num2 = c.Highest * scale;
		if (!(height <= num) && !(num2 <= ceiling))
		{
			return num + (height - num) * (Mathf.Max(ceiling, num + 0.1f) - num) / (num2 - num);
		}
		return height;
	}

	public float HipHeight(Clip c, float t)
	{
		return UnderTheCeiling(c, c.HipsAt(t).y * scale);
	}

	private Vector3 HipsOf(Clip c, float t)
	{
		Quaternion quaternion = pack.LocalRotation(c, t, 0);
		Vector3 vector = (c.HipsAt(t) - quaternion * packPelvis) * scale + quaternion * pelvis;
		return new Vector3(vector.x, UnderTheCeiling(c, vector.y), vector.z);
	}

	private static Vector3 RestPositionOf(Transform t, Transform root)
	{
		Vector3 result = Vector3.zero;
		while ((bool)t && t != root)
		{
			Vector3 localScale = t.localScale;
			result = t.localPosition + t.localRotation * new Vector3(result.x * localScale.x, result.y * localScale.y, result.z * localScale.z);
			t = t.parent;
		}
		return result;
	}

	private Quaternion RelativeRotation(Clip c, float t, int b)
	{
		Quaternion quaternion = pack.LocalRotation(c, t, b);
		int num = pack.parentOf[b];
		while (num >= 0 && !bone[num])
		{
			quaternion = pack.LocalRotation(c, t, num) * quaternion;
			num = pack.parentOf[num];
		}
		return quaternion;
	}

	public void Sample(Clip c, float t, Quaternion[] into, out Vector3 hips)
	{
		for (int i = 0; i < bone.Length; i++)
		{
			if ((bool)bone[i])
			{
				into[i] = toLocal[i] * RelativeRotation(c, t, i) * fromLocal[i];
			}
		}
		hips = HipsOf(c, t);
	}

	public void ReadAnimator(Quaternion[] into, out Vector3 hips)
	{
		for (int i = 0; i < bone.Length; i++)
		{
			Transform transform = bone[i];
			if ((bool)transform)
			{
				Quaternion localRotation = transform.localRotation;
				if (localRotation != lastWritten[i])
				{
					animatorPose[i] = localRotation;
				}
				into[i] = animatorPose[i];
			}
		}
		Vector3 localPosition = bone[0].localPosition;
		if (localPosition != lastWrittenHips)
		{
			animatorHips = localPosition;
		}
		hips = animatorHips;
	}

	private void FindLegs()
	{
		for (int i = 0; i < 2; i++)
		{
			string text = ((i == 1) ? "left" : "right");
			int num = pack.IndexOf(text + "UpperLeg");
			int num2 = pack.IndexOf(text + "LowerLeg");
			int num3 = pack.IndexOf(text + "Foot");
			if (!bone[num] || !bone[num2] || !bone[num3])
			{
				continue;
			}
			List<Transform> list = new List<Transform>();
			Transform transform = bone[num3];
			while ((bool)transform && transform != hipsParent)
			{
				list.Insert(0, transform);
				transform = transform.parent;
			}
			if (list.Count >= 4 && !(list[0] != bone[0]))
			{
				Leg leg = new Leg
				{
					line = list.ToArray(),
					id = new int[list.Count],
					up = num,
					low = num2,
					foot = num3
				};
				for (int j = 0; j < leg.id.Length; j++)
				{
					leg.id[j] = Array.IndexOf(bone, leg.line[j]);
				}
				legs[i] = leg;
			}
		}
	}

	public Vector3 FootPosition(Quaternion[] pose, Vector3 hips, int side, out Quaternion rot)
	{
		Leg leg = legs[side];
		float x = hipsParent.lossyScale.x;
		Vector3 result = hipsParent.TransformPoint(hips);
		rot = hipsParent.rotation * pose[0];
		for (int i = 1; i < leg.line.Length; i++)
		{
			result += rot * (leg.line[i].localPosition * x);
			rot *= ((leg.id[i] >= 0) ? pose[leg.id[i]] : leg.line[i].localRotation);
		}
		return result;
	}

	public static Quaternion RotationBetween(Vector3 a, Vector3 b)
	{
		Vector3 vector = Vector3.Cross(a, b);
		float magnitude = vector.magnitude;
		if (magnitude < 1E-06f)
		{
			return Quaternion.identity;
		}
		return Quaternion.AngleAxis(Mathf.Atan2(magnitude, Vector3.Dot(a, b)) * 57.29578f, vector / magnitude);
	}

	public void PlantFoot(int side, Vector3 at, Quaternion rot, Quaternion[] pose)
	{
		Leg leg = legs[side];
		Transform transform = bone[leg.up];
		Transform transform2 = bone[leg.low];
		Transform transform3 = bone[leg.foot];
		Vector3 position = transform.position;
		Vector3 position2 = transform2.position;
		Vector3 position3 = transform3.position;
		float magnitude = (position2 - position).magnitude;
		float magnitude2 = (position3 - position2).magnitude;
		Vector3 vector = at - position;
		float num = Mathf.Clamp(vector.magnitude, Mathf.Abs(magnitude - magnitude2) + 0.01f, (magnitude + magnitude2) * 0.9985f);
		vector = vector.normalized;
		Vector3 normalized = (position3 - position).normalized;
		Vector3 lhs = position2 - position - normalized * Vector3.Dot(position2 - position, normalized);
		lhs += transform.rotation * Quaternion.Inverse(fromLocal[leg.up]) * Vector3.forward * 0.03f;
		lhs -= vector * Vector3.Dot(lhs, vector);
		if (lhs.sqrMagnitude < 1E-06f)
		{
			lhs = root.forward;
		}
		lhs = lhs.normalized;
		float num2 = (magnitude * magnitude + num * num - magnitude2 * magnitude2) / (2f * num);
		float num3 = Mathf.Sqrt(Mathf.Max(0f, magnitude * magnitude - num2 * num2));
		Vector3 vector2 = position + vector * num2 + lhs * num3;
		Vector3 vector3 = position + vector * num;
		transform.rotation = RotationBetween(position2 - position, vector2 - position) * transform.rotation;
		transform2.rotation = RotationBetween(transform3.position - transform2.position, vector3 - transform2.position) * transform2.rotation;
		transform3.rotation = rot;
		int[] array = new int[3] { leg.up, leg.low, leg.foot };
		foreach (int num4 in array)
		{
			pose[num4] = bone[num4].localRotation;
			lastWritten[num4] = pose[num4];
		}
	}

	public void TurnHand(bool left, Quaternion by)
	{
		int num = pack.IndexOf(left ? "leftHand" : "rightHand");
		if ((bool)bone[num])
		{
			bone[num].rotation = by * bone[num].rotation;
			lastWritten[num] = bone[num].localRotation;
		}
	}

	public void ReachArm(bool left, Vector3 at, Vector3 fingers, Vector3 palm, Vector3 elbow, float weight)
	{
		string text = (left ? "left" : "right");
		int num = pack.IndexOf(text + "UpperArm");
		int num2 = pack.IndexOf(text + "LowerArm");
		int num3 = pack.IndexOf(text + "Hand");
		Transform transform = bone[num];
		Transform transform2 = bone[num2];
		Transform transform3 = bone[num3];
		if ((bool)transform && (bool)transform2 && (bool)transform3 && !(weight <= 0f))
		{
			Quaternion rotation = transform3.rotation;
			at = Vector3.Lerp(transform3.position, at, weight);
			elbow = Vector3.Lerp(transform2.position, elbow, weight);
			Vector3 position = transform.position;
			float magnitude = (transform2.position - position).magnitude;
			float magnitude2 = (transform3.position - transform2.position).magnitude;
			Vector3 vector = at - position;
			float num4 = Mathf.Clamp(vector.magnitude, Mathf.Abs(magnitude - magnitude2) + 0.01f, (magnitude + magnitude2) * 0.985f);
			vector = vector.normalized;
			Vector3 vector2 = elbow - position;
			vector2 = (vector2 - vector * Vector3.Dot(vector2, vector)).normalized;
			float num5 = (magnitude * magnitude + num4 * num4 - magnitude2 * magnitude2) / (2f * num4);
			transform.rotation = RotationBetween(b: position + vector * num5 + vector2 * Mathf.Sqrt(Mathf.Max(0f, magnitude * magnitude - num5 * num5)) - position, a: transform2.position - position) * transform.rotation;
			transform2.rotation = RotationBetween(transform3.position - transform2.position, position + vector * num4 - transform2.position) * transform2.rotation;
			Quaternion rotation2 = Quaternion.LookRotation(new Vector3(left ? (-1f) : 1f, 0f, 0f), Vector3.up);
			Vector3 normalized = fingers.normalized;
			Vector3 upwards = -(palm - normalized * Vector3.Dot(palm, normalized)).normalized;
			Quaternion b = Quaternion.LookRotation(normalized, upwards) * Quaternion.Inverse(rotation2) * fromLocal[num3];
			b = Quaternion.Slerp(rotation, b, weight);
			Vector3 normalized2 = (transform3.position - transform2.position).normalized;
			Quaternion quaternion = b * Quaternion.Inverse(transform3.rotation);
			float num6 = 2f * Mathf.Atan2(quaternion.x * normalized2.x + quaternion.y * normalized2.y + quaternion.z * normalized2.z, quaternion.w) * 57.29578f;
			num6 = Mathf.Repeat(num6 + 180f, 360f) - 180f;
			transform2.rotation = Quaternion.AngleAxis(num6 * 0.65f, normalized2) * transform2.rotation;
			transform3.rotation = b;
			lastWritten[num] = transform.localRotation;
			lastWritten[num2] = transform2.localRotation;
			lastWritten[num3] = transform3.localRotation;
		}
	}

	public Vector3 HipsToParentSpace(Vector3 hips)
	{
		return hipsParent.InverseTransformPoint(root.TransformPoint(hips));
	}

	public Quaternion TurnHips(Quaternion world, Quaternion hips)
	{
		Quaternion rotation = hipsParent.rotation;
		return Quaternion.Inverse(rotation) * world * rotation * hips;
	}

	public Vector3 OffsetToParentSpace(Vector3 world)
	{
		return hipsParent.InverseTransformPoint(hipsParent.position + world);
	}

	public void WritePose(Quaternion[] pose, Vector3 hips)
	{
		for (int i = 0; i < bone.Length; i++)
		{
			Transform transform = bone[i];
			if ((bool)transform)
			{
				transform.localRotation = pose[i];
				lastWritten[i] = transform.localRotation;
			}
		}
		bone[0].localPosition = hips;
		lastWrittenHips = bone[0].localPosition;
	}

	public void WriteBones(Quaternion[] pose, int[] which)
	{
		foreach (int num in which)
		{
			bone[num].localRotation = pose[num];
			lastWritten[num] = bone[num].localRotation;
		}
	}

	public Vector3 HandPose(Clip c, float t, bool left, out Quaternion w)
	{
		return BonePose(c, t, left ? "leftHand" : "rightHand", out w);
	}

	public Vector3 BonePose(Clip c, float t, string name, out Quaternion w)
	{
		int num = 0;
		for (int num2 = pack.IndexOf(name); num2 >= 0; num2 = pack.parentOf[num2])
		{
			chain[num++] = num2;
		}
		Vector3 result = HipsOf(c, t);
		w = pack.LocalRotation(c, t, chain[num - 1]);
		for (int num3 = num - 2; num3 >= 0; num3--)
		{
			result += w * (restPosition[chain[num3]] - restPosition[chain[num3 + 1]]);
			w *= pack.LocalRotation(c, t, chain[num3]);
		}
		return result;
	}

	public Quaternion UprightRotation(int i)
	{
		return bone[i].rotation * Quaternion.Inverse(fromLocal[i]);
	}

	public Vector3 LeftShoulderNow()
	{
		if (!bone[leftUpperArm])
		{
			return root.position + Vector3.up * 1.3f;
		}
		return bone[leftUpperArm].position;
	}

	public void PointLeftArm(Vector3 way, float kick, float weight, Quaternion[] pose)
	{
		Transform transform = bone[leftUpperArm];
		Transform transform2 = (bone[leftFinger] ? bone[leftFinger] : bone[pack.IndexOf("leftHand")]);
		if ((bool)transform && (bool)transform2)
		{
			Vector3 vector = Vector3.Cross(Vector3.up, way);
			if (kick > 0f && vector.sqrMagnitude > 0.001f)
			{
				way = Quaternion.AngleAxis(0f - kick, vector.normalized) * way;
			}
			Quaternion b = RotationBetween((transform2.position - transform.position).normalized, way.normalized);
			transform.rotation = Quaternion.Slerp(Quaternion.identity, b, weight) * transform.rotation;
			pose[leftUpperArm] = (lastWritten[leftUpperArm] = transform.localRotation);
		}
	}
}
