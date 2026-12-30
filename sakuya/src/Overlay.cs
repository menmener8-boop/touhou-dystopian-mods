// Overlay.cs (Sakuya): Plays our animations over the game's, and blends between them.
using System;
using UnityEngine;

namespace SakuyaIzayoi;

public class Overlay
{
	private readonly Rig rig;

	private readonly int boneCount;

	private readonly Quaternion[] animatorPose;

	private readonly Quaternion[] clipPose;

	private readonly Quaternion[] armPose;

	private readonly Quaternion[] shownPose;

	private readonly Quaternion[] boneSpin;

	private readonly Quaternion[] blendFrom;

	private readonly Quaternion[] sideOfTurn;

	private float cameDown;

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

	public float time;

	public float armTime;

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
		sideOfTurn = new Quaternion[boneCount];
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

	private Quaternion Between(int i, Quaternion now, Quaternion old, float share)
	{
		Quaternion quaternion = Quaternion.Inverse(now) * old;
		Quaternion quaternion2 = sideOfTurn[i];
		if (quaternion.x * quaternion2.x + quaternion.y * quaternion2.y + quaternion.z * quaternion2.z + quaternion.w * quaternion2.w < 0f)
		{
			quaternion = new Quaternion(0f - quaternion.x, 0f - quaternion.y, 0f - quaternion.z, 0f - quaternion.w);
		}
		sideOfTurn[i] = quaternion;
		Vector3 vector = new Vector3(quaternion.x, quaternion.y, quaternion.z);
		float magnitude = vector.magnitude;
		if (!(magnitude < 1E-05f))
		{
			return now * Quaternion.AngleAxis(2f * Mathf.Atan2(magnitude, quaternion.w) * share * 57.29578f, vector / magnitude);
		}
		return now;
	}

	public void ComeDownFrom(float metres)
	{
		cameDown = metres;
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

	public void Apply(float dt)
	{
		rig.ReadAnimator(animatorPose, out var hips);
		armWeight = Mathf.MoveTowards(armWeight, armTarget, armRate * dt);
		if (armWeight <= 0f && armTarget <= 0f)
		{
			armClip = null;
		}
		if (armClip != null)
		{
			rig.Sample(armClip, armTime, armPose, out var _);
			float t = armWeight * armWeight * (3f - 2f * armWeight);
			for (int i = 0; i < boneCount; i++)
			{
				if (rig.isArm[i])
				{
					animatorPose[i] = Quaternion.Slerp(animatorPose[i], armPose[i], t);
				}
			}
		}
		Quaternion[] array = animatorPose;
		if (playing)
		{
			rig.Sample(clip, time, clipPose, out var hips3);
			hips = rig.HipsToParentSpace(hips3);
			array = clipPose;
		}
		if (blendRequested)
		{
			blendRequested = false;
			float num = cameDown;
			cameDown = 0f;
			blendLeft = (hasShownPose ? blendTime : 0f);
			blendAge = 0f;
			if (blendLeft > 0f)
			{
				Array.Copy(shownPose, blendFrom, boneCount);
				Array.Copy(boneSpin, blendFromSpin, boneCount);
				blendFromHips = shownHips + rig.OffsetToParentSpace(Vector3.up * num);
				for (int j = 0; j < boneCount; j++)
				{
					sideOfTurn[j] = Quaternion.identity;
				}
				blendFromHipsVelocity = hipsVelocity;
				for (int k = 0; k < 2; k++)
				{
					footFrom[k] = footPosition[k];
					footRotationFrom[k] = footRotation[k];
				}
			}
		}
		bool flag = blendLeft > 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (flag)
		{
			blendLeft -= dt;
			blendAge += dt;
			num2 = Mathf.Clamp01(blendLeft / blendTime);
			num2 = num2 * num2 * (3f - 2f * num2);
			num3 = 0.09f * (1f - Mathf.Exp((0f - blendAge) / 0.09f));
		}
		float num4 = ((dt > 1E-05f) ? 1f : 0f);
		bool flag2 = settling & flag;
		float num5 = (flag2 ? (blendAge / blendTime) : 0f);
		if (flag2 && settleDelay == null)
		{
			PrepareSettleOrder();
		}
		for (int l = 0; l < boneCount; l++)
		{
			if ((bool)rig.bone[l])
			{
				Quaternion quaternion = array[l];
				if (flag2)
				{
					num2 = 1f - Ease((num5 - settleDelay[l]) / settleSpan[l]);
				}
				if (flag && num2 > 0f)
				{
					Quaternion old = LimitedTurn(blendFromSpin[l], num3 * 60f, 0.7f) * blendFrom[l];
					quaternion = Between(l, quaternion, old, num2);
				}
				if (num4 > 0f)
				{
					Quaternion b = LimitedTurn(quaternion * Quaternion.Inverse(shownPose[l]), 1f / (60f * dt), 0.4f);
					boneSpin[l] = (hasShownPose ? Quaternion.Slerp(boneSpin[l], b, 0.6f) : Quaternion.identity);
				}
				shownPose[l] = quaternion;
			}
		}
		if (flag2)
		{
			num2 = 1f - Ease(num5 / 0.8f);
		}
		Vector3 vector = hips;
		if (flag && num2 > 0f)
		{
			vector = Vector3.Lerp(hips, blendFromHips + blendFromHipsVelocity * num3, num2);
		}
		if (num4 > 0f)
		{
			hipsVelocity = (hasShownPose ? Vector3.Lerp(hipsVelocity, (vector - shownHips) / dt, 0.6f) : Vector3.zero);
		}
		if (hipsVelocity.sqrMagnitude > 9f)
		{
			hipsVelocity = hipsVelocity.normalized * 3f;
		}
		shownHips = vector;
		if (flag2)
		{
			shownHips = vector + rig.OffsetToParentSpace(WeightShift());
		}
		if ((playing | flag) || armClip != null || needsRestore)
		{
			rig.WritePose(shownPose, shownHips);
		}
		if (flag2)
		{
			MoveFeet(hips);
		}
		needsRestore = (playing | flag) || armClip != null;
		if (rig.CanStep)
		{
			for (int m = 0; m < 2; m++)
			{
				footPosition[m] = rig.FootPosition(shownPose, shownHips, m, out footRotation[m]);
			}
		}
		if (flag && blendLeft <= 0f)
		{
			blendLeft = 0f;
			settling = false;
		}
		hasShownPose = true;
	}
}
