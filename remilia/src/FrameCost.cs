// FrameCost.cs (Remilia): Measures how long the mod takes per frame.
using System.Diagnostics;

namespace RemiliaScarlet;

internal class FrameCost
{
	private const float Every = 60f;

	private static readonly double Milliseconds = 1000.0 / (double)Stopwatch.Frequency;

	public static readonly Stopwatch InTheGame = new Stopwatch();

	private readonly Stopwatch clock = new Stopwatch();

	private double all;

	private double worst;

	private string during;

	private int frames;

	private float seconds;

	public void Begin()
	{
		clock.Start();
	}

	public void Pause()
	{
		clock.Stop();
	}

	public void EndFrame(float dt, string move, float time)
	{
		clock.Stop();
		double num = (double)clock.ElapsedTicks * Milliseconds;
		double num2 = (double)InTheGame.ElapsedTicks * Milliseconds;
		clock.Reset();
		InTheGame.Reset();
		all += num;
		if (num > worst)
		{
			worst = num;
			during = ((num > 20.0) ? (" (" + (move ?? "no move") + " " + time.ToString("F2") + ", " + num2.ToString("F0") + " of it the game's answer to a blow)") : "");
		}
		frames++;
		seconds += dt;
		if (!(seconds < 60f))
		{
			ModBehaviour.Log("takes " + (all / (double)frames).ToString("F2") + " ms of a frame that lasts " + (seconds * 1000f / (float)frames).ToString("F1") + ", at worst " + worst.ToString("F1") + during);
			all = (worst = 0.0);
			frames = 0;
			seconds = 0f;
		}
	}
}
