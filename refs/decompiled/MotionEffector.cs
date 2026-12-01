using System;
using EFT.Animations;
using UnityEngine;

[Serializable]
public class MotionEffector : IEffector
{
	public float RotationInputClamp = 300f;

	private Vector3 _lastPosition;

	private Vector3 _lastForward;

	[HideInInspector]
	public Vector3 PositionVelocity;

	[HideInInspector]
	public Vector2 RotationVelocity;

	[HideInInspector]
	public Vector3 PositionAcceleration;

	[HideInInspector]
	public Vector2 RotationAcceleration;

	private Vector3 _lastPositionVelocity;

	private Vector2 _lastRotationVelocity;

	private _E5B9 _rotVelSum = new _E5B9(8);

	private _E5B9 _rotAccSum = new _E5B9(8);

	private Vector3 lastRotation;

	private Vector2 v;

	private _E6E0[] _mouseProcessors;

	private _E6E0[] _movementProcessors;

	public MotionEffectorParameters MouseParameters;

	public MotionEffectorParameters MovementParameters;

	public float Intensity = 1f;

	[_E171("From 120;To 120;Component 60;Intensity 80", false)]
	private bool _initialized;

	private Vector3 v2;

	private Vector3 v3;

	public Transform Transform { get; set; }

	public void _E293(PlayerSpring _E000)
	{
		_mouseProcessors = _E6E0._E000(MouseParameters);
		_movementProcessors = _E6E0._E000(MovementParameters);
		Transform = _E000.TrackingTransform;
		_E6E0[] mouseProcessors = _mouseProcessors;
		foreach (_E6E0 obj in mouseProcessors)
		{
			obj._E001(null, _E000.HandsPosition, _E000.HandsRotation);
		}
		_E6E0[] movementProcessors = _movementProcessors;
		foreach (_E6E0 obj2 in movementProcessors)
		{
			obj2._E001(_E000.CameraRotation, _E000.HandsPosition, _E000.HandsRotation);
		}
	}

	public void _E000(float _E000)
	{
		PositionVelocity = Vector3.SmoothDamp(PositionVelocity, Transform.InverseTransformDirection(Transform.position - _lastPosition) / _E000, ref v2, MovementParameters.VelSmooth);
		_lastPosition = Transform.position;
		PositionAcceleration = Vector3.SmoothDamp(PositionAcceleration, PositionVelocity - _lastPositionVelocity, ref v3, MovementParameters.AccSmooth);
		_lastPositionVelocity = PositionVelocity;
		RotationVelocity = _E001() / _E000;
		RotationVelocity.x = Mathf.Clamp(RotationVelocity.x, 0f - RotationInputClamp, RotationInputClamp);
		RotationVelocity.y = Mathf.Clamp(RotationVelocity.y, 0f - RotationInputClamp, RotationInputClamp);
		RotationAcceleration = Vector2.SmoothDamp(RotationAcceleration, RotationVelocity - _lastRotationVelocity, ref v, MouseParameters.AccSmooth);
		_lastRotationVelocity = RotationVelocity;
		_rotVelSum._E001(RotationVelocity);
		RotationVelocity = _rotVelSum.Average;
		_rotAccSum._E001(RotationAcceleration);
		RotationAcceleration = _rotAccSum.Average;
	}

	private Vector2 _E001()
	{
		Vector3 vector = Transform.InverseTransformDirection(_lastForward);
		Vector2 result = new Vector2
		{
			y = Mathf.Atan2(vector.z, vector.y) * 57.29578f - 90f,
			x = (0f - Mathf.Atan2(vector.x, vector.z)) * 57.29578f
		};
		_lastForward = Transform.forward;
		return result;
	}

	public void _E294(float _E000)
	{
		_E000 *= Intensity;
		_E6E0[] mouseProcessors = _mouseProcessors;
		foreach (_E6E0 obj in mouseProcessors)
		{
			obj._E002(this, _E000);
		}
		_E6E0[] movementProcessors = _movementProcessors;
		foreach (_E6E0 obj2 in movementProcessors)
		{
			obj2._E002(this, _E000);
		}
	}

	public string _E295()
	{
		return string.Format(_E914._E000(43103), RotationVelocity, RotationAcceleration, PositionAcceleration * 100f, PositionVelocity * 100f);
	}
}
