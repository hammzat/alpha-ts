using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "150-300")]
public class Dist150x300 : CompositeNode
{
	public override Status Update()
	{
		return Status.Success;
	}
}
