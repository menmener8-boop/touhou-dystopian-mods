// Knife.cs (Sakuya): The data of one knife.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SakuyaIzayoi;

public class Knife
{
	public GameObject body;

	public Transform transform;

	public Vector3 position;

	public Vector3 direction;

	public Vector3 start;

	public Vector3 goal;

	public float age;

	public float launchAt;

	public float speed;

	public float flown;

	public float fadeAge = -1f;

	public float size = 1f;

	public float trail;

	public object homingTarget;

	public Color color;

	public Blow blow;

	public bool flying;

	public bool held;

	public bool launched;

	public bool silent;

	public bool ricochet;

	public bool pierces;

	public HashSet<object> past;

	public Transform bone;

	public Vector3 placeOnBone;

	public Vector3 directionOnBone;

	public float depth;

	public float wrench;

	public float wrenchedAt = -9f;

	public Action<Knife, object> onHit;

	public float reach;

	public float coast;

	public float thaw;

	public bool tumbling;
}
