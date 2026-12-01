using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GoToLean")]
public class GoToLeanPoint : ActionNode
{
	public override Status Update()
	{
		return base.status;
	}
}
