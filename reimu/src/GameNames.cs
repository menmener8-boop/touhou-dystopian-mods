// GameNames.cs (Reimu): Names of the game's objects that are looked up as text (check after updates).
namespace ReimuHakurei;

public static class GameNames
{
	public const string SafeCharacter = "Youmu";

	public const string BaseWeapon = "GhostKatana";

	public const string BaseServant = "Whispa";

	public const string Herself = "Reimu";

	public const string ChargingAnimation = "UnarmedHolding";

	public const string EnemyLayer = "Enemy";

	public const string ThingsLayer = "Interaction";

	public static readonly string[] WallLayers = new string[2] { "Default", "Standable" };

	public static readonly string[] Locomotion = new string[2] { "Free Movement", "Strafing Movement" };

	public static readonly string[] MovementEndings = new string[11]
	{
		"RunStop", "WalkStop", "SprintStop", "GroundDash", "DashBackSwing", "AirDash", "LandLow", "LandHigh", "FlyingHardLand", "LandingRoll",
		"Roll"
	};

	public const string RemiliaSecondPhase = "RemiliaMech2";

	public const string YuyukoSecondPhase = "YuyukoMech2";

	public const string SuwakoSecondPhase = "SuwakoDPSCheck";
}
