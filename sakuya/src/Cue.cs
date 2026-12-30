// Cue.cs (Sakuya): Something that runs at a set moment of a move.
using System;

namespace SakuyaIzayoi;

public class Cue
{
	public float time;

	public Action<Director> run;

	public Cue(float time, Action<Director> run)
	{
		this.time = time;
		this.run = run;
	}
}
