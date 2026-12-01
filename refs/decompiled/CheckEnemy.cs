using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "CheckEnemy")]
public class CheckEnemy : ActionNode
{
	[CompilerGenerated]
	private sealed class _E0EA
	{
		internal _E0FA[] _E000;

		internal CheckEnemy _E001;

		internal Vector3 _E000(int _E000)
		{
			return this._E000[_E000].CustomNavigationPoint.Position - _E001.m__E001.position;
		}
	}

	private BotOwner m__E000;

	private Transform m__E001;

	private Status m__E002;

	private Vector3? m__E003;

	[CompilerGenerated]
	private static Func<_E0FA, bool> m__E004;

	[CompilerGenerated]
	private static Func<CoverPoint, bool> m__E005;

	[CompilerGenerated]
	private static Func<CoverPoint, bool> m__E006;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
		this.m__E003 = null;
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (this.m__E000.Memory.GoalEnemy == null)
		{
			this.m__E002 = Status.Failure;
		}
		else
		{
			this.m__E000.DiversionHelper._E001(goalEnemy.EnemyLastPosition, this.m__E000.Memory.VantagePointsContainer, this.m__E000, this.m__E000.CustomNavigationPoints, _E5B4.HighPolyWithTerrainMask, 40f, _E000);
		}
	}

	public override Status Update()
	{
		_E003();
		return this.m__E002;
	}

	public void _E000(_E0FB _E000)
	{
		if (!_E000.Complete)
		{
			return;
		}
		if (_E000.Succeed)
		{
			if (_E000.VantagePoints.Count == 0)
			{
				this.m__E002 = Status.Error;
				return;
			}
			_E001(_E000);
			_E002(_E000);
			this.m__E002 = Status.Success;
		}
		if (!_E000.Succeed)
		{
			this.m__E002 = Status.Error;
		}
	}

	private void _E001(_E0FB _E000)
	{
		_E0FA[] array = _E000.VantagePoints.Where((_E0FA obj) => obj.CustomNavigationPoint.CovPoints.Any((CoverPoint coverPoint) => coverPoint.Owner == null)).ToArray();
		int num = _E0D1._E000(array.Length, (int num2) => array[num2].CustomNavigationPoint.Position - this.m__E001.position);
		_E000.CurrPoint = array[num];
		_E000.CurrPoint.CustomNavigationPoint.CovPoints.First((CoverPoint coverPoint) => coverPoint.Owner == null).Owner = this.m__E000;
		this.m__E000.BotsGroup.CoverPointMaster._E004(this.m__E000.Memory.CurrCoverPoint);
		this.m__E000.Memory.CurrCoverPoint = null;
	}

	private void _E002(_E0FB _E000)
	{
		_E0FA currPoint = _E000.CurrPoint;
		Vector3? vector;
		if (currPoint.LeftPos.HasValue)
		{
			vector = currPoint.LeftPos;
		}
		else
		{
			if (!currPoint.RightPos.HasValue)
			{
				this.m__E002 = Status.Success;
				return;
			}
			vector = currPoint.RightPos;
		}
		this.m__E003 = vector.Value;
		this.m__E000._E01A(vector.Value);
	}

	private void _E003()
	{
		if (this.m__E003.HasValue)
		{
			Vector3 vector = this.m__E003.Value - this.m__E001.position;
			vector.y = 0f;
			this.m__E002 = ((vector.magnitude < 0.3f) ? Status.Success : Status.Running);
		}
	}

	[CompilerGenerated]
	private static bool _E004(_E0FA _E000)
	{
		return _E000.CustomNavigationPoint.CovPoints.Any((CoverPoint coverPoint) => coverPoint.Owner == null);
	}

	[CompilerGenerated]
	private static bool _E005(CoverPoint _E000)
	{
		return _E000.Owner == null;
	}

	[CompilerGenerated]
	private static bool _E006(CoverPoint _E000)
	{
		return _E000.Owner == null;
	}
}
