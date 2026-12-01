using System;
using System.Collections;
using System.Linq;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for patrol node", icon = "GoToNextPoint")]
public class Patrolling : ActionNode
{
	private const int m__E000 = 30;

	private int m__E001;

	private int m__E002;

	private BotOwner m__E003;

	private Transform m__E004;

	private Transform[] _E005;

	private float _E006;

	private float _E007;

	private int _E008;

	public override void Awake()
	{
		this.m__E003 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E004 = this.m__E003.Transform;
		StaticManager._E003(_E004());
		_E006 = _E001();
	}

	public override void Start()
	{
		_E002(this.m__E003.BotsGroup.BotZone.PatrolPoints);
		if (_E005.Length > 0)
		{
			this.m__E003._E01A(_E005[this.m__E002].position);
			this.m__E003._E016(0.4f);
			if (_E005.Length > 0)
			{
				this.m__E002--;
				_E000();
			}
		}
	}

	public override Status Update()
	{
		this.m__E003.BotDebugState.CurrentAction = _E914._E000(25824);
		_E006 -= Time.deltaTime;
		if (_E006 < 0f && this.m__E003.CanSay)
		{
			this.m__E003._E11E(EPhraseTrigger.OnMutter, 0f);
			_E006 = _E001();
		}
		if (this.m__E001 == _E005.Length)
		{
			return Status.Failure;
		}
		if (!this.m__E003.HasPathAndNotComplete)
		{
			this.m__E003._E01A(_E005[this.m__E002].position);
		}
		this.m__E003._E01B(0.1f);
		Vector3 vector = _E005[this.m__E002].position - this.m__E004.position;
		vector.y = ((!(Mathf.Abs(vector.y) > 0.3f)) ? 0f : vector.y);
		return (!(vector.magnitude < 0.3f)) ? Status.Running : _E000();
	}

	private Status _E000()
	{
		this.m__E002++;
		if (this.m__E002 >= _E005.Length)
		{
			this.m__E002 = 0;
		}
		if (this.m__E003._E01A(_E005[this.m__E002].position) != NavMeshPathStatus.PathComplete)
		{
			this.m__E001++;
			if (this.m__E001 == _E005.Length)
			{
				return Status.Failure;
			}
			StaticManager.Instance.StartCoroutine(_E003());
			return Status.Running;
		}
		return Status.Running;
	}

	private float _E001()
	{
		UnityEngine.Random.seed = DateTime.Now.Millisecond;
		return UnityEngine.Random.Range(15, 30);
	}

	private void _E002(Transform[] _E000)
	{
		_E005 = _E000._E007().ToArray();
		this.m__E002 = 0;
	}

	private IEnumerator _E003()
	{
		yield return new WaitForSeconds(1f);
		_E000();
	}

	private IEnumerator _E004()
	{
		yield return new WaitForSeconds(5f);
		this.m__E001 = 0;
		StaticManager._E003(_E004());
	}
}
