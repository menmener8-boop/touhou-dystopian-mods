// BloodBar.cs (Remilia): The Blood meter on screen.
using UnityEngine;
using UnityEngine.UI;

namespace RemiliaScarlet;

[Extra("bar of her Blood")]
internal class BloodBar
{
	private class Fragment
	{
		public Slant back;

		public Slant fill;

		public Slant shine;

		public float shown;

		public float flash;
	}

	private class Slant : MaskableGraphic
	{
		public float lean;

		private float share = 1f;

		public void Set(float share, Color color)
		{
			if (Mathf.Abs(share - this.share) > 0.002f)
			{
				this.share = share;
				SetVerticesDirty();
			}
			if (this.color != color)
			{
				this.color = color;
			}
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			Rect rect = rectTransform.rect;
			float num = rect.width * share;
			if (!(num < 0.5f))
			{
				Color color = this.color;
				color.r *= 0.62f;
				color.g *= 0.5f;
				color.b *= 0.5f;
				mesh.AddVert(new Vector3(rect.xMin, rect.yMin), color, Vector2.zero);
				mesh.AddVert(new Vector3(rect.xMin + lean, rect.yMax), this.color, Vector2.zero);
				mesh.AddVert(new Vector3(rect.xMin + lean + num, rect.yMax), this.color, Vector2.zero);
				mesh.AddVert(new Vector3(rect.xMin + num, rect.yMin), color, Vector2.zero);
				mesh.AddTriangle(0, 1, 2);
				mesh.AddTriangle(0, 2, 3);
			}
		}
	}

	private const float Height = 13f;

	private const float Gap = 5f;

	private const float Below = 6f;

	private const float Lean = 5f;

	private static readonly Color empty = new Color(0.1f, 0.015f, 0.03f, 0.72f);

	private static readonly Color filling = new Color(0.58f, 0.03f, 0.09f, 0.92f);

	private static readonly Color whole = new Color(0.96f, 0.07f, 0.16f, 1f);

	private static readonly Color light = new Color(1f, 0.8f, 0.84f, 1f);

	private RectTransform row;

	private RectTransform above;

	private readonly Fragment[] fragments = new Fragment[5];

	public void Update(Director director)
	{
		MainSceneUICtrl mainSceneUICtrl = GlobalVar.mainSceneUICtrl;
		RectTransform rectTransform = (((bool)mainSceneUICtrl && (bool)mainSceneUICtrl.energyBar) ? (mainSceneUICtrl.energyBar.transform as RectTransform) : null);
		if (director == null || !rectTransform)
		{
			if ((bool)row && row.gameObject.activeSelf)
			{
				row.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!row || above != rectTransform)
		{
			Remove();
			Build(rectTransform);
		}
		if (!row.gameObject.activeSelf)
		{
			row.gameObject.SetActive(value: true);
		}
		Show(director.blood, director.HasWheel ? director.wager : 0, Time.unscaledDeltaTime);
	}

	private void Build(RectTransform bar)
	{
		above = bar;
		row = new GameObject("Remilia Blood", typeof(RectTransform)).GetComponent<RectTransform>();
		row.gameObject.layer = bar.gameObject.layer;
		row.SetParent(bar.parent, worldPositionStays: false);
		row.SetSiblingIndex(bar.GetSiblingIndex() + 1);
		row.anchorMin = bar.anchorMin;
		row.anchorMax = bar.anchorMax;
		row.pivot = new Vector2(0.5f, 1f);
		row.sizeDelta = new Vector2(bar.sizeDelta.x, 13f);
		row.anchoredPosition = bar.anchoredPosition + Vector2.down * (bar.sizeDelta.y * bar.pivot.y + 6f);
		row.localScale = Vector3.one;
		float num = (bar.sizeDelta.x - 5f - 5f * (float)(fragments.Length - 1)) / (float)fragments.Length;
		for (int i = 0; i < fragments.Length; i++)
		{
			float x = (float)i * (num + 5f);
			fragments[i] = new Fragment
			{
				back = Layer("back", x, num, 0f),
				fill = Layer("fill", x, num, 1.5f),
				shine = Layer("shine", x, num, 0f)
			};
			fragments[i].back.color = empty;
		}
	}

	private Slant Layer(string name, float x, float wide, float inside)
	{
		Slant slant = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<Slant>();
		RectTransform rectTransform = slant.rectTransform;
		rectTransform.gameObject.layer = row.gameObject.layer;
		rectTransform.SetParent(row, worldPositionStays: false);
		Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0f, 0.5f));
		rectTransform.anchorMin = anchorMin;
		rectTransform.pivot = new Vector2(0f, 0.5f);
		rectTransform.anchoredPosition = new Vector2(x + inside, 0f);
		rectTransform.sizeDelta = new Vector2(wide - 2f * inside, 13f - 2f * inside);
		slant.lean = 5f * (13f - 2f * inside) / 13f;
		slant.raycastTarget = false;
		return slant;
	}

	private void Show(BloodMeter blood, int next, float dt)
	{
		for (int i = 0; i < fragments.Length; i++)
		{
			Fragment fragment = fragments[i];
			float num = Mathf.Clamp01(blood.Value - (float)i);
			bool flag = num > 0.999f;
			if ((flag && fragment.shown < 0.999f) || num < fragment.shown - 0.3f)
			{
				fragment.flash = 1f;
			}
			fragment.shown = ((Mathf.Abs(num - fragment.shown) > 0.3f) ? num : Mathf.MoveTowards(fragment.shown, num, dt * 3f));
			fragment.flash = Mathf.MoveTowards(fragment.flash, 0f, dt * 2.8f);
			float num2 = (blood.IsFull ? (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f - (float)i * 0.5f)) : 0f);
			fragment.fill.Set(fragment.shown, Color.Lerp(flag ? whole : filling, light, flag ? (0.22f * num2) : 0f));
			bool flag2 = flag && i >= blood.Whole - next;
			Color color = Color.Lerp(whole, light, 0.7f);
			color.a = fragment.flash * 0.85f + 0.16f * num2 + (flag2 ? (0.34f + 0.14f * Mathf.Sin(Time.unscaledTime * 5f)) : 0f);
			fragment.shine.Set(1f, color);
		}
	}

	public void Remove()
	{
		if ((bool)row)
		{
			Object.Destroy(row.gameObject);
		}
		row = (above = null);
	}
}
