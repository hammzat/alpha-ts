using System;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GoToCoverPoint")]
public class GoToCoverPoint : ActionNode
{
	public float UpdateTime = 1f;

	public float CheckNotReachableTime = 1f;

	public bool SitdownInPoint;

	private BotOwner m__E000;

	private Transform m__E001;

	private float _E002;

	private _E0E9 _E003 = new _E0E9();

	private float _E004 = 0.5f;

	private float _E005;

	private bool _E006;

	private float _E007;

	private bool _E008;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
		_E007 = CheckNotReachableTime;
		CoverPoint currCoverPoint = this.m__E000.Memory.CurrCoverPoint;
		if (currCoverPoint != null)
		{
			this.m__E000._E01A(currCoverPoint.Origin);
		}
		_E001();
	}

	public override Status Update()
	{
		if (_E008)
		{
			_E008 = false;
			return Status.Ready;
		}
		_E002 -= Time.deltaTime;
		if (_E002 < 0f)
		{
			_E001();
		}
		if (_E003.Error)
		{
			return Status.Success;
		}
		if (_E003.Point == null)
		{
			return Status.Running;
		}
		if (!_E006)
		{
			this.m__E000._E018(1f);
			this.m__E000._E016(1f);
			this.m__E000._E01A(_E003.Point.Origin);
			_E006 = true;
		}
		Vector3 vector = _E003.Point.Origin - this.m__E001.position;
		vector.y = ((!(Math.Abs(vector.y) > 1f)) ? 0f : vector.y);
		_E005 = vector.magnitude;
		if (_E005 > _E004)
		{
			return Status.Running;
		}
		_E000();
		return Status.Success;
	}

	private void _E000()
	{
		this.m__E000._E018(0.01f);
		this.m__E000._E015();
	}

	private void _E001()
	{
		_E002 = UpdateTime;
		_E003.Point = null;
		_E003.Error = false;
		_E006 = false;
		this.m__E000.BotsGroup.CoverPointMaster._E001(this.m__E000, _E003);
	}

	public override void ResetStatus()
	{
		base.ResetStatus();
		_E008 = false;
	}
}
