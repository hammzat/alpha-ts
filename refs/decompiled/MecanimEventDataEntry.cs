using System;
using UnityEngine;

[Serializable]
public class MecanimEventDataEntry
{
	public UnityEngine.Object animatorController;

	public int layer;

	public int stateNameHash;

	public MecanimEvent[] events;

	public MecanimEventDataEntry()
	{
		events = new MecanimEvent[0];
	}

	public MecanimEventDataEntry(MecanimEventDataEntry _E000)
	{
		animatorController = _E000.animatorController;
		layer = _E000.layer;
		stateNameHash = _E000.stateNameHash;
		if (_E000.events == null)
		{
			events = new MecanimEvent[0];
			return;
		}
		events = new MecanimEvent[_E000.events.Length];
		for (int i = 0; i < events.Length; i++)
		{
			events[i] = new MecanimEvent(_E000.events[i]);
		}
	}
}
