using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "Running")]
public class Running : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		_E000._E016(1f);
		return Status.Success;
	}
}
