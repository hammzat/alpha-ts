using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EventCondition
{
	public List<EventConditionEntry> conditions;

	private EventConditionEntry[] conditionEntries;

	public EventCondition()
	{
		conditions = new List<EventConditionEntry>();
	}

	public EventCondition(IList<EventConditionEntry> _E000)
	{
		conditions = ((_E000.Count <= 0) ? new List<EventConditionEntry>() : new List<EventConditionEntry>(_E000));
	}

	public bool _E000(Animator _E000)
	{
		if (conditions.Count == 0)
		{
			return true;
		}
		if (conditionEntries == null)
		{
			conditionEntries = new EventConditionEntry[conditions.Count];
			for (int i = 0; i < conditions.Count; i++)
			{
				conditionEntries[i] = conditions[i];
			}
		}
		for (int j = 0; j < conditionEntries.Length; j++)
		{
			if (!string.IsNullOrEmpty(conditionEntries[j].conditionParam) && !conditionEntries[j]._E000(_E000))
			{
				return false;
			}
		}
		return true;
	}
}
