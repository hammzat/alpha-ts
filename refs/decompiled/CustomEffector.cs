using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using UnityEngine;

[Serializable]
public class CustomEffector : IEffector
{
	public WalkPreset AimPose;

	public _E6E3[] _aimPose;

	private float _initAimRotation;

	public Player.ValueBlender _poseTime = new Player.ValueBlender
	{
		Speed = 4f
	};

	private float _poseNormalTime;

	private float _aimTarget;

	public Vector3 Offset => new Vector3(-0.002f, 0f, 0.02f) * (1f - _poseTime.Value);

	public bool Aim
	{
		set
		{
			_poseTime.Target = (value ? 1 : 0);
			_aimPose[0].Processors[1].Intensity = ((_poseTime.Target != 1f) ? (0f - _initAimRotation) : _initAimRotation);
		}
	}

	public void _E293(PlayerSpring _E000)
	{
		_aimPose = AimPose.Curves.Select((AnimVal animVal) => new _E6E3(animVal)).ToArray();
		_E6E3[] aimPose = _aimPose;
		foreach (_E6E3 obj in aimPose)
		{
			obj._E001(null, _E000.HandsPosition, _E000.HandsRotation);
		}
		_initAimRotation = AimPose[0].Vals[1].Intensity;
	}

	public void _E294(float _E000)
	{
		if (!(_poseTime.Value < float.Epsilon))
		{
			_E6E3[] aimPose = _aimPose;
			foreach (_E6E3 obj in aimPose)
			{
				obj._E003(_poseTime.Value, _E000);
			}
		}
	}

	public string _E295()
	{
		throw new NotImplementedException();
	}

	[CompilerGenerated]
	private static _E6E3 _E000(AnimVal _E000)
	{
		return new _E6E3(_E000);
	}
}
