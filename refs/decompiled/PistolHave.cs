using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "Pistol")]
public class PistolHave : CompositeNode
{
	public override Status Update()
	{
		children[0].OnTick();
		return Status.Success;
	}
}
