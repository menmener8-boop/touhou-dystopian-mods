// Amulets.cs (Reimu): Her thrown amulets: throwing, flight and drawing.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReimuHakurei;

public class Amulets
{
	private const int Most = 340;

	private readonly World game;

	private readonly Fx fx;

	private readonly Streaks streaks;

	private readonly List<Shot> shots = new List<Shot>();

	private readonly Stack<Shot> pool = new Stack<Shot>();

	public Func<Vector3, Vector3, bool> passesBorder;

	private int frame;

	public int Count => shots.Count;

	public Amulets(World world, Transform parent)
	{
		game = world;
		fx = world.fx;
		streaks = new Streaks(fx, parent);
	}

	public Shot Throw(Vector3 pos, Vector3 dir, float wait, float speed, Blow blow, object target, bool needle = false)
	{
		if (shots.Count >= 340)
		{
			return null;
		}
		Shot shot = ((pool.Count > 0) ? pool.Pop() : new Shot());
		shot.position = pos;
		shot.direction = dir.normalized;
		shot.launchAt = wait;
		shot.speed = speed;
		shot.blow = blow;
		shot.target = target;
		shot.needle = needle;
		shot.age = (shot.flown = (shot.homing = 0f));
		shot.reach = 34f;
		shot.color = Fx.Vermilion;
		shot.doubled = (shot.pattern = false);
		shot.curve = 0f;
		shot.level = null;
		shot.lookedFrom = pos;
		shot.onHit = null;
		shot.past = null;
		shot.fade = -1f;
		shot.turn = UnityEngine.Random.Range(0f, 360f);
		shot.paper = (needle ? null : fx.papers.Take(pos));
		shots.Add(shot);
		return shot;
	}

	public void Clear()
	{
		for (int num = shots.Count - 1; num >= 0; num--)
		{
			Drop(num);
		}
		streaks.Clear();
	}

	private void Drop(int i)
	{
		Shot shot = shots[i];
		if (shot.paper != null)
		{
			shot.paper.free = true;
			shot.paper = null;
		}
		shot.onHit = null;
		shot.blow = null;
		shot.target = null;
		shots[i] = shots[shots.Count - 1];
		shots.RemoveAt(shots.Count - 1);
		pool.Push(shot);
	}

	public void Update(float dt)
	{
		frame++;
		streaks.Begin();
		for (int num = shots.Count - 1; num >= 0; num--)
		{
			Shot shot = shots[num];
			shot.age += dt;
			if (shot.fade >= 0f)
			{
				shot.fade += dt / 0.16f;
				if (shot.fade >= 1f)
				{
					Drop(num);
				}
				else
				{
					Draw(shot, 1f - shot.fade);
				}
			}
			else if (shot.age >= shot.launchAt && !Fly(shot, dt))
			{
				shot.fade = 0f;
			}
			else
			{
				Draw(shot, 1f);
			}
		}
		streaks.End();
	}

	private bool Fly(Shot s, float dt)
	{
		if (s.flown <= 0f && !s.pattern)
		{
			game.PlaySound(s.needle ? "needle" : "paper", s.needle ? 0.5f : 0.34f, UnityEngine.Random.Range(0.93f, 1.1f));
		}
		if (s.homing > 0f && s.target != null && game.CentreOf(s.target, out var centre))
		{
			Vector3 lhs = centre - s.position;
			if (Vector3.Dot(lhs, s.direction) > 0f || s.flown < 3f)
			{
				s.direction = Towards(s.direction, lhs.normalized, s.homing * (MathF.PI / 180f) * dt);
			}
		}
		if (s.curve != 0f)
		{
			s.direction = Quaternion.AngleAxis(s.curve * dt, Vector3.up) * s.direction;
		}
		if (s.level.HasValue)
		{
			Vector3 normalized = new Vector3(s.direction.x, 0f, s.direction.z).normalized;
			s.direction = (normalized + Vector3.up * Mathf.Clamp((s.level.Value - s.position.y) * 0.7f, -0.5f, 0.5f)).normalized;
		}
		float num = s.speed * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01((s.age - s.launchAt) / 0.06f));
		Vector3 vector = s.position + s.direction * (num * dt);
		if (!s.doubled && !s.needle && !s.pattern && passesBorder != null && passesBorder(s.position, vector))
		{
			Split(s);
		}
		if (s.pattern)
		{
			if (((frame + (int)s.turn) & 1) == 0 && s.flown + num * dt < s.reach)
			{
				s.position = vector;
				s.flown += num * dt;
				return true;
			}
		}
		else
		{
			s.lookedFrom = s.position;
		}
		Vector3 lookedFrom = s.lookedFrom;
		s.lookedFrom = vector;
		World world = game;
		float radius;
		if (s.needle)
		{
			radius = 0.08f;
		}
		else
		{
			radius = (s.pattern ? 0.22f : 0.13f);
		}
		if (world.Sweep(lookedFrom, vector, radius, s.past, out var target, out var at, out var wall))
		{
			s.position = at - s.direction * 0.06f;
			if (target != null)
			{
				s.blow.cutDirection = Vector3.Cross(s.direction, UnityEngine.Random.onUnitSphere).normalized;
				game.ApplyBlow(target, at, s.blow);
				s.onHit?.Invoke(s, target, at);
			}
			else if (wall && !s.pattern)
			{
				fx.Burst(s.position, 4, 2f, s.color, 0.25f, 0.012f);
			}
			return false;
		}
		s.position = vector;
		s.flown += num * dt;
		return s.flown < s.reach;
	}

	private static Vector3 Towards(Vector3 from, Vector3 to, float most)
	{
		float num = Mathf.Acos(Mathf.Clamp(Vector3.Dot(from, to), -1f, 1f));
		if (!(num < 0.001f))
		{
			return (from + (to - from) * Mathf.Clamp01(most / num)).normalized;
		}
		return to;
	}

	private void Split(Shot s)
	{
		s.doubled = true;
		Vector3 normalized = Vector3.Cross(Vector3.up, s.direction).normalized;
		Shot shot = Throw(s.position + normalized * 0.15f, s.direction, 0f, s.speed, s.blow.Copy(), s.target);
		if (shot != null)
		{
			s.position -= normalized * 0.15f;
			shot.doubled = true;
			shot.homing = s.homing;
			shot.past = s.past;
			shot.onHit = s.onHit;
			shot.color = (s.color = Fx.Violet);
			shot.age = s.age;
			shot.launchAt = s.launchAt;
			shot.flown = s.flown;
			fx.Glint(s.position, 0.4f, Fx.Violet, 3f, 0.16f);
		}
	}

	private void Draw(Shot s, float alpha)
	{
		bool flag = s.age >= s.launchAt;
		if (s.needle)
		{
			float len = Mathf.Min(1.5f, 0.22f + s.flown * 0.6f);
			streaks.Add(s.position + s.direction * 0.24f, s.direction, len, 0.055f, s.color, alpha * 0.9f);
			streaks.Add(s.position + s.direction * 0.26f, s.direction, 0.5f, 0.026f, Fx.Paper, alpha);
			streaks.Add(s.position + s.direction * 0.26f, s.direction, 0.5f, 0.012f, Fx.Paper, alpha);
			return;
		}
		Paper paper = s.paper;
		float num = Fx.Snap(s.age / 0.1f);
		paper.position = s.position;
		paper.along = s.direction;
		paper.size = (s.pattern ? 0.3f : 0.19f) * num;
		paper.alpha = alpha;
		paper.halo = s.color;
		ref float haloStrength = ref paper.haloStrength;
		float num2;
		if (s.pattern)
		{
			num2 = 1.1f;
		}
		else
		{
			num2 = (flag ? 2f : 1.2f);
		}
		haloStrength = num2;
		paper.heat = (flag ? (Mathf.Clamp01(s.flown * 0.12f) * 0.55f) : 0f);
		paper.bend = (flag ? (0.1f * Mathf.Sin(s.age * 38f + s.turn)) : (0.22f * Mathf.Sin(s.age * 11f + s.turn)));
		float angle = (flag ? (16f * Mathf.Sin(s.age * 23f + s.turn)) : (30f * Mathf.Sin(s.age * 7f + s.turn)));
		Vector3 vector = Vector3.ProjectOnPlane(Vector3.up, s.direction);
		paper.face = Quaternion.AngleAxis(angle, s.direction) * ((vector.sqrMagnitude > 0.01f) ? vector.normalized : (fx.cameraRotation * Vector3.up));
		if (flag)
		{
			float num3 = Mathf.Min(2f, s.flown);
			if (s.pattern)
			{
				streaks.Add(s.position + s.direction * 0.22f, s.direction, num3, 0.13f, s.color, alpha * 0.55f);
				return;
			}
			streaks.Add(s.position + s.direction * 0.16f, s.direction, num3, 0.085f, s.color, alpha * 0.85f);
			streaks.Add(s.position + s.direction * 0.16f, s.direction, num3 * 0.55f, 0.024f, Fx.Paper, alpha * 0.8f);
		}
	}
}
