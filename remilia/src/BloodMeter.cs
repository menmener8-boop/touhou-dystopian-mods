// BloodMeter.cs (Remilia): Blood rules: gaining, spending, losing on a hit and the damage bonus.
using UnityEngine;

namespace RemiliaScarlet;

public class BloodMeter
{
	public const int Fragments = 5;

	public const float FullBonus = 0.25f;

	public const float SpentBonus = 0.6f;

	private const float PerDamage = 0.2f;

	private const float MostPerSecond = 1.7f;

	private const float LostToAHit = 1f;

	private const float SparedFor = 0.5f;

	private const float FeedsPerDamage = 0.005f;

	public const float MostFedPerSecond = 0.04f;

	public const float KeepsFor = 5f;

	public const float DriesBy = 1f;

	public const float DriesFaster = 1f;

	private float value;

	private float sinceFresh;

	private float mayGain = 1.7f;

	private float mayFeed = 0.04f;

	private float spared;

	public float Value => value;

	public float Share => value / 5f;

	public int Whole => Mathf.FloorToInt(value + 0.0001f);

	public bool IsFull => value >= 4.9999f;

	public float DamageRate(int spent)
	{
		return (1f + 0.25f * Share) * (1f + 0.6f * (float)spent);
	}

	public void Tick(float dt, bool waits = false, float longer = 0f)
	{
		if (!waits)
		{
			float num = Mathf.Max(0f, sinceFresh - 5f - longer);
			sinceFresh += dt;
			float num2 = Mathf.Max(0f, sinceFresh - 5f - longer);
			value = Mathf.Max(0f, value - 1f * (num2 - num) - 0.5f * (num2 * num2 - num * num));
		}
		mayGain = Mathf.Min(1.7f, mayGain + 1.7f * dt);
		mayFeed = Mathf.Min(0.04f, mayFeed + 0.04f * dt);
		spared = Mathf.Max(0f, spared - dt);
	}

	public bool Gain(float damage, float faster = 0f)
	{
		bool isFull = IsFull;
		float num = Mathf.Min(Mathf.Max(0f, damage) * 0.2f, mayGain);
		mayGain -= num;
		Add(num * (1f + faster));
		if (damage > 0f)
		{
			sinceFresh = 0f;
		}
		if (IsFull)
		{
			return !isFull;
		}
		return false;
	}

	public void Add(float fragments)
	{
		value = Mathf.Clamp(value + fragments, 0f, 5f);
		if (fragments > 0f)
		{
			sinceFresh = 0f;
		}
	}

	public bool LoseToAHit(float spares = 0f)
	{
		if (spared > 0f || value <= 0f)
		{
			return false;
		}
		spared = 0.5f;
		Add(-1f * (1f - spares));
		return true;
	}

	public bool Spend()
	{
		if (Whole < 1)
		{
			return false;
		}
		Add(-1f);
		return true;
	}

	public int SpendUpTo(int most)
	{
		int num = Mathf.Min(most, Whole);
		Add(-num);
		return num;
	}

	public int SpendAll()
	{
		int whole = Whole;
		value = 0f;
		return whole;
	}

	public float Feed(float damage)
	{
		float num = Mathf.Min(0.005f * Mathf.Max(0f, damage) * Share, mayFeed);
		mayFeed -= num;
		return num;
	}
}
