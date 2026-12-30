// Shot.cs (Reimu): The data of one flying shot.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

public class Shot
{
	public Vector3 position;

	public Vector3 direction;

	public float speed;

	public float age;

	public float launchAt;

	public float flown;

	public float reach = 34f;

	public Blow blow;

	public object target;

	public float homing;

	public Color color = Fx.Vermilion;

	public bool needle;

	public bool doubled;

	public Action<Shot, object, Vector3> onHit;

	public bool pattern;

	public float curve;

	public float? level;

	internal Vector3 lookedFrom;

	public HashSet<object> past;

	internal Paper paper;

	internal float turn;

	internal float fade = -1f;
}
