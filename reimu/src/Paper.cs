// Paper.cs (Reimu): The data of one paper amulet.
using UnityEngine;

namespace ReimuHakurei;

public class Paper
{
	public Vector3 position;

	public Vector3 along = Vector3.up;

	public Vector3 face = Vector3.forward;

	public float size = 0.17f;

	public float bend;

	public float alpha = 1f;

	public float heat;

	public Color halo = Fx.Vermilion;

	public float haloStrength = 1.4f;

	public int word;

	public bool free;
}
