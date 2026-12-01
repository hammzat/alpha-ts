using System;
using UnityEngine;

namespace EFT;

[Serializable]
public class MovementState
{
	protected _E4FB MovementContext;

	protected AnimatorStateInfo CurrentStateInfo;

	public EPlayerState Name;

	public float RotationSpeedClamp = 99f;

	public float StateSensitivity = 1f;

	public float AnimationAuthority;

	public float AuthoritySpeed = 4f;

	protected bool StickToGround = true;

	protected Vector3 _g;

	protected Vector3 _currentDownForce;

	protected float FreefallTime
	{
		get
		{
			return MovementContext.FreefallTime;
		}
		set
		{
			MovementContext.FreefallTime = value;
		}
	}

	public virtual bool CanLoot => true;

	public virtual void _E1FF(_E4FB _E000)
	{
		MovementContext = _E000;
		_g = Physics.gravity;
	}

	public void _E000(Animator _E000, AnimatorStateInfo _E001, int _E002)
	{
		CurrentStateInfo = _E001;
		if (MovementContext != null)
		{
			MovementContext._E02B(this);
		}
	}

	public void _E001(Animator _E000, AnimatorStateInfo _E001, int _E002)
	{
		CurrentStateInfo = _E001;
		if (MovementContext != null)
		{
			if (MovementContext.OverridenState != null)
			{
				MovementContext.OverridenState.ManualAnimatorMoveUpdate(MovementContext.LastDeltaTime);
			}
			else if (MovementContext.CurrentState == this)
			{
				ManualAnimatorMoveUpdate(MovementContext.LastDeltaTime);
			}
		}
	}

	public void _E002(Animator _E000, AnimatorStateInfo _E001, int _E002)
	{
		CurrentStateInfo = _E001;
	}

	public virtual void _E1F5(bool _E000)
	{
	}

	public virtual void _E1F6(bool _E000)
	{
	}

	protected virtual void ManualAnimatorMoveUpdate(float deltaTime)
	{
		ProcessRotation(deltaTime);
		ProcessAnimatorMovement(deltaTime);
	}

	protected void ProcessRotation(float deltaTime)
	{
		if (Mathf.Abs(MovementContext.HandsToBodyAngle) > MovementContext.TrunkRotationLimit)
		{
			ProcessUpperbodyRotation(deltaTime);
		}
		else
		{
			ProcessBodyRotation();
		}
		Debug.DrawRay(MovementContext.TransformPosition + 1.5f * Vector3.up, MovementContext.TransformForwardVector, Color.red);
		Debug.DrawRay(MovementContext.TransformPosition + 1.5f * Vector3.up, Quaternion.Euler(0f, MovementContext.Yaw, 0f) * Vector3.forward, Color.green);
	}

	protected void ProcessUpperbodyRotation(float deltaTime)
	{
		float num = Mathf.DeltaAngle((float)Math.Sign(MovementContext.HandsToBodyAngle) * MovementContext.TrunkRotationLimit, MovementContext.HandsToBodyAngle);
		MovementContext._E203(Quaternion.Lerp(MovementContext.TransformRotation, MovementContext.TransformRotation * Quaternion.Euler(0f, num, 0f), 30f * deltaTime));
		MovementContext._E012(num * 40f);
	}

	protected void ProcessBodyRotation()
	{
		MovementContext._E012(10f * Mathf.DeltaAngle(MovementContext.PreviousYaw, MovementContext.Yaw));
	}

	protected virtual void LimitMotion(ref Vector3 motion)
	{
		MovementContext._E207(ref motion);
	}

	protected virtual void ProcessAnimatorMovement(float deltaTime)
	{
		Vector3 motion = MovementContext.PlayerAnimator.DeltaPosition;
		if (StickToGround)
		{
			motion += _g * FreefallTime * deltaTime;
		}
		if (MovementContext.IsGrounded)
		{
			FreefallTime = deltaTime;
		}
		else
		{
			FreefallTime += deltaTime;
		}
		LimitMotion(ref motion);
		MovementContext._E202(motion);
		MovementContext._E203(MovementContext.TransformRotation * MovementContext.PlayerAnimator.DeltaRotation);
	}

	public virtual void _E1FA(Vector2 _E000)
	{
	}

	public virtual void _E209(Vector2 _E000)
	{
		if (!(RotationSpeedClamp <= 0f))
		{
			_E000 = MovementContext._E024(_E000) * StateSensitivity;
			if (_E000.magnitude > RotationSpeedClamp)
			{
				_E000 *= RotationSpeedClamp / _E000.magnitude;
			}
			MovementContext.Rotation += _E000;
		}
	}

	public virtual void _E201(bool _E000)
	{
		throw new NotImplementedException(_E914._E000(3662));
	}

	public virtual void _E1F7(bool _E000, Action _E001)
	{
		throw new NotImplementedException(_E914._E000(54768));
	}

	public virtual void _E1F8(bool _E000, Action _E001)
	{
	}

	public virtual void _E20A(bool _E000)
	{
	}

	public virtual void _E20B(bool _E000)
	{
		MovementContext.PlayerAnimator._E008(_E000);
	}

	public virtual void _E20C(bool _E000)
	{
		MovementContext.PlayerAnimator._E008(_E000);
	}

	public virtual void _E20D(float _E000)
	{
		MovementContext._E013(MovementContext.PoseLevel + _E000, _E001: false, 1f);
	}

	public void _E003(float _E000)
	{
		MovementContext._E018(MovementContext.ClampedSpeed + _E000);
	}

	public virtual void _E200(float _E000)
	{
		MovementContext._E017(_E000);
	}

	public virtual void _E1FD()
	{
	}

	public virtual void _E1FB()
	{
	}

	public virtual void _E20E()
	{
		MovementContext.IsInPronePose = true;
	}

	public virtual void _E1FC(bool _E000, bool _E001 = false)
	{
	}

	public virtual void _E1F9(WorldInteractiveObject _E000, EInteractionType _E001)
	{
	}

	public virtual void _E1FE(int _E000)
	{
	}

	public virtual _E4C4 _E20F()
	{
		_E4C4 obj = new _E4C4();
		obj.StateName = Name;
		return obj;
	}

	public virtual void Reset(_E4C4 info)
	{
	}
}
