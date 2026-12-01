using System.Collections.Generic;
using UnityEngine;

public class MecanimEventEmitterWithData : MecanimEventEmitter
{
	public MecanimEventData Data;

	private new Dictionary<int, Dictionary<int, Dictionary<int, List<MecanimEvent>>>> _E000;

	private new readonly Dictionary<int, Dictionary<int, AnimatorStateInfo>> _E001 = new Dictionary<int, Dictionary<int, AnimatorStateInfo>>();

	protected override void Start()
	{
		if (Data == null)
		{
			base.enabled = false;
			return;
		}
		_E000 = _E439._E008(Data);
		base.Start();
	}

	protected override void GetMecanimEvents(List<MecanimEvent> results)
	{
		_E439._E004(results, _E000, _E001, animatorController.GetInstanceID(), animator);
	}
}
