using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "Parent for patrol node", icon = "HasEnemy")]
public class IsPlayerAlive : ActionNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.HealthController.IsAlive)
		{
			_E000.BotDebugState.IsAlive = true;
			return Status.Success;
		}
		_E000.BotDebugState.IsAlive = false;
		return Status.Failure;
	}
}
