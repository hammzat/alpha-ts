using System.Collections.Generic;
using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "Parent for patrol node", icon = "EnemySeen")]
public class ISeeEnemy : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		foreach (KeyValuePair<_E44B, _E0FF> enemyInfo in _E000.Memory.EnemyInfos)
		{
			if (!enemyInfo.Value.IsVisible)
			{
				continue;
			}
			return Status.Success;
		}
		return Status.Failure;
	}
}
