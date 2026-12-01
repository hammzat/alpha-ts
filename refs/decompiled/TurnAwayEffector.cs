using System;
using System.Linq;
using EFT;
using EFT.Animations;
using UnityEngine;

[Serializable]
public class TurnAwayEffector : IEffector
{
	[Serializable]
	public class AnimVal
	{
		public enum ComponentType
		{
			X,
			Y,
			Z
		}

		public float Intensity;

		public float AltIntensity;

		public AnimationCurve Curve;

		public ComponentType Component;

		private int _component;

		public void _E000()
		{
			_component = (int)Component;
		}

		public void _E001(ref Vector3 _E000, float _E001, float _E002)
		{
			_E000[_component] = Curve.Evaluate(_E001) * Mathf.Lerp(AltIntensity, Intensity, _E002);
		}
	}

	[Range(0f, 1f)]
	public float OverlapValue;

	public TurnAwayPose[] Stick2Wall;

	public TurnAwayPose[] Stick2WallTp;

	private TurnAwayPose _currentPose;

	private EPointOfView _pov = EPointOfView.ThirdPerson;

	private int _wTyp = 1;

	public Vector3 Cross;

	private Vector3 _position;

	private Vector3 _rotation;

	public float SmoothTime = 10f;

	public float MaximuOverlapAt = 0.4f;

	public float Overlap;

	public Vector3 Direction;

	public float _weightUpDown = 1f;

	public float direction = 0.5f;

	private float target = 1f;

	public int Weapon
	{
		set
		{
			_wTyp = value;
			_E000();
		}
	}

	public EPointOfView PointOfView
	{
		set
		{
			_pov = value;
			_E000();
		}
	}

	public Vector3 Position => _position;

	public Vector3 Rotation => _rotation;

	public void _E000()
	{
		_currentPose = ((_pov != EPointOfView.FirstPerson) ? Stick2WallTp[_wTyp] : Stick2Wall[_wTyp]);
	}

	public void _E293(PlayerSpring _E000)
	{
		foreach (TurnAwayPose item in Stick2Wall.Concat(Stick2WallTp))
		{
			AnimVal[] pos = item.Pos;
			foreach (AnimVal animVal in pos)
			{
				animVal._E000();
			}
			AnimVal[] rot = item.Rot;
			foreach (AnimVal animVal2 in rot)
			{
				animVal2._E000();
			}
		}
		this._E000();
	}

	public void _E294(float _E000)
	{
		if (Overlap > 0.015f)
		{
			float num = ((!(Cross.y > 0f)) ? 0.2f : 0.4f);
			direction = (Direction.y + 1f + num) / 2f;
			if (Mathf.Abs(_weightUpDown - direction) > 0.55f)
			{
				target = (Mathf.Sign(Direction.y + num) + 1f) / 2f;
			}
			_weightUpDown = Mathf.Lerp(_weightUpDown, target, 10f * _E000);
		}
		float num2 = Mathf.Clamp01(Overlap / MaximuOverlapAt);
		OverlapValue = Mathf.Lerp(OverlapValue, num2, (!(num2 > OverlapValue)) ? (SmoothTime / 2f * _E000) : (SmoothTime * _E000));
		_position = Vector3.zero;
		AnimVal[] pos = _currentPose.Pos;
		foreach (AnimVal animVal in pos)
		{
			animVal._E001(ref _position, OverlapValue, _weightUpDown);
		}
		_rotation = Vector3.zero;
		AnimVal[] rot = _currentPose.Rot;
		foreach (AnimVal animVal2 in rot)
		{
			animVal2._E001(ref _rotation, OverlapValue, _weightUpDown);
		}
	}

	public string _E295()
	{
		throw new NotImplementedException();
	}
}
