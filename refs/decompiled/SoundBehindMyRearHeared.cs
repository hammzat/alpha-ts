using System;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "SoundBehindRearHeared")]
public class SoundBehindMyRearHeared : ActionNode
{
	private BotOwner _E000;

	private Transform _E001;

	private _E0D7 _E002;

	private float _E003;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = _E000.Transform;
	}

	public override void Start()
	{
		_E002 = _E000.Memory;
	}

	public override Status Update()
	{
		if (_E003 > 0f)
		{
			_E003 -= Time.deltaTime;
			return Status.Success;
		}
		if (_E002.PressingLookPoint.HasValue)
		{
			_E000._E01C(_E002.PressingLookPoint.Value);
			UnityEngine.Random.seed = DateTime.Now.Second;
			_E003 = UnityEngine.Random.Range(1f, 2f);
		}
		return Status.Success;
	}
}
