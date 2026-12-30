// CritStacks.cs (Reimu): Stacking critical rate from close combat.
namespace ReimuHakurei;

[Extra("critical rate from close combat")]
public class CritStacks : Stacks
{
	public const int Seconds = 10;

	public const int Most = 10;

	public CritStacks()
		: base("ReimuCriticalIntuition", "CritRate", 10f, 10)
	{
	}
}
