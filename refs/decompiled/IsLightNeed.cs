using System;
using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "", icon = "Question")]
public class IsLightNeed : ActionNode
{
	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.GameDataTime == null)
		{
			return Status.Success;
		}
		DateTime dateTime = _E000.GameDataTime._E001();
		if ((float)dateTime.Hour >= 22f || (float)dateTime.Hour <= 6f)
		{
			return Status.Success;
		}
		return Status.Failure;
	}
}
