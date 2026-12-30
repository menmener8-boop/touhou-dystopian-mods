// Pace.cs (Remilia): Decides her animation speed, allowing for hit stop.
namespace RemiliaScarlet;

public class Pace
{
	public const float LongestFreeze = 0.3f;

	private float given = 1f;

	private float strangeSince = -1f;

	public bool Frozen { get; private set; }

	public float Next(float now, float wanted, float time)
	{
		bool flag = now != given && now != wanted && now != 1f;
		if (!flag)
		{
			strangeSince = -1f;
		}
		else if (strangeSince < 0f)
		{
			strangeSince = time;
		}
		Frozen = flag && time - strangeSince < 0.3f;
		if (!Frozen)
		{
			return given = wanted;
		}
		return now;
	}
}
