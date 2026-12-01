using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "Fight")]
public class Attack : CompositeNode
{
	private int _E000;

	public override Status Update()
	{
		Status status = Status.Error;
		int num;
		for (num = _E000; num < children.Length; num++)
		{
			num = (_E000 = ((num <= children.Length) ? num : 0));
			children[num].OnTick();
			status = children[num].status;
			switch (status)
			{
			case Status.Error:
			{
				for (int i = 0; i < children.Length; i++)
				{
					children[i].ResetStatus();
				}
				_E000 = 0;
				return Status.Error;
			}
			default:
				continue;
			case Status.Running:
				break;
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
		_E000 = 0;
	}
}
