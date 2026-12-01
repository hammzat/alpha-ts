using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "LookAround", icon = "Look")]
public class LookAround : ActionNode
{
	public const float ACTION_DELAY = 1.8f;

	private BotOwner _E000;

	private int _E001;

	private Vector3? _E002;

	private float _E003;

	public override void Start()
	{
		base.Start();
	}

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E000.Memory.GoalTarget == null || !_E000.Memory.GoalTarget.IsCome)
		{
			return Status.Failure;
		}
		if (_E003 > Time.time)
		{
			return Status.Running;
		}
		Vector3? vector = _E002;
		if (vector.HasValue && _E001 >= 0)
		{
			_E000.Memory.GoalTarget._E002(_E001);
			_E002 = null;
		}
		Vector3? vector2 = _E002;
		if (!vector2.HasValue)
		{
			_E001 = _E000.Memory.GoalTarget._E003(out _E002);
			Vector3? vector3 = _E002;
			if (!vector3.HasValue)
			{
				_E000.BotsGroup._E01C(_E000.Memory.GoalTarget);
				_E000.Memory.GoalTarget = null;
				_E002 = null;
				_E001 = -1;
				_E003 = 0f;
				return Status.Success;
			}
			_E000._E01C(_E002.Value);
			_E003 = 1.8f * (Random.value + 0.5f) + Time.time;
		}
		return Status.Running;
	}
}
