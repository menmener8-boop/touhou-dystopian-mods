// ClockSwitch.cs (Sakuya): The on-screen STOP / SLOW indicator.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SakuyaIzayoi;

[Extra("switch between stopping and slowing")]
public class ClockSwitch
{
	private class Piece : MaskableGraphic
	{
		private float at;

		private float wide;

		private float inner;

		private float outer;

		private bool needle;

		public Piece Ring(float at, float wide, float inner, float outer)
		{
			this.at = at;
			this.wide = wide;
			this.inner = inner;
			this.outer = outer;
			rectTransform.sizeDelta = Vector2.one * (outer * 2f);
			SetVerticesDirty();
			return this;
		}

		public Piece Needle(float length, float width)
		{
			needle = true;
			outer = length;
			wide = width;
			rectTransform.sizeDelta = Vector2.one * (length * 2f);
			SetVerticesDirty();
			return this;
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			if (needle)
			{
				mesh.AddVert(new Vector3(0f, outer), color, Vector2.zero);
				mesh.AddVert(new Vector3((0f - wide) * 0.5f, 0f), color, Vector2.zero);
				mesh.AddVert(new Vector3(wide * 0.5f, 0f), color, Vector2.zero);
				mesh.AddVert(new Vector3(0f, (0f - outer) * 0.22f), color, Vector2.zero);
				mesh.AddTriangle(0, 1, 2);
				mesh.AddTriangle(1, 3, 2);
				return;
			}
			int num = Mathf.Max(1, Mathf.CeilToInt(wide / 6f));
			for (int i = 0; i <= num; i++)
			{
				float f = (at + wide * ((float)i / (float)num - 0.5f)) * (MathF.PI / 180f);
				Vector2 vector = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
				mesh.AddVert(vector * inner, color, Vector2.zero);
				mesh.AddVert(vector * outer, color, Vector2.zero);
				if (i > 0)
				{
					int num2 = i * 2;
					mesh.AddTriangle(num2 - 2, num2 - 1, num2 + 1);
					mesh.AddTriangle(num2 - 2, num2 + 1, num2);
				}
			}
		}
	}

	private const string SavedChoice = "SakuyaIzayoi_SlowsInstead";

	private const float Stays = 1.1f;

	private const float Outer = 128f;

	private static readonly Color face = new Color(0.05f, 0.07f, 0.13f, 0.88f);

	private static readonly Color silver = new Color(0.86f, 0.92f, 1f, 1f);

	private static readonly Color dim = new Color(0.3f, 0.36f, 0.5f, 0.75f);

	private static readonly Color ice = new Color(0.4f, 0.68f, 1f, 1f);

	private readonly SwitchKey key;

	private GameObject root;

	private CanvasGroup all;

	private RectTransform middle;

	private Piece hand;

	private Piece left;

	private Piece right;

	private Text stop;

	private Text slow;

	private bool slows;

	private float shown;

	private float stays;

	private float turn;

	private float speed;

	private float Wanted
	{
		get
		{
			if (!slows)
			{
				return 90f;
			}
			return -90f;
		}
	}

	public ClockSwitch(SwitchKey key)
	{
		this.key = key;
		slows = PlayerPrefs.GetInt("SakuyaIzayoi_SlowsInstead", 0) != 0;
	}

	public void Update(Director director, Action<string, float, float> play)
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (director == null)
		{
			stays = 0f;
		}
		else
		{
			director.slowsInstead = slows;
			if (key.Action.WasPressedThisFrame())
			{
				slows = (director.slowsInstead = !slows);
				PlayerPrefs.SetInt("SakuyaIzayoi_SlowsInstead", slows ? 1 : 0);
				stays = 1.1f;
				play(slows ? "tock" : "tick", 1f, 0.85f);
			}
		}
		stays = Mathf.Max(0f, stays - unscaledDeltaTime);
		shown = Mathf.MoveTowards(shown, (stays > 0f) ? 1f : 0f, unscaledDeltaTime * 7f);
		if (shown <= 0f)
		{
			if ((bool)root && root.activeSelf)
			{
				root.SetActive(value: false);
			}
			return;
		}
		if (!root)
		{
			Build();
		}
		if (!root.activeSelf)
		{
			root.SetActive(value: true);
			turn = Wanted + (slows ? 90f : (-90f));
			speed = 0f;
		}
		Show(unscaledDeltaTime);
	}

	private void Show(float dt)
	{
		all.alpha = shown;
		middle.localScale = Vector3.one * Mathf.Lerp(0.88f, 1f, shown);
		dt = Mathf.Min(dt, 0.033f);
		speed += ((Wanted - turn) * 520f - speed * 26f) * dt;
		turn += speed * dt;
		hand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, turn);
		left.color = Color.Lerp(left.color, slows ? dim : silver, 1f - Mathf.Exp((0f - dt) * 16f));
		right.color = Color.Lerp(right.color, slows ? ice : dim, 1f - Mathf.Exp((0f - dt) * 16f));
		stop.color = (slows ? dim : Color.white);
		slow.color = (slows ? Color.white : dim);
	}

	private void Build()
	{
		root = new GameObject("Sakuya clock switch", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
		UnityEngine.Object.DontDestroyOnLoad(root);
		Canvas component = root.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		component.sortingOrder = 400;
		CanvasScaler component2 = root.GetComponent<CanvasScaler>();
		component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component2.referenceResolution = new Vector2(1920f, 1080f);
		component2.matchWidthOrHeight = 1f;
		all = root.GetComponent<CanvasGroup>();
		CanvasGroup canvasGroup = all;
		bool interactable = (all.blocksRaycasts = false);
		canvasGroup.interactable = interactable;
		middle = new GameObject("watch", typeof(RectTransform)).GetComponent<RectTransform>();
		middle.SetParent(root.transform, worldPositionStays: false);
		middle.anchoredPosition = new Vector2(0f, -250f);
		Add().Ring(0f, 360f, 0f, 118f).color = face;
		left = Add().Ring(270f, 172f, 116f, 128f);
		right = Add().Ring(90f, 172f, 116f, 128f);
		Piece piece = left;
		Color color = (right.color = dim);
		piece.color = color;
		for (int i = 0; i < 12; i++)
		{
			Add().Ring((float)i * 30f, (i % 3 == 0) ? 4f : 2f, 128f - ((i % 3 == 0) ? 32f : 26f), 110f).color = silver;
		}
		hand = Add().Needle(88f, 9f);
		hand.color = silver;
		Add().Ring(0f, 360f, 0f, 9f).color = silver;
		Font font = Font.CreateDynamicFontFromOSFont(new string[4] { "Segoe UI", "Yu Gothic UI", "Noto Sans", "Arial" }, 32);
		stop = Label(font, "STOP", new Vector2(-202f, 0f));
		slow = Label(font, "SLOW", new Vector2(202f, 0f));
	}

	private Piece Add()
	{
		Piece piece = new GameObject("piece", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<Piece>();
		piece.rectTransform.SetParent(middle, worldPositionStays: false);
		piece.raycastTarget = false;
		return piece;
	}

	private Text Label(Font font, string words, Vector2 at)
	{
		Text text = new GameObject("text", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<Text>();
		text.rectTransform.SetParent(middle, worldPositionStays: false);
		text.rectTransform.anchoredPosition = at;
		text.rectTransform.sizeDelta = new Vector2(180f, 60f);
		text.font = font;
		text.fontSize = 34;
		text.fontStyle = FontStyle.Bold;
		text.alignment = TextAnchor.MiddleCenter;
		text.text = words;
		text.raycastTarget = false;
		Shadow shadow = text.gameObject.AddComponent<Shadow>();
		shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
		shadow.effectDistance = new Vector2(1.5f, -1.5f);
		return text;
	}

	public void Remove()
	{
		if ((bool)root)
		{
			UnityEngine.Object.Destroy(root);
		}
		root = null;
		shown = (stays = 0f);
	}
}
