// GreyWorld.cs (Sakuya): Grey screen while time is stopped.
using SCPE;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace SakuyaIzayoi;

[Extra("grey world")]
internal class GreyWorld
{
	private static Texture table;

	private LUT grading;

	private Texture previousTable;

	private bool borrowed;

	private float strength;

	private float flash;

	public void Prepare()
	{
		if (!table)
		{
			table = MakeTable();
		}
		flash = 0.02f;
	}

	public void Flash(float power)
	{
		flash = power;
	}

	public void Tint()
	{
		strength = 0.45f;
	}

	public void Clear()
	{
		strength = (flash = 0f);
		Update(0f, 0f);
	}

	public void Update(float dt, float wanted)
	{
		flash = Mathf.MoveTowards(flash, 0f, dt * 3.2f);
		strength = Mathf.MoveTowards(strength, wanted, dt * ((wanted >= 1f) ? 7f : 3f));
		if (strength <= 0f && flash <= 0f)
		{
			GiveBack();
		}
		else
		{
			if (!grading && (!GlobalVar.globalVolume || !GlobalVar.globalVolume.profile.TryGet<LUT>(out grading)))
			{
				return;
			}
			if (!table)
			{
				table = MakeTable();
			}
			if ((bool)table)
			{
				if (!borrowed)
				{
					borrowed = true;
					previousTable = grading.lutNear.value;
				}
				grading.lutNear.value = table;
				grading.intensity.value = Mathf.Max(strength, (flash > 0f) ? 0.01f : 0f);
				grading.invert.value = flash * flash * 0.85f;
			}
		}
	}

	private void GiveBack()
	{
		if (borrowed)
		{
			borrowed = false;
			if ((bool)grading)
			{
				grading.intensity.value = 0f;
				grading.invert.value = 0f;
				grading.lutNear.value = previousTable;
			}
		}
	}

	private static Texture MakeTable()
	{
		Texture2D texture2D = myConfigMgr.instance.GetTextureCfg("Grayscale")?.texture as Texture2D;
		if (!texture2D)
		{
			return null;
		}
		int width = texture2D.width;
		int height = texture2D.height;
		int num = Mathf.Min(width, height);
		if (Mathf.Max(width, height) / num != num)
		{
			ModBehaviour.Log("colour table is " + width + "x" + height + "; using the game's own grey");
			return texture2D;
		}
		Texture2D texture2D2 = myUtils.instance.DuplicateTexture(texture2D);
		bool flag = texture2D2.GetPixel(0, height - 1).grayscale >= texture2D2.GetPixel(0, 0).grayscale;
		Object.Destroy(texture2D2);
		bool flag2 = GraphicsFormatUtility.IsSRGBFormat(texture2D.graphicsFormat);
		Texture2D texture2D3 = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false, !flag2)
		{
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear,
			hideFlags = HideFlags.DontUnloadUnusedAsset
		};
		Color[] array = new Color[width * height];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				float num2 = (float)(j % num) / ((float)num - 1f);
				float num3 = (float)(j / num) / ((float)num - 1f);
				float num4 = (float)i / ((float)num - 1f);
				float num5 = (flag ? num4 : (1f - num4));
				float num6 = 0.3f * num2 + 0.59f * num5 + 0.11f * num3;
				num6 = Mathf.Lerp(num6, num6 * num6 * (3f - 2f * num6), 0.45f);
				float t = Mathf.Clamp01((num2 - Mathf.Max(num5, num3) * 1.45f) / (num2 + 0.04f) * 2.4f);
				Color a = new Color(num6 * 0.86f, num6 * 0.95f, Mathf.Min(1f, num6 * 1.1f + 0.02f));
				array[i * width + j] = Color.Lerp(a, new Color(Mathf.Min(1f, num2 * 1.1f), num5 * 0.6f, num3 * 0.7f), t);
				array[i * width + j].a = 1f;
			}
		}
		texture2D3.SetPixels(array);
		texture2D3.Apply(updateMipmaps: false);
		ModBehaviour.Log("colour table " + width + "x" + height + (flag2 ? " srgb" : " linear") + (flag ? " up" : " down"));
		return texture2D3;
	}
}
