using System;
using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "InDangerZone")]
public class IsEnemyOnDangerPosition : ActionNode
{
	private Transform _E000;

	private BotOwner _E001;

	private _E103 _E002;

	public override void Awake()
	{
		_E001 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E000 = _E001.WeaponRoot;
	}

	public override Status Update()
	{
		if (Math.Abs(_E001.Lean.x) < 0.001f)
		{
			return Status.Success;
		}
		Vector3 position = _E000.position;
		_E002 = _E001.BotsGroup;
		foreach (KeyValuePair<_E44B, _E102> enemy in _E002.Enemies)
		{
			_E44B key = enemy.Key;
			Vector3 position2 = key.WeaponRoot.position;
			Vector3 vector = position - position2;
			Vector3 normalized = vector.normalized;
			if (vector.magnitude < 3f)
			{
				return Status.Failure;
			}
			bool flag = Physics.Linecast(position2, position + Quaternion.Euler(0f, 90f, 0f) * normalized * 0.5f, _E5B4.HighPolyWithTerrainMask);
			bool flag2 = Physics.Linecast(position2, position + Quaternion.Euler(0f, -90f, 0f) * normalized * 0.5f, _E5B4.HighPolyWithTerrainMask);
			if (flag || flag2)
			{
				continue;
			}
			return Status.Success;
		}
		return Status.Failure;
	}
}
