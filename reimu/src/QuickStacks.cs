// QuickStacks.cs (Reimu): Stacking barrage speed from evasions.
namespace ReimuHakurei;

[Extra("faster barrage from evasions")]
public class QuickStacks : Stacks
{
	public const string Effect = "ServantAttackSpeed";

	private const float Seconds = 60f;

	public QuickStacks()
		: base("ReimuQuickeningEvasion", "ServantAttackSpeed", 60f, 10)
	{
	}
}
