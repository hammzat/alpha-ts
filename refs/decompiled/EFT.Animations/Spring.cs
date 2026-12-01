using System;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
public class Spring
{
	public enum VecComponent
	{
		X,
		Y,
		Z
	}

	public Vector3 Zero;

	public float InputIntensity = 1f;

	public float ReturnSpeed = 0.1f;

	public AnimationCurve ReturnSpeedCurve;

	public bool UseCurve;

	public float Damping = 0.5f;

	public Vector3 Min = -Vector3.one * 180f;

	public Vector3 Max = Vector3.one * 180f;

	public float AccelerationMax = 10f;

	private AnimationCurve _curveLimitX;

	private AnimationCurve _curveLimitY;

	private AnimationCurve _curveLimitZ;

	protected float CurveTime;

	public bool Refrash;

	public float Softness = 4f;

	public VecComponent X;

	public VecComponent Y = VecComponent.Y;

	public VecComponent Z = VecComponent.Z;

	public Vector3 Velocity;

	public Vector3 Current;

	protected Vector3 ForceAccumulator;

	protected Vector3 ForceAccumulatorLimitless;

	public bool _update;

	public virtual void FixedUpdate(float dt)
	{
		if (_update)
		{
			Velocity += (_E6DA._E000(ForceAccumulator, AccelerationMax) + ForceAccumulatorLimitless) * InputIntensity;
			ForceAccumulator = Vector3.zero;
			ForceAccumulatorLimitless = Vector3.zero;
			_update = false;
			CurveTime = 0f;
		}
		if (UseCurve)
		{
			CurveTime += dt;
			Velocity -= (Current - Zero) * ReturnSpeedCurve.Evaluate(CurveTime) * ReturnSpeed;
		}
		else
		{
			Velocity -= (Current - Zero) * ReturnSpeed;
		}
		Velocity *= Damping;
		Current += Velocity;
	}

	public void Reset()
	{
		Current = Vector3.zero;
	}

	public Vector3 _E000()
	{
		return Zero + Current;
	}

	public Vector3 _E001()
	{
		return Current;
	}

	public Vector3 _E002()
	{
		Vector3 vector = _E000();
		return new Vector3(vector[(int)X], vector[(int)Y], vector[(int)Z]);
	}

	private Vector3 _E003(Vector3 _E000)
	{
		if (_curveLimitX == null || Refrash)
		{
			Refrash = false;
			_curveLimitX = _E004(Min.x, Max.x, Softness);
			_curveLimitY = _E004(Min.y, Max.y, Softness);
			_curveLimitZ = _E004(Min.z, Max.z, Softness);
		}
		_E000.x = _curveLimitX.Evaluate(_E000.x);
		_E000.y = _curveLimitY.Evaluate(_E000.y);
		_E000.z = _curveLimitZ.Evaluate(_E000.z);
		return _E000;
	}

	private static AnimationCurve _E004(float _E000, float _E001, float _E002 = 1f)
	{
		float num = 2f / _E002;
		AnimationCurve animationCurve = new AnimationCurve(new Keyframe(_E000 * _E002, _E000, 0f, 0f), new Keyframe(0f, 0f, num, num), new Keyframe(_E001 * _E002, _E001, 0f, 0f));
		WrapMode preWrapMode = (animationCurve.postWrapMode = WrapMode.Once);
		animationCurve.preWrapMode = preWrapMode;
		return animationCurve;
	}

	public void _E005(int _E000, float _E001)
	{
		ref Vector3 forceAccumulator = ref ForceAccumulator;
		int index2;
		int index = (index2 = _E000);
		float num = forceAccumulator[index2];
		forceAccumulator[index] = num + _E001;
		_update = true;
	}

	public void _E006(Vector3 _E000)
	{
		ForceAccumulator += _E000;
		_update = true;
	}

	public void _E007(int _E000, float _E001)
	{
		ref Vector3 forceAccumulatorLimitless = ref ForceAccumulatorLimitless;
		int index2;
		int index = (index2 = _E000);
		float num = forceAccumulatorLimitless[index2];
		forceAccumulatorLimitless[index] = num + _E001;
		_update = true;
	}

	public void _E008(Vector3 _E000)
	{
		ForceAccumulatorLimitless += _E000;
		_update = true;
	}
}
