// Knives.cs (Sakuya): Her knives: spawning, flying, lodging and tearing out.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SakuyaIzayoi;

public class Knives
{
	private class Trails
	{
		private const int Max = 320;

		private readonly Vector3[] v = new Vector3[1280];

		private readonly Vector2[] uv = new Vector2[1280];

		private readonly Color[] col = new Color[1280];

		private readonly Mesh m;

		private readonly Fx fx;

		private int n;

		private int shown;

		public Trails(Fx f, Transform parent)
		{
			fx = f;
			GameObject gameObject = new GameObject("sakuya trails");
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			m = new Mesh();
			m.MarkDynamic();
			int[] array = new int[1920];
			int i = 0;
			int num = 0;
			for (; i < 320; i++)
			{
				int num2 = i * 4;
				uv[num2] = new Vector2(0f, 0f);
				uv[num2 + 1] = new Vector2(1f, 0f);
				uv[num2 + 2] = new Vector2(0f, 1f);
				uv[num2 + 3] = new Vector2(1f, 1f);
				array[num++] = num2;
				array[num++] = num2 + 2;
				array[num++] = num2 + 1;
				array[num++] = num2 + 1;
				array[num++] = num2 + 2;
				array[num++] = num2 + 3;
			}
			m.vertices = v;
			m.uv = uv;
			m.colors = col;
			m.triangles = array;
			m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
			gameObject.AddComponent<MeshFilter>().sharedMesh = m;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = f.MaterialFor("streak");
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
			meshRenderer.sortingOrder = 7;
			f.Paint(meshRenderer, Color.white, 4.5f, 1f);
		}

		public void Begin()
		{
			n = 0;
		}

		public void Add(Vector3 head, Vector3 dir, float len, float wide, Color c, float a)
		{
			if (n < 320)
			{
				int num = n++ * 4;
				Vector3 vector = Vector3.Cross((head - fx.cameraPosition).normalized, dir);
				vector = ((vector.sqrMagnitude > 1E-05f) ? vector.normalized : Vector3.up) * wide;
				Vector3 vector2 = head - dir * len;
				c.a = Mathf.Clamp01(a);
				v[num] = vector2 - vector;
				v[num + 1] = head - vector;
				v[num + 2] = vector2 + vector;
				v[num + 3] = head + vector;
				col[num] = (col[num + 1] = (col[num + 2] = (col[num + 3] = c)));
			}
		}

		public void End()
		{
			if (n != 0 || shown != 0)
			{
				for (int i = n * 4; i < shown * 4; i++)
				{
					v[i] = Vector3.zero;
				}
				shown = n;
				m.vertices = v;
				m.colors = col;
			}
		}

		public void Clear()
		{
			n = 0;
			End();
		}
	}

	private readonly World game;

	private readonly Fx fx;

	private readonly Transform holder;

	private readonly List<Knife> knives = new List<Knife>();

	private readonly Stack<GameObject> pool = new Stack<GameObject>();

	public Mesh mesh;

	public Material material;

	public float scale = 0.08f;

	public Quaternion modelRotation = Quaternion.Euler(90f, 0f, 0f);

	private readonly Trails trails;

	private float lastSound;

	private float lastHalt;

	public int Count => knives.Count;

	public Knives(World world, Transform parent)
	{
		game = world;
		fx = world.fx;
		holder = parent;
		trails = new Trails(fx, parent);
	}

	public Knife Spawn(Vector3 pos, Vector3 dir, float wait, float speed, Color c, Blow b, object aim)
	{
		if (knives.Count > 150)
		{
			return null;
		}
		if (b != null && (game.timeStopped || game.timeSlowed))
		{
			b.unpaid = true;
		}
		Knife knife = new Knife
		{
			position = pos,
			start = pos,
			direction = dir.normalized,
			launchAt = wait,
			speed = speed,
			color = c,
			blow = b,
			homingTarget = aim,
			reach = 34f
		};
		knife.body = ((pool.Count > 0) ? pool.Pop() : null);
		if (!knife.body)
		{
			knife.body = new GameObject("sakuya dagger");
			knife.body.transform.SetParent(holder, worldPositionStays: false);
			knife.body.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = knife.body.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = material;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		}
		knife.body.SetActive(value: true);
		knife.transform = knife.body.transform;
		knife.transform.position = pos;
		knife.transform.rotation = Quaternion.LookRotation(knife.direction) * modelRotation;
		knife.transform.localScale = Vector3.zero;
		knives.Add(knife);
		return knife;
	}

	public Knife Lodge(Transform bone, Vector3 at, Vector3 dir, Color c)
	{
		Knife knife = Spawn(at, dir, 99f, 0f, c, null, null);
		if (knife == null)
		{
			return null;
		}
		knife.age = 1f;
		knife.bone = bone;
		knife.placeOnBone = bone.InverseTransformPoint(at);
		knife.directionOnBone = bone.InverseTransformDirection(knife.direction);
		knife.depth = 0.1f;
		PlaceLodged(knife);
		knife.transform.localScale = Vector3.one * scale;
		return knife;
	}

	public void Wrench(Knife k, float degrees)
	{
		k.wrench = degrees;
		k.wrenchedAt = k.age;
		k.depth -= 0.035f;
	}

	public void TearOut(Knife k, Vector3 velocity)
	{
		k.bone = null;
		k.tumbling = true;
		k.direction = velocity.normalized;
		k.speed = velocity.magnitude;
		k.fadeAge = 0f;
	}

	private void PlaceLodged(Knife k)
	{
		k.direction = k.bone.TransformDirection(k.directionOnBone).normalized;
		k.position = k.bone.TransformPoint(k.placeOnBone) - k.direction * k.depth;
		float num = k.age - k.wrenchedAt;
		float angle = ((num < 0.5f) ? (k.wrench * Mathf.Exp((0f - num) * 9f) * Mathf.Cos(num * 34f)) : 0f);
		k.transform.position = k.position;
		k.transform.rotation = Quaternion.AngleAxis(angle, fx.cameraRotation * Vector3.forward) * Quaternion.LookRotation(k.direction) * modelRotation;
	}

	private void Drop(int i)
	{
		Knife knife = knives[i];
		if ((bool)knife.body)
		{
			knife.body.SetActive(value: false);
			pool.Push(knife.body);
		}
		knives[i] = knives[knives.Count - 1];
		knives.RemoveAt(knives.Count - 1);
	}

	public void Clear()
	{
		for (int num = knives.Count - 1; num >= 0; num--)
		{
			Drop(num);
		}
		trails.Clear();
	}

	public void Release(Func<Knife, bool> which)
	{
		foreach (Knife knife in knives)
		{
			if (which(knife))
			{
				knife.launchAt = Mathf.Min(knife.launchAt, knife.age);
			}
		}
	}

	public void Update(float dt)
	{
		trails.Begin();
		for (int num = knives.Count - 1; num >= 0; num--)
		{
			Knife knife = knives[num];
			knife.age += dt;
			float num2 = Fx.Out(knife.age / 0.09f);
			if (knife.fadeAge >= 0f)
			{
				knife.fadeAge += dt;
				float num3 = 1f - Fx.Smooth((knife.fadeAge - 0.16f) / 0.16f);
				if (knife.fadeAge >= 0.32f)
				{
					Drop(num);
					continue;
				}
				knife.transform.localScale = Vector3.one * scale * knife.size * num3;
				if (knife.tumbling)
				{
					knife.position += knife.direction * knife.speed * dt;
					knife.transform.position = knife.position;
					knife.transform.rotation = Quaternion.AngleAxis(dt * 1500f, fx.cameraRotation * Vector3.right) * knife.transform.rotation;
					trails.Add(knife.position + knife.direction * 0.1f, knife.direction, 0.7f, 0.035f, knife.color, num3);
				}
				continue;
			}
			if ((bool)knife.bone)
			{
				PlaceLodged(knife);
				trails.Add(knife.position + knife.direction * 0.02f, knife.direction, 0.34f, 0.03f, knife.color, 0.35f + 0.25f * Mathf.Sin(knife.age * 11f));
				continue;
			}
			if (!knife.launched && knife.age >= knife.launchAt)
			{
				knife.launched = (knife.flying = true);
				knife.start = knife.position;
				knife.coast = (game.timeStopped ? 0.42f : 0f);
				if (!knife.silent && Time.time - lastSound > 0.035f)
				{
					lastSound = Time.time;
					game.PlaySound("throw", 0.5f, UnityEngine.Random.Range(0.93f, 1.1f));
				}
			}
			if (knife.flying)
			{
				bool timeStopped = game.timeStopped;
				if (knife.held && !timeStopped)
				{
					knife.thaw -= dt;
					if (knife.thaw <= 0f)
					{
						knife.held = false;
						knife.speed *= 1.35f;
						knife.flown = 0f;
						if (knife.homingTarget != null && game.CentreOf(knife.homingTarget, out var centre))
						{
							Vector3 normalized = (centre - knife.position).normalized;
							if (Vector3.Dot(normalized, knife.direction) > 0.3f)
							{
								knife.direction = normalized;
							}
						}
						fx.Glint(knife.position, 0.3f, knife.color, 3f, 0.16f);
						if (Time.time - lastSound > 0.04f)
						{
							lastSound = Time.time;
							game.PlaySound("throw", 0.6f, UnityEngine.Random.Range(0.95f, 1.15f));
						}
					}
				}
				if (!knife.held)
				{
					float num4 = knife.speed;
					if (timeStopped)
					{
						num4 = Mathf.Min(num4, 14f) * Mathf.Clamp01((knife.coast - knife.flown) / 0.3f);
						if (knife.coast - knife.flown < 0.03f || num4 < 0.8f)
						{
							knife.held = true;
							knife.thaw = 0.05f + UnityEngine.Random.Range(0f, 0.22f);
							num4 = 0f;
							fx.Glint(knife.position, 0.34f, Fx.Silver);
							if (Time.time - lastHalt > 0.06f)
							{
								lastHalt = Time.time;
								game.PlaySound("halt", 0.45f, UnityEngine.Random.Range(0.95f, 1.15f));
							}
						}
					}
					Vector3 vector = knife.position + knife.direction * num4 * dt;
					if (!timeStopped && Meets(knife, vector, out var hit, out var at, out var wall))
					{
						if (hit != null)
						{
							knife.blow.cutDirection = Vector3.Cross(knife.direction, UnityEngine.Random.onUnitSphere).normalized;
							game.ApplyBlow(hit, at, knife.blow);
							knife.onHit?.Invoke(knife, hit);
							knife.position = at - knife.direction * 0.05f;
							knife.transform.position = knife.position;
							if (knife.ricochet)
							{
								Bounce(knife, hit, at);
							}
						}
						else if (wall)
						{
							knife.position = at - knife.direction * 0.08f;
							knife.transform.position = knife.position;
							fx.Burst(knife.position, 4, 2f, knife.color, 0.25f, 0.012f);
						}
						knife.fadeAge = 0f;
						knife.flying = false;
						continue;
					}
					knife.position = vector;
					knife.flown += num4 * dt;
					if (knife.flown > knife.reach)
					{
						knife.fadeAge = (knife.pierces ? 0.1f : 0.32f);
						knife.flying = false;
						continue;
					}
				}
			}
			float num5 = (knife.launched ? 0f : (Mathf.Sin(knife.age * 5f + knife.start.x * 7f) * 0.012f));
			knife.transform.position = knife.position + Vector3.up * num5;
			knife.transform.rotation = Quaternion.LookRotation(knife.direction) * modelRotation;
			knife.transform.localScale = Vector3.one * scale * knife.size * num2;
			knife.trail = Mathf.MoveTowards(knife.trail, (knife.flying && !knife.held) ? Mathf.Min(2.4f, knife.flown) : 0f, dt * 26f);
			if (knife.trail > 0.05f)
			{
				trails.Add(knife.position + knife.direction * 0.12f, knife.direction, knife.trail, 0.05f, knife.color, 1f);
			}
			trails.Add(knife.position + knife.direction * 0.17f, knife.direction, 0.42f, 0.03f, knife.held ? Fx.Silver : knife.color, knife.launched ? 0.75f : (0.35f + 0.3f * Mathf.Sin(knife.age * 9f + knife.start.z * 5f)));
		}
		trails.End();
	}

	private bool Meets(Knife k, Vector3 next, out object hit, out Vector3 at, out bool wall)
	{
		for (int i = 0; i < 5; i++)
		{
			if (!game.Sweep(k.position, next, 0.11f, k.past, out hit, out at, out wall))
			{
				return false;
			}
			if (!k.pierces || hit == null)
			{
				return true;
			}
			(k.past = k.past ?? new HashSet<object>()).Add(hit);
			k.blow.cutDirection = Vector3.Cross(k.direction, UnityEngine.Random.onUnitSphere).normalized;
			game.ApplyBlow(hit, at, k.blow);
			k.onHit?.Invoke(k, hit);
		}
		hit = null;
		at = next;
		wall = false;
		return false;
	}

	private void Bounce(Knife k, object hit, Vector3 at)
	{
		object obj = game.FindAnother(hit, at, 10f);
		if (obj != null && game.CentreOf(obj, out var centre))
		{
			Blow b = new Blow
			{
				id = k.blow.id,
				kind = k.blow.kind,
				damage = k.blow.damage * 0.6f,
				stagger = k.blow.stagger,
				energy = k.blow.energy,
				unpaid = k.blow.unpaid,
				color = Fx.Red
			};
			Knife knife = Spawn(at, centre - at, 0.03f, k.speed * 1.1f, Fx.Red, b, obj);
			if (knife != null)
			{
				knife.past = new HashSet<object> { hit };
				fx.Glint(at, 0.4f, Fx.Red);
			}
		}
	}
}
