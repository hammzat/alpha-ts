using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GoToWaitingPosition")]
public class GoToWaitingPoint : ActionNode
{
	private BotOwner m__E000;

	private Transform m__E001;

	private CustomNavigationPoint[] m__E002 = new CustomNavigationPoint[100];

	private int m__E003;

	private CustomNavigationPoint m__E004;

	private Status _E005;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
		_E001();
		if (this.m__E003 == 0)
		{
			_E005 = Status.Failure;
			return;
		}
		this.m__E004 = _E003();
		if (this.m__E000._E01A(this.m__E004.Position) != NavMeshPathStatus.PathComplete)
		{
			_E005 = Status.Failure;
		}
		else
		{
			this.m__E000.Memory.CurrCoverPoint = this.m__E004.CovPoints[0];
		}
	}

	public override Status Update()
	{
		_E000();
		return _E005;
	}

	private void _E000()
	{
		if (this.m__E004 != null)
		{
			float sqrMagnitude = (this.m__E004.Position - this.m__E001.position).sqrMagnitude;
			if (sqrMagnitude > 0.1f)
			{
				_E005 = Status.Running;
				return;
			}
			this.m__E000._E018(0.1f);
			_E005 = Status.Success;
		}
	}

	private void _E001()
	{
		this.m__E003 = 0;
		CustomNavigationPoint[] customNavigationPoints = this.m__E000.CustomNavigationPoints;
		for (int i = 0; i < customNavigationPoints.Length && i < this.m__E002.Length; i++)
		{
			if ((this.m__E001.position - customNavigationPoints[i].Position).sqrMagnitude < 2500f && _E002(customNavigationPoints[i]))
			{
				this.m__E002[this.m__E003] = customNavigationPoints[i];
				this.m__E003++;
			}
		}
	}

	private bool _E002(CustomNavigationPoint _E000)
	{
		_E0D7 memory = this.m__E000.Memory;
		foreach (KeyValuePair<_E44B, _E0FF> enemyInfo in memory.EnemyInfos)
		{
			Vector3 normalized = (enemyInfo.Value.EnemyLastPosition - _E000.Position).normalized;
			if (!(Vector3.Dot(normalized, _E000.ToWallVector) < 0.5f))
			{
				continue;
			}
			return false;
		}
		List<_E112> placesForCheck = this.m__E000.BotsGroup.PlacesForCheck;
		for (int i = 0; i < placesForCheck.Count; i++)
		{
			Vector3 normalized2 = (placesForCheck[i].Position - _E000.Position).normalized;
			if (Vector3.Dot(normalized2, _E000.ToWallVector) < 0.5f)
			{
				return false;
			}
		}
		return true;
	}

	private CustomNavigationPoint _E003()
	{
		int num = _E0D1._E000(this.m__E003, (int _E000) => this.m__E002[_E000].Position - this.m__E001.position);
		return this.m__E002[num];
	}

	[CompilerGenerated]
	private Vector3 _E004(int _E000)
	{
		return this.m__E002[_E000].Position - this.m__E001.position;
	}
}
