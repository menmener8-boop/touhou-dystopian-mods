// Ghosts.cs (Sakuya): Afterimages.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UniVRM10;

namespace SakuyaIzayoi;

[Extra("afterimages")]
public class Ghosts
{
	private class Copy
	{
		public GameObject go;

		public Transform[] tr;

		public Mesh[] mesh;

		public Renderer[] shown;

		public Material mat;

		public float age = 9f;

		public float life = 0.32f;
	}

	private const float Short = 0.32f;

	private const float Long = 0.62f;

	private const float SilverEvery = 0.12f;

	private static readonly string[] tints = new string[4] { "_MainColor", "_BaseColor", "_Color", "_TintColor" };

	private readonly SkinnedMeshRenderer[] sourceMeshes;

	private readonly Copy[] copies;

	private readonly bool toon;

	private readonly bool ready;

	private float until;

	private float interval;

	private float next;

	private float silverUntil;

	private Color[] usual;

	private readonly string tint;

	public Ghosts(Vrm10Instance model, Material look, Transform parent, int count)
	{
		if (!model || !look)
		{
			return;
		}
		List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
		SkinnedMeshRenderer[] componentsInChildren = model.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.enabled && (bool)skinnedMeshRenderer.sharedMesh)
			{
				list.Add(skinnedMeshRenderer);
			}
		}
		sourceMeshes = list.ToArray();
		toon = look.shader.name.Contains("RealToon");
		copies = new Copy[count];
		for (int j = 0; j < count; j++)
		{
			Copy copy = (copies[j] = new Copy
			{
				go = new GameObject("sakuya afterimage"),
				tr = new Transform[sourceMeshes.Length],
				mesh = new Mesh[sourceMeshes.Length],
				shown = new Renderer[sourceMeshes.Length],
				mat = new Material(look)
			});
			copy.go.transform.SetParent(parent, worldPositionStays: false);
			for (int k = 0; k < sourceMeshes.Length; k++)
			{
				GameObject gameObject = new GameObject("part");
				gameObject.transform.SetParent(copy.go.transform, worldPositionStays: false);
				copy.tr[k] = gameObject.transform;
				copy.mesh[k] = new Mesh();
				copy.mesh[k].MarkDynamic();
				gameObject.AddComponent<MeshFilter>().sharedMesh = copy.mesh[k];
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				copy.shown[k] = meshRenderer;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
				Material[] array = new Material[sourceMeshes[k].sharedMesh.subMeshCount];
				for (int l = 0; l < array.Length; l++)
				{
					array[l] = copy.mat;
				}
				meshRenderer.sharedMaterials = array;
			}
			copy.go.SetActive(value: false);
		}
		ready = sourceMeshes.Length != 0;
		tint = Array.Find(tints, (string name) => look.HasProperty(name));
		if (tint != null)
		{
			usual = new Color[2]
			{
				look.GetColor(tint),
				new Color(0.8f, 0.88f, 1f, look.GetColor(tint).a)
			};
		}
	}

	private static float Shown(Copy c)
	{
		return (1f - c.age / c.life) * ((c.life == 0.62f) ? (Mathf.Clamp01(c.age / 0.14f) * 0.8f) : 1f);
	}

	public void LeaveSilver()
	{
		if (Time.time > silverUntil + 0.12f)
		{
			next = Time.time;
		}
		silverUntil = Time.time + 0.05f;
	}

	public void StartTrail(float seconds, float gap)
	{
		until = Time.time + seconds;
		interval = Mathf.Max(0.07f, gap);
		next = Time.time;
	}

	public void Update(float dt)
	{
		if (!ready)
		{
			return;
		}
		Copy[] array = copies;
		foreach (Copy copy in array)
		{
			if (!(copy.age >= copy.life))
			{
				copy.age += dt;
				if (copy.age >= copy.life)
				{
					copy.go.SetActive(value: false);
				}
				else
				{
					Fade(copy, Shown(copy));
				}
			}
		}
		bool flag = Time.time <= silverUntil;
		if ((!flag && Time.time > until) || Time.time < next)
		{
			return;
		}
		next = Time.time + (flag ? 0.12f : interval);
		Copy copy2 = copies[0];
		array = copies;
		foreach (Copy copy3 in array)
		{
			if (copy3.age > copy2.age)
			{
				copy2 = copy3;
			}
		}
		for (int j = 0; j < sourceMeshes.Length; j++)
		{
			bool flag2 = (bool)sourceMeshes[j] && sourceMeshes[j].enabled && sourceMeshes[j].gameObject.activeInHierarchy;
			copy2.shown[j].enabled = flag2;
			if (flag2)
			{
				sourceMeshes[j].BakeMesh(copy2.mesh[j]);
				copy2.tr[j].SetPositionAndRotation(sourceMeshes[j].transform.position, sourceMeshes[j].transform.rotation);
			}
		}
		copy2.age = 0f;
		copy2.life = (flag ? 0.62f : 0.32f);
		if (tint != null)
		{
			copy2.mat.SetColor(tint, usual[flag ? 1u : 0u]);
		}
		Fade(copy2, 1f);
		copy2.go.SetActive(value: true);
	}

	private void Fade(Copy c, float x)
	{
		if (toon)
		{
			c.mat.SetFloat("_Cutout", (1f - x) / 2f + 0.5f);
			c.mat.SetFloat("_Opacity", x);
		}
		else
		{
			c.mat.SetFloat("_Alpha", x);
		}
	}

	public void Dispose()
	{
		if (copies == null)
		{
			return;
		}
		Copy[] array = copies;
		foreach (Copy copy in array)
		{
			if ((bool)copy.go)
			{
				UnityEngine.Object.Destroy(copy.go);
			}
			Mesh[] mesh = copy.mesh;
			for (int j = 0; j < mesh.Length; j++)
			{
				UnityEngine.Object.Destroy(mesh[j]);
			}
			UnityEngine.Object.Destroy(copy.mat);
		}
	}
}
