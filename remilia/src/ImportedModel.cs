// ImportedModel.cs (Remilia): Fixes up cloth and materials of an imported VRM model.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UniJSON;
using UnityEngine;
using UniVRM10;

namespace RemiliaScarlet;

[Extra("imported models")]
internal static class ImportedModel
{
	private class Mat
	{
		public string name;

		public string alphaMode;

		public bool doubleSided;

		public int queue;
	}

	public enum Look
	{
		Solid,
		CutOut,
		Clear,
		Hidden
	}

	public static void CalmCloth(Vrm10Instance v, bool live)
	{
		foreach (Vrm10InstanceSpringBone.Spring spring in v.SpringBone.Springs)
		{
			bool flag = false;
			foreach (VRM10SpringBoneJoint joint in spring.Joints)
			{
				if ((bool)joint)
				{
					if (joint.name.Contains("Hair") || joint.name.Contains("hair"))
					{
						flag = true;
					}
					joint.m_dragForce = Mathf.Max(joint.m_dragForce, 0.72f);
					if (joint.name.Contains("Skirt") || joint.name.Contains("Coat") || joint.name.Contains("Cloth") || joint.name.Contains("スカート") || joint.name.Contains("リボン") || joint.name.Contains("羽"))
					{
						joint.m_stiffnessForce = Mathf.Max(joint.m_stiffnessForce, 3f);
						joint.m_gravityPower = Mathf.Max(joint.m_gravityPower, 0.25f);
						joint.m_gravityDir = Vector3.down;
					}
				}
			}
			if (!flag && !spring.Center)
			{
				spring.Center = v.transform;
			}
		}
		if (!live)
		{
			return;
		}
		LogType filterLogType = Debug.unityLogger.filterLogType;
		Debug.unityLogger.filterLogType = LogType.Exception;
		try
		{
			v.Runtime.SpringBone.ReconstructSpringBone();
		}
		finally
		{
			Debug.unityLogger.filterLogType = filterLogType;
		}
	}

	private static string PlainName(string n)
	{
		while (n.EndsWith(" (Instance)"))
		{
			n = n.Substring(0, n.Length - 11);
		}
		return n;
	}

	private static List<Mat> ReadMaterials(string file)
	{
		if (string.IsNullOrEmpty(file) || !File.Exists(file))
		{
			return null;
		}
		string json;
		using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(file)))
		{
			if (binaryReader.ReadUInt32() != 1179937895)
			{
				return null;
			}
			binaryReader.ReadUInt32();
			binaryReader.ReadUInt32();
			int count = binaryReader.ReadInt32();
			binaryReader.ReadUInt32();
			json = Encoding.UTF8.GetString(binaryReader.ReadBytes(count));
		}
		JsonNode self = json.ParseAsJson();
		List<Mat> list = new List<Mat>();
		if (!self.TryGet("materials", out var found))
		{
			return list;
		}
		foreach (JsonNode item in found.ArrayItems())
		{
			Mat mat = new Mat
			{
				name = (item.TryGet("name", out var found2) ? found2.GetString() : ""),
				alphaMode = (item.TryGet("alphaMode", out var found3) ? found3.GetString() : null)
			};
			if (item.TryGet("doubleSided", out var found4))
			{
				mat.doubleSided = found4.GetBoolean();
			}
			list.Add(mat);
		}
		if (self.TryGet("extensions", out var found5) && found5.TryGet("VRM", out var found6) && found6.TryGet("materialProperties", out var found7))
		{
			int num = 0;
			foreach (JsonNode item2 in found7.ArrayItems())
			{
				if (num < list.Count && item2.TryGet("renderQueue", out var found8))
				{
					list[num].queue = found8.GetInt32();
				}
				num++;
			}
		}
		return list;
	}

	public static void Hide(GameObject model, Dictionary<string, Look> known)
	{
		if (known == null)
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = model.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			Mesh mesh = null;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (!skinnedMeshRenderer.sharedMesh)
				{
					break;
				}
				if (j >= skinnedMeshRenderer.sharedMesh.subMeshCount)
				{
					break;
				}
				if ((bool)sharedMaterials[j] && known.TryGetValue(PlainName(sharedMaterials[j].name), out var value) && value == Look.Hidden)
				{
					mesh = (mesh ? mesh : UnityEngine.Object.Instantiate(skinnedMeshRenderer.sharedMesh));
					mesh.SetTriangles(new int[0], j);
				}
			}
			if ((bool)mesh)
			{
				skinnedMeshRenderer.sharedMesh = mesh;
			}
		}
	}

	public static void FixMaterials(GameObject model, string file, Dictionary<string, Look> known = null)
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		Renderer[] componentsInChildren = model.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if ((bool)material && (bool)material.shader && material.shader.name == "Universal Render Pipeline/Lit")
				{
					hashSet.Add(material);
				}
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		List<Mat> list = null;
		int num = 0;
		try
		{
			list = ReadMaterials(file);
		}
		catch (Exception e)
		{
			ModBehaviour.LogOnce("reading the model's materials", e);
		}
		Shader shader = Shader.Find("VRM10/Universal Render Pipeline/MToon10");
		List<Material> list2 = new List<Material>();
		int num2 = 0;
		foreach (Material item in hashSet)
		{
			string name = PlainName(item.name);
			Mat mat = list?.Find((Mat x) => PlainName(x.name) == name);
			if (mat != null)
			{
				num++;
			}
			int num3 = mat?.queue ?? 0;
			string text = mat?.alphaMode;
			float num4;
			if (text == "BLEND" || num3 >= 2900)
			{
				num4 = 2f;
			}
			else
			{
				num4 = ((text == "MASK" || num3 >= 2450) ? 1f : 0f);
			}
			if (known != null)
			{
				num4 = ((!known.TryGetValue(name, out var value)) ? 0f : (value switch
				{
					Look.Clear => 2f, 
					Look.CutOut => 1f, 
					_ => 0f, 
				}));
			}
			string text2 = name.ToUpperInvariant();
			bool flag = num4 > 0f && !text2.Contains("SKIN") && !text2.Contains("FACE") && !text2.Contains("EYE");
			bool flag2 = (mat != null && mat.doubleSided) || (flag && known == null) || name == "羽";
			Texture texture = item.GetTexture("_BaseMap");
			int num5;
			if (!texture && item.HasProperty("_EmissionMap"))
			{
				num5 = (((bool)item.GetTexture("_EmissionMap")) ? 1 : 0);
				if (num5 != 0)
				{
					texture = item.GetTexture("_EmissionMap");
				}
			}
			else
			{
				num5 = 0;
			}
			Texture texture2 = item.GetTexture("_BumpMap");
			Vector2 textureScale = item.GetTextureScale("_BaseMap");
			Vector2 textureOffset = item.GetTextureOffset("_BaseMap");
			Color value2 = ((num5 != 0) ? Color.white : item.GetColor("_BaseColor"));
			float value3 = (item.HasProperty("_BumpScale") ? item.GetFloat("_BumpScale") : 1f);
			if (!shader)
			{
				item.SetTexture("_BaseMap", texture);
				item.SetColor("_BaseColor", value2);
				item.SetColor("_EmissionColor", Color.black);
				item.SetFloat("_Metallic", 0f);
				item.SetFloat("_Smoothness", 0.1f);
				if (num4 > 0f)
				{
					item.SetFloat("_AlphaClip", 1f);
					item.SetFloat("_Cutoff", 0.4f);
					item.EnableKeyword("_ALPHATEST_ON");
					item.renderQueue = 2450;
				}
				continue;
			}
			item.shaderKeywords = new string[0];
			item.shader = shader;
			item.SetOverrideTag("RenderType", "");
			item.renderQueue = -1;
			item.SetTexture("_MainTex", texture);
			item.SetTextureScale("_MainTex", textureScale);
			item.SetTextureOffset("_MainTex", textureOffset);
			item.SetTexture("_BumpMap", texture2);
			item.SetFloat("_BumpScale", value3);
			item.SetTexture("_EmissionMap", null);
			item.SetColor("_EmissionColor", Color.black);
			value2.a = 1f;
			item.SetColor("_Color", value2);
			item.SetColor("_ShadeColor", new Color(0.86f, 0.83f, 0.9f));
			item.SetColor("_OutlineColor", new Color(0.3f, 0.25f, 0.3f));
			item.SetFloat("_OutlineWidthMode", 1f);
			item.SetFloat("_AlphaMode", num4);
			item.SetFloat("_DoubleSided", flag2 ? 1f : 0f);
			if (num4 > 0f)
			{
				num2++;
			}
			list2.Add(item);
		}
		if (list2.Count > 0)
		{
			foreach (Material item2 in list2)
			{
				myUtils.instance.SwapToRealToon(new Material[1] { item2 });
			}
		}
		ModBehaviour.Log("guest materials: " + hashSet.Count + " plain ones redrawn, " + num + " found in the file, " + num2 + " with clear parts" + ((list == null) ? ", file not read" : "") + "; now " + string.Join("/", hashSet.Select((Material m) => m.shader.name).Distinct()));
	}
}
