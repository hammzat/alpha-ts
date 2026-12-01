using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for patrol node", icon = "Sequence")]
public class CustomResetSequence : Sequence
{
	private int _E000;

	public override void Start()
	{
		_E000 = 0;
	}

	public override Status Update()
	{
		if (_E000 >= children.Length)
		{
			_E000 = 0;
		}
		Status status = Status.Error;
		for (; _E000 < children.Length; _E000++)
		{
			children[_E000].OnTick();
			status = children[_E000].status;
			switch (status)
			{
			case Status.Failure:
			{
				for (int j = 0; j < children.Length; j++)
				{
					children[j].ResetStatus();
				}
				return status;
			}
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
