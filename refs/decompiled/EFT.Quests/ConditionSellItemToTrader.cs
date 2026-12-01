using System.Collections.Generic;

namespace EFT.Quests;

public class ConditionSellItemToTrader : ConditionOneTarget
{
	[_E066]
	public string trader { get; private set; }

	protected override List<object> IdentityFields()
	{
		List<object> list = base.IdentityFields();
		list.Add(trader);
		return list;
	}
}
