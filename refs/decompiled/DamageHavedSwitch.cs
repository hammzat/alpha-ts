using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Composite node/", description = "Parent for fight nodes", icon = "Switch")]
public class DamageHavedSwitch : CompositeNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (!_E000.Memory.DamageHaved)
		{
			children[1].OnTick();
			return children[1].status;
		}
		children[0].OnTick();
		return children[0].status;
	}
}
