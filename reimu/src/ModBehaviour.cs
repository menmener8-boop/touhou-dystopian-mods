// ModBehaviour.cs (Reimu): START HERE: where the game loads the mod.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TD.Modding;
using UnityEngine;

namespace ReimuHakurei;

public class ModBehaviour : TD.Modding.ModBehaviour
{
	public const string Tag = "[ReimuHakurei] ";

	private static readonly HashSet<string> logged = new HashSet<string>();

	private MonoBehaviour character;

	public static Action<string> Writer = (string text) =>
	{
		Debug.Log(text);
	};

	public static void Log(string text)
	{
		Writer("[ReimuHakurei] " + text);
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
				RestingNotice.Show(gameObject, "Reimu Hakurei is resting", "The game was updated and changed something she cannot do without.\nYour save is not affected. Details: mods/ReimuHakurei/checkup.txt");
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
		((ReimuCharacter)(character = gameObject.AddComponent<ReimuCharacter>())).Begin(mod.contentPath);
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
		((ReimuCharacter)character).End();
		UnityEngine.Object.Destroy(character);
		character = null;
	}
}
