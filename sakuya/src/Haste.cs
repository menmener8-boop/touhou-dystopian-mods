// Haste.cs (Sakuya): Speed multipliers.
namespace SakuyaIzayoi;

public struct Haste
{
	public float steps;

	public float attacks;

	public float charging;

	public float barrage;

	public static readonly Haste None = new Haste
	{
		steps = 1f,
		attacks = 1f,
		charging = 1f,
		barrage = 1f
	};
}
