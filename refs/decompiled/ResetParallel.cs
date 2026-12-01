using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Runs all the children at once. You can use this node to run more than one running (highlighted in blue) node at a time. The execution is stopped if a child returns Error. Returns the status of the last node", icon = "Parallel")]
public class ResetParallel : CompositeNode
{
	public override Status Update()
	{
		Status status = Status.Error;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].OnTick();
			status = children[i].status;
			if (status == Status.Error || status == Status.Failure)
			{
				for (int j = i; j < children.Length; j++)
				{
					children[j].ResetStatus();
				}
				break;
			}
		}
		return status;
	}

	public override void ResetStatus()
	{
		base.ResetStatus();
		for (int i = 0; i < children.Length; i++)
		{
			children[i].ResetStatus();
		}
	}
}
