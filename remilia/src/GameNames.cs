// GameNames.cs (Remilia): Names of the game's objects that are looked up as text (check after updates).
namespace RemiliaScarlet;

public static class GameNames
{
	public const string SafeCharacter = "Youmu";

	public const string BaseWeapon = "GreatSword";

	public const string BaseServant = "Flan";

	public const string Herself = "Remilia";

	public const string BossScene = "Remilia_Boss_BF";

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
