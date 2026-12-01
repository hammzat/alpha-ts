using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "DamageHave")]
public class HaveDamage : CompositeNode
{
	public override Status Update()
	{
		Status status = Status.Running;
		for (int i = 0; i < children.Length; i++)
		{
			ActionNode actionNode = children[i];
			actionNode.OnTick();
			actionNode.EditorOnTick();
			status = actionNode.status;
			switch (status)
			{
			case Status.Running:
				return status;
			case Status.Error:
				return Status.Failure;
			}
		}
		return status;
	}
}
