using System;
using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "GoToWaitingPosition")]
public class WaitingInspection : ActionNode
{
	private BotOwner m__E000;

	private Transform m__E001;

	private CustomNavigationPoint m__E002;

	private Vector3 m__E003 = Vector3.up;

	private Vector3 m__E004;

	private Vector3 _E005;

	private float _E006;

	private Queue<Vector3> _E007 = new Queue<Vector3>();

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		this.m__E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
		this.m__E002 = this.m__E000.Memory.CurrCoverPoint.Parent;
		_E003();
		_E000();
		_E001();
	}

	private void _E000()
	{
		_E005 = Vector3.Cross(Vector3.up, this.m__E002.ToWallVector);
		this.m__E004 = Vector3.Cross(this.m__E002.ToWallVector, Vector3.up);
		Vector3 vector = this.m__E002.Position + this.m__E003;
		bool flag = Physics.Raycast(vector, _E005, out var _, 20f, _E5B4.HighPolyWithTerrainMask);
		bool flag2 = Physics.Raycast(vector, this.m__E004, out var _, 20f, _E5B4.HighPolyWithTerrainMask);
		if (flag2 && flag)
		{
			this.m__E000._E01C(vector - this.m__E002.ToWallVector);
			return;
		}
		if (flag2)
		{
			this.m__E000._E01C(vector + _E005);
		}
		if (flag)
		{
			this.m__E000._E01C(vector + this.m__E004);
		}
	}

	private void _E001()
	{
		_E007.Clear();
		Vector3 vector = _E005 * 5f;
		for (int i = 0; i < 4; i++)
		{
			vector = Quaternion.Euler(0f, 40f, 0f) * vector;
			if (!Physics.Raycast(this.m__E002.Position, vector, 15f, _E5B4.HighPolyWithTerrainMask))
			{
				_E007.Enqueue(vector);
			}
		}
	}

	public override Status Update()
	{
		_E002();
		return Status.Running;
	}

	private void _E002()
	{
		if (_E006 > 0f)
		{
			_E006 -= Time.deltaTime;
			return;
		}
		_E003();
		_E004();
	}

	private void _E003()
	{
		UnityEngine.Random.seed = DateTime.Now.Second;
		_E006 = UnityEngine.Random.Range(5f, 10f);
	}

	private void _E004()
	{
		if (_E007.Count > 0)
		{
			Vector3 vector = _E007.Dequeue();
			this.m__E000._E01C(this.m__E001.position + vector);
		}
	}
}
