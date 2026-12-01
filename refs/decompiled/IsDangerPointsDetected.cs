using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "IsDangerPointsDetected", icon = "HasEnemy")]
public class IsDangerPointsDetected : ActionNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		return (_E000.Memory.GoalTarget != null) ? Status.Success : Status.Failure;
	}
}
