using System.Collections.Generic;
using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "Aiming")]
public class Aiming : ActionNode
{
	public bool SetZeroAngle;

	private BotOwner _E000;

	private Transform _E001;

	private Vector3 _E002;

	private float _E003;

	private AnimationCurve _E004;

	private float _E005;

	private BotAimingSettings _E006;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = _E000.WeaponRoot;
		_E003 = _E000.Settings.ScatteringPerMeter;
		_E006 = BotAimingSettings.Instance;
		if (_E003 <= 0f)
		{
			_E003 = 0.01f;
		}
		_E004 = _E006.HandOscillationCurve;
		_E004.postWrapMode = WrapMode.Loop;
	}

	public override Status Update()
	{
		if (SetZeroAngle)
		{
			_E000._E014(0f);
			return Status.Success;
		}
		Dictionary<_E44B, _E0FF> enemyInfos = _E000.Memory.EnemyInfos;
		foreach (KeyValuePair<_E44B, _E0FF> item in enemyInfos)
		{
			_E0FF value = item.Value;
			if (!value.CanShoot)
			{
				continue;
			}
			_E002 = value._E002();
			Vector3 vector = _E002 - _E001.position;
			float magnitude = vector.magnitude;
			float num = _E004.Evaluate(Time.realtimeSinceStartup);
			_E005 = magnitude * _E003;
			float num2 = _E005 * num;
			float f = (0f - vector.y + num2) / magnitude;
			f = 57.29578f * Mathf.Asin(f);
			float num3 = 10f / magnitude;
			_E000._E014(f + num3);
			if (Mathf.Abs(Mathf.DeltaAngle(_E000.GetPlayer.Rotation.y, f)) > 5f)
			{
				return Status.Running;
			}
			return Status.Success;
		}
		return Status.Error;
	}
}
