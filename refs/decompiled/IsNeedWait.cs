using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "", icon = "Question")]
public class IsNeedWait : ActionNode
{
	[CompilerGenerated]
	private sealed class _E0F3
	{
		internal List<_E112> _E000;

		internal Vector3 _E001;

		internal Vector3 _E000(int _E000)
		{
			return this._E000[_E000].Position - _E001;
		}
	}

	public float ShotgunMaxDist;

	public float PistolMaxDist;

	private BotOwner m__E000;

	private Transform _E001;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = this.m__E000.Transform;
	}

	public override Status Update()
	{
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return Status.Failure;
		}
		List<_E112> placesForCheck = this.m__E000.BotsGroup.PlacesForCheck;
		Vector3 vector = new Vector3(1000f, 1000f, 1000f);
		float num = float.MaxValue;
		if (placesForCheck.Count > 0)
		{
			vector = _E000(placesForCheck, _E001.position);
			num = (vector - _E001.position).sqrMagnitude;
		}
		float sqrMagnitude = (goalEnemy.CurrPosition - _E001.position).sqrMagnitude;
		if (sqrMagnitude < PistolMaxDist * PistolMaxDist && sqrMagnitude < num * num)
		{
			return Status.Failure;
		}
		Weapon weapon = this.m__E000.Weapon;
		if (weapon is _E30D)
		{
			return Status.Success;
		}
		bool flag = sqrMagnitude < ShotgunMaxDist * ShotgunMaxDist && sqrMagnitude < num * num;
		if (weapon is _E311)
		{
			return (!flag) ? Status.Success : Status.Failure;
		}
		return Status.Failure;
	}

	private Vector3 _E000(List<_E112> _E000, Vector3 _E001)
	{
		int index = _E0D1._E000(_E000.Count, (int index2) => _E000[index2].Position - _E001);
		return _E000[index].Position;
	}
}
