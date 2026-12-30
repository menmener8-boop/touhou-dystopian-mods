// Blow.cs (Reimu): The data of one blow (damage and what it does).
using System;
using UnityEngine;

namespace ReimuHakurei;

public class Blow
{
	public string id;

	public Trick kind;

	public float damage = 1f;

	public float critical;

	public bool melee;

	public bool charged;

	public float points;

	public float stagger = 1f;

	public float energy = 1f;

	public float hitStop;

	public float hitStopSpeed = 0.1f;

	public float effectSize = 1f;

	public Func<object, float> shove;

	public bool outwards;

	public Vector3? epicentre;

	public Color color = Fx.Vermilion;

	public Vector3 cutDirection = Vector3.right;

	public bool quiet;

	public bool blunt;

	public bool silent;

	public bool unpaid;

	public Blow Copy()
	{
		return (Blow)MemberwiseClone();
	}
}
