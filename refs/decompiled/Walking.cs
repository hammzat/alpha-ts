using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "Walking")]
public class Walking : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		_E000._E016(0.01f);
		return Status.Success;
	}
}
