using System;
using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Composite node/", description = "", icon = "Cover")]
public class Covering : CompositeNode
{
	[NonSerialized]
	private int _E000;

	private BotOwner _E001;

	public override void ResetStatus()
	{
		base.ResetStatus();
		_E000 = -1;
	}

	public override void Start()
	{
		_E001 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if ((float)_E001.BulletCount > _E001.CriticalBulletCount)
		{
			return Status.Failure;
		}
		Status status = Status.Error;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].OnTick();
			status = children[i].status;
			if (status == Status.Success)
			{
				continue;
			}
			if (_E000 > i)
			{
				for (int j = i + 1; j < children.Length; j++)
				{
					children[j].ResetStatus();
				}
			}
			_E000 = i;
			break;
		}
		return status;
	}
}
