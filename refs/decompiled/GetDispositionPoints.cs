using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GetVantagePoints")]
public class GetDispositionPoints : ActionNode
{
	[CompilerGenerated]
	private sealed class _E0EC
	{
		internal Vector3 _E000;

		internal Vector3 _E001;

		private static Func<CoverPoint, bool> m__E002;

		internal bool _E000(_E0FA _E000)
		{
			return _E000.CustomNavigationPoint.CovPoints.Any((CoverPoint coverPoint) => coverPoint.Owner == null) && Vector3.Dot(_E000.CustomNavigationPoint.ToWallVector, (this._E000 - _E000.CustomNavigationPoint.Position).normalized) > 0.1f;
		}

		internal int _E001(_E0FA _E000, _E0FA _E001)
		{
			Vector3 lhs = _E000.CustomNavigationPoint.Position - this._E000;
			Vector3 lhs2 = _E001.CustomNavigationPoint.Position - this._E000;
			if (Vector3.Dot(lhs, this._E001) < Vector3.Dot(lhs2, this._E001))
			{
				return 1;
			}
			return -1;
		}

		private static bool _E002(CoverPoint _E000)
		{
			return _E000.Owner == null;
		}
	}

	[CompilerGenerated]
	private sealed class _E0ED
	{
		internal CustomNavigationPoint[] _E000;

		internal GetDispositionPoints _E001;

		internal Vector3 _E000(int _E000)
		{
			return this._E000[_E000].Position - _E001.m__E001.position;
		}
	}

	public float MaxDistance;

	public bool SetVantagePointInMemory;

	private BotOwner m__E000;

	private Transform m__E001;

	private Transform m__E002;

	private _E0FF m__E003;

	private _E0FB m__E004;

	private bool _E005;

	private Status _E006;

	[CompilerGenerated]
	private static Func<CoverPoint, bool> _E007;

	[CompilerGenerated]
	private static Func<_E0FA, CustomNavigationPoint> _E008;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
		this.m__E002 = this.m__E000.WeaponRoot;
	}

	public override void Start()
	{
		this.m__E004 = this.m__E000.Memory.VantagePointsContainer;
		this.m__E003 = this.m__E000.Memory._E002(this.m__E001.position);
		if (this.m__E003 == null)
		{
			this.m__E004.Complete = true;
			return;
		}
		this.m__E000.DiversionHelper._E001(this.m__E002.position, this.m__E004, this.m__E000, this.m__E000.CustomNavigationPoints, _E5B4.HighPolyWithTerrainMask, MaxDistance, _E000);
		_E006 = Status.Running;
	}

	public void _E000(_E0FB _E000)
	{
		if (!this.m__E004.Complete || !this.m__E004.Succeed)
		{
			_E006 = Status.Error;
			return;
		}
		if (this.m__E004.VantagePoints.Count == 0)
		{
			this.m__E000.Memory.DispositionNeed = false;
			this.m__E000.Memory.DamageHaved = false;
			_E006 = Status.Error;
		}
		if (SetVantagePointInMemory)
		{
			_E001();
		}
		_E006 = Status.Success;
	}

	public override Status Update()
	{
		if (_E005)
		{
			_E005 = false;
			_E006 = Status.Ready;
		}
		return _E006;
	}

	private void _E001()
	{
		CustomNavigationPoint customNavigationPoint = _E002();
		Vector3 enemyPoint = this.m__E004.EnemyPoint;
		Vector3 rhs = customNavigationPoint.Position - enemyPoint;
		List<_E0FA> list = this.m__E004.VantagePoints.Where((_E0FA _E000) => _E000.CustomNavigationPoint.CovPoints.Any((CoverPoint coverPoint) => coverPoint.Owner == null) && Vector3.Dot(_E000.CustomNavigationPoint.ToWallVector, (enemyPoint - _E000.CustomNavigationPoint.Position).normalized) > 0.1f).ToList();
		list.Sort(delegate(_E0FA _E000, _E0FA _E001)
		{
			Vector3 lhs = _E000.CustomNavigationPoint.Position - enemyPoint;
			Vector3 lhs2 = _E001.CustomNavigationPoint.Position - enemyPoint;
			return (Vector3.Dot(lhs, rhs) < Vector3.Dot(lhs2, rhs)) ? 1 : (-1);
		});
		if (list.Count > 0)
		{
			this.m__E004.CurrPoint = list[Mathf.FloorToInt((float)list.Count / 2f)];
			this.m__E004.CurrPoint.CustomNavigationPoint.CovPoints.First((CoverPoint _E000) => _E000.Owner == null).Owner = this.m__E000;
			this.m__E000.BotsGroup.CoverPointMaster._E004(this.m__E000.Memory.CurrCoverPoint);
			this.m__E000.Memory.CurrCoverPoint = null;
		}
	}

	private CustomNavigationPoint _E002()
	{
		CustomNavigationPoint[] array = this.m__E004.VantagePoints.Select((_E0FA _E000) => _E000.CustomNavigationPoint).ToArray();
		_E0D7 memory = this.m__E000.Memory;
		if (memory.CurrCoverPoint != null)
		{
			return memory.CurrCoverPoint.Parent;
		}
		int num = _E0D1._E000(array.Length, (int _E000) => array[_E000].Position - this.m__E001.position);
		return array[num];
	}

	public override void ResetStatus()
	{
		base.ResetStatus();
		_E005 = false;
	}

	[CompilerGenerated]
	private static bool _E003(CoverPoint _E000)
	{
		return _E000.Owner == null;
	}

	[CompilerGenerated]
	private static CustomNavigationPoint _E004(_E0FA _E000)
	{
		return _E000.CustomNavigationPoint;
	}
}
