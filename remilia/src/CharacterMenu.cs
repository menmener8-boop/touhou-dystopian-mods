// CharacterMenu.cs (Remilia): The F6 menu: opening, input and choosing.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RemiliaScarlet;

[Extra("character menu")]
internal class CharacterMenu
{
	private static class MenuInput
	{
		private const float PauseMenuWaits = 0.3f;

		private static float pauseMenuBackAt = -1f;

		private static readonly Func<bool, bool> askTaken = AskTaken;

		public static bool IsTaken => Guard.Ask("keys for the character menu", askTaken, about: true, otherwise: false);

		[Extra("keys for the character menu")]
		private static bool AskTaken(bool _)
		{
			return !GlobalVar.isInputActive;
		}

		public static void Take()
		{
			pauseMenuBackAt = -1f;
			Guard.Run("keys for the character menu", Hold, with: true);
		}

		public static void GiveBack()
		{
			Guard.Run("keys for the character menu", Hold, with: false);
			pauseMenuBackAt = Time.unscaledTime + 0.3f;
		}

		public static void Update()
		{
			if (pauseMenuBackAt >= 0f && Time.unscaledTime >= pauseMenuBackAt)
			{
				pauseMenuBackAt = -1f;
				Guard.Run("keys for the character menu", WakePauseMenu);
			}
		}

		[Extra("keys for the character menu")]
		private static void Hold(bool on)
		{
			if (on)
			{
				GlobalVar.mainSceneUICtrl.pauseMenuManager.hotkey.Disable();
			}
			GlobalVar.mainSceneUICtrl.LockInput(on);
		}

		[Extra("keys for the character menu")]
		private static void WakePauseMenu()
		{
			GlobalVar.mainSceneUICtrl.pauseMenuManager.hotkey.Enable();
		}
	}

	private readonly CharacterBook.Page hers;

	private readonly Func<bool> mayChange;

	private readonly Action<string, string> notify;

	private CharacterMenuView view;

	private List<CharacterBook.Page> pages;

	private Vector2 lastPointer;

	public CharacterMenu(CharacterBook.Page hers, Func<bool> mayChange, Action<string, string> notify)
	{
		this.hers = hers;
		this.mayChange = mayChange;
		this.notify = notify;
	}

	public void Update()
	{
		MenuInput.Update();
		Keyboard current = Keyboard.current;
		bool flag = current?.f6Key.wasPressedThisFrame ?? false;
		if (view == null)
		{
			if (flag && CharacterBook.Shows(hers))
			{
				Open();
			}
			return;
		}
		view.Update(Time.unscaledDeltaTime);
		if (flag || !mayChange() || !CharacterBook.Shows(hers))
		{
			Close();
		}
		else
		{
			Listen(current, Gamepad.current, Mouse.current);
		}
	}

	private void Open()
	{
		pages = CharacterBook.All();
		if (pages.Exists((CharacterBook.Page p) => p.IsBusy) || MenuInput.IsTaken)
		{
			return;
		}
		if (!mayChange())
		{
			notify("Not here", "Characters can only be changed in the lobby");
			return;
		}
		int num = pages.FindIndex((CharacterBook.Page p) => p.IsPlayed);
		view = new CharacterMenuView(pages, num);
		view.Select(Mathf.Max(0, num));
		lastPointer = Pointer(Mouse.current);
		MenuInput.Take();
	}

	public void Close()
	{
		if (view != null)
		{
			view.Destroy();
			view = null;
			MenuInput.GiveBack();
		}
	}

	private void Listen(Keyboard keys, Gamepad pad, Mouse mouse)
	{
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		if (keys != null)
		{
			num += ((keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) ? 1 : 0) - ((keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame) ? 1 : 0);
			flag |= keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame;
			flag2 |= keys.escapeKey.wasPressedThisFrame;
			for (int i = 0; i < pages.Count && i < 9; i++)
			{
				if (keys[(Key)(41 + i)].wasPressedThisFrame || keys[(Key)(85 + i)].wasPressedThisFrame)
				{
					Choose(i);
					return;
				}
			}
		}
		if (pad != null)
		{
			num += ((pad.dpad.down.wasPressedThisFrame || pad.leftStick.down.wasPressedThisFrame) ? 1 : 0) - ((pad.dpad.up.wasPressedThisFrame || pad.leftStick.up.wasPressedThisFrame) ? 1 : 0);
			flag |= pad.buttonSouth.wasPressedThisFrame;
			flag2 |= pad.buttonEast.wasPressedThisFrame;
		}
		if (num != 0)
		{
			view.Select((view.Selected + num + view.Count) % view.Count);
		}
		if (mouse != null)
		{
			Vector2 vector = Pointer(mouse);
			int num2 = view.RowAt(vector);
			if (num2 >= 0 && (vector != lastPointer || mouse.leftButton.wasPressedThisFrame))
			{
				view.Select(num2);
			}
			lastPointer = vector;
			if (mouse.leftButton.wasPressedThisFrame)
			{
				flag |= num2 >= 0;
				flag2 |= !view.Covers(vector);
			}
		}
		if (flag2)
		{
			Close();
		}
		else if (flag)
		{
			Choose(view.Selected);
		}
	}

	private static Vector2 Pointer(Mouse mouse)
	{
		return mouse?.position.ReadValue() ?? Vector2.zero;
	}

	private void Choose(int row)
	{
		CharacterBook.Page page = pages.Find((CharacterBook.Page p) => p.IsPlayed);
		CharacterBook.Page page2 = ((row < pages.Count) ? pages[row] : null);
		Close();
		if (page2 == null)
		{
			page?.PutAway();
		}
		else if (!page2.IsPlayed)
		{
			page2.Play();
		}
	}
}
