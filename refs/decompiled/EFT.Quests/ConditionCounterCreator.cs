using System.Collections.Generic;

namespace EFT.Quests;

public class ConditionCounterCreator : Condition
{
	[_E066]
	public _E540 counter { get; private set; }

	[_E066]
	public _E545.Type type { get; private set; }

	protected override List<object> IdentityFields()
	{
		List<object> list = base.IdentityFields();
		list.Add(counter.id);
		return list;
	}
}
