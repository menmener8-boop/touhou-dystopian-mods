// CharacterFaces.cs (Remilia): Finds the portraits for the character menu.
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace RemiliaScarlet;

[Extra("portraits in the character menu")]
internal static class CharacterFaces
{
	private static readonly Regex Named = new Regex("sprite=\"(?<sheet>[^\"]+)\".*index=\"(?<number>\\d+)\"");

	public static Sprite Find(string tag)
	{
		Match match = Named.Match(tag ?? "");
		TMP_SpriteAsset tMP_SpriteAsset = (match.Success ? Resources.Load<TMP_SpriteAsset>(TMP_Settings.defaultSpriteAssetPath + match.Groups["sheet"].Value) : null);
		int num = (match.Success ? int.Parse(match.Groups["number"].Value) : (-1));
		if (!tMP_SpriteAsset || num >= tMP_SpriteAsset.spriteCharacterTable.Count)
		{
			return null;
		}
		if (tMP_SpriteAsset.spriteCharacterTable[num].glyph is TMP_SpriteGlyph tMP_SpriteGlyph && (bool)tMP_SpriteGlyph.sprite)
		{
			return tMP_SpriteGlyph.sprite;
		}
		GlyphRect glyphRect = tMP_SpriteAsset.spriteCharacterTable[num].glyph.glyphRect;
		Texture2D texture2D = tMP_SpriteAsset.spriteSheet as Texture2D;
		if (!texture2D || glyphRect.width <= 0)
		{
			return null;
		}
		return Sprite.Create(texture2D, new Rect(glyphRect.x, glyphRect.y, glyphRect.width, glyphRect.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}
}
