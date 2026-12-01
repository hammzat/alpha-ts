using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "AimAndShoot")]
public class AimAndShoot : CompositeNode
{
	public override Status Update()
	{
		Status status = Status.Error;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].OnTick();
			status = children[i].status;
			switch (status)
			{
			case Status.Error:
			{
				for (int k = 0; k < children.Length; k++)
				{
					children[k].ResetStatus();
				}
				break;
			}
			case Status.Failure:
			{
				for (int j = 0; j < children.Length; j++)
				{
					children[j].ResetStatus();
				}
				break;
			}
			default:
				continue;
			}
			break;
		}
		return status;
	}

	public override void ResetStatus()
	{
		for (int i = 0; i < children.Length; i++)
		{
			children[i].ResetStatus();
		}
	}
}
