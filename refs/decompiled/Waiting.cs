using BehaviourMachine;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Waiting")]
public class Waiting : ActionNode
{
	public float WaitingTime;

	private float _E000;

	public override void Start()
	{
		_E000 = WaitingTime;
	}

	public override Status Update()
	{
		if (_E000 > 0f)
		{
			_E000 -= Time.deltaTime;
			return Status.Running;
		}
		return Status.Success;
	}
}
