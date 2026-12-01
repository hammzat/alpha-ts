using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for patrol node", icon = "ParallelSelector")]
public class ParallelFinisher : CompositeNode
{
	public override void Start()
	{
		ActionNode[] array = children;
		foreach (ActionNode actionNode in array)
		{
			actionNode.ResetStatus();
			actionNode.OnTick();
		}
	}

	public override Status Update()
	{
		bool flag = false;
		for (int i = 0; i < children.Length; i++)
		{
			Status status = children[i].status;
			if (status == Status.Running || status == Status.Ready)
			{
				flag = true;
				children[i].OnTick();
			}
			if (status == Status.Error)
			{
				break;
			}
		}
		if (flag)
		{
			return Status.Running;
		}
		return Status.Success;
	}
}
