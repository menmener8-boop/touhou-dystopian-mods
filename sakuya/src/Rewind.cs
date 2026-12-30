// Rewind.cs (Sakuya): Winning back lost health.
using Invector.vCharacterController;
using UnityEngine;

namespace SakuyaIzayoi;

[Extra("healing")]
internal class Rewind
{
	private const float Share = 0.4f;

	private const float Seconds = 5f;

	private const int Blows = 5;

	private readonly GameWorld world;

	private readonly vThirdPersonController body;

	private float health;

	private float regainable;

	private float perBlow;

	private float left;

	public Rewind(GameWorld world, vThirdPersonController body)
	{
		this.world = world;
		this.body = body;
		health = body.currentHealth;
	}

	public void Update()
	{
		float currentHealth = body.currentHealth;
		if (currentHealth < health && currentHealth > 0f)
		{
			Lose(health - currentHealth);
		}
		health = currentHealth;
		if (regainable > 0f && !world.timeStopped)
		{
			left -= Time.deltaTime;
			if (left <= 0f)
			{
				regainable = 0f;
			}
		}
	}

	private void Lose(float lost)
	{
		float num = world.TalentValue("SakuyaPerfectSquare");
		regainable += lost * ((num > 0f) ? num : 0.4f);
		perBlow = regainable / 5f;
		left = 5f;
	}

	public bool Regain()
	{
		if (regainable <= 0f || body.isDead)
		{
			return false;
		}
		float num = Mathf.Min(perBlow, regainable);
		regainable = ((regainable - num < 0.01f) ? 0f : (regainable - num));
		float recoverHealthRate = GlobalVar.globalEffect.GetRecoverHealthRate();
		float num2 = world.TalentValue("SakuyaPerfectSquare");
		float num3 = num / ((num2 > 0f) ? num2 : 0.4f);
		Heal((recoverHealthRate > 0f) ? Mathf.Min(num, num3 / recoverHealthRate) : num);
		return true;
	}

	public void HealShare(float share)
	{
		if (!body.isDead)
		{
			Heal((float)body.maxHealth * share);
		}
	}

	private void Heal(float by)
	{
		body.playerAttributeMgr.UpdateHealth(by);
		health = body.currentHealth;
	}
}
