using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for patrol node", icon = "Sniper2")]
public class ReadyToFight : CompositeNode
{
	public override Status Update()
	{
		for (int i = 0; i < children.Length; i++)
		{
			children[i].OnTick();
		}
		Status status = Status.Success;
		for (int j = 0; j < children.Length; j++)
		{
			status = children[j].status;
			if (status != Status.Success && status != Status.Error && status != Status.Failure && status == Status.Running)
			{
				return status;
			}
		}
		return status;
	}
}
