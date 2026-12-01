using System;
using System.Collections;
using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Node for opening door", icon = "OpenDoor")]
public class DoorOpening : ActionNode
{
	private bool m__E000;

	private NavMeshLink m__E001;

	private Door m__E002;

	private BotOwner m__E003;

	private System.Random m__E004;

	private float _E005;

	private bool _E006;

	private NavMeshLink[] _E007;

	private UnityEngine.Coroutine _E008;

	private Transform _E009;

	public override void Awake()
	{
		this.m__E003 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E009 = this.m__E003.WeaponRoot;
		this.m__E004 = new System.Random();
	}

	public override Status Update()
	{
		if (this.m__E003.BotState != EBotState.Active)
		{
			return Status.Success;
		}
		if (_E007 == null)
		{
			_E007 = this.m__E003.BotsGroup.BotZone.Links;
			return Status.Success;
		}
		if (this.m__E000)
		{
			this.m__E003.BotDebugState.CurrentAction = _E914._E000(25649);
			this.m__E003._E014(0f);
			return Status.Running;
		}
		_E006 = false;
		this.m__E001 = null;
		this.m__E002 = null;
		Vector3 position = _E009.position;
		for (int i = 0; i < _E007.Length; i++)
		{
			if (!(Mathf.Abs(_E007[i].Door.CurrentAngle) > 30f))
			{
				this.m__E001 = _E007[i];
				_E006 = (this.m__E001.Position - position).magnitude < 1f;
				if (_E006 && _E004(this.m__E003.NavmeshPath, this.m__E001.Door))
				{
					_E001();
					return Status.Running;
				}
			}
		}
		return Status.Success;
	}

	private bool _E000()
	{
		foreach (KeyValuePair<_E44B, _E0FF> enemyInfo in this.m__E003.Memory.EnemyInfos)
		{
			if (enemyInfo.Value.IsVisible)
			{
				this.m__E003.GetPlayer._E118(this.m__E002, EInteractionType.Breach);
				return true;
			}
		}
		return false;
	}

	public void _E001()
	{
		this.m__E000 = true;
		this.m__E002 = this.m__E001.Door;
		this.m__E003._E019();
		if (_E000())
		{
			_E005 = 2.5f;
			_E002();
		}
		else
		{
			_E002();
		}
	}

	private void _E002()
	{
		_E008 = StaticManager.Instance.StartCoroutine(_E003(_E005));
	}

	private IEnumerator _E003(float _E000)
	{
		if (this.m__E003.GetPlayer == null)
		{
			yield break;
		}
		if (Mathf.Abs(this.m__E002.CurrentAngle) < 30f && this.m__E002.DoorState != WorldInteractiveObject.EDoorState.Open)
		{
			int num = this.m__E004.Next(0, 100);
			if (num >= 40)
			{
				_E005 = 2.2f;
				if (this.m__E002.DoorState != WorldInteractiveObject.EDoorState.Interacting)
				{
					this.m__E003.GetPlayer._E118(this.m__E002, EInteractionType.Open);
				}
				yield return new WaitForSeconds(_E000);
				StaticManager._E003(_E003(_E005));
			}
			else
			{
				_E005 = 2f;
				if (this.m__E002.DoorState != WorldInteractiveObject.EDoorState.Interacting)
				{
					this.m__E003.GetPlayer._E118(this.m__E002, EInteractionType.Breach);
				}
				yield return new WaitForSeconds(_E000);
				StaticManager._E003(_E003(_E005));
			}
		}
		else
		{
			this.m__E003._E017();
			this.m__E000 = false;
		}
	}

	private bool _E004(_E0DC._E0DD _E000, Door _E001)
	{
		if ((int)(_E001.DoorState & WorldInteractiveObject.EDoorState.Locked) > 0)
		{
			return false;
		}
		return true;
	}

	public override void Reset()
	{
		if (_E008 != null)
		{
			StaticManager._E004(_E008);
		}
	}
}
