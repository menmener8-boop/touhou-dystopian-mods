// Blow.cs (Sakuya): The data of one blow (damage and what it does).
using UnityEngine;

namespace SakuyaIzayoi;

public class Blow
{
	public string id;

	public Trick kind;

	public float damage = 1f;

	public float multiplier = 1f;

	public float stagger = 1f;

	public float energy = 1f;

	public float hitStop;

	public float hitStopSpeed = 0.1f;

	public float effectSize = 1f;

	public float push;

	public Color color = Fx.Ice;

	public Vector3 cutDirection = Vector3.right;

	public bool quiet;

	public bool bleed;

	public bool blunt;

	public bool unpaid;

	public Blow Copy()
	{
		return (Blow)MemberwiseClone();
	}
}
