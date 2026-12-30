// Move.cs (Remilia): One move: its animation, hits and cues.
using System.Collections.Generic;
using UnityEngine;

namespace RemiliaScarlet;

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

	public bool airborne;

	public bool through;

	public float rest = 1.15f;

	public float joins;

	public float holdFrom;

	public float holdTo;

	public List<Pause> pauses = new List<Pause>();

	public Trick kind;

	public List<Hit> hits = new List<Hit>();

	public List<Cue> cues = new List<Cue>();

	public float safeFrom;

	public float safeTo;

	public string[] tags = new string[0];

	public Color color = Fx.Blood;

	public float Length => to - from;
}
