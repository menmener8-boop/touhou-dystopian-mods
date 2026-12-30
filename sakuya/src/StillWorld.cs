// StillWorld.cs (Sakuya): Stopped time.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SakuyaIzayoi;

[Extra("enemies held in stopped time")]
public class StillWorld
{
	private class HeldProjectile
	{
		public SpawnObjMgr shot;

		public Transform transform;

		public Vector3 position;

		public Quaternion rotation;

		public Vector3 velocity;

		public Vector3 rotationSpeed;

		public float speed;

		public bool tracesTarget;

		public bool staysOut;

		public Collider[] colliders;

		public ParticleSystem[] particles;

		public Rigidbody body;
	}

	private const float Reach = 70f;

	private const float LookEvery = 0.15f;

	private readonly Transform player;

	private readonly Scene poolScene;

	private readonly int enemyMask;

	private readonly Action beginClocks;

	private readonly Action pauseNewClocks;

	private readonly Action releaseClocks;

	private readonly List<HeldEnemy> enemies = new List<HeldEnemy>();

	private readonly List<HeldProjectile> projectiles = new List<HeldProjectile>();

	private readonly HashSet<UnityEngine.Object> known = new HashSet<UnityEngine.Object>();

	private readonly Collider[] near = new Collider[256];

	private readonly List<GameObject> roots = new List<GameObject>(1024);

	private readonly Stopwatch watch = new Stopwatch();

	private float nextLook;

	public bool IsHolding { get; private set; }

	public StillWorld(Transform player, Scene poolScene, int enemyMask, Action beginClocks, Action pauseNewClocks, Action releaseClocks)
	{
		this.player = player;
		this.poolScene = poolScene;
		this.enemyMask = enemyMask;
		this.beginClocks = beginClocks;
		this.pauseNewClocks = pauseNewClocks;
		this.releaseClocks = releaseClocks;
	}

	public void Begin()
	{
		if (!IsHolding)
		{
			IsHolding = true;
			Guard.Run("boss countdowns in stopped time", beginClocks);
			Look();
			ModBehaviour.Log("held " + enemies.Count + " enemies and " + projectiles.Count + " projectiles in " + watch.Elapsed.TotalMilliseconds.ToString("0.0") + " ms");
		}
	}

	public void Update()
	{
		if (IsHolding && Time.time >= nextLook)
		{
			Guard.Run("boss countdowns in stopped time", pauseNewClocks);
			Look();
		}
	}

	private void Look()
	{
		watch.Restart();
		nextLook = Time.time + 0.15f;
		foreach (HeldEnemy enemy in enemies)
		{
			enemy.PauseTweens();
		}
		int num = Physics.OverlapSphereNonAlloc(player.position, 70f, near, enemyMask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			AIUnitMgr componentInParent = near[i].GetComponentInParent<AIUnitMgr>();
			if ((bool)componentInParent && !known.Contains(componentInParent) && GameWorld.IsAlive(componentInParent))
			{
				known.Add(componentInParent);
				enemies.Add(HeldEnemy.Prepare(componentInParent));
				enemies[enemies.Count - 1].Hold();
			}
		}
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			LookForShots(SceneManager.GetSceneAt(j));
		}
		LookForShots(poolScene);
		watch.Stop();
	}

	private void LookForShots(Scene scene)
	{
		if (!scene.IsValid() || !scene.isLoaded)
		{
			return;
		}
		roots.Clear();
		scene.GetRootGameObjects(roots);
		foreach (GameObject root in roots)
		{
			if (root.activeSelf && !known.Contains(root) && root.TryGetComponent<SpawnObjMgr>(out var component) && component.isInited)
			{
				known.Add(root);
				Hold(component);
			}
		}
		roots.Clear();
	}

	private void Hold(SpawnObjMgr shot)
	{
		Transform sender = shot.GetSender();
		if ((bool)sender && !(sender == player) && sender.gameObject.layer == 9)
		{
			HeldProjectile heldProjectile = new HeldProjectile
			{
				shot = shot,
				transform = shot.transform,
				position = shot.transform.position,
				rotation = shot.transform.rotation,
				speed = shot.speed,
				rotationSpeed = shot.rotationSpeed,
				tracesTarget = shot.traceTarget,
				staysOut = (shot.noAutoRelease && !KeptShots.All.Contains(shot)),
				body = shot.GetComponent<Rigidbody>(),
				colliders = Array.FindAll(shot.GetComponentsInChildren<Collider>(), (Collider c) => c.enabled),
				particles = shot.GetComponentsInChildren<ParticleSystem>()
			};
			projectiles.Add(heldProjectile);
			shot.speed = 0f;
			shot.rotationSpeed = Vector3.zero;
			shot.traceTarget = false;
			shot.noAutoRelease = true;
			Collider[] colliders = heldProjectile.colliders;
			for (int num = 0; num < colliders.Length; num++)
			{
				colliders[num].enabled = false;
			}
			ParticleSystem[] particles = heldProjectile.particles;
			for (int num = 0; num < particles.Length; num++)
			{
				particles[num].Pause(withChildren: false);
			}
			if ((bool)heldProjectile.body && !heldProjectile.body.isKinematic)
			{
				heldProjectile.velocity = heldProjectile.body.velocity;
				heldProjectile.body.velocity = Vector3.zero;
			}
			DOTween.Pause(heldProjectile.transform);
		}
	}

	public void HoldInPlace()
	{
		if (!IsHolding)
		{
			return;
		}
		foreach (HeldEnemy enemy in enemies)
		{
			enemy.KeepInPlace();
		}
		foreach (HeldProjectile projectile in projectiles)
		{
			if ((bool)projectile.shot && projectile.shot.gameObject.activeSelf)
			{
				HeldEnemy.Pin(projectile.transform, projectile.position, projectile.rotation);
				if ((bool)projectile.body && !projectile.body.isKinematic && projectile.body.velocity != Vector3.zero)
				{
					projectile.body.velocity = Vector3.zero;
				}
			}
		}
	}

	public void Release()
	{
		if (!IsHolding)
		{
			return;
		}
		IsHolding = false;
		known.Clear();
		Guard.Undo("boss countdowns in stopped time", releaseClocks);
		foreach (HeldEnemy enemy in enemies)
		{
			Guard.Undo("enemies held in stopped time", enemy.Release);
		}
		foreach (HeldProjectile projectile in projectiles)
		{
			Guard.Undo("enemies held in stopped time", () =>
			{
				Release(projectile);
			});
		}
		enemies.Clear();
		projectiles.Clear();
	}

	private static void Release(HeldProjectile projectile)
	{
		if (!projectile.shot)
		{
			return;
		}
		projectile.shot.speed = projectile.speed;
		projectile.shot.rotationSpeed = projectile.rotationSpeed;
		projectile.shot.traceTarget = projectile.tracesTarget;
		projectile.shot.noAutoRelease = projectile.staysOut;
		Collider[] colliders = projectile.colliders;
		foreach (Collider collider in colliders)
		{
			if ((bool)collider)
			{
				collider.enabled = true;
			}
		}
		if (!projectile.shot.gameObject.activeSelf)
		{
			return;
		}
		ParticleSystem[] particles = projectile.particles;
		foreach (ParticleSystem particleSystem in particles)
		{
			if ((bool)particleSystem)
			{
				particleSystem.Play(withChildren: false);
			}
		}
		if ((bool)projectile.body && !projectile.body.isKinematic)
		{
			projectile.body.velocity = projectile.velocity;
		}
		DOTween.Play(projectile.transform);
	}
}
