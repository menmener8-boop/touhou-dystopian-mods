// Overlay.cs (Remilia): Plays our animations over the game's, and blends between them.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

public class Overlay
{
	private class Swerve
	{
		public Clip clip;

		public float time;

		public float left;

		public float fade;

		public Vector3 restHips;

		public Quaternion[] rest;
	}

	private readonly Rig rig;

	private readonly int boneCount;

	private readonly Quaternion[] animatorPose;

	private readonly Quaternion[] clipPose;

	private readonly Quaternion[] armPose;

	private readonly Quaternion[] shownPose;

	private readonly Quaternion[] boneSpin;

	private readonly Quaternion[] blendFrom;

	private readonly Quaternion[] blendFromSpin;

	private Vector3 shownHips;

	private Vector3 hipsVelocity;

	private Vector3 blendFromHipsVelocity;

	private Vector3 blendFromHips;

	private bool hasShownPose;

	private bool playing;

	private bool needsRestore;

	private bool blendRequested;

	private float blendLeft;

	private float blendTime;

	private float blendAge;

	private float armWeight;

	private float armTarget;

	private float armRate = 6f;

	public Clip clip;

	public Clip armClip;

	public Quaternion lean = Quaternion.identity;

	public float time;

	public float armTime;

	public Vector3 pointWay;

	public float pointKick;

	private Quaternion unpointed;

	private bool pointed;

	private const float MomentumDecay = 0.09f;

	private Vector3 settledFrom;

	private const float FootSlack = 0.001f;

	private bool settling;

	private bool stepsChosen;

	private readonly Vector3[] footPosition = new Vector3[2];

	private readonly Vector3[] footFrom = new Vector3[2];

	private readonly Quaternion[] footRotation = new Quaternion[2];

	private readonly Quaternion[] footRotationFrom = new Quaternion[2];

	private readonly float[] stepStart = new float[2];

	private readonly float[] stepEnd = new float[2];

	private readonly float[] stepHeight = new float[2];

	private float[] settleDelay;

	private float[] settleSpan;

	private const float SwerveFade = 0.1f;

	private readonly Swerve[] swerves = new Swerve[2];

	private Quaternion[] swervePose;

	private int swerving;

	public float loose = 1f;

	private float looseNow = 1f;

	private int[] fist;

	private Quaternion[] closed;

	public bool Busy
	{
		get
		{
			if (clip == null && armClip == null)
			{
				return blendLeft > 0f;
			}
			return true;
		}
	}

	public bool Playing => playing;

	public bool Settling => settling;

	public float SettleAge => blendAge;

	public Overlay(Rig r)
	{
		rig = r;
		boneCount = r.bone.Length;
		animatorPose = new Quaternion[boneCount];
		clipPose = new Quaternion[boneCount];
		armPose = new Quaternion[boneCount];
		shownPose = new Quaternion[boneCount];
		boneSpin = new Quaternion[boneCount];
		blendFromSpin = new Quaternion[boneCount];
		blendFrom = new Quaternion[boneCount];
		for (int i = 0; i < boneCount; i++)
		{
			boneSpin[i] = Quaternion.identity;
		}
	}

	public void Play(Clip c, float at, float blend)
	{
		clip = c;
		time = at;
		playing = true;
		settling = false;
		StartBlend(blend);
	}

	public void Stop(float blend)
	{
		if (playing)
		{
			playing = false;
			clip = null;
			StartBlend(blend);
		}
	}

	public void Settle(float seconds)
	{
		if (playing)
		{
			playing = false;
			clip = null;
			StartBlend(seconds);
			settling = rig.CanStep;
			stepsChosen = false;
			settledFrom = rig.root.position;
		}
	}

	public void Gather(float seconds)
	{
		if (!playing && !settling && hasShownPose)
		{
			StartBlend(seconds);
			settling = rig.CanStep;
			stepsChosen = false;
			settledFrom = rig.root.position;
		}
	}

	public void CutSettleShort(float blend)
	{
		if (settling)
		{
			settling = false;
			StartBlend(blend);
		}
	}

	private void PrepareSettleOrder()
	{
		settleDelay = new float[boneCount];
		settleSpan = new float[boneCount];
		for (int i = 0; i < boneCount; i++)
		{
			string text = rig.pack.bones[i];
			settleDelay[i] = 0f;
			settleSpan[i] = 0.8f;
			if (text == "neck" || text == "head")
			{
				settleSpan[i] = 0.7f;
			}
			else if (text.EndsWith("Shoulder") || text.EndsWith("UpperArm"))
			{
				settleDelay[i] = 0.03f;
				settleSpan[i] = 0.87f;
			}
			else if (text.EndsWith("LowerArm"))
			{
				settleDelay[i] = 0.06f;
				settleSpan[i] = 0.9f;
			}
			else if (rig.isArm[i])
			{
				settleDelay[i] = 0.09f;
				settleSpan[i] = 0.91f;
			}
		}
	}

	public void AddSwerve(Clip c)
	{
		if (swervePose == null)
		{
			swervePose = new Quaternion[boneCount];
			for (int i = 0; i < swerves.Length; i++)
			{
				swerves[i] = new Swerve
				{
					rest = new Quaternion[boneCount]
				};
			}
		}
		if (swerves[swerving].clip != null)
		{
			swerves[swerving].fade = 10f;
		}
		swerving = 1 - swerving;
		Swerve swerve = swerves[swerving];
		swerve.clip = c;
		swerve.time = 0f;
		swerve.left = 1f;
		swerve.fade = 0f;
		rig.Sample(c, 0f, swerve.rest, out swerve.restHips);
	}

	private bool AddSwerves(Quaternion[] pose, ref Vector3 hips, float pointing, float dt)
	{
		looseNow = Mathf.MoveTowards(looseNow, loose, 8f * dt);
		if (swervePose == null)
		{
			return false;
		}
		bool result = false;
		Swerve[] array = swerves;
		foreach (Swerve swerve in array)
		{
			if (swerve.clip == null)
			{
				continue;
			}
			swerve.time += dt;
			swerve.left -= swerve.fade * dt;
			if (swerve.left <= 0f || swerve.time >= swerve.clip.Length)
			{
				swerve.clip = null;
				continue;
			}
			result = true;
			rig.Sample(swerve.clip, swerve.time, swervePose, out var hips2);
			float num = swerve.left * swerve.left * (3f - 2f * swerve.left);
			hips += (rig.HipsToParentSpace(hips2) - rig.HipsToParentSpace(swerve.restHips)) * num;
			for (int j = 0; j < boneCount; j++)
			{
				float num2;
				if (rig.isArm[j])
				{
					num2 = looseNow * (rig.isLiftedArm[j] ? (1f - pointing) : 1f);
				}
				else
				{
					num2 = (rig.isLeg[j] ? Mathf.Lerp(0.35f, 1f, looseNow) : Mathf.Lerp(0.75f, 1f, looseNow));
				}
				if ((bool)rig.bone[j] && num2 > 0f)
				{
					Quaternion b = swervePose[j] * Quaternion.Inverse(swerve.rest[j]);
					pose[j] = Quaternion.Slerp(Quaternion.identity, b, num * num2) * pose[j];
				}
			}
		}
		return result;
	}

	private static float Ease(float x)
	{
		x = Mathf.Clamp01(x);
		return x * x * x * (x * (6f * x - 15f) + 10f);
	}

	private void ChooseSteps(float x, Vector3 b0, Vector3 b1)
	{
		stepsChosen = true;
		float[] array = new float[2];
		for (int i = 0; i < 2; i++)
		{
			Vector3 vector = footFrom[i] - ((i == 0) ? b0 : b1);
			stepHeight[i] = vector.y;
			vector.y = 0f;
			array[i] = vector.magnitude;
		}
		int num = ((!(stepHeight[0] > stepHeight[1] + 0.04f) && (stepHeight[1] > stepHeight[0] + 0.04f || !(array[0] >= array[1]))) ? 1 : 0);
		bool flag = array[1 - num] > 0.05f || stepHeight[1 - num] > 0.03f;
		bool flag2 = array[num] > 0.05f || stepHeight[num] > 0.03f;
		stepStart[num] = x;
		stepEnd[num] = (flag ? 0.5f : 0.64f);
		stepStart[1 - num] = (flag ? 0.46f : x);
		stepEnd[1 - num] = (flag ? 0.92f : 0.8f);
		for (int j = 0; j < 2; j++)
		{
			stepHeight[j] = (((j == num) ? flag2 : flag) ? Mathf.Min(0.095f, 0.025f + 0.15f * array[j]) : 0f);
		}
	}

	private void MoveFeet(Vector3 wantHips)
	{
		Vector3 vector = rig.root.position - settledFrom;
		vector.y = 0f;
		if (vector.magnitude > 0.001f)
		{
			Vector3 vector2 = vector * (1f - 0.001f / vector.magnitude);
			footFrom[0] += vector2;
			footFrom[1] += vector2;
			settledFrom += vector2;
		}
		float num = blendAge / blendTime;
		Vector3 vector3 = rig.FootPosition(animatorPose, wantHips, 0, out var rot);
		Vector3 vector4 = rig.FootPosition(animatorPose, wantHips, 1, out var rot2);
		if (!stepsChosen && num >= 0.13f)
		{
			ChooseSteps(num, vector3, vector4);
		}
		for (int i = 0; i < 2; i++)
		{
			Vector3 b = ((i == 0) ? vector3 : vector4);
			Vector3 vector5 = footFrom[i];
			Quaternion b2 = ((i == 0) ? rot : rot2);
			Quaternion quaternion = footRotationFrom[i];
			if (stepsChosen)
			{
				float num2 = Mathf.Clamp01((num - stepStart[i]) / (stepEnd[i] - stepStart[i]));
				float t = Ease(num2);
				float num3 = Mathf.Sin(MathF.PI * num2);
				vector5 = Vector3.Lerp(vector5, b, t) + Vector3.up * stepHeight[i] * num3;
				quaternion = Quaternion.Slerp(quaternion, b2, t);
				if (stepHeight[i] > 0f)
				{
					quaternion = Quaternion.AngleAxis(16f * num3 * (1f - num2), rig.root.right) * quaternion;
				}
			}
			rig.PlantFoot(i, vector5, quaternion, shownPose);
		}
	}

	private Vector3 WeightShift()
	{
		if (!stepsChosen)
		{
			return Vector3.zero;
		}
		float num = blendAge / blendTime;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < 2; i++)
		{
			if (!(stepHeight[i] <= 0f))
			{
				float num2 = Mathf.Sin(MathF.PI * Mathf.Clamp01((num - stepStart[i]) / (stepEnd[i] - stepStart[i])));
				zero += rig.root.right * ((i == 0) ? (-0.022f) : 0.022f) * num2 - Vector3.up * 0.01f * num2;
			}
		}
		return zero;
	}

	private void StartBlend(float blend)
	{
		blendRequested = true;
		blendTime = blend;
	}

	public void Arms(Clip c, float at, float blend)
	{
		armClip = c;
		armTime = at;
		armTarget = 1f;
		armRate = 1f / blend;
	}

	public void ArmsDown(float blend)
	{
		armTarget = 0f;
		armRate = 1f / blend;
	}

	private static Quaternion LimitedTurn(Quaternion q, float k, float most)
	{
		if (q.w < 0f)
		{
			q = new Quaternion(0f - q.x, 0f - q.y, 0f - q.z, 0f - q.w);
		}
		Vector3 vector = new Vector3(q.x, q.y, q.z);
		float magnitude = vector.magnitude;
		if (magnitude < 1E-05f)
		{
			return Quaternion.identity;
		}
		return Quaternion.AngleAxis(Mathf.Clamp(2f * Mathf.Atan2(magnitude, q.w) * k, 0f - most, most) * 57.29578f, vector / magnitude);
	}

	public void HoldInRightHand(Clip like)
	{
		closed = new Quaternion[boneCount];
		rig.Sample(like, 0f, closed, out var _);
		List<int> list = new List<int>();
		for (int i = 0; i < boneCount; i++)
		{
			string text = rig.pack.bones[i];
			if ((bool)rig.bone[i] && rig.isArm[i] && text.StartsWith("right") && !text.EndsWith("Shoulder") && !text.EndsWith("Arm") && !text.EndsWith("Hand"))
			{
				list.Add(i);
			}
		}
		fist = list.ToArray();
	}

	public void Apply(float dt)
	{
		rig.ReadAnimator(animatorPose, out var hips);
		if (fist != null)
		{
			int[] array = fist;
			foreach (int num in array)
			{
				animatorPose[num] = closed[num];
			}
		}
		armWeight = Mathf.MoveTowards(armWeight, armTarget, armRate * dt);
		if (armWeight <= 0f && armTarget <= 0f)
		{
			armClip = null;
		}
		Quaternion[] array2 = animatorPose;
		if (playing)
		{
			rig.Sample(clip, time, clipPose, out var hips2);
			hips = rig.HipsToParentSpace(hips2);
			array2 = clipPose;
			clipPose[0] = rig.TurnHips(lean, clipPose[0]);
		}
		float num2 = armWeight * armWeight * (3f - 2f * armWeight);
		if (armClip != null)
		{
			rig.Sample(armClip, armTime, armPose, out var _);
			for (int j = 0; j < boneCount; j++)
			{
				if (rig.isLiftedArm[j])
				{
					array2[j] = Quaternion.Slerp(array2[j], armPose[j], num2);
				}
			}
		}
		bool flag = AddSwerves(array2, ref hips, num2, dt);
		if (blendRequested)
		{
			blendRequested = false;
			blendLeft = (hasShownPose ? blendTime : 0f);
			blendAge = 0f;
			if (blendLeft > 0f)
			{
				Array.Copy(shownPose, blendFrom, boneCount);
				Array.Copy(boneSpin, blendFromSpin, boneCount);
				blendFromHips = shownHips;
				blendFromHipsVelocity = hipsVelocity;
				for (int k = 0; k < 2; k++)
				{
					footFrom[k] = footPosition[k];
					footRotationFrom[k] = footRotation[k];
				}
			}
		}
		bool flag2 = blendLeft > 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (flag2)
		{
			blendLeft -= dt;
			blendAge += dt;
			num3 = Mathf.Clamp01(blendLeft / blendTime);
			num3 = num3 * num3 * (3f - 2f * num3);
			num4 = 0.09f * (1f - Mathf.Exp((0f - blendAge) / 0.09f));
		}
		float num5 = ((dt > 1E-05f) ? 1f : 0f);
		bool flag3 = settling & flag2;
		float num6 = (flag3 ? (blendAge / blendTime) : 0f);
		if (flag3 && settleDelay == null)
		{
			PrepareSettleOrder();
		}
		for (int l = 0; l < boneCount; l++)
		{
			if ((bool)rig.bone[l])
			{
				Quaternion quaternion = array2[l];
				if (flag3)
				{
					num3 = 1f - Ease((num6 - settleDelay[l]) / settleSpan[l]);
				}
				if (flag2 && num3 > 0f)
				{
					Quaternion b = LimitedTurn(blendFromSpin[l], num4 * 60f, 0.7f) * blendFrom[l];
					quaternion = Quaternion.Slerp(quaternion, b, num3);
				}
				if (num5 > 0f)
				{
					Quaternion b2 = LimitedTurn(quaternion * Quaternion.Inverse((pointed && l == rig.leftUpperArm) ? unpointed : shownPose[l]), 1f / (60f * dt), 0.4f);
					boneSpin[l] = (hasShownPose ? Quaternion.Slerp(boneSpin[l], b2, 0.6f) : Quaternion.identity);
				}
				shownPose[l] = quaternion;
			}
		}
		if (flag3)
		{
			num3 = 1f - Ease(num6 / 0.8f);
		}
		Vector3 vector = hips;
		if (flag2 && num3 > 0f)
		{
			vector = Vector3.Lerp(hips, blendFromHips + blendFromHipsVelocity * num4, num3);
		}
		if (num5 > 0f)
		{
			hipsVelocity = (hasShownPose ? Vector3.Lerp(hipsVelocity, (vector - shownHips) / dt, 0.6f) : Vector3.zero);
		}
		if (hipsVelocity.sqrMagnitude > 9f)
		{
			hipsVelocity = hipsVelocity.normalized * 3f;
		}
		shownHips = vector;
		if (flag3)
		{
			shownHips = vector + rig.OffsetToParentSpace(WeightShift());
		}
		if ((((playing | flag2) || armClip != null) | flag) || needsRestore)
		{
			rig.WritePose(shownPose, shownHips);
			pointed = armClip != null && pointWay != Vector3.zero;
			if (pointed)
			{
				unpointed = shownPose[rig.leftUpperArm];
				rig.PointLeftArm(pointWay, pointKick, num2, shownPose);
			}
		}
		else if (fist != null)
		{
			rig.WriteBones(shownPose, fist);
		}
		if (flag3)
		{
			MoveFeet(hips);
		}
		needsRestore = ((playing | flag2) || armClip != null) | flag;
		if (rig.CanStep)
		{
			for (int m = 0; m < 2; m++)
			{
				footPosition[m] = rig.FootPosition(shownPose, shownHips, m, out footRotation[m]);
			}
		}
		if (flag2 && blendLeft <= 0f)
		{
			blendLeft = 0f;
			settling = false;
		}
		hasShownPose = true;
	}
}
