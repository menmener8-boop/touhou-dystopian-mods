// SlowWorld.cs (Sakuya): Slowed time.
using System;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using Invector.vCharacterController.AI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SakuyaIzayoi;

[Extra("slowed time")]
internal class SlowWorld
{
	private class Mover
	{
		public Transform transform;

		public Vector3 position;

		public Quaternion rotation;

		public void HoldBack(float speed)
		{
			Vector3 vector = transform.position;
			Quaternion b = transform.rotation;
			if ((vector - position).sqrMagnitude < 6.25f)
			{
				vector = Vector3.Lerp(position, vector, speed);
				b = Quaternion.Slerp(rotation, b, speed);
				transform.SetPositionAndRotation(vector, b);
			}
			position = vector;
			rotation = b;
		}
	}

	private class SlowEnemy : Mover
	{
		public AIUnitMgr unit;

		public Animator animator;

		public float usual = 1f;

		public float given;
	}

	private class SlowShot : Mover
	{
		public SpawnObjMgr shot;

		public bool staysOut;

		public ParticleSystem[] particles;

		public float[] usual;
	}

	private const float Reach = 70f;

	private const float LookEvery = 0.05f;

	private const float Leap = 2.5f;

	private const float Unhurt = 0.99f;

	private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly FieldInfo[] trickMoments = Moments(typeof(AITrickMgr), "trickStartTime", "commonCDEndTime", "nextValidStaggerResistanceTime", "lastStaggerResistanceTime");

	private static readonly FieldInfo[] moveMoments = Moments(typeof(AIMoveMgr), "nextMoveUpdateTime", "wanderCDEndTime", "wanderTimeoutTime", "lastMoveStartTime");

	private static readonly FieldInfo[] bodyMoments = Moments(typeof(vControlAICombat), "staggerEndTime", "freezeEndTime", "_attackTime", "_tryBlockTime", "_blockingTime");

	private static readonly FieldInfo patience = typeof(AITrickMgr).GetField("releaseTimeoutTimer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo cooldowns = typeof(AITrickMgr).GetField("nextReleaseTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly Transform player;

	private readonly Scene poolScene;

	private readonly int enemyMask;

	private readonly List<SlowEnemy> enemies = new List<SlowEnemy>();

	private readonly List<SlowShot> shots = new List<SlowShot>();

	private readonly HashSet<UnityEngine.Object> known = new HashSet<UnityEngine.Object>();

	private readonly Collider[] near = new Collider[256];

	private readonly List<GameObject> roots = new List<GameObject>(1024);

	private float speed = 1f;

	private float nextLook;

	private bool slow;

	private static FieldInfo[] Moments(Type type, params string[] names)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		foreach (string name in names)
		{
			Type type2 = type;
			while (type2 != null)
			{
				FieldInfo field = type2.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null && field.FieldType == typeof(float))
				{
					list.Add(field);
					break;
				}
				type2 = type2.BaseType;
			}
		}
		return list.ToArray();
	}

	public SlowWorld(Transform player, Scene poolScene, int enemyMask)
	{
		this.player = player;
		this.poolScene = poolScene;
		this.enemyMask = enemyMask;
	}

	public void Begin(float speed)
	{
		if (slow)
		{
			Release();
		}
		slow = true;
		this.speed = speed;
		Look();
		ModBehaviour.Log("slowed " + enemies.Count + " enemies and " + shots.Count + " projectiles to " + (speed * 100f).ToString("0") + " %; " + (trickMoments.Length + moveMoments.Length + bodyMoments.Length) + " of 13 moments found");
	}

	public void Update()
	{
		if (slow && Time.time >= nextLook)
		{
			Look();
		}
	}

	private void Look()
	{
		nextLook = Time.time + 0.05f;
		int num = Physics.OverlapSphereNonAlloc(player.position, 70f, near, enemyMask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			AIUnitMgr componentInParent = near[i].GetComponentInParent<AIUnitMgr>();
			if ((bool)componentInParent && !known.Contains(componentInParent) && GameWorld.IsAlive(componentInParent))
			{
				known.Add(componentInParent);
				Animator animator = componentInParent.controlAICombat.animator;
				enemies.Add(new SlowEnemy
				{
					unit = componentInParent,
					transform = componentInParent.transform,
					position = componentInParent.transform.position,
					rotation = componentInParent.transform.rotation,
					animator = animator,
					usual = (((bool)animator && animator.speed > 0.99f) ? animator.speed : 1f)
				});
			}
		}
		foreach (SlowEnemy enemy in enemies)
		{
			PaceTweens(enemy.transform, speed);
		}
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			LookForShots(SceneManager.GetSceneAt(j));
		}
		LookForShots(poolScene);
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
				Slow(component);
			}
		}
		roots.Clear();
	}

	private void Slow(SpawnObjMgr shot)
	{
		Transform sender = shot.GetSender();
		if ((bool)sender && !(sender == player) && sender.gameObject.layer == 9)
		{
			known.Add(shot.gameObject);
			SlowShot slowShot = new SlowShot
			{
				shot = shot,
				transform = shot.transform,
				position = shot.transform.position,
				rotation = shot.transform.rotation,
				staysOut = shot.noAutoRelease,
				particles = shot.GetComponentsInChildren<ParticleSystem>()
			};
			slowShot.usual = new float[slowShot.particles.Length];
			for (int i = 0; i < slowShot.particles.Length; i++)
			{
				ParticleSystem.MainModule main = slowShot.particles[i].main;
				slowShot.usual[i] = main.simulationSpeed;
				main.simulationSpeed = slowShot.usual[i] * speed;
			}
			if (!shot.noAutoRelease)
			{
				KeptShots.All.Add(shot);
			}
			shot.noAutoRelease = true;
			PaceTweens(slowShot.transform, speed);
			shots.Add(slowShot);
		}
	}

	private static void PaceTweens(Transform of, float speed)
	{
		if (!of)
		{
			return;
		}
		List<Tween> list = DOTween.TweensByTarget(of);
		if (list == null)
		{
			return;
		}
		foreach (Tween item in list)
		{
			item.timeScale = speed;
		}
	}

	public void HoldBack()
	{
		if (!slow)
		{
			return;
		}
		float later = Time.deltaTime * (1f - speed);
		for (int num = enemies.Count - 1; num >= 0; num--)
		{
			SlowEnemy slowEnemy = enemies[num];
			if (!GameWorld.IsAlive(slowEnemy.unit))
			{
				enemies.RemoveAt(num);
				GiveBack(slowEnemy);
			}
			else
			{
				slowEnemy.HoldBack(speed);
				Slow(slowEnemy);
				Postpone(slowEnemy.unit, later);
			}
		}
		for (int num2 = shots.Count - 1; num2 >= 0; num2--)
		{
			SlowShot slowShot = shots[num2];
			if (!slowShot.shot || !slowShot.shot.gameObject.activeSelf)
			{
				shots.RemoveAt(num2);
				if ((bool)slowShot.shot)
				{
					known.Remove(slowShot.shot.gameObject);
					GiveBack(slowShot);
				}
			}
			else
			{
				slowShot.shot.noAutoRelease = true;
				slowShot.HoldBack(speed);
			}
		}
	}

	private void Slow(SlowEnemy enemy)
	{
		Animator animator = enemy.animator;
		if ((bool)animator && !Mathf.Approximately(animator.speed, enemy.given) && !(animator.speed < 0.99f))
		{
			enemy.usual = animator.speed;
			animator.speed = (enemy.given = enemy.usual * speed);
		}
	}

	private static void Postpone(AIUnitMgr unit, float later)
	{
		PutOff(unit.trickMgr, trickMoments, later);
		PutOff(unit.moveMgr, moveMoments, later);
		PutOff(unit.controlAICombat, bodyMoments, later);
		if (!unit.trickMgr)
		{
			return;
		}
		if (patience != null)
		{
			patience.SetValue(unit.trickMgr, Mathf.Max(0f, (float)patience.GetValue(unit.trickMgr) - later));
		}
		if (!(cooldowns != null) || !(cooldowns.GetValue(unit.trickMgr) is MyDic<int, float> myDic))
		{
			return;
		}
		foreach (int key in myDic.GetKeys())
		{
			myDic.dic[key] += later;
		}
	}

	private static void PutOff(object whose, FieldInfo[] moments, float later)
	{
		if (whose == null || (whose is UnityEngine.Object obj && !obj))
		{
			return;
		}
		foreach (FieldInfo fieldInfo in moments)
		{
			float num = (float)fieldInfo.GetValue(whose);
			if (num > 0f)
			{
				fieldInfo.SetValue(whose, num + later);
			}
		}
	}

	public void Release()
	{
		if (!slow)
		{
			return;
		}
		slow = false;
		known.Clear();
		foreach (SlowEnemy enemy in enemies)
		{
			Guard.Undo("slowed time", () =>
			{
				GiveBack(enemy);
			});
		}
		foreach (SlowShot shot in shots)
		{
			Guard.Undo("slowed time", () =>
			{
				GiveBack(shot);
			});
		}
		enemies.Clear();
		shots.Clear();
		KeptShots.All.Clear();
	}

	private static void GiveBack(SlowEnemy enemy)
	{
		if ((bool)enemy.animator && Mathf.Approximately(enemy.animator.speed, enemy.given))
		{
			enemy.animator.speed = enemy.usual;
		}
		PaceTweens(enemy.transform, 1f);
	}

	private static void GiveBack(SlowShot shot)
	{
		if (!shot.shot)
		{
			return;
		}
		KeptShots.All.Remove(shot.shot);
		shot.shot.noAutoRelease = shot.staysOut;
		for (int i = 0; i < shot.particles.Length; i++)
		{
			if ((bool)shot.particles[i])
			{
				ParticleSystem.MainModule main = shot.particles[i].main;
				main.simulationSpeed = shot.usual[i];
			}
		}
		PaceTweens(shot.transform, 1f);
	}
}
