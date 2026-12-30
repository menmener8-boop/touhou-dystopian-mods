// CharacterMenuView.cs (Remilia): Draws the F6 menu.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RemiliaScarlet;

[Extra("character menu")]
internal class CharacterMenuView
{
	private class Row
	{
		public RectTransform box;

		public Image back;

		public Image bar;

		public Color color;

		public float lit;
	}

	private const float Width = 640f;

	private const float Edge = 28f;

	private const float HeadHeight = 92f;

	private const float RowHeight = 100f;

	private const float HomeHeight = 60f;

	private const float Gap = 10f;

	private const float FootHeight = 58f;

	private const int Corner = 18;

	private const float SecondsToAppear = 0.14f;

	private static readonly Color Panel = new Color(0.075f, 0.066f, 0.098f, 0.97f);

	private static readonly Color White = new Color(0.97f, 0.96f, 0.98f);

	private static readonly Color Quiet = new Color(0.72f, 0.7f, 0.77f);

	private static readonly Color Faint = new Color(1f, 1f, 1f, 0.05f);

	private static Sprite rounded;

	private static Sprite round;

	private static Font font;

	private readonly GameObject root;

	private readonly CanvasGroup all;

	private readonly RectTransform panel;

	private readonly List<Row> rows = new List<Row>();

	private float age;

	public int Selected { get; private set; }

	public int Count => rows.Count;

	public CharacterMenuView(List<CharacterBook.Page> pages, int played)
	{
		rounded = (rounded ? rounded : Shape(18));
		round = (round ? round : Shape(48));
		font = (font ? font : Font.CreateDynamicFontFromOSFont(new string[4] { "Segoe UI", "Yu Gothic UI", "Noto Sans", "Arial" }, 32));
		root = new GameObject("Character menu", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
		Object.DontDestroyOnLoad(root);
		Canvas component = root.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		component.sortingOrder = 5000;
		CanvasScaler component2 = root.GetComponent<CanvasScaler>();
		component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component2.referenceResolution = new Vector2(1920f, 1080f);
		component2.matchWidthOrHeight = 1f;
		all = root.GetComponent<CanvasGroup>();
		all.alpha = 0f;
		RectTransform rectTransform = Picture(root.transform, null, new Color(0f, 0f, 0f, 0.55f)).rectTransform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
		float y = 92f + (float)pages.Count * 110f + ((played >= 0) ? 70f : 0f) + 58f;
		panel = Picture(root.transform, rounded, Panel).rectTransform;
		panel.anchorMin = (panel.anchorMax = (panel.pivot = new Vector2(0.5f, 0.5f)));
		panel.anchoredPosition = Vector2.zero;
		panel.sizeDelta = new Vector2(640f, y);
		Label(panel, "Characters", 34, White, 28f, 0f, 400f, 92f, TextAnchor.MiddleLeft, FontStyle.Bold);
		Key(panel, "F6", 566f, 29f, 46f);
		float num = 92f;
		for (int i = 0; i < pages.Count; i++)
		{
			AddCharacter(pages[i], i, i == played, num);
			num += 110f;
		}
		if (played >= 0)
		{
			AddHome(pages[played], num);
			num += 70f;
		}
		Label(panel, "Arrows or mouse to choose   ·   Enter to play   ·   Esc to close", 17, Quiet, 0f, num - 4f, 640f, 58f, TextAnchor.MiddleCenter);
		Update(0f);
	}

	private void AddCharacter(CharacterBook.Page page, int number, bool played, float y)
	{
		Row row = AddRow(y, 100f, page.Color);
		Face(row.box, page.Icon, page.Color, 20f, 14f, 72f);
		float x = 112f;
		Label(row.box, page.Name, 28, White, x, 17f, 330f, 38f, TextAnchor.MiddleLeft, FontStyle.Bold);
		Label(row.box, page.Line, 18, Quiet, x, 53f, 420f, 28f, TextAnchor.MiddleLeft);
		float num = 564f;
		if (played)
		{
			Place(Picture(row.box, rounded, new Color(page.Color.r, page.Color.g, page.Color.b, 0.9f)), num - 92f, 22f, 92f, 30f);
			Label(row.box, "Playing", 17, new Color(0.06f, 0.05f, 0.08f), num - 92f, 22f, 92f, 29f, TextAnchor.MiddleCenter, FontStyle.Bold);
		}
		else if (number < 9)
		{
			Key(row.box, (number + 1).ToString(), num - 34f, 20f, 34f);
		}
	}

	private void AddHome(CharacterBook.Page page, float y)
	{
		Row row = AddRow(y, 60f, Quiet);
		Face(row.box, page.HomeIcon, Quiet, 34f, 8f, 44f);
		Label(row.box, "Back to " + page.HomeName, 21, White, 112f, 0f, 420f, 60f, TextAnchor.MiddleLeft);
	}

	private Row AddRow(float y, float height, Color color)
	{
		Row row = new Row
		{
			back = Picture(panel, rounded, Faint),
			color = color
		};
		row.box = row.back.rectTransform;
		Place(row.back, 28f, y, 584f, height);
		row.bar = Picture(row.box, rounded, color);
		Place(row.bar, 0f, height * 0.2f, 5f, height * 0.6f);
		rows.Add(row);
		return row;
	}

	private static void Face(Transform on, Sprite icon, Color color, float x, float y, float size)
	{
		Place(Picture(on, round, new Color(color.r, color.g, color.b, 0.22f)), x, y, size, size);
		if ((bool)icon)
		{
			Image image = Picture(on, icon, Color.white);
			image.type = Image.Type.Simple;
			image.preserveAspect = true;
			Place(image, x + size * 0.05f, y + size * 0.05f, size * 0.9f, size * 0.9f);
		}
	}

	private static void Key(Transform on, string text, float x, float y, float width)
	{
		Place(Picture(on, rounded, new Color(1f, 1f, 1f, 0.1f)), x, y, width, 34f);
		Label(on, text, 18, Quiet, x, y, width, 33f, TextAnchor.MiddleCenter, FontStyle.Bold);
	}

	public void Select(int row)
	{
		Selected = Mathf.Clamp(row, 0, rows.Count - 1);
	}

	public void Update(float dt)
	{
		age += dt;
		float num = Mathf.Clamp01(age / 0.14f);
		num = 1f - (1f - num) * (1f - num);
		all.alpha = num;
		panel.localScale = Vector3.one * (0.965f + 0.035f * num);
		for (int i = 0; i < rows.Count; i++)
		{
			Row row = rows[i];
			ref float lit = ref row.lit;
			float num2;
			if (dt <= 0f)
			{
				num2 = ((i == Selected) ? 1f : 0f);
			}
			else
			{
				num2 = Mathf.MoveTowards(row.lit, (i == Selected) ? 1f : 0f, dt * 9f);
			}
			lit = num2;
			Color b = new Color(row.color.r, row.color.g, row.color.b, 0.24f);
			row.back.color = Color.Lerp(Faint, b, row.lit);
			row.bar.color = new Color(row.color.r, row.color.g, row.color.b, 0.25f + 0.75f * row.lit);
		}
	}

	public int RowAt(Vector2 pointer)
	{
		return rows.FindIndex((Row r) => RectTransformUtility.RectangleContainsScreenPoint(r.box, pointer, null));
	}

	public bool Covers(Vector2 pointer)
	{
		return RectTransformUtility.RectangleContainsScreenPoint(panel, pointer, null);
	}

	public void Destroy()
	{
		Object.Destroy(root);
	}

	private static Image Picture(Transform on, Sprite picture, Color color)
	{
		Image image = new GameObject("picture", typeof(RectTransform)).AddComponent<Image>();
		image.transform.SetParent(on, worldPositionStays: false);
		image.sprite = picture;
		image.type = Image.Type.Sliced;
		image.color = color;
		image.raycastTarget = false;
		return image;
	}

	private static void Label(Transform on, string text, int size, Color color, float x, float y, float width, float height, TextAnchor anchor, FontStyle style = FontStyle.Normal)
	{
		Text text2 = new GameObject("label", typeof(RectTransform)).AddComponent<Text>();
		text2.transform.SetParent(on, worldPositionStays: false);
		text2.font = font;
		text2.text = text;
		text2.fontSize = size;
		text2.fontStyle = style;
		text2.color = color;
		text2.alignment = anchor;
		text2.horizontalOverflow = HorizontalWrapMode.Overflow;
		text2.verticalOverflow = VerticalWrapMode.Overflow;
		text2.raycastTarget = false;
		Place(text2, x, y, width, height);
	}

	private static void Place(Graphic what, float x, float y, float width, float height)
	{
		RectTransform rectTransform = what.rectTransform;
		Vector2 vector = (rectTransform.pivot = new Vector2(0f, 1f));
		Vector2 anchorMin = (rectTransform.anchorMax = vector);
		rectTransform.anchorMin = anchorMin;
		rectTransform.anchoredPosition = new Vector2(x, 0f - y);
		rectTransform.sizeDelta = new Vector2(width, height);
	}

	private static Sprite Shape(int corner)
	{
		int num = corner * 2 + 4;
		Texture2D texture2D = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: false)
		{
			hideFlags = HideFlags.DontUnloadUnusedAsset,
			wrapMode = TextureWrapMode.Clamp
		};
		Color32[] array = new Color32[num * num];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				float num2 = Mathf.Max((float)(corner - j) - 0.5f, (float)j + 0.5f - (float)(num - corner), 0f);
				float num3 = Mathf.Max((float)(corner - i) - 0.5f, (float)i + 0.5f - (float)(num - corner), 0f);
				float num4 = Mathf.Clamp01((float)corner + 0.5f - Mathf.Sqrt(num2 * num2 + num3 * num3));
				array[i * num + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num4 * 255f));
			}
		}
		texture2D.SetPixels32(array);
		texture2D.Apply();
		Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, num, num), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(corner, corner, corner, corner));
		sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
		return sprite;
	}
}
