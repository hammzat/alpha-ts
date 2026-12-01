using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "BotWeaponType")]
public class BotWeaponType : CompositeNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.Weapon == null)
		{
			return Status.Success;
		}
		if (_E000.Weapon is _E2EF || _E000.Weapon is _E2F1 || _E000.Weapon is _E303 || _E000.Weapon is _E305 || _E000.Weapon is _E317 || _E000.Weapon is _E319)
		{
			children[0].OnTick();
		}
		else if (_E000.Weapon is _E30D)
		{
			children[1].OnTick();
		}
		else if (_E000.Weapon is _E311)
		{
			children[2].OnTick();
		}
		return Status.Success;
	}
}
