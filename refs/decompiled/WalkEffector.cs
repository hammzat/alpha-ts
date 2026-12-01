using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using UnityEngine;

[Serializable]
public class WalkEffector : IEffector
{
	public enum EWalkPreset
	{
		normal,
		lame,
		sprint,
		duck
	}

	public float StepFrequency = 1f;

	public float Intensity = 1f;

	public float SideSpeedMultyplyer = 1.6f;

	public float BackSpeedMultyplyer = 2f;

	public float Treshold = 0.01f;

	private Vector3 _lastPosition;

	private bool _isWalking;

	public WalkPreset[] Presets;

	public _E6E3[][] PresetProcessors;

	public Vector2[] IntensityMinMax = new Vector2[2]
	{
		new Vector2(0.5f, 1.33f),
		new Vector2(0.5f, 0.7f)
	};

	public EWalkPreset CurrentWalkPreset;

	public int LegsBroken;

	public EPlayerPose Pose = EPlayerPose.Stand;

	private float _speed;

	public Transform Transform { get; set; }

	public float Speed
	{
		get
		{
			return _speed;
		}
		set
		{
			_speed = value;
			Vector2 vector = ((CurrentWalkPreset != EWalkPreset.duck) ? IntensityMinMax[0] : IntensityMinMax[1]);
			Intensity = Mathf.Lerp(vector.x, vector.y, _speed);
		}
	}

	public void _E293(PlayerSpring _E000)
	{
		PresetProcessors = Presets.Select((WalkPreset walkPreset) => walkPreset.Curves.Select((AnimVal animVal) => new _E6E3(animVal)).ToArray()).ToArray();
		Transform = _E000.TrackingTransform;
		foreach (_E6E3 item in PresetProcessors.SelectMany((_E6E3[] result) => result))
		{
			item._E001(_E000.CameraRotation, _E000.HandsPosition, _E000.HandsRotation, Intensity, StepFrequency, _E005: true);
		}
	}

	public void _E294(float _E000)
	{
		Vector3 vector = Transform.InverseTransformDirection(Transform.position - _lastPosition);
		_lastPosition = Transform.position;
		vector.z = ((!(vector.z > 0f)) ? (vector.z * BackSpeedMultyplyer) : vector.z);
		float magnitude = new Vector2(vector.x * SideSpeedMultyplyer, vector.z).magnitude;
		float stepFrequency = StepFrequency;
		if (magnitude > Treshold * Time.deltaTime)
		{
			_isWalking = true;
			_E6E3[] array = PresetProcessors[(int)CurrentWalkPreset];
			foreach (_E6E3 obj in array)
			{
				obj._E004(_E000 * stepFrequency, Intensity);
			}
		}
		else if (_isWalking)
		{
			_isWalking = false;
			_E6E3[] array2 = PresetProcessors[(int)CurrentWalkPreset];
			foreach (_E6E3 obj2 in array2)
			{
				obj2._E000(Intensity, stepFrequency);
				obj2._E005();
			}
		}
	}

	public string _E295()
	{
		throw new NotImplementedException();
	}

	public void _E000()
	{
		Speed = _speed;
	}

	[CompilerGenerated]
	private static _E6E3[] _E001(WalkPreset _E000)
	{
		return _E000.Curves.Select((AnimVal animVal) => new _E6E3(animVal)).ToArray();
	}

	[CompilerGenerated]
	private static IEnumerable<_E6E3> _E002(_E6E3[] _E000)
	{
		return _E000;
	}

	[CompilerGenerated]
	private static _E6E3 _E003(AnimVal _E000)
	{
		return new _E6E3(_E000);
	}
}
