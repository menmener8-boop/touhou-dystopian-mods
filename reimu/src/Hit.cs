// Hit.cs (Reimu): One hit inside a move: time, reach, damage and sound.
using System;
using UnityEngine;

namespace ReimuHakurei;

public class Hit
{
	public float time;

	public With with;

	public float extraLength;

	public float power;

	public Vector3 offset;

	public float radius;

	public Blow blow;

	public string sound;

	public float shake;

	public Action<object> struck;

	public Hit(float time, With with, float damage, float radius, float forward, Trick kind, float extraLength = 0.5f, float power = 1f)
	{
		this.time = time;
		this.with = with;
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
			effectSize = power,
			blunt = (with != With.Gohei),
			melee = true
		};
	}

	public Hit Push(float metres, bool outwards = false)
	{
		blow.shove = (object _) => metres;
		blow.outwards = outwards;
		return this;
	}
}
