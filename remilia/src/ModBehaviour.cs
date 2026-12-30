// ModBehaviour.cs (Remilia): START HERE: where the game loads the mod.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TD.Modding;
using UnityEngine;

namespace RemiliaScarlet;

public class ModBehaviour : TD.Modding.ModBehaviour
{
	public const string Tag = "[RemiliaScarlet] ";

	private static readonly HashSet<string> logged = new HashSet<string>();

	private MonoBehaviour character;

	public static Action<string> Writer = (string text) =>
	{
		Debug.Log(text);
	};

	public static void Log(string text)
	{
		Writer("[RemiliaScarlet] " + text);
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
				RestingNotice.Show(gameObject, "Remilia Scarlet is resting", "The game was updated and changed something she cannot do without.\nYour save is not affected. Details: mods/RemiliaScarlet/checkup.txt");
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
		((RemiliaCharacter)(character = gameObject.AddComponent<RemiliaCharacter>())).Begin(mod.contentPath);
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
		((RemiliaCharacter)character).End();
		UnityEngine.Object.Destroy(character);
		character = null;
	}
}
