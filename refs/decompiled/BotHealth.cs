using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "BotHealth")]
public class BotHealth : CompositeNode
{
	private _E494 _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>().HealthController;
	}

	public override Status Update()
	{
		if (_E000.SummaryHealth.CurrentValue <= _E000.SummaryHealth.MaxValue * 0.6f)
		{
			children[1].OnTick();
		}
		else
		{
			children[0].OnTick();
		}
		return Status.Success;
	}
}
