// Cue.cs (Remilia): Something that runs at a set moment of a move.
using System;

namespace RemiliaScarlet;

public class Cue
{
	public float time;

	public Action run;

	public bool always;

	public Cue(float time, Action run)
	{
		this.time = time;
		this.run = run;
	}
}
