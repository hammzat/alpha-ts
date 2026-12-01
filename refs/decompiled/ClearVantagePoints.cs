using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "ClearVantagePoints")]
public class ClearVantagePoints : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		_E000.Memory.VantagePointsContainer._E000();
		return Status.Success;
	}
}
