// Seals.cs (Reimu): Seal stacks: adding, burning, spending and healing.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

public class Seals
{
	private class Marked
	{
		public object target;

		public int count;

		public float left;

		public float nextTick;

		public float age;

		public float flash;

		public readonly List<Paper> papers = new List<Paper>();

		public readonly List<float> born = new List<float>();

		public readonly List<Vector3> from = new List<Vector3>();

		public Fx.Seal ring;

		public float vulnerable;

		public float vulnerableAge;

		public Paper mark;

		public Fx.Seal markRing;
	}

	private const int WithoutTalents = 3;

	private const int WithSealing = 5;

	private const int WithBinding = 10;

	private const float Seconds = 3f;

	private const float FirePerSecond = 0.4f;

	private const float TickEvery = 0.5f;

	private readonly World game;

	private readonly List<Marked> all = new List<Marked>();

	private readonly List<object> near = new List<object>();

	private float lastSlap;

	public const int HealsPerSecond = 5;

	public const float HealsFromAfar = 0.5f;

	private float nextHeal;

	private float stillOwed;

	public bool Burn => game.TalentValue("ReimuBurningSeals") > 0f;

	public int Most
	{
		get
		{
			if (Burn)
			{
				if (!(game.TalentValue("ReimuTenfoldSeals") > 0f))
				{
					return 5;
				}
				return 10;
			}
			return 3;
		}
	}

	private float Lasts => 3f + game.TalentValue("ReimuLastingSeals");

	public Seals(World world)
	{
		game = world;
	}

	private Marked Find(object target)
	{
		foreach (Marked item in all)
		{
			if (item.target == target)
			{
				return item;
			}
		}
		return null;
	}

	private Marked FindOrMake(object target)
	{
		Marked marked = Find(target);
		if (marked == null)
		{
			List<Marked> list = all;
			Marked marked2 = new Marked
			{
				target = target,
				nextTick = 0.5f
			};
			marked = marked2;
			list.Add(marked2);
		}
		return marked;
	}

	public int On(object target)
	{
		if (target != null)
		{
			return Find(target)?.count ?? 0;
		}
		return 0;
	}

	public int MostNear(Vector3 centre, float radius)
	{
		int num = 0;
		foreach (Marked item in all)
		{
			if (item.count > num && game.CentreOf(item.target, out var centre2) && (centre2 - centre).magnitude < radius + 1f)
			{
				num = item.count;
			}
		}
		return num;
	}

	public int On(object target, out float left, out float vulnerable)
	{
		Marked marked = ((target == null) ? null : Find(target));
		left = marked?.left ?? 0f;
		vulnerable = marked?.vulnerable ?? 0f;
		return marked?.count ?? 0;
	}

	public void Add(object target, int howMany, Vector3 from)
	{
		if (target == null || howMany <= 0 || !game.CentreOf(target, out var _))
		{
			return;
		}
		Marked marked = FindOrMake(target);
		marked.left = Lasts;
		int count = marked.count;
		marked.count = Mathf.Min(Mathf.Max(Most, marked.count), marked.count + howMany);
		for (int i = count; i < marked.count; i++)
		{
			Paper paper = game.fx.papers.Take(from);
			paper.size = 0.001f;
			marked.papers.Add(paper);
			marked.born.Add(marked.age + (float)(i - count) * 0.05f);
			marked.from.Add(from);
		}
		if (marked.count > count)
		{
			marked.flash = 1f;
			if (Time.time - lastSlap > 0.06f)
			{
				lastSlap = Time.time;
				game.PlaySound("slap", 0.55f, 0.92f + 0.05f * (float)marked.count);
			}
		}
	}

	public void Spread(Vector3 centre, float radius, int howMany)
	{
		if (howMany <= 0)
		{
			return;
		}
		near.Clear();
		game.FindAll(centre, radius, near);
		foreach (object item in near)
		{
			Add(item, howMany, centre);
		}
	}

	public int Spend(object target)
	{
		Marked marked = ((target == null) ? null : Find(target));
		if (marked == null || marked.count == 0)
		{
			return 0;
		}
		int count = marked.count;
		foreach (Paper paper in marked.papers)
		{
			Paper p = paper;
			Vector3 from = p.position;
			float size = p.size;
			game.fx.Quad("glow", from, Quaternion.identity, 0f, 0.15f, (Fx.Piece q, float k) =>
			{
				game.CentreOf(target, out var centre);
				p.position = Vector3.Lerp(from, (centre == Vector3.zero) ? from : centre, Fx.In(k));
				p.heat = 1f;
				p.haloStrength = 2f + 4f * k;
				p.size = size * (1f - 0.4f * k);
			}).done = () =>
			{
				p.free = true;
			};
		}
		marked.papers.Clear();
		marked.born.Clear();
		marked.from.Clear();
		marked.count = 0;
		marked.left = 0f;
		return count;
	}

	public void Heal(object target, bool fromAfar)
	{
		float num = game.TalentValue("ReimuHealingSeals") * 0.01f;
		if (num <= 0f)
		{
			return;
		}
		float num2 = (fromAfar ? 0.5f : 1f);
		bool flag = Time.time < nextHeal;
		if (flag)
		{
			num2 = Mathf.Min(num2, stillOwed);
			if (fromAfar || num2 <= 0f)
			{
				return;
			}
		}
		int num3 = On(target);
		if (num3 > 0)
		{
			if (!flag)
			{
				nextHeal = Time.time + 0.2f;
			}
			stillOwed = (flag ? 0f : (1f - num2));
			game.Heal(num * (float)num3 * num2, target);
		}
	}

	public void MakeVulnerable(object target, float share, float seconds)
	{
		if (target != null && game.CentreOf(target, out var centre))
		{
			Marked marked = FindOrMake(target);
			marked.vulnerable = seconds;
			marked.vulnerableAge = 0f;
			if (marked.mark == null)
			{
				marked.mark = game.fx.papers.Take(centre);
				marked.mark.word = 0;
				marked.markRing = game.fx.Rune(centre, Quaternion.identity, 0.34f, 0f, Fx.Violet, full: false);
				marked.markRing.strength = 2f;
				marked.markRing.speed = 5f;
			}
			game.MakeVulnerable(target, share, seconds);
		}
	}

	public void Clear()
	{
		for (int num = all.Count - 1; num >= 0; num--)
		{
			Release(all[num], drift: false);
		}
		all.Clear();
	}

	private void Release(Marked m, bool drift)
	{
		foreach (Paper paper in m.papers)
		{
			if (drift)
			{
				LetFall(paper);
			}
			else
			{
				paper.free = true;
			}
		}
		m.papers.Clear();
		m.born.Clear();
		m.from.Clear();
		m.count = 0;
		m.ring?.End(0.25f);
		m.ring = null;
	}

	private void LetFall(Paper p)
	{
		Vector3 from = p.position;
		Vector3 along = p.along;
		float sway = UnityEngine.Random.Range(0f, 6f);
		Vector3 drift = UnityEngine.Random.onUnitSphere * 0.3f;
		game.fx.Quad("glow", from, Quaternion.identity, 0f, 0.8f, (Fx.Piece q, float k) =>
		{
			p.position = from + drift * k + Vector3.down * (1.1f * k * k) + Vector3.right * (0.09f * Mathf.Sin(k * 9f + sway));
			p.along = Vector3.Lerp(along, new Vector3(Mathf.Sin(k * 5f + sway), 0.2f, Mathf.Cos(k * 5f + sway)), k);
			p.bend = 0.3f * Mathf.Sin(k * 14f);
			p.haloStrength = 1.4f * (1f - k);
			p.alpha = 1f - Fx.Smooth((k - 0.5f) * 2f);
		}).done = () =>
		{
			p.free = true;
		};
	}

	public void Update(float dt)
	{
		for (int num = all.Count - 1; num >= 0; num--)
		{
			Marked marked = all[num];
			marked.age += dt;
			marked.flash = Mathf.MoveTowards(marked.flash, 0f, dt * 5f);
			bool flag = game.CentreOf(marked.target, out var centre);
			if (marked.count > 0)
			{
				marked.left -= dt;
				if (!flag || marked.left <= 0f)
				{
					Release(marked, drift: true);
				}
			}
			UpdateMark(marked, flag, centre, dt);
			if (marked.count == 0)
			{
				marked.ring?.End(0.2f);
				marked.ring = null;
				if (marked.vulnerable <= 0f)
				{
					all[num] = all[all.Count - 1];
					all.RemoveAt(all.Count - 1);
				}
			}
			else
			{
				bool burn = Burn;
				if (burn)
				{
					marked.nextTick -= dt;
					if (marked.nextTick <= 0f)
					{
						marked.nextTick += 0.5f;
						Tick(marked, centre);
					}
				}
				Draw(marked, centre, burn);
			}
		}
	}

	private void Tick(Marked m, Vector3 centre)
	{
		if (game.CanBeHurt(m.target))
		{
			float damage = 0.2f * (float)m.count * (1f + game.TalentValue("ReimuPurifyingBlaze"));
			game.Burn(m.target, damage, 1f + game.TalentValue("ReimuShieldMelting"));
			game.PlaySound("burn", 0.16f + 0.03f * (float)m.count, UnityEngine.Random.Range(0.9f, 1.1f));
			float num = game.RadiusOf(m.target);
			int num2 = Mathf.Min(6, 1 + m.count / 2);
			for (int i = 0; i < num2; i++)
			{
				float f = UnityEngine.Random.Range(0f, 6.28f);
				Flame(m.target, new Vector3(Mathf.Cos(f) * num * 0.8f, UnityEngine.Random.Range(-0.6f, 0.35f), Mathf.Sin(f) * num * 0.8f), UnityEngine.Random.Range(0.2f, 0.3f) + 0.02f * (float)m.count);
			}
			for (int j = 0; j < 3 + m.count; j++)
			{
				Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
				game.fx.motes.Add(centre + onUnitSphere * (num + 0.1f), new Vector3(onUnitSphere.x * 0.5f, UnityEngine.Random.Range(1f, 2.4f), onUnitSphere.z * 0.5f), UnityEngine.Random.Range(0.4f, 0.9f), UnityEngine.Random.Range(0.018f, 0.034f), (j % 3 == 0) ? Fx.Gold : Fx.Vermilion, 5f, -0.5f, 0.8f);
			}
		}
	}

	private void Flame(object target, Vector3 offset, float size)
	{
		for (int i = 0; i < 2; i++)
		{
			bool heart = i == 1;
			float mirrored = ((UnityEngine.Random.value < 0.5f) ? (-1f) : 1f);
			Vector3 last = Vector3.zero;
			game.fx.Quad("flame", Vector3.zero, Quaternion.identity, 0f, 0.5f, (Fx.Piece p, float k) =>
			{
				if (game.CentreOf(target, out var centre))
				{
					last = centre;
				}
				float num = size * (heart ? 0.55f : 1f) * (0.5f + 0.8f * Fx.Out(k * 2f));
				Vector3 vector = last + offset + Vector3.up * (0.35f * k);
				Vector3 vector2 = vector - game.fx.cameraPosition;
				vector2.y = 0f;
				p.tr.position = vector + Vector3.up * (num * 0.8f);
				p.tr.rotation = Quaternion.LookRotation((vector2.sqrMagnitude > 0.01f) ? vector2 : Vector3.forward);
				p.tr.localScale = ((last == Vector3.zero) ? Vector3.zero : new Vector3(num * 0.55f * mirrored, num * (1f + 0.3f * k), 1f));
				game.fx.Paint(p.mr, heart ? Fx.Gold : Fx.Vermilion, heart ? 3f : 2.6f, Fx.Pulse(k, 0.2f));
			}, add: true, heart ? 8 : 7);
		}
	}

	private void Draw(Marked m, Vector3 centre, bool burns)
	{
		float num = game.RadiusOf(m.target) + 0.42f;
		bool flag = m.left < 1f;
		for (int i = 0; i < m.papers.Count; i++)
		{
			Paper paper = m.papers[i];
			float num2 = Mathf.Clamp01((m.age - m.born[i]) / 0.22f);
			if (num2 <= 0f)
			{
				paper.size = 0.001f;
				continue;
			}
			bool flag2 = i >= 5;
			int num3 = (flag2 ? (m.papers.Count - 5) : Mathf.Min(5, m.papers.Count));
			float num4 = (flag2 ? (-1f) : 1f);
			float f = (float)(i % 5) * MathF.PI * 2f / (float)num3 + num4 * m.age * 1.5f;
			Vector3 vector = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			Vector3 b = centre + vector * (num + (flag2 ? 0.1f : 0f)) + Vector3.up * ((flag2 ? (-0.42f) : 0.2f) + 0.05f * Mathf.Sin(m.age * 2.7f + (float)i * 1.9f));
			paper.position = Vector3.Lerp(m.from[i], b, Fx.Out(num2));
			paper.along = (Vector3.up + vector * (0.16f * Mathf.Sin(m.age * 3.3f + (float)i))).normalized;
			paper.face = Vector3.Lerp(Vector3.Cross(vector, Vector3.up), vector, Fx.Smooth(num2));
			paper.size = 0.19f * Fx.Snap(num2);
			paper.bend = 0.07f * Mathf.Sin(m.age * 6f + (float)i * 2f);
			paper.heat = (burns ? (0.35f + 0.25f * Mathf.Sin(m.age * 13f + (float)i * 2.1f)) : 0f);
			paper.halo = ((burns && i % 2 == 1) ? Fx.Gold : Fx.Vermilion);
			paper.haloStrength = (burns ? 2.4f : 1.5f) + 2.2f * m.flash;
			paper.alpha = (flag ? (0.62f + 0.38f * Mathf.Sin(m.age * 26f)) : 1f);
		}
		if (m.ring == null)
		{
			m.ring = game.fx.Rune(centre, Fx.Floor, num * 1.2f, 0f, Fx.Vermilion, full: false);
			m.ring.speed = 3f;
		}
		m.ring.pos = centre + Vector3.up * 0.02f;
		m.ring.radius = num * 1.18f;
		m.ring.rot = Quaternion.Euler(90f + 7f * Mathf.Sin(m.age * 1.3f), 0f, 7f * Mathf.Cos(m.age * 1.1f));
		m.ring.strength = 0.7f + 0.16f * (float)m.count + 1.4f * m.flash;
		m.ring.alpha = (flag ? m.left : 1f);
	}

	private void UpdateMark(Marked m, bool there, Vector3 centre, float dt)
	{
		if (m.mark == null)
		{
			m.vulnerable = 0f;
			return;
		}
		m.vulnerable -= dt;
		m.vulnerableAge += dt;
		if (!there || m.vulnerable <= 0f)
		{
			m.vulnerable = 0f;
			LetFall(m.mark);
			m.mark = null;
			m.markRing.End(0.3f);
			m.markRing = null;
			return;
		}
		Vector3 vector = centre + Vector3.up * (1.28f + 0.3f * game.RadiusOf(m.target) + 0.04f * Mathf.Sin(m.vulnerableAge * 2.4f));
		float num = Fx.Snap(m.vulnerableAge / 0.18f);
		m.mark.position = vector;
		m.mark.along = Vector3.up;
		m.mark.face = -(game.fx.cameraRotation * Vector3.forward);
		m.mark.size = 0.24f * num;
		m.mark.halo = Fx.Violet;
		m.mark.haloStrength = 3f;
		m.mark.alpha = ((m.vulnerable < 1f) ? (0.6f + 0.4f * Mathf.Sin(m.vulnerableAge * 26f)) : 1f);
		m.markRing.pos = vector + game.fx.cameraRotation * Vector3.forward * 0.05f;
		m.markRing.rot = game.fx.Facing(vector);
		m.markRing.alpha = m.mark.alpha;
	}
}
