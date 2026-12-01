using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", description = "Parent for patrol node", icon = "BulletHave")]
public class BulletHave : ActionNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		return ((float)_E000.BulletCount > _E000.CriticalBulletCount) ? Status.Success : Status.Failure;
	}
}
