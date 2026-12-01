using System;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
public class RecoilSpring : Spring
{
	public override void FixedUpdate(float dt)
	{
		if (_update)
		{
			Velocity += (_E6DA._E000(ForceAccumulator, AccelerationMax) + ForceAccumulatorLimitless) * InputIntensity;
			ForceAccumulator = Vector3.zero;
			ForceAccumulatorLimitless = Vector3.zero;
			_update = false;
			CurveTime = Mathf.Min(Current.sqrMagnitude, CurveTime);
		}
		Velocity *= Damping;
		if (UseCurve)
		{
			CurveTime += dt;
			Velocity -= (Current - Zero) * ReturnSpeedCurve.Evaluate(CurveTime) * ReturnSpeed;
		}
		else
		{
			Velocity -= (Current - Zero) * ReturnSpeed;
		}
		Current += Velocity;
	}
}
