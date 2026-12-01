using System;
using BehaviourMachine;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "Shoot")]
public class Shoot : ActionNode
{
	public float SayConversationDelay;

	public float ShootDelay;

	public int ShotCount;

	public float MagicCoeff;

	private float m__E000;

	private BotOwner m__E001;

	private int m__E002;

	private float _E003 = 1f / 14f;

	public override void OnEnable()
	{
		this.m__E001 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E003 = this.m__E001.Settings.ReactionTimePerMeter;
	}

	public override void Start()
	{
		if (this.m__E001.Memory.GoalEnemy != null)
		{
			this.m__E002 = this.m__E001.BulletCount;
			_E001();
			this.m__E001._E012();
			UnityEngine.Random.seed = DateTime.Now.Millisecond;
			this.m__E000 = UnityEngine.Random.Range(0.2f, 0.4f);
			_E000();
		}
	}

	public override Status Update()
	{
		if (this.m__E000 > 0f)
		{
			this.m__E001._E012();
			this.m__E000 -= Time.deltaTime;
			return Status.Running;
		}
		if (this.m__E001.Memory.GoalEnemy == null)
		{
			return Status.Running;
		}
		_E002();
		this.m__E001._E011();
		if (this.m__E002 > this.m__E001.BulletCount)
		{
			this.m__E002 = this.m__E001.BulletCount;
			float magnitude = (this.m__E001.Memory.GoalEnemy.EnemyLastPosition - this.m__E001.Transform.position).magnitude;
			this.m__E000 = magnitude / MagicCoeff;
		}
		this.m__E000 = Mathf.Clamp(this.m__E000, 0.4f, 10f);
		return Status.Running;
	}

	private void _E000()
	{
		Weapon weapon = this.m__E001.Weapon;
		if (weapon != null)
		{
			if (weapon is _E30D)
			{
				MagicCoeff = 40f;
			}
			if (weapon is _E311)
			{
				MagicCoeff = 60f;
			}
			if (weapon is _E2EF || weapon is _E2F1 || weapon is _E303 || weapon is _E305 || weapon is _E317 || weapon is _E319)
			{
				MagicCoeff = 80f;
			}
		}
		else
		{
			MagicCoeff = 80f;
		}
	}

	private void _E001()
	{
		float magnitude = (this.m__E001.Memory.GoalEnemy.EnemyLastPosition - this.m__E001.Transform.position).magnitude;
		this.m__E000 = UnityEngine.Random.Range(0.5f, 1f) + _E003 * magnitude;
		SayConversationDelay = this.m__E000 - 0.3f;
	}

	private void _E002()
	{
		if (SayConversationDelay > 0f)
		{
			SayConversationDelay -= Time.deltaTime;
			return;
		}
		UnityEngine.Random.seed = DateTime.Now.Millisecond;
		if (UnityEngine.Random.Range(1f, 3f) <= 2f && this.m__E001.CanSay)
		{
			this.m__E001._E11E(EPhraseTrigger.OnEnemyConversation, 0f);
		}
		SayConversationDelay = 15f;
	}
}
