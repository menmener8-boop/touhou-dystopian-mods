// SwitchKey.cs (Sakuya): The key setting for switching stop / slow.
using System.Linq;
using Michsky.UI.Beam;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SakuyaIzayoi;

[Extra("key of that switch in the settings")]
public class SwitchKey
{
	private const string Saved = "SakuyaIzayoi_ClockSwitch_";

	private static readonly string[] usual = new string[2] { "<Keyboard>/1", "<Gamepad>/dpad/left" };

	public readonly InputAction Action = new InputAction("Clock switch", InputActionType.Button);

	private GameObject line;

	private float nextLook;

	public SwitchKey()
	{
		for (int i = 0; i < usual.Length; i++)
		{
			Action.AddBinding(usual[i]);
			string text = PlayerPrefs.GetString("SakuyaIzayoi_ClockSwitch_" + i, "");
			if (text != "")
			{
				Action.ApplyBindingOverride(i, text);
			}
		}
		Action.Enable();
	}

	public void Update()
	{
		if ((bool)line || Time.unscaledTime < nextLook)
		{
			return;
		}
		nextLook = Time.unscaledTime + 3f;
		if ((bool)GlobalVar.mainSceneUICtrl && (bool)GlobalVar.myInputMgr)
		{
			myKeyBinding myKeyBinding2 = Resources.FindObjectsOfTypeAll<myKeyBinding>().FirstOrDefault((myKeyBinding k) => k.keyBindingType == KeyBindingType.lockOn && !k.isGamePad && k.gameObject.scene.IsValid());
			if ((bool)myKeyBinding2)
			{
				AddLine(myKeyBinding2.transform.parent);
			}
		}
	}

	private void AddLine(Transform like)
	{
		GameObject gameObject = new GameObject("dark");
		gameObject.SetActive(value: false);
		line = Object.Instantiate(like.gameObject, gameObject.transform);
		line.name = "KeyBinding (Clock switch)";
		myKeyBinding[] componentsInChildren = line.GetComponentsInChildren<myKeyBinding>(includeInactive: true);
		foreach (myKeyBinding obj in componentsInChildren)
		{
			GameObject gameObject2 = obj.gameObject;
			int isGamePad = (obj.isGamePad ? 1 : 0);
			Object.DestroyImmediate(obj);
			gameObject2.AddComponent<SwitchKeyButton>().Set(this, isGamePad);
		}
		LocalizedObject[] componentsInChildren2 = line.GetComponentsInChildren<LocalizedObject>(includeInactive: true);
		foreach (LocalizedObject localizedObject in componentsInChildren2)
		{
			if (!localizedObject.GetComponentInParent<ButtonManager>(includeInactive: true))
			{
				TextMeshProUGUI component = localizedObject.GetComponent<TextMeshProUGUI>();
				Object.DestroyImmediate(localizedObject);
				if ((bool)component)
				{
					component.text = "Stop or slow time (Sakuya)";
				}
			}
		}
		line.transform.SetParent(like.parent, worldPositionStays: false);
		line.transform.SetAsLastSibling();
		Object.Destroy(gameObject);
		ModBehaviour.Log("the key of the clock switch is in the settings: " + Named(0) + ", " + Named(1));
	}

	public string Named(int which)
	{
		return Action.GetBindingDisplayString(which);
	}

	public void Change(int which, string path)
	{
		Action.ApplyBindingOverride(which, path);
		PlayerPrefs.SetString("SakuyaIzayoi_ClockSwitch_" + which, path);
		PlayerPrefs.Save();
	}

	public void Remove()
	{
		Action.Disable();
		if ((bool)line)
		{
			Object.Destroy(line);
		}
		line = null;
	}
}
