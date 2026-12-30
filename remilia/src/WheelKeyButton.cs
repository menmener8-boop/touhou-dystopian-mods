// WheelKeyButton.cs (Remilia): The button that changes that key in the settings.
using System;
using System.Collections;
using Michsky.UI.Beam;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace RemiliaScarlet;

[Extra("key of the Blood Wheel in the settings")]
internal class WheelKeyButton : MonoBehaviour
{
	private WheelKey key;

	private int which;

	private ButtonManager button;

	private HotkeyEvent[] asleep;

	private IDisposable listens;

	public void Set(WheelKey key, int which)
	{
		this.key = key;
		this.which = which;
		button = GetComponent<ButtonManager>();
		button.onClick = new UnityEvent();
		button.onClick.AddListener(Ask);
		button.buttonText = key.Named(which);
	}

	private void OnEnable()
	{
		Show();
	}

	private void OnDisable()
	{
		Wake();
	}

	private void Show()
	{
		if ((bool)button && key != null)
		{
			button.SetText(key.Named(which));
		}
	}

	private void Ask()
	{
		if (listens == null && asleep == null && isActiveAndEnabled)
		{
			StartCoroutine(Listen());
		}
	}

	private IEnumerator Listen()
	{
		asleep = UnityEngine.Object.FindObjectsOfType<HotkeyEvent>();
		HotkeyEvent[] array = asleep;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		button.SetText((which == 0) ? "Press a key" : "Press a button");
		button.Interactable(value: false);
		yield return new WaitForSecondsRealtime(0.15f);
		InputControl pressed = null;
		listens = InputSystem.onAnyButtonPress.CallOnce((InputControl control) =>
		{
			pressed = control;
		});
		while (pressed == null)
		{
			yield return null;
		}
		listens = null;
		string layout = pressed.device.layout;
		if ((layout == "Keyboard" || layout == "Mouse") == (which == 0) && pressed.name != "escape")
		{
			key.Change(which, myKeyBinding.ConvertToStandardFormat(pressed));
		}
		Show();
		yield return new WaitForSecondsRealtime(0.2f);
		Wake();
	}

	private void Wake()
	{
		listens?.Dispose();
		listens = null;
		if (asleep == null)
		{
			return;
		}
		HotkeyEvent[] array = asleep;
		foreach (HotkeyEvent hotkeyEvent in array)
		{
			if ((bool)hotkeyEvent)
			{
				hotkeyEvent.enabled = true;
			}
		}
		asleep = null;
		if ((bool)button)
		{
			button.Interactable(value: true);
		}
	}
}
