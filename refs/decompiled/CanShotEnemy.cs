using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "Parent for patrol node", icon = "EnemySeen")]
public class CanShotEnemy : ActionNode
{
	private BotOwner _E000;

	public bool AnyEnemy;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.Memory.GoalEnemy != null && _E000.Memory.GoalEnemy.CanShoot)
		{
			return Status.Success;
		}
		return Status.Failure;
	}
}
