using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "AttackRunnig")]
public class AttackMoving : ActionNode
{
	public float UpdateTime = 1f;

	public bool StopWhenVisibleOutMove;

	public float DangerTime = 1.5f;

	private BotOwner m__E000;

	private Transform m__E001;

	private Transform m__E002;

	private float m__E003;

	private float m__E004;

	private readonly _E0E9 _E005 = new _E0E9();

	private bool _E006;

	private Vector3 _E007;

	private readonly Vector3 _E008 = Vector3.up * 1.36f;

	private readonly Vector3 _E009 = Vector3.down * 0.42f;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
		this.m__E002 = this.m__E000.GetPlayer.WeaponRoot;
	}

	public override void Start()
	{
		_E000();
		this.m__E000._E015();
	}

	private void _E000()
	{
		this.m__E000.BotsGroup.CoverPointMaster._E001(this.m__E000, _E005);
		this.m__E004 = UpdateTime;
		_E006 = false;
	}

	public override Status Update()
	{
		this.m__E000._E016(1f);
		_E001();
		if (StopWhenVisibleOutMove)
		{
			_E002();
		}
		this.m__E004 -= Time.deltaTime;
		if (this.m__E004 < 0f)
		{
			_E000();
		}
		if (_E005.Error)
		{
			_E005.Point = null;
			return Status.Success;
		}
		if (_E005.Point == null)
		{
			return Status.Running;
		}
		if (!_E006)
		{
			_E006 = true;
			_E003();
			_E005.Point = null;
		}
		return Status.Running;
	}

	private void _E001()
	{
		Vector3 position = this.m__E002.position;
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			Transform weaponRoot = goalEnemy.Person.WeaponRoot;
			Vector3 normalized = (position - weaponRoot.position).normalized;
			if (!(Vector3.Dot(-weaponRoot.up, normalized) < 0.7f) && !Physics.Linecast(weaponRoot.position - weaponRoot.up * 0.1f, position, _E5B4.HighPolyWithTerrainMask))
			{
				this.m__E003 -= Time.deltaTime;
			}
		}
	}

	private void _E002()
	{
		if (this.m__E003 < 0f)
		{
			this.m__E003 = Random.Range(1.5f, 3f);
			this.m__E000._E017();
			return;
		}
		_E0FF goalEnemy = this.m__E000.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		Vector3 position = goalEnemy.Person.WeaponRoot.position;
		_E007 = this.m__E000.NormalizedVelocity;
		if (Physics.Linecast(this.m__E002.position + _E007, position, out var _, _E5B4.HighPolyWithTerrainMask) || _E004())
		{
			if (!Physics.Linecast(this.m__E001.position + _E008 + _E009, position, _E5B4.HighPolyWithTerrainMask))
			{
				this.m__E000._E018(0.1f);
			}
			this.m__E000._E016(1f);
			this.m__E000._E019();
		}
		else
		{
			this.m__E000._E013(Vector2.zero);
			if ((this.m__E001.position - this.m__E000.Destination).sqrMagnitude > 6f)
			{
				this.m__E000._E018(1f);
			}
			this.m__E000._E017();
		}
	}

	private void _E003()
	{
		Vector3 origin = _E005.Point.Origin;
		this.m__E000._E01A(origin);
		this.m__E000._E019();
	}

	private bool _E004()
	{
		for (int i = 0; i < this.m__E000.BotsGroup.AllyCount; i++)
		{
			if (this.m__E000.BotsGroup._E002(i).HealthController.IsAlive && this.m__E000.Memory.GoalEnemy != null)
			{
				Vector3 vector = this.m__E002.position + _E007 * 2f;
				Vector3 enemyWeaponRootLastPos = this.m__E000.Memory.GoalEnemy.EnemyWeaponRootLastPos;
				Vector3 lhs = enemyWeaponRootLastPos - vector;
				Vector3 rhs = this.m__E000.BotsGroup._E002(i).Transform.position - vector;
				if (Physics.Linecast(vector, enemyWeaponRootLastPos, out var _, _E5B4.HighPolyWithTerrainMask))
				{
					return false;
				}
				if (Vector3.Dot(lhs, rhs) < 0f)
				{
					return false;
				}
				float magnitude = Vector3.Cross(lhs, rhs).magnitude;
				float num = magnitude / lhs.magnitude;
				float num2 = Mathf.Clamp(rhs.magnitude / 20f, 2f, 10f);
				if (num < num2)
				{
					return true;
				}
			}
		}
		return false;
	}
}
