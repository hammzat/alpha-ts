using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "0-75")]
public class Dist0x75 : CompositeNode
{
	public override Status Update()
	{
		return Status.Success;
	}
}
