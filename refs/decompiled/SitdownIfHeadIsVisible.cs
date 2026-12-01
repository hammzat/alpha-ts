using System.Collections.Generic;
using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "Parent for patrol node", icon = "Sniper2")]
public class SitdownIfHeadIsVisible : ActionNode
{
	private BotOwner _E000;

	public override void Start()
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
			_E000._E018(0.1f, 0.3f);
			break;
		}
		return Status.Success;
	}
}
