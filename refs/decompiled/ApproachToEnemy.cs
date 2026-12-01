using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "ApproachToEnemy")]
public class ApproachToEnemy : CompositeNode
{
	private int _E000;

	public override Status Update()
	{
		if (_E000 >= children.Length)
		{
			_E000 = 0;
		}
		for (_E000 = 0; _E000 < children.Length; _E000++)
		{
			children[_E000].OnTick();
			Status status = children[_E000].status;
			switch (status)
			{
			case Status.Error:
			{
				for (int i = 0; i < children.Length; i++)
				{
					children[i].ResetStatus();
				}
				return status;
			}
			default:
				continue;
			case Status.Running:
				break;
			}
			break;
		}
		return Status.Running;
	}
}
