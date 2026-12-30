// Move.cs (Reimu): One move: its animation, hits and cues.
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

public class Move
{
	public string title;

	public string clip;

	public float from;

	public float to;

	public string gameAnimation;

	public float gameAnimationLength;

	public float activeUntil;

	public float cancelFrom;

	public float reach;

	public float reachedAt;

	public bool armed = true;

	public bool airborne;

	public bool floats;

	public float rest = 1.15f;

	public float joins;

	public float holdFrom;

	public float holdTo;

	public Trick kind;

	public List<Hit> hits = new List<Hit>();

	public List<Cue> cues = new List<Cue>();

	public string[] tags = new string[0];

	public Color color = Fx.Vermilion;

	public float Length => to - from;
}
