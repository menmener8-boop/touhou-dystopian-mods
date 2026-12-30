// KeptShots.cs (Sakuya): Keeps track of spawners of shots for slowed time.
using System.Collections.Generic;

namespace SakuyaIzayoi;

[Extra("slowed time")]
internal static class KeptShots
{
	public static readonly HashSet<SpawnObjMgr> All = new HashSet<SpawnObjMgr>();
}
