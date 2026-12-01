using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "", icon = "Cover")]
public class DispositionNeed : ActionNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.Memory.DispositionNeed)
		{
			return Status.Success;
		}
		return Status.Failure;
	}
}
