// BloodWheel.cs (Remilia): The wheel for choosing how many Blood fragments to spend.
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace RemiliaScarlet;

[Extra("Blood Wheel")]
public class BloodWheel
{
	private class Slot : MaskableGraphic
	{
		private float at;

		private float wide;

		private float inner;

		private float outer;

		public float Pushed { get; private set; }

		public void Place(float at, float wide, float inner, float outer)
		{
			this.at = at;
			this.wide = wide;
			this.inner = inner;
			this.outer = outer;
			rectTransform.sizeDelta = Vector2.one * (outer * 2f);
			SetVerticesDirty();
		}

		public void Push(float by)
		{
			if (by != Pushed)
			{
				Pushed = by;
				SetVerticesDirty();
			}
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			Color color = this.color;
			color.r *= 0.55f;
			color.g *= 0.45f;
			color.b *= 0.45f;
			float f = at * (MathF.PI / 180f);
			Vector2 vector = new Vector2(Mathf.Sin(f), Mathf.Cos(f)) * Pushed;
			for (int i = 0; i <= 18; i++)
			{
				float f2 = (at + wide * ((float)i / 18f - 0.5f)) * (MathF.PI / 180f);
				Vector2 vector2 = new Vector2(Mathf.Sin(f2), Mathf.Cos(f2));
				mesh.AddVert(vector2 * inner + vector, color, Vector2.zero);
				mesh.AddVert(vector2 * outer + vector, this.color, Vector2.zero);
				if (i > 0)
				{
					int num = i * 2;
					mesh.AddTriangle(num - 2, num - 1, num + 1);
					mesh.AddTriangle(num - 2, num + 1, num);
				}
			}
		}
	}

	private const float Tap = 0.22f;

	private const float Lingers = 0.45f;

	private const float Still = 30f;

	private const float Farthest = 110f;

	private const float Inner = 92f;

	private const float Outer = 178f;

	private const int Slots = 5;

	private const string SavedChoice = "RemiliaScarlet_DashUsesBlood";

	private static readonly Color empty = new Color(0.09f, 0.02f, 0.035f, 0.8f);

	private static readonly Color blood = new Color(0.62f, 0.03f, 0.09f, 0.92f);

	private static readonly Color chosen = new Color(1f, 0.1f, 0.19f, 1f);

	private static readonly Color steel = new Color(0.2f, 0.21f, 0.27f, 0.88f);

	private static readonly Color pale = new Color(1f, 0.9f, 0.93f, 1f);

	private readonly WheelKey key;

	private GameObject root;

	private CanvasGroup all;

	private RectTransform middle;

	private readonly Slot[] slots = new Slot[6];

	private readonly Text[] numbers = new Text[6];

	private Text count;

	private Text worth;

	private Vector2 pointer;

	private bool open;

	private bool moved;

	private float held;

	private float lingers;

	private float shown;

	private int hovered = 1;

	private int inUse;

	private bool dashUses;

	private bool eyesAreStill;

	public BloodWheel(WheelKey key)
	{
		this.key = key;
		dashUses = PlayerPrefs.GetInt("RemiliaScarlet_DashUsesBlood", 1) != 0;
	}

	public static int SlotAt(float right, float up, int of = 5)
	{
		return (Mathf.RoundToInt(Mathf.Atan2(right, up) * 57.29578f / (360f / (float)of)) + of) % of + 1;
	}

	public void Update(Director director)
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (director == null)
		{
			if (open)
			{
				Close();
			}
			lingers = 0f;
		}
		else
		{
			director.dashDrinks = dashUses;
			int num = (director.HasDashChoice ? 6 : 5);
			if (num != inUse)
			{
				inUse = num;
				if ((bool)root)
				{
					Arrange();
				}
			}
			Listen(director, unscaledDeltaTime);
		}
		lingers = Mathf.Max(0f, lingers - unscaledDeltaTime);
		shown = Mathf.MoveTowards(shown, ((open && held > 0.1f) || lingers > 0f) ? 1f : 0f, unscaledDeltaTime * 9f);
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
		}
		Show(director?.blood.Whole ?? 0, unscaledDeltaTime);
	}

	private void Listen(Director director, float dt)
	{
		if (!open)
		{
			if (!key.Action.WasPressedThisFrame())
			{
				return;
			}
			open = true;
			moved = false;
			held = 0f;
			pointer = Vector2.zero;
			hovered = Mathf.Clamp(director.wager, 1, 5);
			KeepTheEyesStill(still: true);
		}
		held += dt;
		if (Mouse.current != null)
		{
			pointer = Vector2.ClampMagnitude(pointer + Mouse.current.delta.ReadValue(), 110f);
		}
		if (Gamepad.current != null)
		{
			Vector2 vector = Gamepad.current.rightStick.ReadValue();
			if (vector.magnitude > 0.5f)
			{
				pointer = vector.normalized * 110f;
			}
		}
		if (pointer.magnitude > 30f)
		{
			moved = true;
			hovered = SlotAt(pointer.x, pointer.y, inUse);
		}
		if (!key.Action.IsPressed())
		{
			if (!moved && held < 0.22f)
			{
				hovered = director.wager % Mathf.Max(1, director.blood.Whole) + 1;
			}
			if (hovered > 5)
			{
				dashUses = (director.dashDrinks = !dashUses);
				PlayerPrefs.SetInt("RemiliaScarlet_DashUsesBlood", dashUses ? 1 : 0);
			}
			else
			{
				director.wager = hovered;
			}
			lingers = 0.45f;
			Close();
		}
	}

	private void Close()
	{
		open = false;
		KeepTheEyesStill(still: false);
	}

	private void KeepTheEyesStill(bool still)
	{
		MyInputMgr myInputMgr = GlobalVar.myInputMgr;
		if (still != eyesAreStill && (bool)myInputMgr && myInputMgr.look != null)
		{
			eyesAreStill = still;
			if (still)
			{
				myInputMgr.look.Disable();
			}
			else
			{
				myInputMgr.look.Enable();
			}
		}
	}

	private void Build()
	{
		root = new GameObject("Remilia Blood Wheel", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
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
		middle = new GameObject("middle", typeof(RectTransform)).GetComponent<RectTransform>();
		middle.SetParent(root.transform, worldPositionStays: false);
		Font font = Font.CreateDynamicFontFromOSFont(new string[4] { "Segoe UI", "Yu Gothic UI", "Noto Sans", "Arial" }, 32);
		for (int i = 0; i <= 5; i++)
		{
			slots[i] = new GameObject("slot", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<Slot>();
			slots[i].rectTransform.SetParent(middle, worldPositionStays: false);
			slots[i].raycastTarget = false;
			numbers[i] = Label(font, (i < 5) ? 38 : 21, Vector2.zero);
			numbers[i].text = (i + 1).ToString();
		}
		Arrange();
		count = Label(font, 64, new Vector2(0f, 12f));
		worth = Label(font, 24, new Vector2(0f, -36f));
		worth.color = new Color(1f, 0.62f, 0.7f);
	}

	private void Arrange()
	{
		for (int i = 0; i <= 5; i++)
		{
			bool flag = i < inUse;
			slots[i].gameObject.SetActive(flag);
			numbers[i].gameObject.SetActive(flag);
			if (flag)
			{
				slots[i].Place((float)i * 360f / (float)inUse, 360f / (float)inUse - 5f, 92f, 178f);
				float f = (float)i * MathF.PI * 2f / (float)inUse;
				numbers[i].rectTransform.anchoredPosition = new Vector2(Mathf.Sin(f), Mathf.Cos(f)) * 135f;
			}
		}
	}

	private Text Label(Font font, int size, Vector2 at)
	{
		Text text = new GameObject("text", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<Text>();
		text.rectTransform.SetParent(middle, worldPositionStays: false);
		text.rectTransform.anchoredPosition = at;
		text.rectTransform.sizeDelta = new Vector2(180f, 90f);
		text.font = font;
		text.fontSize = size;
		text.fontStyle = FontStyle.Bold;
		text.alignment = TextAnchor.MiddleCenter;
		text.color = Color.white;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		Shadow shadow = text.gameObject.AddComponent<Shadow>();
		shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
		shadow.effectDistance = new Vector2(1.5f, -1.5f);
		return text;
	}

	private void Show(int has, float dt)
	{
		all.alpha = shown;
		middle.localScale = Vector3.one * Mathf.Lerp(0.86f, 1f, shown);
		float num = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f);
		for (int i = 0; i < 5; i++)
		{
			bool flag = i < hovered && hovered <= 5;
			bool flag2 = i < has;
			Color color;
			if (flag)
			{
				color = (flag2 ? chosen : Color.Lerp(empty, chosen, 0.3f));
			}
			else
			{
				color = (flag2 ? blood : empty);
			}
			if (i == hovered - 1)
			{
				color = Color.Lerp(color, pale, 0.16f + 0.14f * num);
			}
			slots[i].color = Color.Lerp(slots[i].color, color, 1f - Mathf.Exp((0f - dt) * 22f));
			slots[i].Push(Mathf.MoveTowards(slots[i].Pushed, (i == hovered - 1) ? 10f : 0f, dt * 90f));
			numbers[i].color = ((flag2 | flag) ? Color.white : new Color(1f, 1f, 1f, 0.4f));
		}
		if (inUse > 5)
		{
			bool flag3 = hovered > 5;
			Color color2 = (dashUses ? blood : steel);
			slots[5].color = Color.Lerp(slots[5].color, flag3 ? Color.Lerp(color2, pale, 0.2f + 0.14f * num) : color2, 1f - Mathf.Exp((0f - dt) * 22f));
			slots[5].Push(Mathf.MoveTowards(slots[5].Pushed, flag3 ? 10f : 0f, dt * 90f));
			numbers[5].text = (dashUses ? "DASH\nON" : "DASH\nOFF");
			if (flag3)
			{
				count.text = (dashUses ? "ON" : "OFF");
				worth.text = "Dash uses Blood";
				return;
			}
		}
		count.text = hovered.ToString();
		worth.text = "+" + Mathf.RoundToInt((float)Mathf.Min(hovered, Mathf.Max(has, 0)) * 0.6f * 100f) + "%";
	}

	public void Remove()
	{
		if (open)
		{
			Close();
		}
		if ((bool)root)
		{
			UnityEngine.Object.Destroy(root);
		}
		root = null;
		shown = (lingers = 0f);
	}
}
