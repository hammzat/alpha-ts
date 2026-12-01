using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Cover")]
public class IsCoveringNeed : ActionNode
{
	private BotOwner _E000;

	public override Status Update()
	{
		return Status.Error;
	}
}
