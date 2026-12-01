using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Reflection")]
public class GoAndFindHim : ActionNode
{
	private enum FindingState
	{
		GoToEnemy,
		CustomPath,
		GoToAttackPoint,
		NotFoundPoints
	}

	[CompilerGenerated]
	private sealed class _E0EE
	{
		internal _E0FA[] _E000;

		internal GoAndFindHim _E001;

		internal Vector3 _E000(int _E000)
		{
			return _E001.m__E00F.position - this._E000[_E000].CustomNavigationPoint.Position;
		}
	}

	[CompilerGenerated]
	private sealed class _E0EF
	{
		internal CustomNavigationPoint[] _E000;

		internal GoAndFindHim _E001;

		internal Vector3 _E000(int _E000)
		{
			return _E001.m__E00F.position - this._E000[_E000].Position;
		}
	}

	private BotOwner m__E000;

	private Player m__E001;

	private readonly _E0FB m__E002 = new _E0FB();

	private Status m__E003;

	private _E4E8 m__E004;

	private float m__E005;

	private Vector3 m__E006;

	private Vector3 m__E007;

	private readonly _E0F6 m__E008 = new _E0F6();

	private _E115 m__E009;

	private _E116 m__E00A;

	private FindingState m__E00B;

	private bool m__E00C;

	private Vector3 m__E00D;

	private static System.Random m__E00E;

	private Transform m__E00F;

	private float m__E010;

	[CompilerGenerated]
	private static Func<_E0FA, bool> m__E011;

	[CompilerGenerated]
	private static Func<_E0FA, int> m__E012;

	[CompilerGenerated]
	private static Func<_E0FF, Vector3> _E013;

	private Status _E000
	{
		get
		{
			return this.m__E003;
		}
		set
		{
			this.m__E003 = value;
		}
	}

	static GoAndFindHim()
	{
		GoAndFindHim.m__E00E = new System.Random();
	}

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.GetPlayer;
		this.m__E00F = this.m__E001.Transform;
		this.m__E008._E000(this.m__E000);
		this.m__E00A = new _E116(this.m__E000);
		this.m__E009 = new _E115(this.m__E000, this.m__E00A);
	}

	public override void End()
	{
		if (this._E000 == Status.Error && this.m__E000.CanSay)
		{
			this.m__E000._E11E(EPhraseTrigger.OnLostVisual, 0f);
		}
	}

	public override void Start()
	{
		this.m__E000._E016(0.8f);
		this.m__E000._E017();
		this.m__E004 = this.m__E001.Physical.Sprinting;
		if (this.m__E000.Memory.CurrCoverPoint != null)
		{
			this.m__E000._E01A(this.m__E000.Memory.CurrCoverPoint.Origin);
		}
		_E000();
	}

	private void _E000()
	{
		this._E000 = Status.Running;
		this.m__E005 = Time.time + (float)UnityEngine.Random.Range(3, 7);
		this.m__E002._E000();
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null || !goalEnemy.IsVisible)
		{
			this.m__E00B = FindingState.NotFoundPoints;
			this._E000 = Status.Failure;
		}
		else
		{
			_E44B person = goalEnemy.Person;
			this.m__E00A._E000(person.Transform);
			this.m__E000.DiversionHelper._E001(person.WeaponRoot.position, this.m__E002, this.m__E000, this.m__E000.CustomNavigationPoints, _E5B4.HighPolyWithTerrainMask, 20f, _E001, _E007: true);
		}
	}

	private void _E001(_E0FB _E000)
	{
		if (_E000.Complete)
		{
			if (_E000.Succeed)
			{
				_E0FA obj = _E005();
				CustomNavigationPoint customNavigationPoint = _E006();
				_E007(obj, customNavigationPoint);
				this.m__E000._E01A(this.m__E00D = customNavigationPoint.Position);
			}
			else
			{
				this.m__E00B = FindingState.NotFoundPoints;
				_E00D();
			}
			this._E000 = Status.Running;
		}
	}

	public override Status Update()
	{
		if (this.m__E00C)
		{
			this.m__E00C = false;
			return this._E000 = Status.Ready;
		}
		if (this.m__E000.Memory.GoalEnemy == null)
		{
			return Status.Failure;
		}
		if (Time.time > this.m__E005 && this.m__E000.CanSay)
		{
			this.m__E000._E11E(EPhraseTrigger.OnLostVisual, 0f);
			this.m__E005 = Time.time + 9000f;
		}
		if (this.m__E00B != FindingState.NotFoundPoints)
		{
			_E00F();
		}
		this.m__E00A.Update();
		this.m__E009.Update(this.m__E007);
		if (this.m__E000.BotDebugState != null)
		{
			this.m__E000.BotDebugState.CurrentAction = _E914._E000(25660);
		}
		_E002();
		return this._E000;
	}

	private void _E002()
	{
		switch (this.m__E00B)
		{
		case FindingState.NotFoundPoints:
			_E00D();
			break;
		case FindingState.GoToEnemy:
			if (_E003())
			{
				_E004();
			}
			break;
		case FindingState.CustomPath:
			_E00A();
			break;
		case FindingState.GoToAttackPoint:
			if (_E003())
			{
				_E000();
			}
			this._E000 = Status.Running;
			break;
		}
	}

	public override void ResetStatus()
	{
		base.ResetStatus();
		if (this.m__E000 != null)
		{
			this.m__E000._E013(Vector2.zero);
		}
		if (!(this.m__E000 == null))
		{
			PathFinderManager._E002(this.m__E000);
			if (this.m__E000.DiversionHelper != null)
			{
				this.m__E000.DiversionHelper._E002(this.m__E000);
			}
		}
	}

	private bool _E003()
	{
		return Vector3.Distance(this.m__E00F.position, this.m__E006) < 0.5f;
	}

	private void _E004()
	{
		if (this.m__E000.Memory.GoalEnemy != null)
		{
			this.m__E000.Memory.GoalEnemy = null;
		}
		this._E000 = Status.Error;
	}

	private _E0FA _E005()
	{
		_E0FA[] array = this.m__E002.VantagePoints.Where(delegate(_E0FA _E000)
		{
			Vector3? leftPos = _E000.LeftPos;
			int result;
			if (!leftPos.HasValue)
			{
				Vector3? rightPos = _E000.RightPos;
				result = (rightPos.HasValue ? 1 : 0);
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}).ToArray();
		if (array.Length == 0)
		{
			_E00D();
			return null;
		}
		int num = _E0D1._E000(array.Length, (int _E000) => this.m__E00F.position - array[_E000].CustomNavigationPoint.Position);
		_E0FA obj;
		if ((float)GoAndFindHim.m__E00E.Next(0, 100) > 80f)
		{
			obj = array[num];
			this.m__E006 = _E00E(obj);
		}
		else
		{
			array = array.OrderBy((_E0FA _E000) => GoAndFindHim.m__E00E.Next()).ToArray();
			obj = array[0];
			this.m__E006 = _E00E(obj);
		}
		return obj;
	}

	private CustomNavigationPoint _E006()
	{
		CustomNavigationPoint[] customNavigationPoints = this.m__E000.CustomNavigationPoints;
		return (this.m__E000.Memory.CurrCoverPoint == null) ? customNavigationPoints[_E0D1._E000(customNavigationPoints.Length, (int _E000) => this.m__E00F.position - customNavigationPoints[_E000].Position)] : this.m__E000.Memory.CurrCoverPoint.Parent;
	}

	private void _E007(_E0FA _E000, CustomNavigationPoint _E001)
	{
		if (Physics.Raycast(this.m__E006, Vector3.down, out var hitInfo, 3f))
		{
			this.m__E006 = hitInfo.point;
		}
		else
		{
			this.m__E006 += Vector3.down;
		}
		_E0D7 memory = this.m__E000.Memory;
		Vector3[] array = memory.EnemyInfos.Values.Select((_E0FF obj) => obj.EnemyWeaponRootLastPos).ToArray();
		if (_E000 != null)
		{
			PathFinderManager._E003(this.m__E000.CustomNavigationPointsDict, _E000.CustomNavigationPoint, _E001, _E008, this.m__E000, array);
		}
	}

	private void _E008(CustomPath _E000)
	{
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.m__E003 = Status.Error;
			return;
		}
		this.m__E000._E017();
		if (_E000.Status == EPathStatus.Complete)
		{
			this.m__E000.Memory.LeanPoints.Clear();
			_E000._E000(new Corner
			{
				Pos = this.m__E006
			});
			this.m__E007 = goalEnemy.Person.WeaponRoot.position;
			_E000.Update(this.m__E007, this.m__E000.Memory.LeanPoints, this.m__E009);
		}
		else
		{
			this.m__E000.CurrPath = null;
			this.m__E000._E01A(this.m__E006);
			this.m__E00B = FindingState.GoToAttackPoint;
			_E009();
		}
	}

	private void _E009()
	{
		this.m__E000._E016(0.5f);
		this.m__E000._E018(1f);
		this.m__E000.Memory.CurrCoverPoint = null;
		this.m__E000.BotsGroup.CoverPointMaster._E004(this.m__E000.Memory.CurrCoverPoint);
	}

	private void _E00A()
	{
		if (this.m__E000.CurrPath == null)
		{
			_E1E1._E001(this.m__E000, _E914._E000(25647));
			this._E000 = Status.Error;
			return;
		}
		this.m__E010 -= Time.deltaTime;
		this._E000 = Status.Running;
		bool flag = _E00C();
		List<Corner> corners = this.m__E000.CurrPath.Corners;
		if (corners.Count == 0)
		{
			_E000();
		}
		else
		{
			_E00B(corners, flag);
		}
	}

	private void _E00B(IList<Corner> _E000, bool _E001)
	{
		_E000.RemoveAt(0);
		if (!_E001 && _E000.Count == 1 && this.m__E000.CanSay)
		{
			this.m__E000._E11E(EPhraseTrigger.OnLostVisual, 0f);
		}
		if (_E000.Count == 0)
		{
			this.m__E000.CurrPath = null;
			this._E000();
			return;
		}
		_E1E1._E001(this.m__E000, _E914._E000(25607));
		if (this.m__E000._E01A(this.m__E00D = _E000[0].Pos) != NavMeshPathStatus.PathComplete)
		{
			this._E000();
		}
	}

	private bool _E00C()
	{
		if (this.m__E010 > 0f)
		{
			return false;
		}
		if (this.m__E000.CanSay)
		{
			this.m__E000._E11E(EPhraseTrigger.OnLostVisual, 0f);
		}
		UnityEngine.Random.seed = (int)Time.time;
		this.m__E010 = UnityEngine.Random.Range(10f, 20f);
		return true;
	}

	private void _E00D()
	{
		_E1E1._E001(this.m__E000, _E914._E000(25842));
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null || !this.m__E000.Memory._E00B(goalEnemy.Person))
		{
			this.m__E00B = FindingState.NotFoundPoints;
			this.m__E003 = Status.Error;
			return;
		}
		Vector3 position = goalEnemy.Person.Transform.position;
		NavMeshPathStatus navMeshPathStatus = this.m__E000._E01A(this.m__E006 = position);
		if (navMeshPathStatus == NavMeshPathStatus.PathPartial || navMeshPathStatus == NavMeshPathStatus.PathInvalid)
		{
			if (this.m__E000.CanSay)
			{
				this.m__E000._E11E(EPhraseTrigger.OnLostVisual, 0f);
			}
			_E004();
		}
		else
		{
			this.m__E00B = FindingState.GoToEnemy;
		}
	}

	private Vector3 _E00E(_E0FA _E000)
	{
		UnityEngine.Random.seed = DateTime.Now.Millisecond;
		Vector3? leftPos = _E000.LeftPos;
		if (leftPos.HasValue)
		{
			Vector3? rightPos = _E000.RightPos;
			if (rightPos.HasValue)
			{
				return ((!(UnityEngine.Random.Range(0f, 100f) > 50f)) ? _E000.RightPos : _E000.LeftPos).Value;
			}
		}
		Vector3? leftPos2 = _E000.LeftPos;
		return ((!leftPos2.HasValue) ? _E000.RightPos : _E000.LeftPos).Value;
	}

	private void _E00F()
	{
		if (this.m__E000.CurrPath == null)
		{
			return;
		}
		this.m__E004.Current = 100f;
		List<Corner> corners = this.m__E000.CurrPath.Corners;
		if (corners.Count < 1)
		{
			return;
		}
		float sqrMagnitude = (this.m__E00F.position - corners[0].Pos).sqrMagnitude;
		if (sqrMagnitude * sqrMagnitude > 16f)
		{
			if (!this.m__E001.IsSprintEnabled)
			{
				this.m__E000._E018(1f, 0.3f);
				this.m__E001._E115(_E000: true);
			}
		}
		else if (this.m__E001.IsSprintEnabled)
		{
			this.m__E001._E115(_E000: false);
		}
	}

	[CompilerGenerated]
	private static bool _E010(_E0FA _E000)
	{
		Vector3? leftPos = _E000.LeftPos;
		int result;
		if (!leftPos.HasValue)
		{
			Vector3? rightPos = _E000.RightPos;
			result = (rightPos.HasValue ? 1 : 0);
		}
		else
		{
			result = 1;
		}
		return (byte)result != 0;
	}

	[CompilerGenerated]
	private static int _E011(_E0FA _E000)
	{
		return GoAndFindHim.m__E00E.Next();
	}

	[CompilerGenerated]
	private static Vector3 _E012(_E0FF _E000)
	{
		return _E000.EnemyWeaponRootLastPos;
	}
}
