// CutOuts.cs (Remilia): Impact frames of the ultimates.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RemiliaScarlet;

[Extra("impact frames of the ultimates")]
public class CutOuts
{
	private class Part
	{
		public Mesh baked;

		public readonly Transform[] tr = new Transform[5];

		public readonly MeshFilter[] filter = new MeshFilter[5];

		public readonly MeshRenderer[] shown = new MeshRenderer[5];

		public Vector3 pos;

		public Quaternion rot;

		public Vector3 scale;

		public bool hers;
	}

	private const int MostParts = 60;

	private const int Copies = 5;

	private readonly Fx fx;

	private readonly Transform holder;

	private readonly Func<Transform> her;

	private readonly Action<Vector3, float, List<Transform>> others;

	private readonly List<Part> parts = new List<Part>();

	private readonly List<Transform> found = new List<Transform>();

	private readonly List<Renderer> looks = new List<Renderer>();

	private Material[] solid = new Material[0];

	private int used;

	public CutOuts(Fx fx, Transform parent, Func<Transform> her, Action<Vector3, float, List<Transform>> others)
	{
		this.fx = fx;
		this.her = her;
		this.others = others;
		holder = new GameObject("cut-outs").transform;
		holder.SetParent(parent, worldPositionStays: false);
		fx.cutOut = (Vector3 at, float reach) =>
		{
			Guard.Run("impact frames of the ultimates", () =>
			{
				Cut(at, reach);
			});
		};
		fx.showCutOuts = (Color hers, Color theirs, Color edge) =>
		{
			Guard.Run("impact frames of the ultimates", () =>
			{
				Show(hers, theirs, edge);
			});
		};
		fx.putCutOutsAway = () =>
		{
			Guard.Run("impact frames of the ultimates", PutAway);
		};
	}

	private void Cut(Vector3 at, float reach)
	{
		PutAway();
		Transform transform = her();
		if ((bool)transform)
		{
			Take(transform, hers: true);
		}
		found.Clear();
		others(at, reach, found);
		for (int i = 0; i < found.Count && i < 8; i++)
		{
			Take(found[i], hers: false);
		}
	}

	private void Take(Transform body, bool hers)
	{
		looks.Clear();
		body.GetComponentsInChildren(includeInactive: false, looks);
		foreach (Renderer look in looks)
		{
			if (used >= 60 || !look.enabled || !look.isVisible)
			{
				continue;
			}
			SkinnedMeshRenderer skinnedMeshRenderer = look as SkinnedMeshRenderer;
			MeshFilter meshFilter = (skinnedMeshRenderer ? null : look.GetComponent<MeshFilter>());
			Mesh mesh;
			if ((bool)skinnedMeshRenderer)
			{
				mesh = skinnedMeshRenderer.sharedMesh;
			}
			else
			{
				mesh = (meshFilter ? meshFilter.sharedMesh : null);
			}
			if ((bool)mesh && (bool)look.sharedMaterial && ((bool)skinnedMeshRenderer || look.sharedMaterial.renderQueue <= 2600))
			{
				Part part = ((used < parts.Count) ? parts[used] : Make());
				used++;
				part.hers = hers;
				part.pos = look.transform.position;
				part.rot = look.transform.rotation;
				part.scale = Vector3.one;
				if ((bool)skinnedMeshRenderer)
				{
					skinnedMeshRenderer.BakeMesh(part.baked);
					mesh = part.baked;
				}
				else
				{
					part.scale = look.transform.lossyScale;
				}
				for (int i = 0; i < 5; i++)
				{
					part.filter[i].sharedMesh = mesh;
					part.shown[i].sharedMaterials = Solid(mesh.subMeshCount);
				}
			}
		}
	}

	private Material[] Solid(int count)
	{
		if (solid.Length != count)
		{
			solid = new Material[count];
			for (int i = 0; i < count; i++)
			{
				solid[i] = fx.CutOutMaterial;
			}
		}
		return solid;
	}

	private Part Make()
	{
		Part part = new Part
		{
			baked = new Mesh()
		};
		part.baked.MarkDynamic();
		for (int i = 0; i < 5; i++)
		{
			GameObject gameObject = new GameObject("cut-out");
			gameObject.transform.SetParent(holder, worldPositionStays: false);
			part.tr[i] = gameObject.transform;
			part.filter[i] = gameObject.AddComponent<MeshFilter>();
			part.shown[i] = gameObject.AddComponent<MeshRenderer>();
			part.shown[i].shadowCastingMode = ShadowCastingMode.Off;
			part.shown[i].receiveShadows = false;
			gameObject.SetActive(value: false);
		}
		parts.Add(part);
		return part;
	}

	private void Show(Color hers, Color theirs, Color edge)
	{
		Vector3 cameraPosition = this.fx.cameraPosition;
		Vector3 vector = this.fx.cameraRotation * Vector3.right * this.fx.EdgeWidth;
		Vector3 vector2 = this.fx.cameraRotation * Vector3.up * this.fx.EdgeWidth;
		for (int i = 0; i < used; i++)
		{
			Part part = parts[i];
			float num = this.fx.FlattenBy((part.pos - cameraPosition).magnitude);
			for (int j = 0; j < 5; j++)
			{
				bool flag = j > 0;
				Vector3 vector3 = j switch
				{
					4 => -vector - vector2, 
					3 => vector2 - vector, 
					2 => vector - vector2, 
					1 => vector + vector2, 
					_ => Vector3.zero, 
				};
				part.tr[j].SetPositionAndRotation(cameraPosition + (part.pos - cameraPosition) * num + vector3, part.rot);
				part.tr[j].localScale = part.scale * num;
				part.shown[j].sortingOrder = this.fx.CutOutPlace(part.hers, flag);
				Fx fx = this.fx;
				MeshRenderer r = part.shown[j];
				Color c;
				if (flag)
				{
					c = edge;
				}
				else
				{
					c = (part.hers ? hers : theirs);
				}
				fx.Paint(r, c, 1f, 1f);
				if (!part.tr[j].gameObject.activeSelf)
				{
					part.tr[j].gameObject.SetActive(value: true);
				}
			}
		}
	}

	private void PutAway()
	{
		for (int i = 0; i < used; i++)
		{
			Transform[] tr = parts[i].tr;
			foreach (Transform transform in tr)
			{
				if ((bool)transform)
				{
					transform.gameObject.SetActive(value: false);
				}
			}
		}
		used = 0;
	}

	public void Dispose()
	{
		fx.cutOut = null;
		fx.showCutOuts = null;
		fx.putCutOutsAway = null;
		foreach (Part part in parts)
		{
			UnityEngine.Object.Destroy(part.baked);
		}
		if ((bool)holder)
		{
			UnityEngine.Object.Destroy(holder.gameObject);
		}
	}
}
