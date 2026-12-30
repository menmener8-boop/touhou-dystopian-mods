// CompanionOrb.cs (Reimu): The great yin-yang orb of the ultimate.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ReimuHakurei;

[Extra("great orb of the companion")]
public class CompanionOrb
{
	private class Storm
	{
		public Transform body;

		public float age;

		public float size;
	}

	private const string Card = "ReimuBomb";

	private const string OrbPicture = "yinyang";

	public const float OrbSeconds = 4.6f;

	public const float StormRadius = 4f;

	private readonly List<Storm> storms = new List<Storm>();

	private int next;

	private readonly List<ParticleSystem> steady = new List<ParticleSystem>();

	private readonly List<ParticleSystem> restless = new List<ParticleSystem>();

	private static readonly Vector3 OutOfSight = new Vector3(0f, -900f, 0f);

	private float warming;

	public Transform Body { get; private set; }

	public float Radius => 0.48f;

	public static CompanionOrb Borrow(Transform vault, Transform stage)
	{
		SpwanPrefab spawnPrefab = myConfigMgr.instance.GetSpawnPrefab("ReimuBomb");
		Transform transform = (((bool)spawnPrefab && (bool)spawnPrefab.Value) ? spawnPrefab.Value.transform : null);
		if (!transform)
		{
			ModBehaviour.Log("great orb: the game has no ReimuBomb");
			return null;
		}
		List<Transform> source = transform.Cast<Transform>().ToList();
		Transform orb = source.FirstOrDefault(HasOrbPicture);
		Transform transform2 = (from p in source
			where p != orb
			orderby p.GetComponentsInChildren<ParticleSystem>(includeInactive: true).Length descending
			select p).FirstOrDefault();
		if (!orb || !transform2)
		{
			ModBehaviour.Log("great orb: ReimuBomb is built differently now");
			return null;
		}
		CompanionOrb companionOrb = new CompanionOrb
		{
			Body = Copy(orb, vault, stage)
		};
		ParticleSystem[] componentsInChildren = companionOrb.Body.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			(Stretch(particleSystem) ? companionOrb.steady : companionOrb.restless).Add(particleSystem);
		}
		for (int num2 = 0; num2 < 3; num2++)
		{
			companionOrb.storms.Add(new Storm
			{
				body = Copy(transform2, vault, stage)
			});
		}
		companionOrb.Warm();
		ModBehaviour.Log("great orb: hers is " + orb.name + ", then " + transform2.name);
		return companionOrb;
	}

	private static bool HasOrbPicture(Transform part)
	{
		Renderer[] componentsInChildren = part.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (!material)
				{
					continue;
				}
				if (!material.name.ToLowerInvariant().Contains("yinyang"))
				{
					if (!material.HasProperty("_MainTex"))
					{
						continue;
					}
					Texture texture = material.GetTexture("_MainTex");
					if ((object)texture == null || !texture.name.ToLowerInvariant().Contains("yinyang"))
					{
						continue;
					}
				}
				return true;
			}
		}
		return false;
	}

	private static Transform Copy(Transform part, Transform vault, Transform stage)
	{
		Transform transform = Object.Instantiate(part, vault);
		for (int i = 0; i < 4; i++)
		{
			Component[] componentsInChildren = transform.GetComponentsInChildren<Component>(includeInactive: true);
			foreach (Component component in componentsInChildren)
			{
				if (component is MonoBehaviour || component is Collider || component is Rigidbody || component is AudioSource)
				{
					Object.DestroyImmediate(component);
				}
			}
		}
		transform.name = "reimu " + part.name;
		transform.gameObject.SetActive(value: false);
		transform.SetParent(stage, worldPositionStays: false);
		return transform;
	}

	private static bool Stretch(ParticleSystem part)
	{
		ParticleSystem.MainModule main = part.main;
		bool flag = main.startLifetime.constantMax >= main.duration * 0.9f;
		main.duration = 4.6f;
		if (flag)
		{
			main.startLifetime = 4.6f;
		}
		return flag;
	}

	public void Hold(bool held)
	{
		foreach (ParticleSystem item in steady)
		{
			if ((bool)item)
			{
				ParticleSystem.MainModule main = item.main;
				main.simulationSpeed = (held ? 0.02f : 1f);
			}
		}
		foreach (ParticleSystem item2 in restless)
		{
			if ((bool)item2)
			{
				ParticleSystem.MainModule main2 = item2.main;
				main2.loop = held;
			}
		}
	}

	private void Warm()
	{
		Body.position = OutOfSight;
		Body.localScale = Vector3.one * 0.01f;
		Body.gameObject.SetActive(value: true);
		foreach (Storm storm in storms)
		{
			_ = storm;
			Burst(OutOfSight, 0.01f);
		}
		warming = 0.4f;
	}

	public Transform Take()
	{
		warming = 0f;
		return Body;
	}

	public void Burst(Vector3 ground, float radius)
	{
		Storm storm = storms[next++ % storms.Count];
		storm.age = 0f;
		storm.size = radius / 4f;
		storm.body.position = ground;
		storm.body.rotation = Quaternion.identity;
		storm.body.gameObject.SetActive(value: false);
		storm.body.gameObject.SetActive(value: true);
		Grow(storm);
		ParticleSystem[] componentsInChildren = storm.body.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem obj in componentsInChildren)
		{
			obj.Clear(withChildren: false);
			obj.Play(withChildren: false);
		}
	}

	public void Update(float dt)
	{
		if (warming > 0f && (warming -= dt) <= 0f && (bool)Body)
		{
			Body.gameObject.SetActive(value: false);
		}
		foreach (Storm storm in storms)
		{
			if ((bool)storm.body && storm.body.gameObject.activeSelf)
			{
				storm.age += dt;
				Grow(storm);
				if (storm.age > 1.7f)
				{
					storm.body.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private static void Grow(Storm one)
	{
		one.body.localScale = Vector3.one * (one.size * Mathf.Lerp(0.4f, 1f, Mathf.Clamp01((one.age - 0.1f) / 0.6f)));
	}

	public void Hide()
	{
		if ((bool)Body)
		{
			Body.gameObject.SetActive(value: false);
		}
		foreach (Storm storm in storms)
		{
			if ((bool)storm.body)
			{
				storm.body.gameObject.SetActive(value: false);
			}
		}
	}
}
