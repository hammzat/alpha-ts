using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using EFT.InventoryLogic;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "GrenadeHave")]
public class GrenadeHave : CompositeNode
{
	private _E326 _E000;

	private int _E001 = 60;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>().GetPlayer._E003.Inventory;
	}

	public override Status Update()
	{
		_E001--;
		if (_E001 > 0)
		{
			return Status.Success;
		}
		_E001 = 60;
		IEnumerable<Item> enumerable = _E000._E004();
		_E31D obj = null;
		foreach (Item item in enumerable)
		{
			obj = item as _E31D;
			if (obj != null)
			{
				break;
			}
		}
		if (obj == null)
		{
			children[0].OnTick();
		}
		else
		{
			children[1].OnTick();
		}
		return Status.Success;
	}
}
