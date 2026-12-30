// Ghosts.cs (Remilia): Afterimages.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UniVRM10;

namespace RemiliaScarlet;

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
	}

	private readonly SkinnedMeshRenderer[] sourceMeshes;

	private readonly Copy[] copies;

	private readonly bool toon;

	private readonly bool ready;

	private float until;

	private float interval;

	private float next;

	private float life = 0.32f;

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
				go = new GameObject("remilia afterimage"),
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
			if (!(copy.age >= life))
			{
				copy.age += dt;
				if (copy.age >= life)
				{
					copy.go.SetActive(value: false);
				}
				else
				{
					Fade(copy, 1f - copy.age / life);
				}
			}
		}
		if (!(Time.time > until) && !(Time.time < next))
		{
			next = Time.time + interval;
			Stamp();
		}
	}

	public void Stamp()
	{
		if (!ready)
		{
			return;
		}
		Copy copy = copies[0];
		Copy[] array = copies;
		foreach (Copy copy2 in array)
		{
			if (copy2.age > copy.age)
			{
				copy = copy2;
			}
		}
		for (int j = 0; j < sourceMeshes.Length; j++)
		{
			bool flag = (bool)sourceMeshes[j] && sourceMeshes[j].enabled && sourceMeshes[j].gameObject.activeInHierarchy;
			copy.shown[j].enabled = flag;
			if (flag)
			{
				sourceMeshes[j].BakeMesh(copy.mesh[j]);
				copy.tr[j].SetPositionAndRotation(sourceMeshes[j].transform.position, sourceMeshes[j].transform.rotation);
			}
		}
		copy.age = 0f;
		Fade(copy, 1f);
		copy.go.SetActive(value: true);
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
				Object.Destroy(copy.go);
			}
			Mesh[] mesh = copy.mesh;
			for (int j = 0; j < mesh.Length; j++)
			{
				Object.Destroy(mesh[j]);
			}
			Object.Destroy(copy.mat);
		}
	}
}
