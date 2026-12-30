// GameNames.cs (Sakuya): Names of the game's objects that are looked up as text (check after updates).
namespace SakuyaIzayoi;

public static class GameNames
{
	public const string SafeCharacter = "Youmu";

	public const string BaseWeapon = "GhostKatana";

	public const string BaseServant = "Whispa";

	public const string ChargeLevelEffect = "MaxHoldingLevelPlus";

	public const string BossScene = "Sakuya_Boss_BF";

	public const string BossTitle = "Sakuya";

	public const string ChargingAnimation = "UnarmedHolding";

	public const string BladeHitSound = "SowrdHit";

	public const string Theme = "LunaDial";

	public const string GreyTexture = "Grayscale";

	public const int EnemyLayerNumber = 9;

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
