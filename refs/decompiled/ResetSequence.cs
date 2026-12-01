using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for patrol node", icon = "Sequence")]
public class ResetSequence : Sequence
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
			case Status.Error:
			{
				for (int i = 0; i < children.Length; i++)
				{
					children[i].ResetStatus();
				}
				break;
			}
			default:
				continue;
			case Status.Failure:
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
