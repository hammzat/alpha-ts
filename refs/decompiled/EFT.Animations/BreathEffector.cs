using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CW2.Animations;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
public class BreathEffector : IEffector
{
	public float Stiffness;

	public _E4E6 Physical;

	private Spring _handsRotationSpring;

	public float Intensity = 1f;

	[Header("Smooth Random")]
	private float _shakeIntensity = 1f;

	public SmoothRandom XRandom;

	public SmoothRandom YRandom;

	[Header("Curve Driven")]
	private float _breathIntensity = 1f;

	private float _breathFrequency = 1f;

	public AnimVal[] Curves;

	private _E6E3[] Processors;

	private float _cameraSensetivity = 1f;

	public void _E293(PlayerSpring _E000)
	{
		Processors = Curves.Select((AnimVal animVal) => new _E6E3(animVal)).ToArray();
		_handsRotationSpring = _E000.HandsRotation;
		_E6E3[] processors = Processors;
		foreach (_E6E3 obj in processors)
		{
			obj._E001(_E000.CameraRotation, _E000.HandsPosition, _E000.HandsRotation, _breathIntensity, _breathFrequency);
		}
	}

	public void _E294(float _E000)
	{
		if (Physical.O2.On)
		{
			_breathIntensity = 0.25f;
			_shakeIntensity = 0.25f;
		}
		else
		{
			float t = (Physical.Sprinting.Current + Physical.O2.Current) / (Physical.Sprinting.Capacity + Physical.O2.Capacity);
			_breathIntensity = Mathf.Clamp(Mathf.Lerp(4f, 1f, t), 1f, 1.5f) * Intensity;
			_shakeIntensity = Mathf.Clamp(Mathf.Lerp(4f, 1f, t), 1f, 1.5f) * Intensity;
			_breathFrequency = Mathf.Clamp(Mathf.Lerp(4f, 1f, t), 1f, 2.5f) * _E000;
			_cameraSensetivity = Mathf.Lerp(3f, 0f, t) * Intensity;
		}
		float y = YRandom._E000(_E000);
		float z = XRandom._E000(_E000);
		_handsRotationSpring._E006(new Vector3(0f, y, z) * _shakeIntensity);
		Processors[0]._E004(_breathFrequency, _breathIntensity);
		Processors[1]._E004(_breathFrequency, _breathIntensity * _cameraSensetivity);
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
