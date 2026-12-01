using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Patrol")]
public class BruteForce : CompositeNode
{
	private int _E000;

	public override Status Update()
	{
		if (_E000 >= children.Length)
		{
			_E000 = 0;
		}
		Status status = Status.Running;
		while (_E000 < children.Length)
		{
			ActionNode actionNode = children[_E000];
			actionNode.OnTick();
			status = actionNode.status;
			if (status == Status.Running)
			{
				break;
			}
			_E000++;
		}
		return status;
	}
}
