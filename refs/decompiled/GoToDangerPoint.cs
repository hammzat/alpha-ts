using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GoToDangerPoint")]
public class GoToDangerPoint : ActionNode
{
	public const float UPDATE_TIME = 1f;

	public const float NOT_REACHEBLE_TIME = 1f;

	public bool SitdownInPoint;

	private BotOwner m__E000;

	private Transform m__E001;

	private float _E002;

	private float _E003 = 0.5f;

	private float _E004;

	private bool _E005;

	private float _E006;

	private bool _E007;

	private Vector3 _E008;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
		_E006 = 1f;
		_E001();
	}

	public override Status Update()
	{
		if (_E007)
		{
			_E007 = false;
			return Status.Ready;
		}
		_E002 -= Time.deltaTime;
		if (_E002 < 0f)
		{
			_E001();
		}
		_E112 goalTarget = this.m__E000.Memory.GoalTarget;
		if (goalTarget == null || goalTarget.IsCome)
		{
			return Status.Failure;
		}
		_E008 = goalTarget.Position;
		this.m__E000._E01A(_E008);
		this.m__E000._E01C(_E008);
		if (!_E005)
		{
			this.m__E000._E018(1f);
			this.m__E000._E016(1f);
			this.m__E000._E01A(goalTarget.Position);
			_E005 = true;
		}
		if (!this.m__E000.IsCurrentPathComplete)
		{
			return Status.Running;
		}
		_E000();
		return Status.Success;
	}

	private void _E000()
	{
		this.m__E000.Memory.GoalTarget.IsCome = true;
		this.m__E000._E018(0.01f);
		this.m__E000._E015();
	}

	private void _E001()
	{
		_E002 = 1f;
		_E005 = false;
	}

	public override void ResetStatus()
	{
		base.ResetStatus();
		_E007 = false;
	}
}
