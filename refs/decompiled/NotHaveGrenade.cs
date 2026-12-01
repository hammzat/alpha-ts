using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "NotHaveGreande")]
public class NotHaveGrenade : CompositeNode
{
	public override Status Update()
	{
		children[0].OnTick();
		return Status.Success;
	}
}
