// MirrorButton.cs (Remilia): The model button at the lobby mirror.
using System;
using System.Reflection;
using Michsky.UI.Beam;
using UnityEngine;
using UnityEngine.Events;

namespace RemiliaScarlet;

[Extra("mirror button")]
internal class MirrorButton
{
	private const float LookEvery = 0.3f;

	private static readonly MethodInfo changeSkin = typeof(SkinUIMgr).GetMethod("OnSkinChange", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly RemiliaCharacter remilia;

	private readonly GameObject[] buttons = new GameObject[2];

	private float nextLook;

	public MirrorButton(RemiliaCharacter remilia)
	{
		this.remilia = remilia;
		if (changeSkin == null)
		{
			throw new MissingMethodException("SkinUIMgr.OnSkinChange");
		}
	}

	public void Update()
	{
		if (!(Time.unscaledTime < nextLook))
		{
			nextLook = Time.unscaledTime + 0.3f;
			SkinUIMgr skinUIMgr = GlobalVar.skinUIMgr;
			if ((bool)skinUIMgr)
			{
				Show(0, skinUIMgr, skinUIMgr.modUI, skinUIMgr.modButtonParent);
				Show(1, skinUIMgr, skinUIMgr.skinUI, skinUIMgr.generalSkinButtonParent);
			}
		}
	}

	private void Show(int which, SkinUIMgr mirror, GameObject panel, Transform list)
	{
		if (!panel || !list)
		{
			return;
		}
		if (!remilia.IsPlayed)
		{
			if ((bool)buttons[which])
			{
				buttons[which].SetActive(value: false);
			}
		}
		else if (panel.activeInHierarchy)
		{
			if (!buttons[which])
			{
				buttons[which] = Make(mirror, list);
			}
			buttons[which].SetActive(value: true);
			bool flag = remilia.Input.cc.humanModelMgr.modelName == "RemiliaScarletModel";
			buttons[which].GetComponent<ShopButtonManager>().SetState(flag ? ShopButtonManager.State.Purchased : ShopButtonManager.State.Default);
		}
	}

	private GameObject Make(SkinUIMgr mirror, Transform list)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(mirror.skinButtonPrefab, list);
		gameObject.name = "RemiliaDefault";
		gameObject.transform.SetAsFirstSibling();
		ShopButtonManager component = gameObject.GetComponent<ShopButtonManager>();
		component.cfgTitle = "RemiliaScarletModel";
		component.useLocalization = false;
		LocalizedObject component2 = gameObject.GetComponent<LocalizedObject>();
		if ((bool)component2)
		{
			component2.enabled = false;
		}
		component.SetText("Remilia Scarlet");
		if ((bool)CharacterData.Icon)
		{
			component.SetIcon(CharacterData.Icon);
		}
		UnityAction back = () =>
		{
			if (remilia.IsPlayed && !remilia.Input.cc.humanModelMgr.isInModelChange && !mirror.isInModLoading)
			{
				changeSkin.Invoke(mirror, new object[1] { "RemiliaScarletModel" });
			}
			nextLook = 0f;
		};
		component.onPurchaseClick.AddListener(back);
		component.onClick.AddListener(() =>
		{
			if ((bool)ControllerManager.instance && ControllerManager.instance.gamepadEnabled)
			{
				back();
			}
		});
		return gameObject;
	}
}
