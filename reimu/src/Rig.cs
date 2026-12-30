// Rig.cs (Reimu): Carries our animations over to the model's skeleton.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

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

	public bool[] isLeftArm;

	public bool[] isLeg;

	public int leftUpperArm;

	private int leftFinger;

	private readonly Leg[] legs = new Leg[2];

	private readonly int[] chain = new int[12];

	private static readonly Vector3 RodGrip = new Vector3(0.063f, -0.014f, 0f);

	private static readonly Vector3 RodDirection = new Vector3(-0.037f, 0.077f, 0.996f).normalized;

	private int rightHand = -1;

	private readonly int[] seal = new int[4] { -1, -1, -1, -1 };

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
			isLeftArm = new bool[num],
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
					rig.isLeftArm[i] = p.bones[i].StartsWith("left");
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
		rig.scale = rig.restPosition[num2].y / p.restPositions[num2].y;
		rig.hipsParent = rig.bone[num2].parent;
		rig.animatorHips = rig.bone[num2].localPosition;
		rig.lastWrittenHips = Vector3.one * 999f;
		rig.FindLegs();
		return rig;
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
		hips = c.HipsAt(t) * scale;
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

	private static Quaternion RotationBetween(Vector3 a, Vector3 b)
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
		Vector3 result = c.HipsAt(t) * scale;
		w = pack.LocalRotation(c, t, chain[num - 1]);
		for (int num3 = num - 2; num3 >= 0; num3--)
		{
			result += w * (restPosition[chain[num3]] - restPosition[chain[num3 + 1]]);
			w *= pack.LocalRotation(c, t, chain[num3]);
		}
		return result;
	}

	public void GoheiPose(Clip c, float t, out Vector3 grip, out Vector3 dir)
	{
		Vector3 vector = HandPose(c, t, left: false, out var w);
		grip = vector + w * (RodGrip * scale);
		dir = w * RodDirection;
	}

	public bool GoheiNow(out Vector3 grip, out Vector3 dir, out Vector3 side)
	{
		rightHand = ((rightHand < 0) ? pack.IndexOf("rightHand") : rightHand);
		Transform transform = bone[rightHand];
		if (!transform)
		{
			grip = root.position;
			dir = Vector3.up;
			side = Vector3.right;
			return false;
		}
		Quaternion quaternion = UprightRotation(rightHand);
		grip = transform.position + quaternion * (RodGrip * scale);
		dir = quaternion * RodDirection;
		side = quaternion * Vector3.up;
		return true;
	}

	public Quaternion UprightRotation(int i)
	{
		return bone[i].rotation * Quaternion.Inverse(fromLocal[i]);
	}

	public bool AmuletNow(out Vector3 at, out Vector3 along, out Vector3 face)
	{
		at = (along = (face = Vector3.up));
		if (seal[0] < 0)
		{
			seal[0] = pack.IndexOf("leftIndexIntermediate");
			seal[1] = pack.IndexOf("leftMiddleIntermediate");
			seal[2] = pack.IndexOf("leftIndexProximal");
			seal[3] = pack.IndexOf("leftMiddleProximal");
		}
		int[] array = seal;
		foreach (int num in array)
		{
			if (!bone[num])
			{
				return false;
			}
		}
		Vector3 position = bone[seal[0]].position;
		Vector3 position2 = bone[seal[1]].position;
		along = ((position - bone[seal[2]].position).normalized + (position2 - bone[seal[3]].position).normalized).normalized;
		face = Vector3.ProjectOnPlane(position - position2, along).normalized;
		at = (position + position2) * 0.5f + along * (0.078f * scale);
		return true;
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

	public Vector3 LeftPalmNow(out Vector3 faces)
	{
		int num = pack.IndexOf("leftHand");
		if (!bone[num])
		{
			faces = root.forward;
			return root.position + Vector3.up * 1.2f + root.forward * 0.5f;
		}
		Quaternion quaternion = UprightRotation(num);
		faces = quaternion * Vector3.down;
		return bone[num].position + quaternion * (new Vector3(-0.075f, -0.025f, 0f) * scale);
	}
}
