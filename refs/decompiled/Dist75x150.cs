using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "75-150")]
public class Dist75x150 : CompositeNode
{
	public override Status Update()
	{
		return Status.Success;
	}
}
