using System.Collections.Generic;

namespace EFT.Quests;

public abstract class ConditionOneTarget : Condition
{
	[_E066]
	public string target { get; private set; }

	protected override List<object> IdentityFields()
	{
		List<object> list = base.IdentityFields();
		list.Add(target);
		return list;
	}
}
