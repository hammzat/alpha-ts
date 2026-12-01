using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Reflection")]
public class StopMove : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override void Start()
	{
		_E000._E015();
	}

	public override Status Update()
	{
		return Status.Success;
	}
}
