using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "")]
public class LookToEnemy : ActionNode
{
	public float TurnSpeed = 10f;

	private float _E000;

	private BotOwner _E001;

	private float _E002;

	private AnimationCurve _E003;

	private BotAimingSettings _E004;

	private _E0DE _E005;

	public override void Awake()
	{
		_E001 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E004 = BotAimingSettings.Instance;
		_E003 = _E004.HandOscillationCurve;
		_E003.postWrapMode = WrapMode.Loop;
		_E005 = _E001.Settings;
		_E000 = _E005.ScatteringPerMeter;
		if (_E000 <= 0f)
		{
			_E000 = 0.01f;
		}
	}

	public override Status Update()
	{
		if (_E001.GetPlayer.IsSprintEnabled)
		{
			_E001.GetPlayer._E115(_E000: false);
			return Status.Running;
		}
		_E0FF goalEnemy = _E001.Memory.GoalEnemy;
		Vector3 position;
		if (goalEnemy != null)
		{
			position = goalEnemy.Person.Transform.position;
		}
		else
		{
			_E0FF obj = _E001.Memory._E002(_E001.GetPlayer.Position);
			if (obj == null)
			{
				return Status.Error;
			}
			position = obj.Person.Transform.position;
		}
		Vector3 vector = position - _E001.GetPlayer.Position;
		float magnitude = vector.magnitude;
		vector.y = 0f;
		Vector3 to = -_E001.GetPlayer.WeaponRoot.up;
		to.y = 0f;
		float num = Mathf.Abs(Vector3.Angle(vector, to));
		float num2 = Mathf.Clamp(TurnSpeed / num, 0.05f, 1f);
		float num3 = _E003.Evaluate(Time.realtimeSinceStartup);
		_E002 = magnitude * _E000;
		_E001._E01C(position - _E001.GetPlayer.WeaponRoot.right * 0.2f + _E001.Transform.right * (_E002 * num3), num2);
		return (!(num > 5f)) ? Status.Success : Status.Running;
	}
}
