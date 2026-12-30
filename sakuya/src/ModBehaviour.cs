// ModBehaviour.cs (Sakuya): START HERE: where the game loads the mod.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TD.Modding;
using UnityEngine;

namespace SakuyaIzayoi;

public class ModBehaviour : TD.Modding.ModBehaviour
{
	public const string Tag = "[SakuyaIzayoi] ";

	private static readonly HashSet<string> logged = new HashSet<string>();

	private MonoBehaviour character;

	public static Action<string> Writer = (string text) =>
	{
		Debug.Log(text);
	};

	public static void Log(string text)
	{
		Writer("[SakuyaIzayoi] " + text);
	}

	public static void LogOnce(string what, Exception e)
	{
		if (logged.Add(what + e.Message))
		{
			Log(what + " failed: " + e);
		}
	}

	protected override void OnAfterSetup()
	{
		try
		{
			if (Checkup.Run(mod.contentPath).CanPlay)
			{
				Wake();
			}
			else
			{
				RestingNotice.Show(gameObject, "Sakuya Izayoi is resting", "The game was updated and changed something she cannot do without.\nYour save is not affected. Details: mods/SakuyaIzayoi/checkup.txt");
			}
		}
		catch (Exception e)
		{
			LogOnce("start", e);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Wake()
	{
		((SakuyaCharacter)(character = gameObject.AddComponent<SakuyaCharacter>())).Begin(mod.contentPath);
	}

	protected override void OnBeforeDeactivate()
	{
		if (character != null)
		{
			PutToSleep();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PutToSleep()
	{
		((SakuyaCharacter)character).End();
		UnityEngine.Object.Destroy(character);
		character = null;
	}
}
