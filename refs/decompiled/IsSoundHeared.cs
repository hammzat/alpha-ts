using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "", icon = "Heared")]
public class IsSoundHeared : ActionNode
{
	private BotOwner _E000;

	private Transform _E001;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = _E000.Transform;
	}

	public override Status Update()
	{
		List<_E112> placesForCheck = _E000.BotsGroup.PlacesForCheck;
		if (placesForCheck.Count == 0)
		{
			return Status.Failure;
		}
		int index = 0;
		float num = float.MaxValue;
		bool flag = false;
		for (int i = 0; i < placesForCheck.Count; i++)
		{
			if (!(placesForCheck[i].CheckingPlayer != _E000))
			{
				float sqrMagnitude = (placesForCheck[i].Position - _E001.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					index = i;
					num = sqrMagnitude;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			return Status.Failure;
		}
		_E000.Memory.CurrentPlaceForCheck = placesForCheck[index];
		return Status.Success;
	}
}
