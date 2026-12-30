// Hit.cs (Sakuya): One hit inside a move: time, reach, damage and sound.
using System;
using UnityEngine;

namespace SakuyaIzayoi;

public class Hit
{
	public float time;

	public int hands;

	public string drawnAs;

	public float extraLength;

	public float power;

	public Vector3 offset;

	public float radius;

	public Blow blow;

	public string sound;

	public float shake;

	public bool leavesKnife;

	public Hit(float time, int hands, string drawnAs, float damage, float radius, float forward, Trick kind, float extraLength = 0.8f, float power = 1f)
	{
		this.time = time;
		this.hands = hands;
		this.drawnAs = drawnAs;
		this.extraLength = extraLength;
		this.power = power;
		this.radius = radius;
		offset = new Vector3(0f, 1.1f, forward);
		blow = new Blow
		{
			kind = kind,
			damage = damage,
			hitStop = 0.05f * power,
			hitStopSpeed = 0.05f,
			effectSize = power
		};
	}

	public Hit Push(float metres)
	{
		blow.push = metres;
		return this;
	}

	public Hit With(Action<Hit> change)
	{
		change(this);
		return this;
	}
}
