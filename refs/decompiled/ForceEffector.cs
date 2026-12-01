using System;
using EFT.Animations;
using UnityEngine;

[Serializable]
public class ForceEffector : IEffector
{
	[Serializable]
	public class Val
	{
		public ComponentType From;

		public Target To;

		public ComponentType Component;

		public float Intensity;

		private Spring _target;

		private int _component;

		private int _fromComponent;

		public void _E000(Spring _E000, Spring _E001, Spring _E002)
		{
			switch (To)
			{
			case Target.RootRotation:
				_target = _E000;
				break;
			case Target.HandsPosition:
				_target = _E001;
				break;
			case Target.HandsRotation:
				_target = _E002;
				break;
			}
			_component = (int)Component;
			_fromComponent = (int)From;
		}

		public void _E001(Vector3 _E000)
		{
			_target._E007(_component, _E000[_fromComponent] * Intensity);
		}
	}

	public float Intensity = 1f;

	[_E171("From 60;To 120;Component 60;Intensity 80", false)]
	public Val[] Vals;

	private bool _initialized;

	private readonly _E5BA _forceSum = new _E5BA(6);

	private Vector3 _force;

	private int _framesLeft;

	private Spring CameraRotationSpring;

	[SerializeField]
	private float _eulersNoiseXYMaxValue = 0.5f;

	[SerializeField]
	private float _eulersNoiseZMaxValue = 1f;

	public void _E293(PlayerSpring _E000)
	{
		CameraRotationSpring = _E000.CameraRotation;
		Val[] vals = Vals;
		foreach (Val val in vals)
		{
			val._E000(_E000.CameraRotation, _E000.CameraPosition, _E000.HandsRotation);
		}
	}

	public void _E294(float _E000)
	{
		if (_framesLeft >= 0)
		{
			_framesLeft--;
			_forceSum._E001(_force);
			_force = _forceSum.Average;
			Val[] vals = Vals;
			foreach (Val val in vals)
			{
				val._E001(_force);
			}
			_force = Vector3.zero;
		}
	}

	public string _E295()
	{
		throw new NotImplementedException();
	}

	public void _E000(Vector3 _E000, float _E001 = 1f)
	{
		_force += _E000.normalized * Mathf.Clamp(Intensity * _E001 * 0.0005f, 0.0003f, 0.0006f);
		_framesLeft = _forceSum.Length;
		Vector3 vector = new Vector3(UnityEngine.Random.Range(0f - _eulersNoiseXYMaxValue, _eulersNoiseXYMaxValue), UnityEngine.Random.Range(0f - _eulersNoiseXYMaxValue, _eulersNoiseXYMaxValue), UnityEngine.Random.Range(0f - _eulersNoiseZMaxValue, _eulersNoiseZMaxValue)) * _E001;
		if (CameraRotationSpring != null)
		{
			CameraRotationSpring._E006(vector);
		}
		else
		{
			Debug.LogError(_E914._E000(43132));
		}
	}
}
