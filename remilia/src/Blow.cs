// Blow.cs (Remilia): The data of one blow (damage and what it does).
using System;
using UnityEngine;

namespace RemiliaScarlet;

public class Blow
{
	public string id;

	public Trick kind;

	public float damage = 1f;

	public float critical;

	public bool melee;

	public float stagger = 1f;

	public float energy = 1f;

	public float hitStop;

	public float hitStopSpeed = 0.1f;

	public float effectSize = 1f;

	public Func<object, float> shove;

	public bool outwards;

	public Vector3? epicentre;

	public Color color = Fx.Blood;

	public Vector3 cutDirection = Vector3.right;

	public bool quiet;

	public bool blunt;

	public bool silent;

	public bool unpaid;

	public int paid;

	public float extra;

	public Func<object, float> more;

	public bool gungnir;

	public bool barrage;

	public bool ultimate;

	public bool Fed => paid > 0;

	public Blow Copy()
	{
		return (Blow)MemberwiseClone();
	}
}
