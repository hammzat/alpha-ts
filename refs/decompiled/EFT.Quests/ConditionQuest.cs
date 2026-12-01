using System.Collections.Generic;

namespace EFT.Quests;

public class ConditionQuest : ConditionOneTarget
{
	[_E066]
	public QuestStatus status { get; private set; }

	protected override List<object> IdentityFields()
	{
		List<object> list = base.IdentityFields();
		list.Add(status);
		return list;
	}
}
