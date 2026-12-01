using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "StandUp")]
public class GoToDivesrionPoint : ActionNode
{
	private BotOwner m__E000;

	private CustomPath m__E001;

	private int m__E002;

	private Vector3 _E003;

	private float _E004;

	private Vector3 _E005;

	private Vector3 _E006 = Vector3.up * 1.36f;

	private bool _E007;

	private _E0FB _E008;

	private Transform _E009;

	private Transform _E00A;

	[CompilerGenerated]
	private static Func<_E0FF, bool> _E00B;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E009 = this.m__E000.Transform;
		_E00A = this.m__E000.WeaponRoot;
	}

	public override void Start()
	{
		_E008 = this.m__E000.Memory.VantagePointsContainer;
		this.m__E001 = this.m__E000.CurrPath;
		this.m__E002 = 0;
		_E003 = this.m__E001.Corners[this.m__E002].Pos;
		this.m__E000._E01A(_E003);
		_E005 = _E008.EnemyPoint;
	}

	public override Status Update()
	{
		if (this.m__E000.Memory.EnemyInfos.Values.First((_E0FF _E000) => _E000.CanShoot) == null)
		{
			_E000();
		}
		if ((_E009.position - _E003).magnitude < 1f)
		{
			if (this.m__E002 == this.m__E001.Corners.Count - 1)
			{
				this.m__E000.Memory.DamageHaved = false;
				return Status.Success;
			}
			this.m__E000._E01A(_E003 = this.m__E001.Corners[++this.m__E002].Pos);
			return Status.Running;
		}
		return Status.Running;
	}

	private void _E000()
	{
		_E004 -= Time.deltaTime;
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		Vector3 enemyWeaponRootLastPos = this.m__E000.Memory.GoalEnemy.EnemyWeaponRootLastPos;
		if ((_E00A.position - enemyWeaponRootLastPos).magnitude > 4f && !Physics.Linecast(_E00A.position, enemyWeaponRootLastPos, _E5B4.HighPolyWithTerrainMask))
		{
			this.m__E000._E01C(enemyWeaponRootLastPos);
			return;
		}
		if (Vector3.Dot(_E005 - _E009.position + _E006, this.m__E000.NormalizedVelocity) < 0.1f)
		{
			this.m__E000._E01B(0.1f);
			return;
		}
		if (_E004 < 0f)
		{
			Vector3 vector = ((!_E007) ? (_E008.EnemyPoint - _E006) : this.m__E000.Memory.GoalEnemy.Person.Transform.position);
			_E001(vector, _E009.position);
			_E004 = 1.5f;
		}
		this.m__E000._E01C(_E005, 0.1f);
	}

	private void _E001(Vector3 _E000, Vector3 _E001)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (!NavMesh.CalculatePath(_E000, _E001, -1, navMeshPath))
		{
			return;
		}
		for (int i = 0; i < navMeshPath.corners.Length; i++)
		{
			if (!Physics.Linecast(navMeshPath.corners[i] + _E006, _E001 + _E006, _E5B4.HighPolyWithTerrainMask))
			{
				_E005 = navMeshPath.corners[i] + _E006;
				break;
			}
		}
	}

	[CompilerGenerated]
	private static bool _E002(_E0FF _E000)
	{
		return _E000.CanShoot;
	}
}
