using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "Diversion")]
public class CalculateDiversionPath : ActionNode
{
	private BotOwner m__E000;

	private _E0FB m__E001;

	private Status _E002;

	[CompilerGenerated]
	private static Func<_E0FF, Vector3> _E003;

	public override void Start()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Memory.VantagePointsContainer;
		if (this.m__E001.Succeed)
		{
			_E0FA currPoint = this.m__E000.Memory.VantagePointsContainer.CurrPoint;
			_E0D7 memory = this.m__E000.Memory;
			int count = memory.EnemyInfos.Count;
			Vector3[] array = memory.EnemyInfos.Values.Select((_E0FF _E000) => _E000.EnemyWeaponRootLastPos).ToArray();
			if (!this.m__E000.GetPlayer.HealthController.IsAlive || this.m__E000.Memory.CurrCoverPoint == null)
			{
				this.m__E001.Succeed = false;
				return;
			}
			_E002 = Status.Running;
			PathFinderManager._E003(this.m__E000.CustomNavigationPointsDict, currPoint.CustomNavigationPoint, this.m__E000.Memory.CurrCoverPoint.Parent, _E000, this.m__E000, array);
		}
	}

	public void _E000(CustomPath _E000)
	{
		switch (_E000.Status)
		{
		case EPathStatus.Complete:
			this.m__E000.CurrPath = _E000;
			_E002 = Status.Success;
			break;
		case EPathStatus.Invalid:
			this.m__E000.Memory.DamageHaved = false;
			_E002 = Status.Error;
			break;
		}
	}

	public override Status Update()
	{
		if (!this.m__E001.Succeed)
		{
			this.m__E000.Memory.DamageHaved = false;
			return Status.Error;
		}
		return _E002;
	}

	[CompilerGenerated]
	private static Vector3 _E001(_E0FF _E000)
	{
		return _E000.EnemyWeaponRootLastPos;
	}
}
