// Move.cs (Sakuya): One move: its animation, hits and cues.
using System.Collections.Generic;
using UnityEngine;

namespace SakuyaIzayoi;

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

	public float goesOnFrom;

	public float reach;

	public float reachedAt;

	public bool keepsSpeed;

	public bool armed = true;

	public bool airborne;

	public bool startsInstantly;

	public float endWithoutParry;

	public Trick kind;

	public List<Hit> hits = new List<Hit>();

	public List<Cue> cues = new List<Cue>();

	public string[] tags = new string[0];

	public int holds = 3;

	public string next;

	public string parriesWith;

	public float parriesFrom;

	public Color color = Fx.Ice;

	public float Length => to - from;

	public float Decided
	{
		get
		{
			float num = from;
			foreach (Hit hit in hits)
			{
				num = Mathf.Max(num, hit.time);
			}
			if (hits.Count == 0)
			{
				foreach (Cue cue in cues)
				{
					num = Mathf.Max(num, cue.time);
				}
			}
			return num;
		}
	}
}
